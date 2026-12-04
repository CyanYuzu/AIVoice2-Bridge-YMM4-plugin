# A.I.VOICE2 Bridge for YMM4 — 日本語ガイド

[简体中文](https://github.com/CyanYuzu/AIVoice2-Bridge-YMM4-plugin/blob/v0.1.2/docs/INSTALLATION.md) · [English](https://github.com/CyanYuzu/AIVoice2-Bridge-YMM4-plugin/blob/v0.1.2/docs/INSTALLATION.en.md)

YMM4 のキャラクター設定で A.I.VOICE2 のボイスを選び、タイムラインから台詞を合成できます。合成は起動中の正規の A.I.VOICE2 Editor が行います。

## 必要なもの

- Windows x64 と YMM4。4.58.0.0（.NET 11）と 4.56.1.1（.NET 10）で検証しました。
- 正規ライセンスで認証済みの A.I.VOICE2 Editor 2.13.0 または 2.14.1 と、利用できるボイスライブラリ。
- [Editor 用 AIVoice2 Bridge 0.1.2](https://github.com/CyanYuzu/AIVoice2-Bridge/releases/tag/v0.1.2)。YMM4 用プラグインとは別に導入します。

## インストール

1. A.I.VOICE2 Editor を終了します。Editor 用ブリッジの ZIP を展開し、管理者として PowerShell を開きます。展開先で次を実行します。Program Files 以外にインストールしている場合は、末尾に `-EditorRoot 'D:\Apps\AIVoice2Editor'` を追加してください。

   ```powershell
   powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\INSTALL.ps1
   ```

2. [YMM4 用プラグインの配布ページ](https://github.com/CyanYuzu/AIVoice2-Bridge-YMM4-plugin/releases/tag/v0.1.2)を開きます。YMM4 4.58.0.0 用は `-net11.ymme`、4.56.1.1 用は `-net10.ymme` です。YMM4 を終了してから `.ymme` を開きます。
3. 手動で導入する場合は、同じランタイム向けの ZIP を展開し、`AIVoice2Bridge.YMM4.dll` を YMM4 フォルダーの `user\plugin\AIVoice2Bridge\` に置きます。以前の版がある場合は、YMM4 を終了してから同じ場所の DLL を更新してください。
4. A.I.VOICE2 Editor を通常どおり起動し、認証と読み込みを待ちます。YMM4 の「設定」→「音声合成」→「A.I.VOICE2 Bridge」で「接続を確認」と「ボイス一覧を更新」を押してください。
5. キャラクター設定の音源から `A.I.VOICE2 Bridge / ボイス名` を選び、タイムラインに台詞を追加します。

## 表示言語とトラブルシューティング

- プラグインは YMM4 の表示言語に合わせて、日本語・簡体字中国語・英語で表示されます。音声の言語は選択したボイスライブラリと辞書に依存します。
- 接続できない場合は、Editor 用ブリッジが入っていることと、YMM4 と Editor を同じ Windows ユーザー、同じ権限で起動していることを確認してください。セッションファイル欄は通常は空欄のままで使えます。
- ボイスが表示されない場合は、Editor 側でインストールと認証を確認し、YMM4 でボイス一覧を更新してください。
- スタイルを複数設定する場合は、重みの合計を 100% 以下にしてください。すべて 0% の場合はボイスの既定値を使います。
- YMM4 プラグインを外す場合は、YMM4 を閉じて導入した DLL を取り除きます。Editor 側のブリッジを解除する場合は、Editor を閉じて手順 1 のコマンドに `-Uninstall` を追加します。

プラグインのコードは GNU AGPL v3 で提供しています。[ソースコードとライセンス](https://github.com/CyanYuzu/AIVoice2-Bridge-YMM4-plugin/tree/v0.1.2)
