# 插件验收

## 0.1.2 界面语言

在 .NET 10 和 .NET 11 的 YMM4 SDK 上验证简体中文、日语、英语与英语回退。每个目标有 12 项检查，覆盖 WPF 设置按钮、语音参数以及错误信息。测试特意让 YMM4 的显示语言与 Windows 的界面区域不同，以确认插件采用 YMM4 的选择。任务 ID、错误码和原厂诊断细节仍可用于排障。

YMM4 4.58.0.0 的 `YukkuriMovieMaker.Plugin.dll` 在 `YMMSettings.Default.Language` 提供当前显示语言，内置 `EnumComboBoxItemViewModel` 通过 `DisplayAttribute.GetName()` 读取词典选项的文本。桥接插件使用前者选择语言，并把本地化资源提供给后者。构建只输出一个插件 DLL，三语安装说明分别随包提供。

## 0.1.1 与 A.I.VOICE2 Editor 2.14.1

2026-12-04，在 Windows x64 上使用 Editor 2.14.1、Bridge DLL 0.1.2 和 8 个正版声库复测。

| YMM4 SDK | 运行时 | 实际声库验收 | 缓存重启 |
|---|---|---|---|
| 4.56.1.1 | .NET 10 | 58/58 | 1/1 |
| 4.58.0.0 | .NET 11 | 58/58 | 1/1 |

原版 YMM4 4.58.0.0 载入 `net11` DLL，设置页刷新出 8 个声库，角色设置显示可选声库及插件语音参数。用户选择琴叶葵并从实际时间线生成台词。原生任务状态为 `succeeded`，YMM4 语音缓存中的最终 WAV 与 DLL 返回的 SHA-256 一致，核对为 48 kHz 单声道 PCM16，约 2.82 秒。

WAV 合成的 58 项验收经实际 `IVoicePlugin` 和 `IVoiceSpeaker` 完成，覆盖参数变化、重复一致性、WAV 完整性、批量、超时、取消和恢复。两种 `.ymme` 的归档结构、DLL 和许可证均经过包检查。本轮 GUI 使用手工安装。

YMM4 4.58.0.0 的 `YukkuriMovieMaker.runtimeconfig.json` 声明 `net11.0`，且 SDK 程序集依赖 `System.Runtime, Version=11.0.0.0`。用旧 .NET 10 构建目标会触发 CS1705。构建脚本现按实际安装目录的运行时选择目标，两个运行时的包名带不同后缀。

## 0.1.0 历史验收

开发验收直接引用本机真实 YMM4 SDK，调用插件的 `IVoicePlugin` / `IVoiceSpeaker`。
实际音频由本机正版 A.I.VOICE2 Editor 2.13.0 中的协议2 DLL 生成，没有 mock 合成、Python 服务或重做引擎。

机器记录为 `evidence/acceptance.json`：**57 项通过**，包括8个声库的真实 WAV、无扩展名宿主路径、
重复合成一致性、百分比参数、风格混合、项目参数克隆、嵌套撤销传播、切换声库的参数迁移、
原厂错误恢复、输出保护、定向取消、超时停止确认、8个并发调用的串行执行以及格式和哈希校验。
YMM4 SDK 本身会按 Range 约束处理越界参数，验收以实际宿主行为为准。

`evidence/cache-restart.json` 验证独立验收宿主进程重启后声库缓存仍可用。
验收宿主的设置、临时 EXE 和 SDK 依赖只位于 `build/acceptance`，不进入发行包，也不是插件运行依赖。

WPF 设置控件在 STA 线程构造并离屏绘制，条件风格滑块按元数据正确显示与隐藏。
该检查证明控件可创建、绑定和布局，不等于已经在实际 YMM4 窗口逐项点击验收。
图像和真实 WAV 位于 `acceptance.json` 指定的 `run_directory`。

实际 YMM4 的正常启动、插件模块路径、安装文件哈希及状态单独记录在 `evidence/ymm4-runtime.json`。
不能把 DLL 复制成功或静态元数据检查当作宿主窗口已显示声库和台词生成按钮已实测。

本次原版 YMM4 正常启动后已实际加载安装目录中的 `AIVoice2Bridge.YMM4.dll`，
主窗口正常响应，并注册了插件设置文件。宿主内角色选择及时间线点击生成尚未逐项操作验收。
首次使用需要在本插件设置页点击“更新声库”，将 Editor 的声库列表载入该 YMM4 实例。

本机8个批量任务累计33.8293秒音频，墙钟7.0789秒，RTF约0.2093；该数字仅对应验收文本与本机。

## 适用范围

目标版本为本机 YMM4 4.56.1.1 / Windows x64 / .NET10 与原版 Editor 2.13.0 / Bridge协议2。
未验证其他宿主版本、跨语言自然度、逐音素时序或数天连续运行。
当前宿主语音接口没有 CancellationToken；直接接口验收的取消测试使用插件提供的显式重载，
不代表宿主取消按钮能透传取消。普通 YMM4 调用仍受配置的合成超时与定向任务清理保护。
