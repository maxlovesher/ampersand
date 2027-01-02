# Ampersand interaction preview

## Inspection and plan

At 55caa4a both commits contain only documentation and a 2080 x 620 promotional sheet. The README describes walks, naps, character selection, local Claude Code and Codex reactions, and update checks. The actual implementation and integration contracts are unavailable. The sheet includes eight poses with baked-in props and backgrounds. No editable rig or sound files are present.

1. Build a reusable local state model, gesture recognizer, motion and reaction priorities. Adapt existing poses at runtime in a separate Windows host.
2. Add feeding, personality, saved needs and dialogue. Exercise state transitions before adding autonomous play.
3. Layer costume actions, opt-in simulated cursor chase, mischief, toys and games over the same controller. Test rendering and persistence.
4. When application source becomes available, connect its existing renderer and real event stream to the model. Preserve the original sessions, pets and update path. Defer room, AI and network features until that boundary is available.

## Run on Windows 10 or 11

Open AmpersandPlay.exe. This is a separate unsigned WPF preview. Use the tray menu to exit. Running it alongside the original will show two pets. No installer or startup registration is used.

The first launch opens Settings. Right-click the cat for Play & care. Press Ctrl+Alt+P to hide and pause or resume. If another app owns this shortcut, use the tray menu. Double-click the tray icon for the same toggle.

- Click, double-click, rapid click, hold, or move gently across the face or belly. With the button down, short back-and-forth movements stroke. Moving more than 19 logical pixels from the press picks up the cat. Reverse direction quickly to shake, then release while moving to throw.
- Kitchen pauses roaming. Click a snack or drag it near the mouth. The heart marks a favourite. Mix ingredients to serve a recipe. Supplies are unlimited. Feeding special items while already full can trigger a nap pose.
- Closet offers 18 themed overlays and a saved favourite. Play includes toy reactions, rock-paper-scissors and timed bug catching. Try a classic cheat code with the panel focused.
- In Settings enable Chase a cursor replica, choose Playful or higher, leave quiet and reduced motion off, close the panel and approach the idle cat. Click to reclaim the replica or wait seven seconds. The real cursor stays under your control.
- Quiet suppresses speech and chimes. Reduced motion limits autonomous movement and rotation. Explicit throws still use gravity.

## Build and verify

From PowerShell run .\companion\build.ps1. It uses the 64-bit .NET Framework 4.x compiler, WPF, Windows Forms tray API, System.Drawing and Windows emoji fonts. No NuGet or network dependencies. The build embeds the original PNG and runs --test in a hidden process. test.log reports checks and offscreen renders, including repeated physics frames. These are smoke tests, not pixel comparisons. Test real mouse capture, drop, display scaling, tray recovery and keyboard conflicts on a desktop before distribution.

Only the preview writes its settings and progress to %LOCALAPPDATA%\AmpersandPlay\pet.xml. Exit before moving that file to reset. No app session reads, network, microphone, camera, keyboard recording or cursor control. The application registers one system hotkey and samples pointer coordinates while visible. The optional reaction sound uses a Windows chime.

## Scope

This first increment targets the primary work area. Window climbing, monitor transitions, complete parkour, a full game catalogue, independent toy physics, code-driven outfit switching, full translations, relationship unlocks and advanced progression are pending. Faces and some movements share poses. Costumes use animated glyph props, not full sprite sets. Glyphs vary by Windows version. Personality changes preferences, lines and selected behaviours. Digital DNA, multiplayer, AI providers and developer integrations are outside this preview. No simulated coding events are emitted.

## Pixel expressions

![Ampersand expression sheet](expressions.png)
