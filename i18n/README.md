# 多语言构建流程（AirLink ADB）

界面文案的"中文原文就是 key"。改文案 = 改中文，再补 6 种语言。

## 文件

| 文件 | 作用 |
| --- | --- |
| `strings.json` | 主界面 502 条中文原文清单（`{ "id": n, "zh": "中文" }`） |
| `all.json` | 按 id 存放的 6 语译文（列 en/fr/it/de/es/hant） |
| `setup.json` / `outsetup.json` | 安装/卸载程序额外的 50 条与译文，已并入上面两张表（id 506-555） |
| `appnames.json` / `outapp.json` | 90 个包名的中文显示名与译文 |
| `assemble.ps1` | `id@@en@@fr@@it@@de@@es@@hant` 文本 → JSON，并校验条数与空值 |
| `gen-strings.ps1` | JSON → `Strings.g.cs`（UTF-8 **带 BOM**，转义 `\ " 换行 制表符`） |
| `wrap.ps1` | 把源码里的中文字面量包成 `L.T(...)`（已执行，勿重复跑） |

## 产物

- `..\Strings.g.cs` — `Strings.Map`（中文 → 6 语），编译进主程序与安装程序
- `..\AppNames.g.cs` — `AppNameStrings.Map`（中文应用名 → 6 语）

## 新增一条文案（推荐做法）

1. 代码里写成 `L.T("中文原文")`，不要直接写中文。
2. 在 `strings.json` 末尾追加 `{ "id": <下一个号>, "zh": "中文原文" }`。
3. 在 `all.json` 里补同号条目：
   ```json
   "556": { "en": "...", "fr": "...", "it": "...", "de": "...", "es": "...", "hant": "..." }
   ```
4. 重新生成：
   ```powershell
   powershell -NoProfile -ExecutionPolicy Bypass -File .\i18n\gen-strings.ps1 -Dir .\i18n -OutPath .\Strings.g.cs
   ```
5. 用第 4 步之外的方式重编译主程序和安装程序（见根目录构建命令 / `installer\build-setup.ps1`）。

## 注意

- `Strings.g.cs` 必须是 UTF-8 **带 BOM**，否则 csc 会把中文当成乱码。
- `all.json` 里的反斜杠要写成 JSON 转义 `\\`（只有 518 号那条含 `%APPDATA%\AirLinkADB`）。
- 不要给 `const` 字段、正则、`==` / `IndexOf` / `StartsWith` 比较、`case` 标签、逐字字符串加 `L.T`。
  这类地方保留中文常量，只在"显示层"翻译（例：`ScanJunk` 的分类键保持 ASCII，由 `JunkListing.CategoryLabel` 翻）。
- 机器上的默认语言取自 `%APPDATA%\AirLinkADB\config.ini` 的 `lang=`，没有则跟随 Windows 系统语言。
- 语言代码：`zh` / `en` / `fr` / `it` / `de` / `es` / `zh-tw`。

## 使用说明（dist 下的 7 份文档）

| 文件 | 语言 |
| --- | --- |
| `使用说明.txt` | 简体中文 |
| `README.TraditionalChinese.txt` | 繁體中文 |
| `README.English.txt` | English |
| `README.French.txt` | Français |
| `README.Italian.txt` | Italiano |
| `README.German.txt` | Deutsch |
| `README.Spanish.txt` | Español |

文件名一律用 ASCII：WScript.Shell 创建快捷方式时会按系统 ANSI 代码页转换路径，
含 `ñ`/`ç` 这类字符的名字在中文系统上会变成 `?`，导致开始菜单里的说明链接建不出来。
安装程序按当前语言选对应文档，开始菜单链接名也跟着翻译。