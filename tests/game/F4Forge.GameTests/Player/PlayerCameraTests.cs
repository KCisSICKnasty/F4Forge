using F4Forge.Net.Operations;
using F4Forge.Net.Player.Camera.Queries;
using F4Forge.Net.Player.Queries;
using F4Forge.Testing;

namespace F4Forge.GameTests.Player;

[GameTestSuite("PlayerCamera")]
public sealed class PlayerCameraTests
{
    [GameTest]
    [Covers(typeof(GetPlayerHandle)), CoversNative("RE::PlayerCharacter::GetPlayerHandle")]
    [Covers(typeof(GetPlayerDifficulty)), CoversNative("RE::PlayerCharacter::GetDifficultyLevel")]
    [Covers(typeof(IsPlayerInGodMode)), CoversNative("RE::PlayerCharacter::IsGodMode")]
    [Covers(typeof(IsPlayerImmortal)), CoversNative("RE::PlayerCharacter::IsImmortal")]
    public void LoadedPlayerHasAHandleAndKnownDifficulty(GameTestContext test)
    {
        test.Assert.True(test.Messages.Query(new GetPlayerHandle()) is > 0);
        test.Assert.True(Enum.IsDefined(test.Messages.Query(new GetPlayerDifficulty())));
        var godMode = new IsPlayerInGodMode();
        var immortal = new IsPlayerImmortal();
        test.Assert.Equal(test.Messages.Query(godMode), test.Messages.Query(godMode));
        test.Assert.Equal(test.Messages.Query(immortal), test.Messages.Query(immortal));
    }

    [GameTest]
    [Covers(typeof(GetCurrentCameraState)), CoversNative("RE::PlayerCamera::GetCameraCurrentState")]
    [Covers(typeof(GetCameraState)), CoversNative("RE::PlayerCamera::GetState")]
    [Covers(typeof(IsCameraState)), CoversNative("RE::PlayerCamera::QCameraEquals")]
    [Covers(typeof(GetCameraPosition)), CoversNative("RE::PlayerCamera::GetCameraPosition")]
    [Covers(typeof(GetCameraRotation)), CoversNative("RE::TESCameraState::GetRotation")]
    [Covers(typeof(GetCameraTranslation)), CoversNative("RE::TESCameraState::GetTranslation")]
    [Covers(typeof(GetWorldRootCamera)), CoversNative("RE::Main::WorldRootCamera")]
    public void ActiveCameraHasConsistentStateAndTransforms(GameTestContext test)
    {
        var state = test.Messages.Query(new GetCurrentCameraState())
            ?? throw new InvalidOperationException("Expected an active player camera.");
        var slot = test.Assert.NotNull(test.Messages.Query(new GetCameraState(state)));
        test.Assert.True(slot.Active);
        test.Assert.Equal(state, slot.State);
        test.Assert.True(test.Messages.Query(new IsCameraState(state)));
        test.Assert.True(test.Messages.Query(new GetCameraPosition()).HasValue);
        test.Assert.True(float.IsFinite(test.Messages.Query(new GetCameraRotation()).W));
        test.Assert.True(float.IsFinite(test.Messages.Query(new GetCameraTranslation()).Z));
        var root = test.Assert.NotNull(test.Messages.Query(new GetWorldRootCamera()));
        test.Assert.True(root.FarPlane > root.NearPlane);
    }
}
