# Android 中文版 v5 主角反馈验收

2026-12-17，Unity 6000.0.28f1，独立工程副本，Play Mode。测试使用临时存档目录。

| 检查 | 结果 |
| --- | --- |
| PlayerPoseCheck | 通过。左右朝向、面具、动作帧、武器跟随、闪烁及换图重置 |
| PlayerFeedbackCheck | 通过。问号消失、补给站边界、撞头粒子、两种推进器喷射、气泡切帧、水流耗氧、死亡爆散与溺水姿态 |
| 重试分支 | 通过。无记录重新开始、有记录恢复、拒绝返回标题、存档丢失回退菜单 |
| TravelCombatCheck | 通过。首次回归在门怪接触致死后无法传送。分开验证致死后禁止交互，以及离开接触区后的北极星房间往返 |
| ContinuousCampaignCheck | 救援路线通过。脚本控制位置并辅助战斗，含核心战缺氧救援、外壁及结局 |

未在手机上验证触控、音画效果或实际覆盖安装。连续流程未逐帧比对原版移动轨迹。

## APK 核验

`A-Little-zh-CN-v5.apk`，包名 `com.knightdream.alittle`，版本名 1.0，版本号 5，ARM64，最低 API 23。签名验证通过，与 v4 证书相同。ZIP 完整性检查通过，包内中文字体和中文脚本与项目资源一致，包含新增动作反馈及死亡重试方法的元数据。

SHA-256 为 `d8b404d9bf7092eeab56110b8ea9970a871f72c5f137eafe83caabe0e135d9a7`。

## 验收输出摘录

```text
PLAYER POSE PASS
V5_FEEDBACK_PASS
PASS original Start/Cave/Pole transfers; invisible entrances; locked exit; Polar Star chest, transmission return, capsule persistence; door has 6 HP and sets flag 301 on death.
PASS destination events, first/repeat village branches, return travel, locked Arthur door, additional village exit; flags and weapon survive disk save/restore.
PASS CONTINUOUS_OPENING_OK
PASS Title New, Start / Shelt transmission, flag 430, skip flag 5, Start return.
PASS 01-opening Mimi flags=9 items=
PASS 02-village EggX flags=26 items=1,4,7
PASS 03-sand MazeI flags=77 items=1,4,7,9,10,15
PASS Kazuma escape: original choice/outer-wall interaction/escape script, hidden player, end page, track 26 and no credit roll.
PASS 04-outer-wall Oside flags=124 items=1,4,7,9,10,15,17,21,23,30
PASS CONTINUOUS_CAMPAIGN_OK: one quest-state lineage from new game through the selected ending route; scripted triggers, controlled positions, HP/experience fixtures and AI damage helpers. NOT physical keyboard traversal or movement parity.
ANDROID_APK_OK 172559797
```
