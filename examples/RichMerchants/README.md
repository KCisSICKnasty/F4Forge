# Rich Merchants

This F4Forge example tops up the current merchant's caps when the barter menu
opens. It adds only the difference between the current balance and the configured
minimum. Merchants at or above the minimum keep their existing balance. Starting
a new game, loading a save, and trading within an already open menu do not trigger
top-ups. When the menu uses a temporary inventory, the plugin also updates that
copy so the new balance is available in the current trade.

The plugin uses the inventory reference reported by the barter menu, including
references for DLC, mod-added, and settlement merchants. It skips a top-up if
the inventory is unavailable.

## Build and install

From the repository root:

```powershell
.\examples\RichMerchants\build-archive.ps1
```

Extract `examples/RichMerchants/dist/RichMerchants-1.0.0.zip` into the Fallout 4
directory containing `Fallout4.exe`. The archive contains only
`Data/F4ForgeNet/RichMerchants.dll`. Use a F4Forge build that
includes the barter menu and inventory operations.

In Dear Modding UI, open **RichMerchants → Settings** and set
**[Merchants] MinimumCaps**. Without the UI, edit the same key in the
`RichMerchants-*.cfg` file generated under `Data/F4ForgeNet/Config/`.
The default is `5000`; use `0` to disable future top-ups. The chosen value takes
effect the next time barter opens. Caps already added to a save are not removed
when the plugin is disabled.
