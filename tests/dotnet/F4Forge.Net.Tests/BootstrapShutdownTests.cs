using System.Runtime.InteropServices;
using F4Forge.Net.Hosting;
using F4Forge.Net.Interop;
using F4Forge.Net.Messaging;

namespace F4Forge.Net.Tests;

public sealed partial class BootstrapShutdownTests
{
    [LibraryImport("F4Forge.TestTransport", EntryPoint = "TestCreate")]
    private static partial ChannelBinding Create();

    [LibraryImport("F4Forge.TestTransport", EntryPoint = "TestDestroy")]
    private static partial void Destroy();

    // Use the actual unmanaged entry points so this exercises transport detachment,
    // including the period when the plugin is still completing asynchronous startup.
    private static unsafe int Start(ChannelBinding channel, string directory)
    {
        delegate* unmanaged[Cdecl]<Bootstrap.Arguments*, int> start = &Bootstrap.Start;
        fixed (char* path = directory)
        {
            var arguments = new Bootstrap.Arguments { Channel = channel, Directory = path };
            return start(&arguments);
        }
    }

    private static unsafe int Stop()
    {
        delegate* unmanaged[Cdecl]<int> stop = &Bootstrap.Stop;
        return stop();
    }

    [Fact]
    public async Task StopDetachesBeforeCleanupAndRejectsOverlappingStartup()
    {
        var root = Directory.CreateTempSubdirectory("F4Forge.Stop.");
        var plugin = root.CreateSubdirectory("Data/F4ForgeNet/Fixture").FullName;
        var host = root.CreateSubdirectory("Data/F4SE/Plugins").FullName;
        var release = Path.Combine(plugin, "release-start");
        var disposed = Path.Combine(plugin, "disposed");
        var binding = Create();
        try
        {
            foreach (var name in new[] { "Fixture.dll", "FixtureDependency.dll" })
            {
                File.Copy(Path.Combine(AppContext.BaseDirectory, name), Path.Combine(plugin, name));
            }
            File.WriteAllText(Path.Combine(plugin, "async-start"), string.Empty);
            File.WriteAllText(Path.Combine(plugin, "ignore-cancellation"), string.Empty);

            Assert.Equal(0, Start(binding, host));
            var observer = new NativeChannel(binding);
            Assert.Equal(plugin, observer.Call<string>("fixture.starting", null));
            Assert.Equal(0, Stop());
            Assert.Equal(0, Stop());
            var error = Assert.Throws<MessageException>(() => observer.Call<string>("fixture.starting", null));
            Assert.Equal("method_not_found", error.Code);
            Assert.False(File.Exists(disposed));
            Assert.NotEqual(0, Start(binding, host));

            File.WriteAllText(release, string.Empty);
            // A new, empty host may start only after DisposeAsync has finished
            // writing the marker and the previous transport is fully detached.
            var nextHost = root.CreateSubdirectory("Next/Data/F4SE/Plugins").FullName;
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(10));
            while (Start(binding, nextHost) != 0)
            {
                await Task.Delay(10, timeout.Token);
            }
            Assert.Equal("disposed\n", await File.ReadAllTextAsync(disposed, timeout.Token));
            Assert.Equal(0, Stop());
        }
        finally
        {
            File.WriteAllText(release, string.Empty);
            Stop();
            Destroy();
            root.Delete(recursive: true);
        }
    }
}
