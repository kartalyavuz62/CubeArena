# debug.md

## Unity CLI cannot create the project
- **When I:** ran `Unity -batchmode -quit -createProject ~/Desktop/unity/CubeArena`
- **I expected:** a new empty Unity project
- **But:** exit code 198, only Logs/Temp/UserSettings folders were made
- **Output Log:** `[Licensing::Module] Error: 'com.unity.editor.headless' was not found.` / `No valid Unity Editor license found.`
- **My prompt:** "go" (phase 1: create project + git)
- **The fix:** wrote the minimal skeleton by hand (`Assets/`, `Packages/manifest.json`, `ProjectSettings/ProjectVersion.txt`) and opened it in Unity Hub, which generates the rest
- **Did it work?:** yes, Unity generated ProjectSettings on first open

## Unity editor does not open (no license)
- **When I:** opened the project in the Unity editor (GUI, no batchmode)
- **I expected:** Unity imports the skeleton and shows an empty editor
- **But:** Unity quit right away, no Library folder was created
- **Output Log:** `[Licensing::Module] Error: Access token is unavailable; failed to update` / `'com.unity.editor.ui' was not found.` / `No valid Unity Editor license found.`
- **My prompt:** "sen kontrol et pc yi hallet"
- **The fix:** sign in to Unity Hub and add a free Personal license (Hub > Preferences > Licenses > Add). First try failed: `Cannot save ULF license file ... The operation was canceled` because `/Library/Application Support/Unity/` could not be created in time (admin prompt). Removed the empty `Unity_lic.ulf` and tried again.
- **Did it work?:** yes, second try after the folder existed; Unity_lic.ulf saved, editor opens with 0 errors

## ArenaBuilder did not compile and Unity did not recompile in the background
- **When I:** added `Assets/Editor/ArenaBuilder.cs` and created `Temp/build_arena.trigger`
- **I expected:** Unity compiles the editor script and builds `Assets/Scenes/Arena.unity`
- **But:** first nothing happened, then a compile error; no scene was saved
- **Output Log:** `Assets/Editor/ArenaBuilder.cs(40,9): error CS0246: The type or namespace name 'Scene' could not be found`
- **My prompt:** "Evet, geç" (phase 4: scene setup)
- **The fix:** added `using UnityEngine.SceneManagement;`. Unity only refreshes/recompiles while it is the frontmost app, so the script keeps Unity in front (System Events `set frontmost`) until the log shows `#JOB_DONE_OK`
- **Did it work?:** yes, log shows `Arena scene saved to Assets/Scenes/Arena.unity #JOB_DONE_OK`

## EditMode tests failed in SetUp
- **When I:** ran the Health guard tests (`touch Temp/run_tests.trigger`)
- **I expected:** `TESTS PASS passed=7`
- **But:** all 7 tests failed in SetUp
- **Output Log:** `Unhandled log message: '[Assert] Assertion failed on expression: 'ShouldRunBehaviour()''`
- **My prompt:** "Evet, çalıştı" (go on to phase 5: automated test)
- **The fix:** `SendMessage("Start")` is not allowed on a MonoBehaviour in Edit Mode; call the private `Start()` with reflection (`GetMethod("Start", BindingFlags.NonPublic | BindingFlags.Instance).Invoke`). Also: create the trigger only after compile finished, a domain reload stops a running test run
- **Did it work?:** yes, `TESTS PASS passed=7 failed=0 #JOB_DONE_OK`

## One gem could give its score twice
- **When I:** reviewed the old code before the final submission (touch a gem and press Space in the same frame)
- **I expected:** one gem gives 10 points once
- **But:** `Destroy()` removes the object only at the end of the frame, so `item == null` was still false and `Apply` could run a second time
- **Output Log:** nothing (no warning or error)
- **My prompt:** check the old code for mistakes and possible bugs and fix them
- **The fix:** `Interactable` has a private `isUsed` flag with the property `IsUsed`; `OnTriggerEnter` and `Pulse` skip used items
- **Did it work?:** yes, test `UsedGemCannotBeUsedAgainInTheSameFrame` passes

## Unity hung while compiling
- **When I:** ran the EditMode tests from the command line
- **I expected:** a result in about a minute
- **But:** no result after more than 6 minutes, the compiler used 0% CPU
- **Output Log:** last line `Starting: ... bee_backend ... ScriptAssemblies`, no error
- **My prompt:** same as above
- **The fix:** the disk was full and iCloud had moved about 2900 project files off the Mac, so every read waited for a download. Tests run in a clone outside the Desktop
- **Did it work?:** yes, all tests run in 14 seconds
