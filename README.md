# INARI 轻松模式 / Light Mode

面向 Steam《INARI: The Seven Daughters》Playtest 的非官方单人辅助 Mod。使用游戏内中文面板，适合体验剧情和练习操作。

## 功能

- 生命上限、攻击力、移速、普通苦无冷却调整
- 应用时回血，实时显示游戏读取到的数值
- F7 切换自动回血和短时连续受击保护（部分特殊伤害或剧情机制仍可能生效）
- F8 恢复本次运行中记录的原数值
- 兼容指定的民间简体中文补丁

## 安装（Windows x64）

1. 退出游戏。建议备份自己的存档（Windows 默认位于 %USERPROFILE%\AppData\LocalLow\Inari\Inari\Saves）。
2. 安装并验证 [wangzhitang 的简体中文补丁 v1.0.0](https://github.com/wangzhitang/INARI-Playtest-Chinese/releases/tag/v1.0.0)。它提供 UnityDoorstop 4.6.0 加载器和汉化资源。本仓库不重新分发这些第三方文件。
3. 下载 [INARI-Light-Mode-v1.0.0.zip](./INARI-Light-Mode-v1.0.0.zip)，完整解压。
4. 在 Steam 中右键游戏，选择管理 → 浏览本地文件，复制包含 Inari.exe 的文件夹路径。
5. 在解压目录打开 PowerShell，输入以下命令，替换示例路径：

   ```powershell
   powershell -NoProfile -ExecutionPolicy Bypass -File .\Install.ps1 -GameDir "D:\SteamLibrary\steamapps\common\INARI Playtest"
   ```

   安装脚本会检查依赖、验证插件校验值，并备份加载配置及旧版本插件后再安装。
6. 通过 Steam 启动游戏。默认生命上限 5、攻击力 4、移速 6、苦无冷却 0.1 秒。

## 操作

| 快捷键 | 功能 |
| --- | --- |
| F6 或 Home | 打开或隐藏面板 |
| F7 | 切换受击保护和自动回血 |
| F8 | 关闭辅助并恢复记录的原数值 |

在面板中点击 + / − 调整数值，再点击「应用并回满生命」。F6 隐藏后可以正常操作。建议先用较低数值体验；保护模式不是对所有特殊死亡机制的绝对免疫。重启游戏会恢复插件默认设置。

## 卸载

先退出游戏，在本仓库目录运行：

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\Uninstall.ps1 -GameDir "D:\SteamLibrary\steamapps\common\INARI Playtest"
```

脚本会恢复安装前的 Doorstop 配置和原插件文件，保留汉化；如曾安装过其他修改器，将恢复安装前状态。若希望完整恢复无辅助的简中补丁，可将 Doorstop 配置的 target_assembly 指回 InariChineseMod\InariChineseMod.dll。

## 兼容性与排错

- 本地实测基于 Playtest Steam AppID 5573140、Build 27645122，Unity 6000.3.9f1。正式版或其他 Build 可能不兼容。
- 游戏目录下 InariChinese\Light.log 会显示初始化和角色数值回读。不要上传包含个人路径、账号或存档的完整日志。
- 不支持其他同时使用 Doorstop 启动入口的 Mod 自动合并。游戏更新后请先关闭辅助、验证原版能启动，再尝试适配。
- 该 Mod 修改运行时游戏状态，存档可能受游戏自身保存逻辑影响。恢复功能不会撤销已经完成的关卡、获得的物品或其他存档进度。

## 源码与构建

仓库中的 Light.cs 为 C# 源码；安装 ZIP 中包含 src/Light.cs、mod/InariAssist.dll 以及构建脚本。
安装 .NET SDK 后，在 PowerShell 中运行：

```powershell
.\Build.ps1 -GameDir "D:\SteamLibrary\steamapps\common\INARI Playtest"
```

构建脚本直接引用你合法安装的游戏程序集，不随包分发游戏文件。

## 致谢与声明

本项目不是官方产品，与游戏开发商和发行商无关联。仅供自己拥有游戏的玩家单人体验。感谢原游戏创作者、UnityDoorstop 项目及 wangzhitang 的汉化项目。游戏和第三方项目的权利分别归其权利人所有。本仓库未附带游戏本体、字体、音频、截图、汉化译文或第三方 DLL。源码公开供查阅，未另行指定开源许可证。

