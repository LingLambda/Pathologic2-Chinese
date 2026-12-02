<p align="center"><img src="docs/images/banner.png" alt="Pathologic 2 · 完美汉化" width="720"></p>

# 《瘟疫2》简体中文补丁（Pathologic 2 Chinese）

为 Ice-Pick Lodge 的《Pathologic 2》（瘟疫2）制作的玩家汉化。游戏官方只提供英、俄、葡三种语言；本补丁把“简体中文”作为**第四种语言**加入游戏，不覆盖任何原有语言，未翻译的个别文本会自动回退为英文。

## 致谢

本项目接续 **刀仔文** 于 2021 年发布的未完成汉化（QQ 群 635421732）。仓库第一个提交即其原始译文，后续所有修改都可通过 git 历史与之对照。没有他的工作就没有这个补丁，特此感谢。

## 安装

到 [Releases](https://github.com/LingLambda/Pathologic2-Chinese/releases) 下载压缩包，按包内《安装说明.txt》操作：

1. 解压到游戏根目录（与 `Pathologic.exe` 同级）。
2. 运行 `瘟疫2中文补丁.exe`（Linux/Proton：`./install-linux`），选择安装。
3. 游戏内 Settings → Language，把 Text 和 Subtitles 设为“简体中文”。

Steam 更新或验证文件后需重新运行安装程序。卸载同样运行该程序并选择 2。

## 与旧版汉化相比

- **字体方案**：旧版因字体不含汉字，加载界面和字幕无法显示。本补丁向 `sharedassets0.assets` 注入思源黑体/宋体，挂为该文件内全部 21 个字体的后备字体（`m_FallbackFonts`），TextMeshPro 提示框则换用中文源字体。修补结果已用 UnityPy 读回核对；游戏内实际显示效果尚待玩家确认，欢迎反馈截图。
- **适配当前版本**：游戏升级到 Unity 2022.3 后，旧的 UABE 安装包已失效，旧译文的键也有增删。译文已按新版本重新对齐。
- **补全**：新增界面文本（698 行）、全部字幕（3411 行）以及剧情中缺译的 254 行。
- **校订**：统一术语（见 [docs/glossary.md](docs/glossary.md)）、标点和省略号。逐行对照英文和俄文修正旧译误译的工作尚未完成。

## 进度

| 部分 | 文件 | 状态 |
|---|---|---|
| 剧情、对话、物品、任务 | `Data/VirtualMachine/*/Localizations/ChineseSimplified.txt` | 已全部翻译；旧译已统一标点与术语，逐行审校尚未开始 |
| 界面 | `Pathologic_Data/StreamingAssets/Localizations/ChineseSimplified.txt` | 已翻译 |
| 字幕 | `Pathologic_Data/StreamingAssets/Localizations/Subtitles_ChineseSimplified.txt` | 已翻译 |

## 仓库结构

- 译文文件的路径与游戏目录一致，格式与游戏原文件相同：每行 `<键> <译文>`，换行写作字面量 `\n`。
- `installer/`：安装器（C# / .NET 10，基于 [AssetsTools.NET](https://github.com/nesrak1/AssetsTools.NET)），负责复制译文、登记语言、修补字体。
- `tools/l10n.py`：`normalize`（统一标点/术语）、`check`（与游戏英文比对缺键与标签）、`stats`（覆盖率）。
- `tools/build_release.sh <版本>`：生成发布包。
- `docs/工作笔记.md`：游戏本地化机制与字体方案的技术笔记。

## 参与校对

发现错译、错别字欢迎提 Issue 或 PR。修改译文后请运行：

```sh
python tools/l10n.py normalize
python tools/l10n.py check --game <游戏根目录>
```

## 许可

- 安装器与工具代码：MIT（见 [LICENSE](LICENSE)）。
- 译文为玩家自制的非商业翻译，原文版权归 Ice-Pick Lodge 所有。
- 字体：Noto Sans SC / Noto Serif SC，SIL Open Font License 1.1（发布包内 `fonts/OFL.txt`）。
- `installer/classdata.tpk` 来自 [UABEA](https://github.com/nesrak1/UABEA)（MIT）。
- `docs/images/` 中的宣传图以游戏官方封面为底图（版权归 Ice-Pick Lodge），“完美汉化”字样使用马善政毛笔楷书（Ma Shan Zheng，SIL Open Font License 1.1）。
