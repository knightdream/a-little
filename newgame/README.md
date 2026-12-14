# 新游戏原型

独立 Unity + C# 2D 游戏项目，参考洞窟物语的玩法组织方式。使用本仓库 CSE2 的洞窟物语美术作为参考原型资源，玩法代码仍独立实现。

## 当前主游玩入口

打开 Assets/Scenes/CaveStoryOpening.unity 后点击 Play，先进入标题界面；默认构建也进入此场景。标题 ↑↓ 选择 New／Load，←→ 切换原版／扩展模式，Z／Enter 确认。A/D 移动，空格跳跃，X 射击，S 交互，I 打开背包，F9 读档。默认使用原版模式，Shift 不改变移动；标题页选择扩展模式后 New，启用 Shift 地面疾跑。Esc 打开暂停菜单，R 请求在当前模式重新开始，F9 请求读档，均按菜单确认／取消；死亡后可在菜单继续或重开。生命、氧气和推进器燃料按状态显示，体力只在扩展模式显示。

两种模式独立存档：原版为 `cse2-original-v2.json`，扩展沿用 `cse2-opening-v1.json` 文件名；文件位于 Unity `Application.persistentDataPath`。F9 读取当前模式的存档。旧 v1 存档按扩展模式兼容，请先在标题选择扩展模式再选 Load；新写入的内容版本为 v3，记录模式、水流移动模式和选中物品，兼容 v1／v2。详见[第八阶段原版模式与连续验收](../Doc/第八阶段原版模式与连续验收.md)。进度详见 [玩家状态与周边功能](../Doc/玩家状态与周边功能.md)。

## 早期测试房的打开和运行

1. Unity Hub → Add project from disk → 选择当前 `newgame` 文件夹。
2. 使用 **Unity 6000.0.28f1** 打开。
3. 打开 `Assets/Scenes/TestRoom.unity`，点击 Play，并点击 Game 窗口获得键盘焦点。
4. 如场景缺失，执行菜单 **New Game → Create Test Room**。

操作：A/D 或方向键移动，空格跳跃，J 射击，R 重置整个房间。

## 代码结构

```text
Assets/
├── Scenes/TestRoom.unity         测试场景，只保存启动组件
├── Scripts/
│   ├── Core/
│   │   ├── GameBootstrap.cs      创建关卡、玩家、敌人，镜头和原型 HUD
│   │   └── Prototype.cs          占位图形、刚体创建工具
│   ├── Player/
│   │   └── PlayerController.cs   移动、跳跃缓冲、土狼时间、生命、输入
│   ├── Combat/
│   │   └── Projectile.cs         子弹移动和命中
│   ├── Enemies/
│   │   └── Walker.cs             巡逻 → 受击停顿 → 再次命中后冲撞
│   └── World/
│       ├── TestRoom.cs           整数网格测试关卡，地形使用第 8 层
│       └── ExperiencePickup.cs   经验掉落和拾取
└── Editor/PrototypeSetup.cs      一键生成测试场景
```

NPC 的行为用状态机组织，思路对应 CSE2 的 `act_no`；移动和碰撞采用 Unity Rigidbody2D。Unity 坐标向上为正，1 个世界单位是一个地形格，不使用 CSE2 的 0x200 定点单位。参数不可直接照抄。

目前是最小原型：有平台跳跃、水平射击、三只敌人、受伤保护和经验计数；敌人受到停顿期间的第二次攻击就冲撞，这不是原作行为的逐帧复刻。生命归零后玩家原地重置到出生点，R 则重新加载整个房间。经验尚未驱动武器升级。界面暂用英文，避免占位阶段的系统字体差异。

后续可逐步加入 Tilemap 编辑、斜坡、动画、武器升级、对话和存档。当前没有这些完整系统，也没有导入原作地图或素材。

项目使用 Unity 传统 Input API；Player Settings 中 Active Input Handling 应为 Input Manager (Old) 或 Both。

## 验证记录

2026-10-13：Unity 6000.0.28f1 批处理编译通过，测试场景生成通过；进入 Play Mode 后验证了玩家落地、三只敌人生成、连续受伤保护、经验计数和子弹生成。尚未进行人工画面检查、键盘操作及完整战斗流程验收。

`Assets/Editor/PrototypeSmokeCheck.cs` 是上述运行检查的入口，可通过 Unity 批处理 `-executeMethod NewGame.Editor.PrototypeSmokeCheck.Run` 执行（不要同时传 `-quit`，检查完成会自动退出）。

## macOS 窗口版

在 Unity 菜单执行 **New Game → Build Windowed Mac App**，输出到 `Builds/macOS/A Little.app`。默认窗口 1100 × 700，允许调整窗口大小。双击该应用可独立运行，不需要打开 Unity 编辑器。

## 角色动画与斜跳

当前移动代码支持固定起跳速度、空中左右移动和转向；斜跳由水平速度与纵向跳跃共同形成，无需独立斜跳动画。PNG 动画素材已保存在根目录 Doc，尚未接入 Unity；J 键仍为射击。

具体资源版本、画布对齐、状态驱动与近战判定处理见[角色动作与 Unity 接入说明](../Doc/角色动作与Unity接入说明.md)，美术首选与备选见[美术方向](../Doc/美术方向.md)。

## 洞窟物语素材接入（2026-12-09）

角色、持枪、敌人、洞窟地形、背景、子弹与经验掉落使用 `Assets/Resources/CaveStory` 中的 PNG。来源为 `CSE2/game_english/data` 对应 PBM（实际为位图），转换时将非背景图的纯黑色键变为透明，采用 Point 过滤、无压缩、无 mipmap。素材来源保留为 Cave Story / Pixel，不将其标为本项目原创资源。

`CaveArt.cs` 缓存图集切片、转换左上角坐标并创建独立视觉子节点；玩家按速度更新走路、上升、下降和朝向，敌人按原型巡逻/冲撞状态播放。当前是素材接入，不是原版物理和 AI 的完整复刻。地图布局和碰撞尺寸保留，Doc 中原创人物动画仍单独保留。

验证：临时工程副本通过 Unity 编译、运行场景检查、角色及敌人视觉组件检查和七张图集加载检查；实际 Camera 渲染预览见 `../Doc/美术概念/Unity参考素材接入/游戏画面.png`。未进行完整人工操作验收。

## CSE2 还原第一阶段：独立运行底座

打开 `Assets/Scenes/CaveStoryFoundation.unity` 查看 50Hz 定点逻辑演示，菜单 `New Game → Foundation → Run Acceptance Checks` 执行自动检查。详细操作和验收范围见[第一阶段说明](../Doc/第一阶段运行底座.md)。该场景独立于现有 TestRoom，不含正式玩家跳跃和地图碰撞。

## 第二阶段：原版地图预览

打开 `Assets/Scenes/CaveStoryMaps.unity`，1/2 切换地图，WASD 移动镜头，滚轮缩放，F 适配，G 网格，T 属性，点击图块查看数据。此阶段没有玩家碰撞和 NPC，详见[第二阶段说明](../Doc/第二阶段原版地图与美术.md)。

## 原版起点可玩片段

入口场景 `Assets/Scenes/CaveStoryOpening.unity`，新增基础玩家运动及 Start/Cave 门交互，区别于地图调试查看器。尚未复原开场演出和完整关卡实体。详见 [起点可玩流程](../Doc/起点可玩流程.md)。

起点可玩片段现有存档/补给交互：下键或 S，Z/Enter 确认，Esc 取消，F9 读档。独立 JSON 存档，不兼容或覆盖原版 Profile.dat；已通过独立临时文件读写与恢复测试。

- [原版全部地图接入与索引](../Doc/原版全部地图接入.md)

- [原版传送与开局敌人](../Doc/第三阶段传送与开局敌人.md)

- [村庄剧情、Balrog 与 Igor](../Doc/第四阶段村庄剧情与Boss.md)

- [第五阶段：草原、沙区与仓库剧情](../Doc/第五阶段草原与沙区.md)

迷宫后的原版流程已扩展到 Core、水路、Ironhead、崩坏蛋之回廊和双龙后的外壁入口。详情及验收方法见 [第六阶段说明](../Doc/第六阶段迷宫核心与水路.md)。获得 Booster 后可按 B 装备，空中再次按跳跃使用；水流战使用四向移动。

外壁之后已扩展种植园任务链、最后洞窟、最终 Boss 与圣域分支。I 打开物品背包，可读 Sue 的信及检查蘑菇徽章。实现范围、验收入口和未还原的演出详见 [第七阶段说明](../Doc/第七阶段外壁种植园与终局.md)。

后续工作统一查看 [原版系统对照与补齐计划任务表](../Doc/原版系统对照与补齐计划.md)。

## 第九阶段标题与菜单

标题、新游戏／继续、暂停、返回标题、退出和死亡菜单见[第一批实现与验收](../Doc/第九阶段第一批标题与菜单.md)。独立窗口验收包位于 `Builds/macOS-stage9/A Little.app`。标题音乐、开场演出与中文仍属于后续批次。

## 第九阶段第二批玩家界面

I：背包；Tab／Q／E：切换武器与物品；方向键或 WASD：选择；Z／Enter：使用／装备；X／Esc：取消或关闭。传送窗口同样支持键盘，确认会前往当前选中目的地。取得 Map System 后按 M 或在背包使用它查看当前区域地图。

B／P 进入推进器／生命药水的原版物品事件，按提示确认。界面打开时世界与挑战计时暂停，确认键不会串到跳跃／射击。存档内容升级为 v3，文件名保持不变；详情见[第二批实现和存档核对](../Doc/第九阶段第二批玩家界面与存档.md)。

本批窗口包：`Builds/macOS-stage9-batch2/A Little.app`（本机产物，不入 Git）；验收产品使用独立存档目录，正式包不带测试物品或权限。

## 第九阶段第三批运动、武器与实体

X 点按或按住射击。三级泡泡枪松开 X 释放刺弹，Spur 按住蓄力后松开发射，Q／E 切换武器取消蓄力。跟随星星和两类导弹掉落已接入。运动参考数据生成与测试方法见[第三批记录](../Doc/第九阶段第三批运动武器与实体.md)。
