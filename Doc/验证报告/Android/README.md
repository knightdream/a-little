# Android 试装记录

2026-12-14，Unity 6000.0.28f1、IL2CPP、ARM64。Android 13 模拟器，横屏 2220×1080。使用调试签名，已验证 v1、v2 签名、覆盖安装和冷启动。[安装日志](安装.txt) · [校验值](SHA256.txt) · [构建与操作](../../../newgame/Android.md)

通过 ADB 注入触摸操作。从[标题](title.png)点击 New，使用 Z 推进[对白](dialog.png)，进入[起始房间](start.png)。实测[跳跃](jump.png)、[向右移动](moved.png)、[开关背包](pack.png)和[后台返回自动暂停](paused.png)。检查期间未见 Unity 或 AndroidRuntime 错误日志。

[模拟输入](输入回归.txt)覆盖移动加跳跃、单指释放和输入屏蔽。未连接安卓真机，尚未实测双指手感、战斗、长时间运行或不同厂商系统。部分菜单仍显示桌面键位提示。
