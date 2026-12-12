# Game exit

The F4SE entry point arms this hook after all components start successfully.
Startup failures still use the rollback in `Components::Start`.

## Shutdown boundary

On Fallout 4 1.11.240 the entry function (Address Library ID 4812562) calls the
main loop (4484191) at offset 0x1B. The next call, at 0x20, starts engine
shutdown (2228909). The loop handles the main menu reset internally. The
quit branch returns to the caller, outside F4Forge event leases and dispatch.
Stopping inside an event callback would wait for that callback to finish.

Installation checks the runtime, both direct call targets and the shutdown
prologue before enabling MinHook. The detour accepts only the expected return
address on the game thread. It claims the host once, stops components in reverse
startup order and forwards control to the engine. The trampoline stays valid
for the rest of the process. There is no fallback during DLL detach.

## Verification

The standalone `F4Forge.GameExit.Tests` target uses a synthetic call site and a
real MinHook detour on a test function. Run it with `scripts/test-modules.ps1`.
Before enabling a new runtime, verify its call sequence and ABI in the executable.

In game, check the `game.exit` hook status and the installation message in
`F4Forge.log`. Return to the main menu and load a save. The host should still
respond. Quit to desktop and check for exactly one pair of messages in order.

```text
Stopping components on game exit.
Components stopped before engine shutdown.
```

The second message confirms that native shutdown returned. Managed asynchronous
cleanup can still be in progress when the process exits.
