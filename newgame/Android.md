# Android 手机测试版

在 Unity 6000.0.28f1 中使用 Android Build Support 及随附的 SDK、NDK 和 OpenJDK。入口场景为 `CaveStoryOpening`。当前目标为 ARM64、Android 6.0（API 23）或以上、OpenGL ES 3.0，实际兼容范围需逐台验证。

## 安装与操作

将 [简体中文 APK](Builds/Android/A-Little-zh-CN.apk) 传到手机后打开，按系统提示安装。也可使用已连接且已授权的测试设备执行 `adb install -r newgame/Builds/Android/A-Little-zh-CN.apk`。包名为 `com.knightdream.alittle`，使用本机 Android 调试签名。若旧包签名不同，先保留存档，不要直接卸载。

中文版第 3 版（versionCode 3）使用[主角头像](Assets/Launcher.png)作为应用图标。Android 可能先显示系统启动图标。进入游戏后，[noge工作室闪屏](Assets/Resources/NogeSplash.png)等比居中，从黑底淡入 0.6 秒，停留 1 秒，再用 0.6 秒淡出至黑底，随后播放开场。Unity 默认闪屏已关闭。编辑器直接进入开场，便于调试。

横屏运行，中央保持 4∶3，左右触控区避开屏幕安全区域外的刘海和圆角。标题和菜单直接点选。

| 触控 | 功能 |
|---|---|
| 左下方向键 | 左右移动，上瞄，下交互或空中下瞄 |
| Z / X | 跳跃或确认 / 射击或推进普通对白 |
| 背包 / 地图 | 背包 / 区域地图（取得地图后） |
| 上一个 / 下一个 | 切换武器或背包标签 |
| II | 暂停 |
| 冲刺 | 扩展模式冲刺 |

可同时按方向与跳跃。二选一可直接点 是或否。暂停菜单可调整音乐、音效以及外接键盘和手柄绑定。普通探索时切到后台自动暂停。存档仍需使用游戏内存档点。

## 重新构建

先切换 Unity 的活动平台到 Android，选择 **New Game → Build Android APK**。构建会设置 Android 标识、横屏方向、IL2CPP 和调试签名，生成单一 APK。建议在独立工程副本中运行，避免影响桌面构建设置。命令行也可在仓库根目录执行以下命令，先关闭正在使用同一工程的 Unity 编辑器。

```bash
/Applications/Unity/Hub/Editor/6000.0.28f1/Unity.app/Contents/MacOS/Unity \
  -batchmode -quit -buildTarget Android -projectPath "$PWD/newgame" \
  -executeMethod NewGame.Editor.AndroidBuild.Build -logFile /tmp/alittle-android.log
```

Builds 目录由 Git 忽略。测试包用于本地试用，未配置商店签名和 AAB 发布。

Android 13 ARM64 模拟器已验证中文版从第 1 版[覆盖安装](../Doc/验证报告/简体中文/覆盖安装.txt)到第 2 版。可查看[应用列表](../Doc/验证报告/简体中文/launcher.png)和[冷启动顺序](../Doc/验证报告/简体中文/启动顺序.png)。

第 3 版已在 Android 13 ARM64 模拟器上从第 2 版[覆盖安装](../Doc/验证报告/简体中文/覆盖安装-v3.txt)，[冷启动录屏](../Doc/验证报告/简体中文/noge-fade.mp4)显示工作室标志淡入、停留、淡出，接着进入游戏开场。
