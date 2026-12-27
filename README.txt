================================================================================
                         Loria - CmdPause - README
================================================================================
TABLE OF CONTENTS

 No. | Section
-----+-------------------------------------------------
 1 | FEATURES
 a |----- Tactical pause
 b |----- Controls and hotkeys
 c |----- Camera scrolling
 d |----- Other features
 2 | INSTALLATION INSTRUCTIONS
 3 | OVERVIEW & HOW TO USE
 a |----- Launcher and installation folder
 b |----- Tactical pause and menus
 c |----- Camera scrolling
 d |----- Hotkey settings
 4 | COMPATIBILITY & TROUBLESHOOTING
 5 | CREDITS, RIGHTS & DISCLAIMER
 6 | Licenses


--------------------------------------------------------------------------------
1. FEATURES
--------------------------------------------------------------------------------
 a |----- Tactical pause
- Pause and resume a single-player battle with one configurable hotkey.
- Select units and issue orders while the simulation is paused, then resume
  play to let those orders execute.
- A bold yellow "TACTICAL PAUSE" label appears at the top of the screen.
- Includes fixes intended to refresh recruitment queues and building placement
  previews during tactical pause. Live gameplay verification remains pending.

 b |----- Controls and hotkeys
- Search and customize the game's hotkeys in the launcher.
- Resolve duplicate bindings with Swap, Reassign, or Cancel.
- Clear a binding, reset the selected action, or restore defaults.
- Toggle typing mode with Ctrl+Alt+F12 to temporarily suspend remapping and the
  tactical-pause shortcut.

 c |----- Camera scrolling
- Customize Pan Up, Pan Down, Pan Left, and Pan Right independently.
- These actions appear directly below Tactical pause / resume, in that order.
- Camera controls remain available during tactical pause.

 d |----- Other features
- Detect installations through Steam, GOG, Windows registrations, and common
  folders, with manual browsing if detection fails.
- Remember the selected installation folder and keyboard settings.
- Back up the original game assembly and restore it through "Uninstall mod".
- Launch verified Steam installations through Steam to avoid the game's
  configuration window appearing twice because of Steam's automatic relaunch.


--------------------------------------------------------------------------------
2. INSTALLATION INSTRUCTIONS
--------------------------------------------------------------------------------
Step 1: Extract the contents of this ZIP file into a normal folder. The launcher
        and Readme should appear immediately; there is no enclosing package folder.
        Keep the "support" folder beside "Loria-CmdPause.exe".
Step 2: Save your current match and close Loria.
Step 3: Open "Loria-CmdPause.exe" and check the detected installation folder.
        Use "..." to browse to the folder containing Loria.exe and Loria_Data.
        Some installations have an extra nested "Loria" folder.
Step 4: Choose your hotkeys, then click "Save & Play" to save the settings,
        install or update the mod, and launch Loria.
Step 5: Start a single-player match and use the Tactical Pause shortcut shown
        in the launcher. The default is Space.

The launcher closes after starting the game. The installed mod remains active
when Loria is later launched directly or through its store.


--------------------------------------------------------------------------------
3. OVERVIEW & HOW TO USE
--------------------------------------------------------------------------------
Loria - CmdPause is a launcher and tactical-pause mod for Loria. It lets you
pause a single-player battle, issue orders during the pause, and resume play.
It also provides a searchable editor for the game's keyboard bindings.

A- LAUNCHER AND INSTALLATION FOLDER
----------------------------------
- This launcher is solely for Loria; there is no game-edition selector.
- Check the GAME INSTALLATION path and use "..." to select another folder.
- The launcher remembers the installation folder and hotkeys for next time.
- "Save" in the hotkey editor saves the keyboard profile. "Save & Play" also
  installs or updates the mod and starts the game.
- Close Loria before installing, updating, or uninstalling the mod.
- Share the complete ZIP, not the launcher executable alone.

B- TACTICAL PAUSE AND MENUS
---------------------------
- Press Space, or your assigned Tactical Pause key, to pause or resume.
- Select units and issue commands during the pause. Simulation progress resumes
  when you press the shortcut again.
- Space is reserved for tactical pause by default; its native binding is cleared.
- F10 opens or closes the game menu. Escape cancels an action or closes an
  already-open menu; it does not open the menu.
- Close the menu before toggling tactical pause. The pause key is ignored while
  a menu or cutscene blocks game input, or while a text field is focused.
- Tactical pause is intended for single-player use. Multiplayer is unsupported.

C- CAMERA SCROLLING
-------------------
- Pan Up, Pan Down, Pan Left, and Pan Right use the arrow keys by default.
- Click a key cell in the launcher to change the corresponding camera key.
- Camera movement remains available while tactically paused.
- Mouse wheel and other non-keyboard camera axes keep their native behavior.

D- HOTKEY SETTINGS
------------------
Default controls:

 Action                            | Default key
-----------------------------------+------------------
 Tactical pause / resume           | Space
 Pan Up                            | Up arrow
 Pan Down                          | Down arrow
 Pan Left                          | Left arrow
 Pan Right                         | Right arrow
 Open / close menu                 | F10
 Cancel / close an open menu        | Escape
 Quick-save                        | F5
 Quick-load                        | F9
 Select idle worker                | F8
 Cycle selected subgroup           | Tab
 Toggle typing mode                | Ctrl+Alt+F12 (fixed)

- Search for an action, then click its key cell to assign a replacement key.
- If a key is already assigned, choose Swap, Reassign, or Cancel.
- Bindings accept single keys. Native Shift/Ctrl/Alt behavior remains available,
  including command queuing and control-group modifiers. Replacement key chords
  cannot be assigned.
- Remapping a number also affects that group key's native modifier combinations.
- "Native A", "Native B", and similar entries represent all contextual actions
  that use that letter. They do not separate individual units' abilities.
- In-game tooltips continue to show the original hotkey labels.
- Press Ctrl+Alt+F12 to suspend remapping and the pause shortcut for typing;
  press it again to restore them.
- Restart Loria after changing the keyboard profile to load the new bindings.
- Settings are stored under %LOCALAPPDATA%\LoriaCmdPause.


--------------------------------------------------------------------------------
4. COMPATIBILITY & TROUBLESHOOTING
--------------------------------------------------------------------------------
Requirements:
- Windows, .NET Framework 4.x, and Windows PowerShell.
- A legally obtained Loria installation with the supported game assembly.
- Permission to write to the game's Loria_Data\Managed folder.

Compatibility:
- Detection supports multiple installation locations and is not limited to GOG.
  Finding a folder does not guarantee that its game build is compatible.
- The patch accepts only the inspected original Assembly-CSharp.dll, SHA-256:
  B8411409BFC5FC63716C838872D3734101A39C5C55D9D9D210D1EF224C00D702
- Unknown builds are rejected without patching the game assembly. Game updates
  or other mods that alter this assembly may require a new CmdPause release.
- Compilation, simulated runtime checks, and isolated installation/restoration
  checks have passed. These do not replace live gameplay testing. Recruitment,
  building placement, abilities, combat, queued orders, and save/load during
  pause still need gameplay verification. Use a separate test save.

Troubleshooting:
- Game not detected: browse to the folder containing Loria.exe and Loria_Data.
- Access denied: close the launcher and run it as administrator if Windows
  permissions prevent writing to the game folder.
- Game already running: save and close Loria before using "Save & Play".
- Pause does not activate: close the game menu, check the assigned key, and make
  sure typing mode is off and a single-player match is running.
- New bindings do not apply: save the profile and restart Loria.
- Steam configuration window repeats: select the actual Steam library copy and
  start it with "Save & Play" so the launcher can use the verified Steam route.

Installation changes:
- Patches Loria_Data\Managed\Assembly-CSharp.dll and adds
  Loria.CmdPause.Runtime.dll in that folder.
- Keeps the original as Assembly-CSharp.dll.cmdpause-original and records the
  patched checksum in Assembly-CSharp.dll.cmdpause-sha256.
- The installer does not edit saved games. No background keyboard hook is used.

Removal and recovery:
Save and close Loria, open the launcher, select the same installation, and click
"Uninstall mod". This restores the verified original assembly. User settings
and the original backup are retained. You can then delete the extracted mod
folder; deleting that folder alone does not uninstall the game patch.

If a game update or another mod has changed the assembly, uninstall refuses to
overwrite it. Use the store's file verification/repair function to restore the
current game files. Do not copy an old backup over a newer game version.


--------------------------------------------------------------------------------
5. CREDITS, RIGHTS & DISCLAIMER
--------------------------------------------------------------------------------
Mod author: Sloul Des Tucs

THIRD-PARTY CREDITS
- Mono.Cecil contributors: managed-assembly reading and patching library.
- CrusaderHD - CmdPause contributors: launcher foundation.
- OpenAI Codex: development assistance.

Loria and related trademarks belong to their respective rights holders. This
unofficial fan-made mod is not affiliated with, endorsed by, or sponsored by
Loria's developers or publishers. The package contains no Loria executable,
game assets, or patched game assembly and requires a legally obtained game copy.

This modification is provided "AS IS", without warranty of any kind. Use it at
your own risk. Keep backups of saved games and custom settings.


--------------------------------------------------------------------------------
6. Licenses
--------------------------------------------------------------------------------
Mod code is provided under the MIT license in "support\LICENSE.txt". The
Mono.Cecil license is included in "support\Mono.Cecil-LICENSE.txt". Preserve
these notices when sharing the package. Loria remains the property of its
respective rights holders.

Launcher, runtime, and patcher source files are included in "support". To rebuild,
run the following in PowerShell from the extracted package folder:

  .\support\Build.ps1 -GameDirectory "PATH-TO-FOLDER-CONTAINING-LORIA.EXE"

The build uses the installed .NET Framework compiler and your own game assemblies.
