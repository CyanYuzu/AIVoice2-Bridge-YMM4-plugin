# A.I.VOICE2 Bridge for YMM4 — English guide

[简体中文](https://github.com/CyanYuzu/AIVoice2-Bridge-YMM4-plugin/blob/v0.1.2/docs/INSTALLATION.md) · [日本語](https://github.com/CyanYuzu/AIVoice2-Bridge-YMM4-plugin/blob/v0.1.2/docs/INSTALLATION.ja.md)

Use an A.I.VOICE2 voice in YMM4’s character settings and generate dialogue directly on the timeline. The original A.I.VOICE2 Editor must be running to synthesize audio.

## Requirements

- Windows x64 and YMM4. Tested with 4.58.0.0 (.NET 11) and 4.56.1.1 (.NET 10).
- A licensed, activated copy of A.I.VOICE2 Editor 2.13.0 or 2.14.1 with at least one usable voice library.
- [AIVoice2 Bridge 0.1.2 for the Editor](https://github.com/CyanYuzu/AIVoice2-Bridge/releases/tag/v0.1.2). The Editor bridge and the YMM4 plugin are installed separately.

## Installation

1. Close A.I.VOICE2 Editor. Extract the Editor bridge ZIP, open PowerShell as administrator, and run the command below from the extracted folder. For a custom install path, append `-EditorRoot 'D:\Apps\AIVoice2Editor'`.

   ```powershell
   powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\INSTALL.ps1
   ```

2. Open the [YMM4 plugin release](https://github.com/CyanYuzu/AIVoice2-Bridge-YMM4-plugin/releases/tag/v0.1.2). Select `-net11.ymme` for YMM4 4.58.0.0 or `-net10.ymme` for 4.56.1.1. Close YMM4 and open the downloaded `.ymme` to install.
3. For a manual install, extract the matching ZIP. Put `AIVoice2Bridge.YMM4.dll` in `user\plugin\AIVoice2Bridge\` under the YMM4 folder. To update an existing manual installation, close YMM4 and replace the DLL in the same folder.
4. Open A.I.VOICE2 Editor and wait for it to finish loading. In YMM4, open **Settings → Speech synthesis → A.I.VOICE2 Bridge**, then select **Check connection** and **Refresh voices**.
5. In the character's voice settings, choose `A.I.VOICE2 Bridge / voice name` and add a line of dialogue to the timeline.

## Language and troubleshooting

- The plugin follows YMM4’s display language: Japanese, Simplified Chinese, or English. The spoken language depends on your installed voice and dictionary.
- If the connection fails, check the Editor bridge installation. Run both apps as the same Windows user at the same privilege level. Usually the **Session file** field can be left blank.
- If voices are missing, check that they are installed and activated in A.I.VOICE2 Editor, then refresh voices in YMM4.
- When mixing styles, keep the total at or below 100%. Setting all style weights to zero uses the voice’s default style.
- To remove the YMM4 plugin, close YMM4 and remove its installed DLL. To uninstall the Editor bridge, close the Editor and add `-Uninstall` to the command in step 1.

The plugin is licensed under GNU AGPL v3. [Source code and license](https://github.com/CyanYuzu/AIVoice2-Bridge-YMM4-plugin/tree/v0.1.2)
