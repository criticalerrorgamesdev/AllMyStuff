# AllMyStuff and the Windows workspace

Only the main Windows x64 window participates, using product ID 3. Drag the grip to the left or top of another participating window to create a sidebar or tabs. Drag an entry away to detach it. The footer shows the version and existing performance readings. A dash means a reading is unavailable.

The application links the small connector in `gui/src-tauri/dock`. It verifies the SHA-256 of the exact sibling `CEC Shared` workspace DLL named by `WorkspacePin.h` before loading it. A missing or mismatched DLL leaves the standalone window in use. The connector does not download the workspace. Keep the folder and hash together when updating the pin.

The workspace receives the product title, icon, layout and visible update state. It cannot initiate an update or install another app from this host. AllMyStuff keeps its own updater and restart decisions. The installer and self-update archive require no bundled Node runtime or marketplace helper for this integration.

The handoff waits for the existing PIN guard to signal a safe screen. Popouts, remote screens and terminal windows do not attach.

The Windows connector targets Dock-52380e6a454e58abcdb1c221. Grouped windows use one native outline, 6 DIP resize edges and the monitor work area when maximized. The WebView uses physical frame metrics converted once at the display scale. The shared 38 DIP footer stays outside the scrolling body and blends into the sidebar. The main app stays independent when the matching component is missing.

## Local checks

Run these commands from `gui` with the project dependencies, CMake and Visual Studio 2022 installed.

```powershell
pnpm check
pnpm build
node --test src/cec-workspace.test.mjs
cmake -S tests -B src-tauri/target/dock-test -G "Visual Studio 17 2022" -A x64
cmake --build src-tauri/target/dock-test --config Release
ctest --test-dir src-tauri/target/dock-test -C Release --output-on-failure
```

With matching CEC Dock SDK sources available, add `-DCEC_DOCK_SDK=<absolute-path>` to the configure command to include the hidden two-window test. Its local fixture simulates tab selection, reveal notifications, cancellation and restart in three navigation modes. It never starts the desktop services or calls an installer.

Before shipping, verify the packaged app with and without the pinned component, in-place upgrades, repair and removal on an isolated Windows machine. Check first-frame restoration after a real restart, including a locked startup. The hidden fixture cannot establish those results.
