# 第九批全流程与独立包

2026-12-17，Unity 6000.0.28f1。运行时代码为 c342bd1。本批新增 Windows 构建入口、安卓版本号 6 和编辑器读档检查。macOS 由原窗口版入口构建。独立包在 newgame/Builds 下，见 [SHA-256](SHA256.txt) 和 [自动验收输出](自动验收.txt)。

## 路线和读档

| 路线 | 外壁时剧情标记数量 | 结果 |
|---|---:|---|
| 推进器 0.8 | 115 | 普通结局 |
| 推进器 2.0，未救援 | 118 | 未进入圣域，普通结局 |
| 推进器 2.0，救援 | 124 | 圣域、Ballos、真结局 |

三次均从标题新游戏开始。每条路线另从 EggX2 快照测试 Kazuma 离开，检查终页、音乐 26 和无字幕，再恢复快照走主线。使用脚本定位、生命上限 899、经验和战斗辅助，未验证真人操作难度。演出检查单独核对普通字幕 223 个事件、真结局 236 个事件。

新增 CampaignRestoreCheck。每条路线分别从 Mimi、EggX、MazeI、Oside 的磁盘存档恢复，共 12 次。每次先开始新游戏，再读档并比较整个序列化快照，12 次均一致。另测旧版、损坏存档、背包、区域地图、传送、暂停、死亡菜单、按键映射、模拟手柄和音频输出。

## 独立包与边界

- Android/A-Little-zh-CN-v6.apk，ARM64，版本名 1.0，版本号 6。签名验证通过，证书与 v5 相同。Android 13 只读模拟器使用主机 GPU。通过触屏输入进入[标题](title.png)、[开场通信](intro.png)、[初始房间](start.png)，跳到右侧[存档站](save.png)并[确认保存](saved.png)。结束进程后重新启动，[继续游戏](continue.png)回到[存档站](restored.png)，生命 3/3。未使用真机。
- A-Little-macOS-v6.zip，窗口版，深度签名检查通过。M1 Pro 上启动并初始化 Metal，10 秒后测试进程退出。未验证公证、全程键盘及正常菜单退出重启。
- A-Little-Windows-x64-v6.zip，使用与编辑器同版的官方 Windows Mono 模块临时构建，模块包摘要及签名已核对。构建成功，确认 PE32+ x86-64，需整包解压。当前环境无 Windows，尚未启动验证。
- 三包均通过 ZIP 完整性检查。仍需实体手柄、安卓真机、Windows 实机、桌面干净环境、全路线人工通关和中文长对白目测。

## 复跑

用独立工程副本，保留同级 Doc 目录中的第十阶段第四批/SYS-16 的 normal.txt、true.txt 基准（位于 Doc/验证报告 下）。在仓库根目录执行以下命令。Windows 入口要求 Unity Windows Mono 支持，Android 入口要求 Android Build Support。

```bash
set -e
base=$(mktemp -d)
mkdir -p "$base/game" "$base/Doc/验证报告/第十阶段第四批/SYS-16"
rsync -a newgame/Assets newgame/Packages newgame/ProjectSettings newgame/Tools "$base/game/"
cp Doc/验证报告/第十阶段第四批/SYS-16/{normal,true}.txt "$base/Doc/验证报告/第十阶段第四批/SYS-16/"
unity=/Applications/Unity/Hub/Editor/6000.0.28f1/Unity.app/Contents/MacOS/Unity
for method in ContinuousCampaignCheck.RunStandard ContinuousCampaignCheck.RunUnrescuedBooster2 ContinuousCampaignCheck.Run CampaignRestoreCheck.Run OpeningMenuCheck.Run PlayerInterfaceCheck.Run SettingsCheck.Run AudioCheck.Run CinematicsCheck.Run; do
  "$unity" -batchmode -projectPath "$base/game" -executeMethod "NewGame.Editor.$method" -logFile "$base/$method.log"
done
# 按本机已安装平台选择构建命令
"$unity" -batchmode -quit -projectPath "$base/game" -buildTarget StandaloneOSX -executeMethod NewGame.Editor.MacBuild.BuildRelease
"$unity" -batchmode -quit -projectPath "$base/game" -buildTarget Win64 -executeMethod NewGame.Editor.MacBuild.BuildWindowsRelease
"$unity" -batchmode -quit -projectPath "$base/game" -buildTarget Android -executeMethod NewGame.Editor.AndroidBuild.Build
```
