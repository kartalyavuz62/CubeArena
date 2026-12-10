# debug.md

## Unity CLI cannot create the project
- **When I:** ran `Unity -batchmode -quit -createProject ~/Desktop/unity/CubeArena`
- **I expected:** a new empty Unity project
- **But:** exit code 198, only Logs/Temp/UserSettings folders were made
- **Output Log:** `[Licensing::Module] Error: 'com.unity.editor.headless' was not found.` / `No valid Unity Editor license found.`
- **My prompt:** "go" (phase 1: create project + git)
- **The fix:** wrote the minimal skeleton by hand (`Assets/`, `Packages/manifest.json`, `ProjectSettings/ProjectVersion.txt`) and opened it in Unity Hub, which generates the rest
- **Did it work?:** pending until the project opens in Hub

## Unity editor does not open (no license)
- **When I:** opened the project in the Unity editor (GUI, no batchmode)
- **I expected:** Unity imports the skeleton and shows an empty editor
- **But:** Unity quit right away, no Library folder was created
- **Output Log:** `[Licensing::Module] Error: Access token is unavailable; failed to update` / `'com.unity.editor.ui' was not found.` / `No valid Unity Editor license found.`
- **My prompt:** "sen kontrol et pc yi hallet"
- **The fix:** sign in to Unity Hub and add a free Personal license (Hub > Preferences > Licenses > Add)
- **Did it work?:** pending
