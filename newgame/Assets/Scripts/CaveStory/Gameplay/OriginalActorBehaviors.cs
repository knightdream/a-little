// State machines translated from CSE2/src/NpcAct*.cpp. Original code: Daisuke Amaya.
// See CSE2/LICENCE.txt. Regenerate with Tools/port_village_actors.py; validate in Play Mode.
namespace NewGame.CaveStory { public sealed partial class StageActor {
private static readonly Frame[] grcKitL={new Frame(0, 0, 24, 24),new Frame(24, 0, 48, 24),new Frame(48, 0, 72, 24),new Frame(0, 0, 24, 24),new Frame(72, 0, 96, 24),new Frame(0, 0, 24, 24),new Frame(96, 0, 120, 24),new Frame(120, 0, 144, 24),new Frame(144, 0, 168, 24),new Frame(168, 0, 192, 24),new Frame(192, 0, 216, 24),new Frame(216, 0, 240, 24),new Frame(240, 0, 264, 24),new Frame(264, 0, 288, 24),new Frame(0, 48, 24, 72),new Frame(24, 48, 48, 72),new Frame(48, 48, 72, 72),new Frame(72, 48, 96, 72),new Frame(288, 0, 312, 24),new Frame(24, 48, 48, 72),new Frame(96, 48, 120, 72)};
private static readonly Frame[] grcKitR={new Frame(0, 24, 24, 48),new Frame(24, 24, 48, 48),new Frame(48, 24, 72, 48),new Frame(0, 24, 24, 48),new Frame(72, 24, 96, 48),new Frame(0, 24, 24, 48),new Frame(96, 24, 120, 48),new Frame(120, 24, 144, 48),new Frame(144, 24, 168, 48),new Frame(168, 24, 192, 48),new Frame(192, 24, 216, 48),new Frame(216, 24, 240, 48),new Frame(240, 24, 264, 48),new Frame(264, 24, 288, 48),new Frame(0, 72, 24, 96),new Frame(24, 72, 48, 96),new Frame(48, 72, 72, 96),new Frame(72, 72, 96, 96),new Frame(288, 24, 312, 48),new Frame(24, 72, 48, 96),new Frame(96, 72, 120, 96)};
private static readonly Frame[] Frames1_rect={new Frame(0, 16, 16, 32),new Frame(16, 16, 32, 32),new Frame(32, 16, 48, 32),new Frame(48, 16, 64, 32),new Frame(64, 16, 80, 32),new Frame(80, 16, 96, 32)};
private static readonly Frame[] Frames2_rcLeft={new Frame(32, 0,  64, 24),new Frame(0, 0,  32, 24),new Frame(32, 0,  64, 24),new Frame(64, 0,  96, 24),new Frame(96, 0, 128, 24),new Frame(128, 0, 160, 24),new Frame(160, 0, 192, 24)};
private static readonly Frame[] Frames2_rcRight={new Frame(32, 24,  64, 48),new Frame(0, 24,  32, 48),new Frame(32, 24,  64, 48),new Frame(64, 24,  96, 48),new Frame(96, 24, 128, 48),new Frame(128, 24, 160, 48),new Frame(160, 24, 192, 48)};
private static readonly Frame[] Frames4_rcLeft={new Frame(16, 0,  17,  1),new Frame(16, 0,  32, 16),new Frame(32, 0,  48, 16),new Frame(48, 0,  64, 16),new Frame(64, 0,  80, 16),new Frame(80, 0,  96, 16),new Frame(96, 0, 112, 16),new Frame(112, 0, 128, 16)};
private static readonly Frame[] Frames4_rcUp={new Frame(16,   0, 17,   1),new Frame(80,  48, 96,  64),new Frame(0, 128, 16, 144),new Frame(16, 128, 32, 144),new Frame(32, 128, 48, 144),new Frame(48, 128, 64, 144),new Frame(64, 128, 80, 144),new Frame(80, 128, 96, 144)};
private static readonly Frame[] Frames5_rcLeft={new Frame(0, 48, 16, 64),new Frame(16, 48, 32, 64),new Frame(32, 48, 48, 64)};
private static readonly Frame[] Frames5_rcRight={new Frame(0, 64, 16, 80),new Frame(16, 64, 32, 80),new Frame(32, 64, 48, 80)};
private static readonly Frame[] Frames6_rcLeft={new Frame(0, 80, 16, 96),new Frame(16, 80, 32, 96),new Frame(32, 80, 48, 96),new Frame(48, 80, 64, 96),new Frame(64, 80, 80, 96)};
private static readonly Frame[] Frames6_rcRight={new Frame(0, 96, 16, 112),new Frame(16, 96, 32, 112),new Frame(32, 96, 48, 112),new Frame(48, 96, 64, 112),new Frame(64, 96, 80, 112)};
private static readonly Frame[] Frames7_rcLeft={new Frame(256, 64, 288,  80),new Frame(256, 80, 288,  96),new Frame(256, 96, 288, 112)};
private static readonly Frame[] Frames7_rcRight={new Frame(288, 64, 320,  80),new Frame(288, 80, 320,  96),new Frame(288, 96, 320, 112)};
private static readonly Frame[] Frames8_rcLeft={new Frame(80, 80,  96, 96),new Frame(96, 80, 112, 96)};
private static readonly Frame[] Frames8_rcRight={new Frame(80, 96,  96, 112),new Frame(96, 96, 112, 112)};
private static readonly Frame[] Frames9_rect_left={new Frame(0, 0, 40, 24),new Frame(80, 0, 120, 24),new Frame(120, 0, 160, 24)};
private static readonly Frame[] Frames9_rect_right={new Frame(0, 24, 40, 48),new Frame(80, 24, 120, 48),new Frame(120, 24, 160, 48)};
private static readonly Frame[] Frames11_rect_left={new Frame(208, 104, 224, 120),new Frame(224, 104, 240, 120),new Frame(240, 104, 256, 120)};
private static readonly Frame[] Frames12_rect_left={new Frame(0, 0, 40, 24),new Frame(160, 0, 200, 24),new Frame(80, 0, 120, 24),new Frame(120, 0, 160, 24),new Frame(240, 0, 280, 24),new Frame(200, 0, 240, 24),new Frame(280, 0, 320, 24),new Frame(0, 0, 0, 0),new Frame(80, 48, 120, 72),new Frame(0, 48, 40, 72),new Frame(0, 0, 40, 24),new Frame(40, 48, 80, 72),new Frame(0, 0, 40, 24),new Frame(280, 0, 320, 24)};
private static readonly Frame[] Frames12_rect_right={new Frame(0, 24, 40, 48),new Frame(160, 24, 200, 48),new Frame(80, 24, 120, 48),new Frame(120, 24, 160, 48),new Frame(240, 24, 280, 48),new Frame(200, 24, 240, 48),new Frame(280, 24, 320, 48),new Frame(0, 0, 0, 0),new Frame(80, 72, 120, 96),new Frame(0, 72, 40, 96),new Frame(0, 24, 40, 48),new Frame(40, 72, 80, 96),new Frame(0, 24, 40, 48),new Frame(280, 24, 320, 48)};
private static readonly Frame[] Frames13_rect={new Frame(128, 0, 144, 16),new Frame(144, 0, 160, 16),new Frame(160, 0, 176, 16),new Frame(176, 0, 192, 16)};
private static readonly Frame[] Frames14_rect={new Frame(192, 0, 208, 16),new Frame(208, 0, 224, 16),new Frame(224, 0, 240, 16)};
private static readonly Frame[] Frames15_rcLeft={new Frame(240, 0, 256, 16),new Frame(256, 0, 272, 16),new Frame(272, 0, 288, 16)};
private static readonly Frame[] Frames16_rect={new Frame(96, 16, 112, 32),new Frame(112, 16, 128, 32),new Frame(128, 16, 144, 32),new Frame(144, 16, 160, 32),new Frame(160, 16, 176, 32),new Frame(176, 16, 192, 32),new Frame(192, 16, 208, 32),new Frame(208, 16, 224, 32)};
private static readonly Frame[] Frames17_rect={new Frame(288, 0, 304, 16),new Frame(304, 0, 320, 16)};
private static readonly Frame[] Frames18_rect={new Frame(224, 16, 240, 40),new Frame(192, 112, 208, 136)};
private static readonly Frame[] Frames20_rcRight={new Frame(288, 40, 320, 64),new Frame(288, 40, 320, 64),new Frame(288, 64, 320, 88)};
private static readonly Frame[] Frames22_rect={new Frame(240, 16, 264, 48),new Frame(248, 152, 272, 184)};
private static readonly Frame[] Frames23_rect={new Frame(264, 16, 288, 20),new Frame(264, 20, 288, 24),new Frame(264, 24, 288, 28),new Frame(264, 28, 288, 32),new Frame(264, 32, 288, 36),new Frame(264, 36, 288, 40),new Frame(264, 40, 288, 44),new Frame(264, 44, 288, 48)};
private static readonly Frame[] Frames24_rcLeft={new Frame(0, 0, 24, 24),new Frame(24, 0, 48, 24),new Frame(48, 0, 72, 24),new Frame(72, 0, 96, 24),new Frame(96, 0, 120, 24),new Frame(120, 0, 144, 24)};
private static readonly Frame[] Frames24_rcRight={new Frame(0, 24, 24, 48),new Frame(24, 24, 48, 48),new Frame(48, 24, 72, 48),new Frame(72, 24, 96, 48),new Frame(96, 24, 120, 48),new Frame(120, 24, 144, 48)};
private static readonly Frame[] Frames25_rcLeft={new Frame(256, 64, 288, 80),new Frame(256, 80, 288, 96)};
private static readonly Frame[] Frames26_rect_left={new Frame(32, 80, 48, 96),new Frame(48, 80, 64, 96),new Frame(64, 80, 80, 96),new Frame(80, 80, 96, 96)};
private static readonly Frame[] Frames26_rect_right={new Frame(32, 96, 48, 112),new Frame(48, 96, 64, 112),new Frame(64, 96, 80, 112),new Frame(80, 96, 96, 112)};
private static readonly Frame[] Frames27_rcLeft={new Frame(96, 64, 128, 88)};
private static readonly Frame[] Frames28_rcLeft={new Frame(0, 48, 16, 64),new Frame(16, 48, 32, 64),new Frame(32, 48, 48, 64),new Frame(48, 48, 64, 64),new Frame(64, 48, 80, 64),new Frame(80, 48, 96, 64)};
private static readonly Frame[] Frames28_rcRight={new Frame(0, 64, 16, 80),new Frame(16, 64, 32, 80),new Frame(32, 64, 48, 80),new Frame(48, 64, 64, 80),new Frame(64, 64, 80, 80),new Frame(80, 64, 96, 80)};
private static readonly Frame[] Frames29_rcLeft={new Frame(0, 192, 16, 216),new Frame(16, 192, 32, 216)};
private static readonly Frame[] Frames29_rcRight={new Frame(0, 216, 16, 240),new Frame(16, 216, 32, 240)};
private static readonly Frame[] Frames31_rcLeft={new Frame(0, 80, 16, 96),new Frame(16, 80, 32, 96),new Frame(32, 80, 48, 96),new Frame(48, 80, 64, 96),new Frame(64, 80, 80, 96)};
private static readonly Frame[] Frames31_rcRight={new Frame(0, 96, 16, 112),new Frame(16, 96, 32, 112),new Frame(32, 96, 48, 112),new Frame(48, 96, 64, 112),new Frame(64, 96, 80, 112)};
private static readonly Frame[] Frames32_rect={new Frame(32, 96, 48, 112),new Frame(48, 96, 64, 112)};
private static readonly Frame[] Frames33_rect_left={new Frame(240, 64, 256, 80),new Frame(240, 80, 256, 96)};
private static readonly Frame[] Frames35_rcLeft={new Frame(96, 64, 120, 96),new Frame(120, 64, 144, 96),new Frame(144, 64, 168, 96),new Frame(168, 64, 192, 96)};
private static readonly Frame[] Frames35_rcRight={new Frame(96, 96, 120, 128),new Frame(120, 96, 144, 128),new Frame(144, 96, 168, 128),new Frame(168, 96, 192, 128)};
private static readonly Frame[] Frames36_rect_left={new Frame(0, 0, 40, 24),new Frame(40, 0, 80, 24),new Frame(80, 0, 120, 24),new Frame(120, 0, 160, 24),new Frame(160, 48, 200, 72),new Frame(200, 48, 240, 72)};
private static readonly Frame[] Frames36_rect_right={new Frame(0, 24, 40, 48),new Frame(40, 24, 80, 48),new Frame(80, 24, 120, 48),new Frame(120, 24, 160, 48),new Frame(160, 72, 200, 96),new Frame(200, 72, 240, 96)};
private static readonly Frame[] Frames38_rect={new Frame(128, 64, 144, 80),new Frame(144, 64, 160, 80),new Frame(160, 64, 176, 80),new Frame(176, 64, 192, 80)};
private static readonly Frame[] Frames39_rect={new Frame(224, 64, 240, 80),new Frame(240, 64, 256, 80)};
private static readonly Frame[] Frames40_rcLeft={new Frame(0, 32, 16, 48),new Frame(16, 32, 32, 48),new Frame(32, 32, 48, 48),new Frame(0, 32, 16, 48),new Frame(48, 32, 64, 48),new Frame(0, 32, 16, 48),new Frame(64, 32, 80, 48)};
private static readonly Frame[] Frames40_rcRight={new Frame(0, 48, 16, 64),new Frame(16, 48, 32, 64),new Frame(32, 48, 48, 64),new Frame(0, 48, 16, 64),new Frame(48, 48, 64, 64),new Frame(0, 48, 16, 64),new Frame(64, 48, 80, 64)};
private static readonly Frame[] Frames42_rcLeft={new Frame(0, 0, 16, 16),new Frame(16, 0, 32, 16),new Frame(32, 0, 48, 16),new Frame(0, 0, 16, 16),new Frame(48, 0, 64, 16),new Frame(0, 0, 16, 16),new Frame(64, 0, 80, 16),new Frame(80, 32, 96, 48),new Frame(96, 32, 112, 48),new Frame(128, 32, 144, 48),new Frame(0, 0, 16, 16),new Frame(112, 32, 128, 48),new Frame(160, 32, 176, 48)};
private static readonly Frame[] Frames42_rcRight={new Frame(0, 16, 16, 32),new Frame(16, 16, 32, 32),new Frame(32, 16, 48, 32),new Frame(0, 16, 16, 32),new Frame(48, 16, 64, 32),new Frame(0, 16, 16, 32),new Frame(64, 16, 80, 32),new Frame(80, 48, 96, 64),new Frame(96, 48, 112, 64),new Frame(128, 48, 144, 64),new Frame(0, 16, 16, 32),new Frame(112, 48, 128, 64),new Frame(160, 48, 176, 64)};
private static readonly Frame[] Frames44_rcRight={new Frame(0, 0, 32, 32),new Frame(32, 0, 64, 32),new Frame(64, 0, 96, 32)};
private static readonly Frame[] Frames44_rcLeft={new Frame(0, 0, 32, 32),new Frame(96, 0, 128, 32),new Frame(128, 0, 160, 32)};
private static readonly Frame[] Frames45_rect={new Frame(0, 32, 16, 48),new Frame(16, 32, 32, 48),new Frame(32, 32, 48, 48)};
private static readonly Frame[] Frames47_rect={new Frame(0, 48, 48, 80),new Frame(48, 48, 96, 80),new Frame(96, 48, 144, 80),new Frame(144, 48, 192, 80),new Frame(192, 48, 240, 80)};
private static readonly Frame[] Frames48_rcLeft={new Frame(288, 88, 304, 104),new Frame(304, 88, 320, 104)};
private static readonly Frame[] Frames48_rcRight={new Frame(288, 104, 304, 120),new Frame(304, 104, 320, 120)};
private static readonly Frame[] Frames49_rcLeft={new Frame(0, 80, 32, 104),new Frame(32, 80, 64, 104),new Frame(64, 80, 96, 104)};
private static readonly Frame[] Frames49_rcRight={new Frame(0, 104, 32, 128),new Frame(32, 104, 64, 128),new Frame(64, 104, 96, 128)};
private static readonly Frame[] Frames50_rect={new Frame(48, 32, 64, 48),new Frame(64, 32, 80, 48),new Frame(80, 32, 96, 48),new Frame(96, 32, 112, 48)};
private static readonly Frame[] Frames51_rect_left={new Frame(96, 80, 128, 112),new Frame(128, 80, 160, 112),new Frame(160, 80, 192, 112),new Frame(192, 80, 224, 112),new Frame(224, 80, 256, 112)};
private static readonly Frame[] Frames51_rect_right={new Frame(96, 112, 128, 144),new Frame(128, 112, 160, 144),new Frame(160, 112, 192, 144),new Frame(192, 112, 224, 144),new Frame(224, 112, 256, 144)};
private static readonly Frame[] Frames53_rcLeft={new Frame(0, 128, 24, 144),new Frame(24, 128, 48, 144)};
private static readonly Frame[] Frames53_rcRight={new Frame(48, 128, 72, 144),new Frame(72, 128, 96, 144)};
private static readonly Frame[] Frames54_rcLeft={new Frame(0, 80, 32, 104),new Frame(32, 80, 64, 104),new Frame(64, 80, 96, 104)};
private static readonly Frame[] Frames54_rcRight={new Frame(0, 104, 32, 128),new Frame(32, 104, 64, 128),new Frame(64, 104, 96, 128)};
private static readonly Frame[] Frames55_rcLeft={new Frame(192, 192, 208, 216),new Frame(208, 192, 224, 216),new Frame(192, 192, 208, 216),new Frame(224, 192, 240, 216),new Frame(192, 192, 208, 216),new Frame(240, 192, 256, 216)};
private static readonly Frame[] Frames55_rcRight={new Frame(192, 216, 208, 240),new Frame(208, 216, 224, 240),new Frame(192, 216, 208, 240),new Frame(224, 216, 240, 240),new Frame(192, 216, 208, 240),new Frame(240, 216, 256, 240)};
private static readonly Frame[] Frames56_rcLeft={new Frame(0, 144, 16, 160),new Frame(16, 144, 32, 160),new Frame(32, 144, 48, 160)};
private static readonly Frame[] Frames56_rcRight={new Frame(0, 160, 16, 176),new Frame(16, 160, 32, 176),new Frame(32, 160, 48, 176)};
private static readonly Frame[] Frames57_rect_left={new Frame(96, 80, 128, 112),new Frame(128, 80, 160, 112),new Frame(160, 80, 192, 112),new Frame(192, 80, 224, 112),new Frame(224, 80, 256, 112)};
private static readonly Frame[] Frames57_rect_right={new Frame(96, 112, 128, 144),new Frame(128, 112, 160, 144),new Frame(160, 112, 192, 144),new Frame(192, 112, 224, 144),new Frame(224, 112, 256, 144)};
private static readonly Frame[] Frames58_rcLeft={new Frame(192, 0, 216, 24),new Frame(216, 0, 240, 24),new Frame(240, 0, 264, 24)};
private static readonly Frame[] Frames58_rcRight={new Frame(192, 24, 216, 48),new Frame(216, 24, 240, 48),new Frame(240, 24, 264, 48)};
private static readonly Frame[] Frames60_rcLeft={new Frame(0, 64, 16, 80),new Frame(16, 64, 32, 80),new Frame(32, 64, 48, 80),new Frame(16, 64, 32, 80),new Frame(48, 64, 64, 80),new Frame(16, 64, 32, 80),new Frame(112, 64, 128, 80),new Frame(128, 64, 144, 80)};
private static readonly Frame[] Frames60_rcRight={new Frame(0, 80, 16, 96),new Frame(16, 80, 32, 96),new Frame(32, 80, 48, 96),new Frame(16, 80, 32, 96),new Frame(48, 80, 64, 96),new Frame(16, 80, 32, 96),new Frame(112, 80, 128, 96),new Frame(128, 80, 144, 96)};
private static readonly Frame[] Frames61_rcLeft={new Frame(224, 32, 240, 48),new Frame(240, 32, 256, 48),new Frame(256, 32, 272, 48),new Frame(272, 32, 288, 48),new Frame(288, 32, 304, 48),new Frame(224, 32, 240, 48),new Frame(304, 32, 320, 48),new Frame(224, 32, 240, 48),new Frame(272, 32, 288, 48),new Frame(0, 0, 0, 0),new Frame(112, 32, 128, 48)};
private static readonly Frame[] Frames61_rcRight={new Frame(224, 48, 240, 64),new Frame(240, 48, 256, 64),new Frame(256, 48, 272, 64),new Frame(272, 48, 288, 64),new Frame(288, 48, 304, 64),new Frame(224, 48, 240, 64),new Frame(304, 48, 320, 64),new Frame(224, 48, 240, 64),new Frame(272, 48, 288, 64),new Frame(0, 0, 0, 0),new Frame(112, 32, 128, 48)};
private static readonly Frame[] Frames63_rcLeft={new Frame(64, 64, 80, 80),new Frame(80, 64, 96, 80),new Frame(64, 64, 80, 80),new Frame(96, 64, 112, 80),new Frame(112, 64, 128, 80),new Frame(128, 64, 144, 80)};
private static readonly Frame[] Frames63_rcRight={new Frame(64, 80, 80, 96),new Frame(80, 80, 96, 96),new Frame(64, 80, 80, 96),new Frame(96, 80, 112, 96),new Frame(112, 80, 128, 96),new Frame(128, 80, 144, 96)};
private static readonly Frame[] Frames66_rect={new Frame(32, 192, 56, 216),new Frame(56, 192, 80, 216),new Frame(32, 216, 56, 240),new Frame(56, 216, 80, 240)};
private static readonly Frame[] Frames67_rcLeft={new Frame(80, 0, 96, 16),new Frame(96, 0, 112, 16),new Frame(112, 0, 128, 16),new Frame(128, 0, 144, 16),new Frame(144, 0, 160, 16),new Frame(160, 0, 176, 16),new Frame(176, 0, 192, 16),new Frame(144, 0, 160, 16)};
private static readonly Frame[] Frames67_rcRight={new Frame(80, 16, 96, 32),new Frame(96, 16, 112, 32),new Frame(112, 16, 128, 32),new Frame(128, 16, 144, 32),new Frame(144, 16, 160, 32),new Frame(160, 16, 176, 32),new Frame(176, 16, 192, 32),new Frame(144, 16, 160, 32)};
private static readonly Frame[] Frames68_rect_left={new Frame(0, 0, 40, 24),new Frame(0, 48, 40, 72),new Frame(0, 0, 40, 24),new Frame(40, 48, 80, 72),new Frame(0, 0, 40, 24),new Frame(80, 48, 120, 72),new Frame(120, 48, 160, 72),new Frame(120, 0, 160, 24),new Frame(80, 0, 120, 24)};
private static readonly Frame[] Frames68_rect_right={new Frame(0, 24, 40, 48),new Frame(0, 72, 40, 96),new Frame(0, 24, 40, 48),new Frame(40, 72, 80, 96),new Frame(0, 24, 40, 48),new Frame(80, 72, 120, 96),new Frame(120, 72, 160, 96),new Frame(120, 24, 160, 48),new Frame(80, 24, 120, 48)};
private static readonly Frame[] Frames69_rcLeft={new Frame(48, 0, 64, 16),new Frame(64, 0, 80, 16),new Frame(80, 0, 96, 16),new Frame(96, 0, 112, 16),new Frame(48, 0, 64, 16),new Frame(112, 0, 128, 16)};
private static readonly Frame[] Frames69_rcRight={new Frame(48, 16, 64, 32),new Frame(64, 16, 80, 32),new Frame(80, 16, 96, 32),new Frame(96, 16, 112, 32),new Frame(48, 16, 64, 32),new Frame(112, 16, 128, 32)};
private static readonly Frame[] Frames70_rect={new Frame(96, 48, 112, 64),new Frame(112, 48, 128, 64),new Frame(128, 48, 144, 64),new Frame(144, 48, 160, 64)};
private static readonly Frame[] Frames73_rect={new Frame(72, 16, 74, 18),new Frame(74, 16, 76, 18),new Frame(76, 16, 78, 18),new Frame(78, 16, 80, 18),new Frame(80, 16, 82, 18)};
private static readonly Frame[] Frames74_rcLeft={new Frame(64, 0, 80, 16),new Frame(80, 0, 96, 16),new Frame(96, 0, 112, 16),new Frame(64, 0, 80, 16),new Frame(112, 0, 128, 16),new Frame(64, 0, 80, 16)};
private static readonly Frame[] Frames74_rcRight={new Frame(64, 16, 80, 32),new Frame(80, 16, 96, 32),new Frame(96, 16, 112, 32),new Frame(64, 16, 80, 32),new Frame(112, 16, 128, 32),new Frame(64, 16, 80, 32)};
private static readonly Frame[] Frames75_rcLeft={new Frame(272, 32, 296, 56),new Frame(296, 32, 320, 56)};
private static readonly Frame[] Frames78_rc={new Frame(160, 48, 176, 64),new Frame(176, 48, 192, 64)};
private static readonly Frame[] Frames79_rcLeft={new Frame(0, 0, 16, 16),new Frame(16, 0, 32, 16),new Frame(32, 0, 48, 16)};
private static readonly Frame[] Frames79_rcRight={new Frame(0, 16, 16, 32),new Frame(16, 16, 32, 32),new Frame(32, 16, 48, 32)};
private static readonly Frame[] Frames80_rcLeft={new Frame(0, 64, 24, 88),new Frame(24, 64, 48, 88),new Frame(0, 64, 24, 88),new Frame(48, 64, 72, 88),new Frame(72, 64, 96, 88),new Frame(96, 64, 120, 88),new Frame(120, 64, 144, 88)};
private static readonly Frame[] Frames80_rcRight={new Frame(0, 88, 24, 112),new Frame(24, 88, 48, 112),new Frame(0, 88, 24, 112),new Frame(48, 88, 72, 112),new Frame(72, 88, 96, 112),new Frame(96, 88, 120, 112),new Frame(120, 88, 144, 112)};
private static readonly Frame[] Frames81_rcLeft={new Frame(144, 64, 168, 88),new Frame(168, 64, 192, 88),new Frame(192, 64, 216, 88),new Frame(216, 64, 240, 88),new Frame(144, 64, 168, 88),new Frame(240, 64, 264, 88)};
private static readonly Frame[] Frames81_rcRight={new Frame(144, 88, 168, 112),new Frame(168, 88, 192, 112),new Frame(192, 88, 216, 112),new Frame(216, 88, 240, 112),new Frame(144, 88, 168, 112),new Frame(240, 88, 264, 112)};
private static readonly Frame[] Frames82_rcLeft={new Frame(80, 0, 96, 16),new Frame(96, 0, 112, 16),new Frame(112, 0, 128, 16),new Frame(128, 0, 144, 16),new Frame(144, 0, 160, 16),new Frame(160, 0, 176, 16),new Frame(176, 0, 192, 16),new Frame(144, 0, 160, 16),new Frame(208, 64, 224, 80)};
private static readonly Frame[] Frames82_rcRight={new Frame(80, 16, 96, 32),new Frame(96, 16, 112, 32),new Frame(112, 16, 128, 32),new Frame(128, 16, 144, 32),new Frame(144, 16, 160, 32),new Frame(160, 16, 176, 32),new Frame(176, 16, 192, 32),new Frame(144, 16, 160, 32),new Frame(208, 80, 224, 96)};
private static readonly Frame[] Frames83_rcLeft={new Frame(0, 0, 40, 40),new Frame(40, 0, 80, 40),new Frame(80, 0, 120, 40),new Frame(0, 0, 40, 40),new Frame(120, 0, 160, 40),new Frame(0, 0, 40, 40),new Frame(160, 0, 200, 40),new Frame(200, 0, 240, 40)};
private static readonly Frame[] Frames83_rcRight={new Frame(0, 40, 40, 80),new Frame(40, 40, 80, 80),new Frame(80, 40, 120, 80),new Frame(0, 40, 40, 80),new Frame(120, 40, 160, 80),new Frame(0, 40, 40, 80),new Frame(160, 40, 200, 80),new Frame(200, 40, 240, 80)};
private static readonly Frame[] Frames84_rect_left={new Frame(48, 48, 64, 64),new Frame(64, 48, 80, 64),new Frame(48, 64, 64, 80),new Frame(64, 64, 80, 80)};
private static readonly Frame[] Frames85_rcLeft={new Frame(256, 96, 272, 120),new Frame(256, 96, 272, 120),new Frame(272, 96, 288, 120)};
private static readonly Frame[] Frames85_rcRight={new Frame(256, 96, 272, 120),new Frame(288, 96, 304, 120),new Frame(304, 96, 320, 120)};
private static readonly Frame[] Frames86_rect1={new Frame(0, 80, 16, 96),new Frame(16, 80, 32, 96)};
private static readonly Frame[] Frames86_rect3={new Frame(0, 112, 16, 128),new Frame(16, 112, 32, 128)};
private static readonly Frame[] Frames87_rect2={new Frame(32, 80, 48, 96),new Frame(48, 80, 64, 96)};
private static readonly Frame[] Frames87_rect6={new Frame(64, 80, 80, 96),new Frame(80, 80, 96, 96)};
private static readonly Frame[] Frames88_rcLeft={new Frame(0, 0, 40, 40),new Frame(40, 0, 80, 40),new Frame(80, 0, 120, 40),new Frame(0, 0, 40, 40),new Frame(120, 0, 160, 40),new Frame(0, 0, 40, 40),new Frame(160, 0, 200, 40),new Frame(200, 0, 240, 40),new Frame(0, 80, 40, 120),new Frame(40, 80, 80, 120),new Frame(240, 0, 280, 40),new Frame(280, 0, 320, 40)};
private static readonly Frame[] Frames88_rcRight={new Frame(0, 40, 40, 80),new Frame(40, 40, 80, 80),new Frame(80, 40, 120, 80),new Frame(0, 40, 40, 80),new Frame(120, 40, 160, 80),new Frame(0, 40, 40, 80),new Frame(160, 40, 200, 80),new Frame(200, 40, 240, 80),new Frame(120, 80, 160, 120),new Frame(160, 80, 200, 120),new Frame(240, 40, 280, 80),new Frame(280, 40, 320, 80)};
private static readonly Frame[] Frames89_rcLeft={new Frame(80, 80, 120, 120),new Frame(240, 80, 264, 104),new Frame(264, 80, 288, 104),new Frame(288, 80, 312, 104)};
private static readonly Frame[] Frames89_rcRight={new Frame(200, 80, 240, 120),new Frame(240, 104, 264, 128),new Frame(264, 104, 288, 128),new Frame(288, 104, 312, 128)};
private static readonly Frame[] Frames92_rcLeft={new Frame(272, 216, 288, 240),new Frame(288, 216, 304, 240),new Frame(304, 216, 320, 240)};
private static readonly Frame[] Frames93_rcLeft={new Frame(128, 0, 144, 16),new Frame(144, 0, 160, 16),new Frame(160, 0, 176, 16),new Frame(128, 0, 144, 16),new Frame(176, 0, 192, 16),new Frame(128, 0, 144, 16),new Frame(32, 32, 48, 48)};
private static readonly Frame[] Frames93_rcRight={new Frame(128, 16, 144, 32),new Frame(144, 16, 160, 32),new Frame(160, 16, 176, 32),new Frame(128, 16, 144, 32),new Frame(176, 16, 192, 32),new Frame(128, 16, 144, 32),new Frame(32, 32, 48, 48)};
private static readonly Frame[] Frames94_rect={new Frame(272, 0, 320, 24),new Frame(272, 24, 320, 48),new Frame(272, 48, 320, 72),new Frame(272, 72, 320, 96),new Frame(272, 96, 320, 120)};
private static readonly Frame[] Frames95_rcLeft={new Frame(208, 64, 224, 80),new Frame(224, 64, 240, 80),new Frame(240, 64, 256, 80),new Frame(256, 64, 272, 80)};
private static readonly Frame[] Frames95_rcRight={new Frame(208, 80, 224, 96),new Frame(224, 80, 240, 96),new Frame(240, 80, 256, 96),new Frame(256, 80, 272, 96)};
private static readonly Frame[] Frames96_rc={new Frame(272, 120, 288, 136),new Frame(288, 120, 304, 136),new Frame(304, 120, 320, 136)};
private static readonly Frame[] Frames97_rc={new Frame(272, 136, 288, 152),new Frame(288, 136, 304, 152),new Frame(304, 136, 320, 152)};
private static readonly Frame[] Frames98_rc={new Frame(272, 152, 288, 168),new Frame(288, 152, 304, 168),new Frame(304, 152, 320, 168)};
private static readonly Frame[] Frames99_rc={new Frame(272, 168, 288, 184),new Frame(288, 168, 304, 184),new Frame(304, 168, 320, 184)};
private static readonly Frame[] Frames100_rc={new Frame(272, 48, 288, 64),new Frame(272, 48, 288, 64)};
private static readonly Frame[] Frames101_rect={new Frame(240, 136, 256, 152),new Frame(240, 136, 256, 152),new Frame(256, 136, 272, 152)};
private static readonly Frame[] Frames102_rect={new Frame(208, 120, 224, 136),new Frame(224, 120, 240, 136),new Frame(240, 120, 256, 136),new Frame(256, 120, 272, 136)};
private static readonly Frame[] Frames103_rcLeft={new Frame(192, 96, 208, 120),new Frame(208, 96, 224, 120),new Frame(224, 96, 240, 120)};
private static readonly Frame[] Frames103_rcRight={new Frame(192, 120, 208, 144),new Frame(208, 120, 224, 144),new Frame(224, 120, 240, 144)};
private static readonly Frame[] Frames104_rcLeft={new Frame(0, 112, 32, 144),new Frame(32, 112, 64, 144),new Frame(64, 112, 96, 144)};
private static readonly Frame[] Frames104_rcRight={new Frame(0, 144, 32, 176),new Frame(32, 144, 64, 176),new Frame(64, 144, 96, 176)};
private static readonly Frame[] Frames105_rect={new Frame(128, 32, 144, 48),new Frame(128, 32, 128, 32)};
private static readonly Frame[] Frames107_rcPoweron={new Frame(144, 0, 160, 24),new Frame(160, 0, 176, 24),new Frame(176, 0, 192, 24),new Frame(192, 0, 208, 24),new Frame(208, 0, 224, 24),new Frame(224, 0, 240, 24),new Frame(176, 0, 192, 24),new Frame(192, 0, 208, 24),new Frame(208, 0, 224, 24),new Frame(192, 0, 208, 24)};
private static readonly Frame[] Frames108_rect_left={new Frame(96, 48, 112, 64),new Frame(112, 48, 128, 64),new Frame(128, 48, 144, 64)};
private static readonly Frame[] Frames109_rcLeft={new Frame(240, 0, 256, 24),new Frame(256, 0, 272, 24)};
private static readonly Frame[] Frames109_rcRight={new Frame(240, 24, 256, 48),new Frame(256, 24, 272, 48)};
private static readonly Frame[] Frames110_rcLeft={new Frame(96, 128, 112, 144),new Frame(112, 128, 128, 144),new Frame(128, 128, 144, 144)};
private static readonly Frame[] Frames110_rcRight={new Frame(96, 144, 112, 160),new Frame(112, 144, 128, 160),new Frame(128, 144, 144, 160)};
private static readonly Frame[] Frames111_rcLeft={new Frame(0, 0, 16, 16),new Frame(16, 0, 32, 16)};
private static readonly Frame[] Frames111_rcRight={new Frame(0, 16, 16, 32),new Frame(16, 16, 32, 32)};
private static readonly Frame[] Frames112_rcLeft={new Frame(0, 0, 16, 16),new Frame(16, 0, 32, 16)};
private static readonly Frame[] Frames112_rcRight={new Frame(0, 16, 16, 32),new Frame(16, 16, 32, 32)};
private static readonly Frame[] Frames113_rcLeft={new Frame(224, 0, 240, 16),new Frame(240, 0, 256, 16),new Frame(256, 0, 272, 16),new Frame(224, 0, 240, 16),new Frame(272, 0, 288, 16),new Frame(224, 0, 240, 16),new Frame(288, 0, 304, 16)};
private static readonly Frame[] Frames113_rcRight={new Frame(224, 16, 240, 32),new Frame(240, 16, 256, 32),new Frame(256, 16, 272, 32),new Frame(224, 16, 240, 32),new Frame(272, 16, 288, 32),new Frame(224, 16, 240, 32),new Frame(288, 16, 304, 32)};
private static readonly Frame[] Frames114_rcLeft={new Frame(144, 112, 160, 136),new Frame(160, 112, 176, 136),new Frame(176, 112, 192, 136)};
private static readonly Frame[] Frames115_rcLeft={new Frame(0, 120, 24, 144),new Frame(24, 120, 48, 144),new Frame(48, 120, 72, 144),new Frame(72, 120, 96, 144),new Frame(96, 120, 120, 144),new Frame(120, 120, 144, 144)};
private static readonly Frame[] Frames115_rcRight={new Frame(0, 144, 24, 168),new Frame(24, 144, 48, 168),new Frame(48, 144, 72, 168),new Frame(72, 144, 96, 168),new Frame(96, 144, 120, 168),new Frame(120, 144, 144, 168)};
private static readonly Frame[] Frames117_rcLeft={new Frame(0, 96, 16, 112),new Frame(16, 96, 32, 112),new Frame(0, 96, 16, 112),new Frame(32, 96, 48, 112),new Frame(0, 96, 16, 112),new Frame(176, 96, 192, 112),new Frame(112, 96, 128, 112),new Frame(160, 96, 176, 112),new Frame(144, 96, 160, 112),new Frame(48, 96, 64, 112)};
private static readonly Frame[] Frames117_rcRight={new Frame(0, 112, 16, 128),new Frame(16, 112, 32, 128),new Frame(0, 112, 16, 128),new Frame(32, 112, 48, 128),new Frame(0, 112, 16, 128),new Frame(176, 112, 192, 128),new Frame(112, 112, 128, 128),new Frame(160, 112, 176, 128),new Frame(144, 112, 160, 128),new Frame(48, 112, 64, 128)};
private static readonly Frame[] Frames118_rcLeft={new Frame(0, 32, 32, 56),new Frame(32, 32, 64, 56),new Frame(64, 32, 96, 56),new Frame(96, 32, 128, 56),new Frame(0, 32, 32, 56),new Frame(128, 32, 160, 56),new Frame(0, 32, 32, 56),new Frame(0, 32, 32, 56),new Frame(160, 32, 192, 56)};
private static readonly Frame[] Frames118_rcRight={new Frame(0, 56, 32, 80),new Frame(32, 56, 64, 80),new Frame(64, 56, 96, 80),new Frame(96, 56, 128, 80),new Frame(0, 56, 32, 80),new Frame(128, 56, 160, 80),new Frame(0, 56, 32, 80),new Frame(0, 56, 32, 80),new Frame(160, 56, 192, 80)};
private static readonly Frame[] Frames120_rect={new Frame(64, 0, 80, 16),new Frame(64, 16, 80, 32)};
private static readonly Frame[] Frames121_rect={new Frame(0, 0, 16, 16),new Frame(16, 0, 32, 16),new Frame(112, 0, 128, 16)};
private static readonly Frame[] Frames122_rcLeft={new Frame(0, 0, 16, 16),new Frame(16, 0, 32, 16),new Frame(32, 0, 48, 16),new Frame(0, 0, 16, 16),new Frame(48, 0, 64, 16),new Frame(0, 0, 16, 16),new Frame(80, 0, 96, 16),new Frame(96, 0, 112, 16),new Frame(112, 0, 128, 16),new Frame(128, 0, 144, 16)};
private static readonly Frame[] Frames122_rcRight={new Frame(0, 16, 16, 32),new Frame(16, 16, 32, 32),new Frame(32, 16, 48, 32),new Frame(0, 16, 16, 32),new Frame(48, 16, 64, 32),new Frame(0, 16, 16, 32),new Frame(80, 16, 96, 32),new Frame(96, 16, 112, 32),new Frame(112, 16, 128, 32),new Frame(128, 16, 144, 32)};
private static readonly Frame[] Frames123_rect={new Frame(192, 0, 208, 16),new Frame(208, 0, 224, 16),new Frame(224, 0, 240, 16),new Frame(240, 0, 256, 16)};
private static readonly Frame[] Frames124_rect={new Frame(160, 0, 192, 32),new Frame(192, 0, 224, 32)};
private static readonly Frame[] Frames125_rc={new Frame(0, 96, 16, 112),new Frame(16, 96, 32, 112)};
private static readonly Frame[] Frames126_rcLeft={new Frame(48, 144, 64, 160),new Frame(64, 144, 80, 160),new Frame(48, 144, 64, 160),new Frame(80, 144, 96, 160),new Frame(96, 144, 112, 160),new Frame(112, 144, 128, 160)};
private static readonly Frame[] Frames126_rcRight={new Frame(48, 160, 64, 176),new Frame(64, 160, 80, 176),new Frame(48, 160, 64, 176),new Frame(80, 160, 96, 176),new Frame(96, 160, 112, 176),new Frame(112, 160, 128, 176)};
private static readonly Frame[] Frames127_rcV={new Frame(112, 48, 128, 64),new Frame(112, 64, 128, 80),new Frame(112, 80, 128, 96)};
private static readonly Frame[] Frames127_rcH={new Frame(64, 80, 80, 96),new Frame(80, 80, 96, 96),new Frame(96, 80, 112, 96)};
private static readonly Frame[] Frames128_rcLeft={new Frame(0, 0, 0, 0),new Frame(176, 16, 184, 32),new Frame(184, 16, 192, 32),new Frame(192, 16, 200, 32),new Frame(200, 16, 208, 32)};
private static readonly Frame[] Frames128_rcRight={new Frame(0, 0, 0, 0),new Frame(232, 16, 240, 32),new Frame(224, 16, 232, 32),new Frame(216, 16, 224, 32),new Frame(208, 16, 216, 32)};
private static readonly Frame[] Frames128_rcUp={new Frame(0, 0, 0, 0),new Frame(176, 32, 192, 40),new Frame(176, 40, 192, 48),new Frame(192, 32, 208, 40),new Frame(192, 40, 208, 48)};
private static readonly Frame[] Frames128_rcDown={new Frame(0, 0, 0, 0),new Frame(208, 32, 224, 40),new Frame(208, 40, 224, 48),new Frame(224, 32, 232, 40),new Frame(224, 40, 232, 48)};
private static readonly Frame[] Frames129_rect={new Frame(128, 48, 144, 64),new Frame(144, 48, 160, 64),new Frame(160, 48, 176, 64),new Frame(128, 64, 144, 80),new Frame(144, 64, 160, 80),new Frame(160, 64, 176, 80),new Frame(128, 80, 144, 96),new Frame(144, 80, 160, 96),new Frame(160, 80, 176, 96),new Frame(176, 48, 192, 64),new Frame(192, 48, 208, 64),new Frame(208, 48, 224, 64),new Frame(176, 64, 192, 80),new Frame(192, 64, 208, 80),new Frame(208, 64, 224, 80),new Frame(176, 80, 192, 96),new Frame(192, 80, 208, 96),new Frame(208, 80, 224, 96)};
private static readonly Frame[] Frames130_rcLeft={new Frame(48, 144, 64, 160),new Frame(64, 144, 80, 160),new Frame(48, 144, 64, 160),new Frame(80, 144, 96, 160)};
private static readonly Frame[] Frames130_rcRight={new Frame(48, 160, 64, 176),new Frame(64, 160, 80, 176),new Frame(48, 160, 64, 176),new Frame(80, 160, 96, 176)};
private static readonly Frame[] Frames131_rcLeft={new Frame(144, 144, 160, 160)};
private static readonly Frame[] Frames131_rcRight={new Frame(144, 160, 160, 176)};
private static readonly Frame[] Frames132_rcLeft={new Frame(48, 144, 64, 160),new Frame(64, 144, 80, 160),new Frame(96, 144, 112, 160),new Frame(96, 144, 112, 160),new Frame(128, 144, 144, 160)};
private static readonly Frame[] Frames132_rcRight={new Frame(48, 160, 64, 176),new Frame(64, 160, 80, 176),new Frame(96, 160, 112, 176),new Frame(96, 160, 112, 176),new Frame(128, 160, 144, 176)};
private static readonly Frame[] Frames133_rcLeft={new Frame(176, 32, 192, 48),new Frame(192, 32, 208, 48)};
private static readonly Frame[] Frames133_rcRight={new Frame(176, 48, 192, 64),new Frame(192, 48, 208, 64)};
private static readonly Frame[] Frames134_rcLeft={new Frame(224, 0, 256, 16),new Frame(256, 0, 288, 16),new Frame(288, 0, 320, 16)};
private static readonly Frame[] Frames134_rcRight={new Frame(224, 16, 256, 32),new Frame(256, 16, 288, 32),new Frame(288, 16, 320, 32)};
private static readonly Frame[] Frames135_rcLeft={new Frame(256, 32, 288, 64),new Frame(288, 32, 320, 64)};
private static readonly Frame[] Frames135_rcRight={new Frame(256, 64, 288, 96),new Frame(288, 64, 320, 96)};
private static readonly Frame[] Frames136_rcLeft={new Frame(48, 144, 64, 160),new Frame(64, 144, 80, 160)};
private static readonly Frame[] Frames136_rcRight={new Frame(48, 160, 64, 176),new Frame(64, 160, 80, 176)};
private static readonly Frame[] Frames139_rcLeft={new Frame(0, 128, 24, 160),new Frame(24, 128, 48, 160),new Frame(48, 128, 72, 160)};
private static readonly Frame[] Frames139_rcRight={new Frame(0, 160, 24, 192),new Frame(24, 160, 48, 192),new Frame(48, 160, 72, 192)};
private static readonly Frame[] Frames140_rcLeft={new Frame(0, 0, 32, 32),new Frame(32, 0, 64, 32),new Frame(64, 0, 96, 32),new Frame(96, 0, 128, 32),new Frame(128, 0, 160, 32),new Frame(160, 0, 192, 32),new Frame(192, 0, 224, 32),new Frame(224, 0, 256, 32),new Frame(0, 64, 32, 96),new Frame(32, 64, 64, 96),new Frame(64, 64, 96, 96),new Frame(96, 64, 128, 96),new Frame(128, 64, 160, 96),new Frame(0, 0, 0, 0)};
private static readonly Frame[] Frames140_rcRight={new Frame(0, 32, 32, 64),new Frame(32, 32, 64, 64),new Frame(64, 32, 96, 64),new Frame(96, 32, 128, 64),new Frame(128, 32, 160, 64),new Frame(160, 32, 192, 64),new Frame(192, 32, 224, 64),new Frame(224, 32, 256, 64),new Frame(0, 96, 32, 128),new Frame(32, 96, 64, 128),new Frame(64, 96, 96, 128),new Frame(96, 96, 128, 128),new Frame(128, 96, 160, 128),new Frame(0, 0, 0, 0)};
private static readonly Frame[] Frames141_rect={new Frame(288, 32, 304, 48),new Frame(304, 32, 320, 48)};
private static readonly Frame[] Frames142_rect={new Frame(0, 128, 16, 144),new Frame(16, 128, 32, 144),new Frame(32, 128, 48, 144),new Frame(48, 128, 64, 144),new Frame(64, 128, 80, 144)};
private static readonly Frame[] Frames143_rcLeft={new Frame(208, 32, 224, 48)};
private static readonly Frame[] Frames143_rcRight={new Frame(208, 48, 224, 64)};
private static readonly Frame[] Frames144_rcLeft={new Frame(0, 64, 16, 80),new Frame(16, 64, 32, 80),new Frame(32, 64, 48, 80),new Frame(16, 64, 32, 80),new Frame(128, 64, 144, 80)};
private static readonly Frame[] Frames144_rcRight={new Frame(0, 80, 16, 96),new Frame(16, 80, 32, 96),new Frame(32, 80, 48, 96),new Frame(16, 80, 32, 96),new Frame(128, 80, 144, 96)};
private static readonly Frame[] Frames145_rcLeft={new Frame(96, 32, 112, 48)};
private static readonly Frame[] Frames145_rcRight={new Frame(112, 32, 128, 48)};
private static readonly Frame[] Frames146_rect={new Frame(0, 0, 0, 0),new Frame(256, 0, 272, 240),new Frame(272, 0, 288, 240),new Frame(288, 0, 304, 240),new Frame(304, 0, 320, 240)};
private static readonly Frame[] Frames147_rcLeft={new Frame(0, 96, 16, 112),new Frame(16, 96, 32, 112),new Frame(32, 96, 48, 112),new Frame(48, 96, 64, 112),new Frame(64, 96, 80, 112),new Frame(80, 96, 96, 112)};
private static readonly Frame[] Frames147_rcRight={new Frame(0, 112, 16, 128),new Frame(16, 112, 32, 128),new Frame(32, 112, 48, 128),new Frame(48, 112, 64, 128),new Frame(64, 112, 80, 128),new Frame(80, 112, 96, 128)};
private static readonly Frame[] Frames148_rect_left={new Frame(96, 96, 104, 104),new Frame(104, 96, 112, 104)};
private static readonly Frame[] Frames150_rcLeft={new Frame(0, 0, 16, 16),new Frame(48, 0, 64, 16),new Frame(144, 0, 160, 16),new Frame(16, 0, 32, 16),new Frame(0, 0, 16, 16),new Frame(32, 0, 48, 16),new Frame(0, 0, 16, 16),new Frame(160, 0, 176, 16),new Frame(112, 0, 128, 16)};
private static readonly Frame[] Frames150_rcRight={new Frame(0, 16, 16, 32),new Frame(48, 16, 64, 32),new Frame(144, 16, 160, 32),new Frame(16, 16, 32, 32),new Frame(0, 16, 16, 32),new Frame(32, 16, 48, 32),new Frame(0, 16, 16, 32),new Frame(160, 16, 176, 32),new Frame(112, 16, 128, 32)};
private static readonly Frame[] Frames151_rcLeft={new Frame(192, 0, 208, 16),new Frame(208, 0, 224, 16)};
private static readonly Frame[] Frames151_rcRight={new Frame(192, 16, 208, 32),new Frame(208, 16, 224, 32)};
private static readonly Frame[] Frames156_rect_left={new Frame(96, 112, 112, 128),new Frame(112, 112, 128, 128),new Frame(128, 112, 144, 128)};
private static readonly Frame[] Frames158_rect={new Frame(0, 224, 16, 240),new Frame(16, 224, 32, 240),new Frame(32, 224, 48, 240),new Frame(48, 224, 64, 240),new Frame(64, 224, 80, 240),new Frame(80, 224, 96, 240),new Frame(96, 224, 112, 240),new Frame(112, 224, 128, 240)};
private static readonly Frame[] Frames160_rect_left={new Frame(0, 0, 40, 24),new Frame(40, 0, 80, 24),new Frame(80, 0, 120, 24),new Frame(120, 0, 160, 24)};
private static readonly Frame[] Frames160_rect_right={new Frame(0, 24, 40, 48),new Frame(40, 24, 80, 48),new Frame(80, 24, 120, 48),new Frame(120, 24, 160, 48)};
private static readonly Frame[] Frames161_rect={new Frame(0, 48, 16, 64),new Frame(16, 48, 32, 64),new Frame(32, 48, 48, 64)};
private static readonly Frame[] Frames163_rcLeft={new Frame(192, 0, 208, 16),new Frame(208, 0, 224, 16)};
private static readonly Frame[] Frames163_rcRight={new Frame(192, 16, 208, 32),new Frame(208, 16, 224, 32)};
private static readonly Frame[] Frames164_rcLeft={new Frame(224, 0, 240, 16),new Frame(240, 0, 256, 16)};
private static readonly Frame[] Frames164_rcRight={new Frame(224, 16, 240, 32),new Frame(240, 16, 256, 32)};
private static readonly Frame[] Frames165_rcRight={new Frame(192, 96, 208, 112),new Frame(208, 96, 224, 112)};
private static readonly Frame[] Frames166_rcLeft={new Frame(144, 104, 184, 128),new Frame(184, 104, 224, 128)};
private static readonly Frame[] Frames167_rect={new Frame(304, 0, 320, 16),new Frame(304, 16, 320, 32),new Frame(0, 0, 0, 0)};
private static readonly Frame[] Frames169_rect_left={new Frame(0, 0, 40, 24),new Frame(0, 48, 40, 72),new Frame(0, 0, 40, 24),new Frame(40, 48, 80, 72),new Frame(0, 0, 40, 24),new Frame(80, 48, 120, 72),new Frame(120, 48, 160, 72),new Frame(120, 0, 160, 24),new Frame(80, 0, 120, 24)};
private static readonly Frame[] Frames169_rect_right={new Frame(0, 24, 40, 48),new Frame(0, 72, 40, 96),new Frame(0, 24, 40, 48),new Frame(40, 72, 80, 96),new Frame(0, 24, 40, 48),new Frame(80, 72, 120, 96),new Frame(120, 72, 160, 96),new Frame(120, 24, 160, 48),new Frame(80, 24, 120, 48)};
private static readonly Frame[] Frames170_rcLeft={new Frame(112, 96, 128, 104),new Frame(128, 96, 144, 104)};
private static readonly Frame[] Frames170_rcRight={new Frame(112, 104, 128, 112),new Frame(128, 104, 144, 112)};
private static readonly Frame[] Frames171_rcLeft={new Frame(120, 48, 152, 80),new Frame(152, 48, 184, 80)};
private static readonly Frame[] Frames171_rcRight={new Frame(184, 48, 216, 80),new Frame(216, 48, 248, 80)};
private static readonly Frame[] Frames172_rect={new Frame(248, 48, 264, 80),new Frame(264, 48, 280, 80),new Frame(280, 48, 296, 80)};
private static readonly Frame[] Frames173_rcLeft={new Frame(0, 128, 24, 152),new Frame(24, 128, 48, 152),new Frame(48, 128, 72, 152),new Frame(72, 128, 96, 152)};
private static readonly Frame[] Frames173_rcRight={new Frame(0, 152, 24, 176),new Frame(24, 152, 48, 176),new Frame(48, 152, 72, 176),new Frame(72, 152, 96, 176)};
private static readonly Frame[] Frames174_rect_left={new Frame(120, 80, 136, 96),new Frame(136, 80, 152, 96),new Frame(152, 80, 168, 96)};
private static readonly Frame[] Frames175_rcLeft={new Frame(168, 80, 192, 104),new Frame(192, 80, 216, 104)};
private static readonly Frame[] Frames175_rcRight={new Frame(216, 80, 240, 104),new Frame(240, 80, 264, 104)};
private static readonly Frame[] Frames176_rcLeft={new Frame(96, 128, 128, 144),new Frame(128, 128, 160, 144),new Frame(160, 128, 192, 144)};
private static readonly Frame[] Frames176_rcRight={new Frame(96, 144, 128, 160),new Frame(128, 144, 160, 160),new Frame(160, 144, 192, 160)};
private static readonly Frame[] Frames177_rc={new Frame(192, 128, 208, 144),new Frame(208, 128, 224, 144)};
private static readonly Frame[] Frames178_rect_left={new Frame(0, 224, 16, 240),new Frame(16, 224, 32, 240),new Frame(32, 224, 48, 240)};
private static readonly Frame[] Frames179_rect_left={new Frame(48, 224, 72, 240),new Frame(72, 224, 96, 240),new Frame(96, 224, 120, 240)};
private static readonly Frame[] Frames180_rcLeft={new Frame(0, 96, 16, 112),new Frame(16, 96, 32, 112),new Frame(0, 96, 16, 112),new Frame(32, 96, 48, 112),new Frame(0, 96, 16, 112),new Frame(48, 96, 64, 112),new Frame(64, 96, 80, 112),new Frame(48, 96, 64, 112),new Frame(80, 96, 96, 112),new Frame(48, 96, 64, 112),new Frame(144, 96, 160, 112)};
private static readonly Frame[] Frames180_rcRight={new Frame(0, 112, 16, 128),new Frame(16, 112, 32, 128),new Frame(0, 112, 16, 128),new Frame(32, 112, 48, 128),new Frame(0, 112, 16, 128),new Frame(48, 112, 64, 128),new Frame(64, 112, 80, 128),new Frame(48, 112, 64, 128),new Frame(80, 112, 96, 128),new Frame(48, 112, 64, 128),new Frame(144, 112, 160, 128)};
private static readonly Frame[] Frames181_rcLeft={new Frame(216, 152, 232, 168),new Frame(232, 152, 248, 168)};
private static readonly Frame[] Frames181_rcRight={new Frame(216, 168, 232, 184),new Frame(232, 168, 248, 184)};
private static readonly Frame[] Frames182_rcLeft={new Frame(184, 152, 200, 168),new Frame(200, 152, 216, 168)};
private static readonly Frame[] Frames182_rcRight={new Frame(184, 168, 200, 184),new Frame(200, 168, 216, 184)};
private static readonly Frame[] Frames183_rect={new Frame(56, 96, 80, 120),new Frame(80, 96, 104, 120)};
private static readonly Frame[] Frames184_rc={new Frame(0, 64, 32, 96),new Frame(32, 64, 64, 96),new Frame(64, 64, 96, 96),new Frame(32, 64, 64, 96)};
private static readonly Frame[] Frames186_rc={new Frame(48, 48, 64, 64),new Frame(64, 48, 80, 64),new Frame(80, 48, 96, 64),new Frame(64, 48, 80, 64)};
private static readonly Frame[] Frames187_rect_left={new Frame(224, 104, 256, 136),new Frame(256, 104, 288, 136)};
private static readonly Frame[] Frames187_rect_right={new Frame(224, 136, 256, 168),new Frame(256, 136, 288, 168)};
private static readonly Frame[] Frames188_rect_left={new Frame(288, 104, 304, 120),new Frame(304, 104, 320, 120)};
private static readonly Frame[] Frames188_rect_right={new Frame(288, 120, 304, 136),new Frame(304, 120, 320, 136)};
private static readonly Frame[] Frames189_rect={new Frame(224, 184, 232, 200),new Frame(232, 184, 240, 200),new Frame(240, 184, 248, 200)};
private static readonly Frame[] Frames190_rect={new Frame(192, 32, 208, 48),new Frame(208, 32, 224, 48)};
private static readonly Frame[] Frames192_rcLeft={new Frame(224, 64, 256, 80),new Frame(256, 64, 288, 96)};
private static readonly Frame[] Frames192_rcRight={new Frame(224, 80, 256, 96),new Frame(288, 64, 320, 96)};
private static readonly Frame[] Frames197_rc={new Frame(0, 0, 16, 16),new Frame(16, 0, 32, 16),new Frame(32, 0, 48, 16),new Frame(48, 0, 64, 16)};
private static readonly Frame[] Frames198_rcRight={new Frame(208, 48, 224, 72),new Frame(224, 48, 240, 72),new Frame(240, 48, 256, 72)};
private static readonly Frame[] Frames199_rect={new Frame(72, 16, 74, 18),new Frame(74, 16, 76, 18),new Frame(76, 16, 78, 18),new Frame(78, 16, 80, 18),new Frame(80, 16, 82, 18)};
private static readonly Frame[] Frames200_rcLeft={new Frame(0, 0, 40, 40),new Frame(40, 0, 80, 40),new Frame(80, 0, 120, 40),new Frame(120, 0, 160, 40),new Frame(160, 0, 200, 40),new Frame(200, 0, 240, 40)};
private static readonly Frame[] Frames200_rcRight={new Frame(0, 40, 40, 80),new Frame(40, 40, 80, 80),new Frame(80, 40, 120, 80),new Frame(120, 40, 160, 80),new Frame(160, 40, 200, 80),new Frame(200, 40, 240, 80)};
private static readonly Frame[] Frames201_rcLeft={new Frame(200, 0, 240, 40)};
private static readonly Frame[] Frames201_rcRight={new Frame(200, 40, 240, 80)};
private static readonly Frame[] Frames202_rect_left={new Frame(184, 216, 200, 240),new Frame(200, 216, 216, 240),new Frame(216, 216, 232, 240)};
private static readonly Frame[] Frames203_rcLeft={new Frame(0, 80, 16, 96),new Frame(16, 80, 32, 96),new Frame(32, 80, 48, 96)};
private static readonly Frame[] Frames203_rcRight={new Frame(0, 96, 16, 112),new Frame(16, 96, 32, 112),new Frame(32, 96, 48, 112)};
private static readonly Frame[] Frames204_rc={new Frame(240, 80, 256, 96),new Frame(240, 144, 256, 160)};
private static readonly Frame[] Frames205_rc={new Frame(112, 80, 128, 112),new Frame(128, 80, 144, 112)};
private static readonly Frame[] Frames206_rect_left={new Frame(80, 80, 120, 120),new Frame(120, 80, 160, 120),new Frame(160, 80, 200, 120)};
private static readonly Frame[] Frames207_rc={new Frame(0, 144, 16, 160),new Frame(16, 144, 32, 160),new Frame(32, 144, 48, 160),new Frame(48, 144, 64, 160),new Frame(64, 144, 80, 160)};
private static readonly Frame[] Frames208_rcLeft={new Frame(248, 80, 272, 104),new Frame(272, 80, 296, 104),new Frame(296, 80, 320, 104)};
private static readonly Frame[] Frames208_rcRight={new Frame(248, 104, 272, 128),new Frame(272, 104, 296, 128),new Frame(296, 104, 320, 128)};
private static readonly Frame[] Frames209_rect_left={new Frame(232, 96, 248, 112),new Frame(200, 112, 216, 128),new Frame(216, 112, 232, 128),new Frame(232, 112, 248, 128)};
private static readonly Frame[] Frames210_rcLeft={new Frame(0, 112, 16, 128),new Frame(16, 112, 32, 128)};
private static readonly Frame[] Frames210_rcRight={new Frame(32, 112, 48, 128),new Frame(48, 112, 64, 128)};
private static readonly Frame[] Frames211_rects={new Frame(256, 200, 272, 216),new Frame(272, 200, 288, 216),new Frame(288, 200, 304, 216),new Frame(304, 200, 320, 216)};
private static readonly Frame[] Frames212_rcRight={new Frame(160, 152, 200, 192),new Frame(200, 152, 240, 192),new Frame(240, 112, 280, 152),new Frame(280, 112, 320, 152)};
private static readonly Frame[] Frames213_rect={new Frame(0, 0, 0, 0),new Frame(0, 0, 48, 48),new Frame(48, 0, 96, 48),new Frame(96, 0, 144, 48),new Frame(144, 0, 192, 48),new Frame(192, 0, 240, 48),new Frame(240, 0, 288, 48),new Frame(0, 48, 48, 96),new Frame(48, 48, 96, 96),new Frame(96, 48, 144, 96)};
private static readonly Frame[] Frames214_rect={new Frame(144, 48, 176, 64),new Frame(176, 48, 208, 64),new Frame(208, 48, 240, 64)};
private static readonly Frame[] Frames215_rect={new Frame(0, 0, 0, 0),new Frame(0, 96, 48, 128),new Frame(48, 96, 96, 128),new Frame(96, 96, 144, 128),new Frame(144, 96, 192, 128)};
private static readonly Frame[] Frames217_rect={new Frame(144, 64, 160, 80),new Frame(160, 64, 176, 80),new Frame(176, 64, 192, 80),new Frame(192, 64, 208, 80),new Frame(144, 80, 160, 96),new Frame(160, 80, 176, 96),new Frame(144, 80, 160, 96),new Frame(176, 80, 192, 96)};
private static readonly Frame[] Frames218_rc={new Frame(256, 120, 288, 152),new Frame(288, 120, 320, 152)};
private static readonly Frame[] Frames334_rcLeft={new Frame(160, 184, 168, 200),new Frame(168, 184, 176, 200)};
private static readonly Frame[] Frames334_rcRight={new Frame(176, 184, 184, 200),new Frame(184, 184, 192, 200)};
private static readonly Frame[] Frames335_rc={new Frame(0, 16, 16, 32),new Frame(16, 16, 32, 32),new Frame(32, 16, 48, 32)};
private static readonly Frame[] Frames347_rc={new Frame(256, 48, 272, 64),new Frame(272, 48, 288, 64),new Frame(288, 48, 304, 64),new Frame(304, 48, 320, 64)};public static bool HasPort(int type){switch(type){case 1:case 2:case 4:case 5:case 6:case 7:case 8:case 9:case 11:case 12:case 13:case 14:case 15:case 16:case 17:case 18:case 20:case 21:case 22:case 23:case 24:case 25:case 26:case 27:case 28:case 29:case 31:case 32:case 33:case 34:case 35:case 36:case 38:case 39:case 40:case 41:case 42:case 43:case 44:case 45:case 46:case 47:case 48:case 49:case 50:case 51:case 52:case 53:case 54:case 55:case 56:case 57:case 58:case 60:case 61:case 63:case 66:case 67:case 68:case 69:case 70:case 73:case 74:case 75:case 78:case 79:case 80:case 81:case 82:case 83:case 84:case 85:case 86:case 87:case 88:case 89:case 90:case 91:case 92:case 93:case 94:case 95:case 96:case 97:case 98:case 99:case 100:case 101:case 102:case 103:case 104:case 105:case 106:case 107:case 108:case 109:case 110:case 111:case 112:case 113:case 114:case 115:case 116:case 117:case 118:case 120:case 121:case 122:case 123:case 124:case 125:case 126:case 127:case 128:case 129:case 130:case 131:case 132:case 133:case 134:case 135:case 136:case 137:case 138:case 139:case 140:case 141:case 142:case 143:case 144:case 145:case 146:case 147:case 148:case 149:case 150:case 151:case 152:case 153:case 154:case 155:case 156:case 157:case 158:case 159:case 160:case 161:case 162:case 163:case 164:case 165:case 166:case 167:case 168:case 169:case 170:case 171:case 172:case 173:case 174:case 175:case 176:case 177:case 178:case 179:case 180:case 181:case 182:case 183:case 184:case 185:case 186:case 187:case 188:case 189:case 190:case 191:case 192:case 193:case 194:case 195:case 196:case 197:case 198:case 199:case 200:case 201:case 202:case 203:case 204:case 205:case 206:case 207:case 208:case 209:case 210:case 211:case 212:case 213:case 214:case 215:case 216:case 217:case 218:case 219:case 259:case 271:case 272:case 334:case 335:case 336:case 347:case 349:case 359:return true;default:return false;}}
private void RunPort(){switch(Type){case 1:Act1();break;case 2:Act2();break;case 4:Act4();break;case 5:Act5();break;case 6:Act6();break;case 7:Act7();break;case 8:Act8();break;case 9:Act9();break;case 11:Act11();break;case 12:Act12();break;case 13:Act13();break;case 14:Act14();break;case 15:Act15();break;case 16:Act16();break;case 17:Act17();break;case 18:Act18();break;case 20:Act20();break;case 21:Act21();break;case 22:Act22();break;case 23:Act23();break;case 24:Act24();break;case 25:Act25();break;case 26:Act26();break;case 27:Act27();break;case 28:Act28();break;case 29:Act29();break;case 31:Act31();break;case 32:Act32();break;case 33:Act33();break;case 34:Act34();break;case 35:Act35();break;case 36:Act36();break;case 38:Act38();break;case 39:Act39();break;case 40:Act40();break;case 41:Act41();break;case 42:Act42();break;case 43:Act43();break;case 44:Act44();break;case 45:Act45();break;case 46:Act46();break;case 47:Act47();break;case 48:Act48();break;case 49:Act49();break;case 50:Act50();break;case 51:Act51();break;case 52:Act52();break;case 53:Act53();break;case 54:Act54();break;case 55:Act55();break;case 56:Act56();break;case 57:Act57();break;case 58:Act58();break;case 60:Act60();break;case 61:Act61();break;case 63:Act63();break;case 66:Act66();break;case 67:Act67();break;case 68:Act68();break;case 69:Act69();break;case 70:Act70();break;case 73:Act73();break;case 74:Act74();break;case 75:Act75();break;case 78:Act78();break;case 79:Act79();break;case 80:Act80();break;case 81:Act81();break;case 82:Act82();break;case 83:Act83();break;case 84:Act84();break;case 85:Act85();break;case 86:Act86();break;case 87:Act87();break;case 88:Act88();break;case 89:Act89();break;case 90:Act90();break;case 91:Act91();break;case 92:Act92();break;case 93:Act93();break;case 94:Act94();break;case 95:Act95();break;case 96:Act96();break;case 97:Act97();break;case 98:Act98();break;case 99:Act99();break;case 100:Act100();break;case 101:Act101();break;case 102:Act102();break;case 103:Act103();break;case 104:Act104();break;case 105:Act105();break;case 106:Act106();break;case 107:Act107();break;case 108:Act108();break;case 109:Act109();break;case 110:Act110();break;case 111:Act111();break;case 112:Act112();break;case 113:Act113();break;case 114:Act114();break;case 115:Act115();break;case 116:Act116();break;case 117:Act117();break;case 118:Act118();break;case 120:Act120();break;case 121:Act121();break;case 122:Act122();break;case 123:Act123();break;case 124:Act124();break;case 125:Act125();break;case 126:Act126();break;case 127:Act127();break;case 128:Act128();break;case 129:Act129();break;case 130:Act130();break;case 131:Act131();break;case 132:Act132();break;case 133:Act133();break;case 134:Act134();break;case 135:Act135();break;case 136:Act136();break;case 137:Act137();break;case 138:Act138();break;case 139:Act139();break;case 140:Act140();break;case 141:Act141();break;case 142:Act142();break;case 143:Act143();break;case 144:Act144();break;case 145:Act145();break;case 146:Act146();break;case 147:Act147();break;case 148:Act148();break;case 149:Act149();break;case 150:Act150();break;case 151:Act151();break;case 152:Act152();break;case 153:Act153();break;case 154:Act154();break;case 155:Act155();break;case 156:Act156();break;case 157:Act157();break;case 158:Act158();break;case 159:Act159();break;case 160:Act160();break;case 161:Act161();break;case 162:Act162();break;case 163:Act163();break;case 164:Act164();break;case 165:Act165();break;case 166:Act166();break;case 167:Act167();break;case 168:Act168();break;case 169:Act169();break;case 170:Act170();break;case 171:Act171();break;case 172:Act172();break;case 173:Act173();break;case 174:Act174();break;case 175:Act175();break;case 176:Act176();break;case 177:Act177();break;case 178:Act178();break;case 179:Act179();break;case 180:Act180();break;case 181:Act181();break;case 182:Act182();break;case 183:Act183();break;case 184:Act184();break;case 185:Act185();break;case 186:Act186();break;case 187:Act187();break;case 188:Act188();break;case 189:Act189();break;case 190:Act190();break;case 191:Act191();break;case 192:Act192();break;case 193:Act193();break;case 194:Act194();break;case 195:Act195();break;case 196:Act196();break;case 197:Act197();break;case 198:Act198();break;case 199:Act199();break;case 200:Act200();break;case 201:Act201();break;case 202:Act202();break;case 203:Act203();break;case 204:Act204();break;case 205:Act205();break;case 206:Act206();break;case 207:Act207();break;case 208:Act208();break;case 209:Act209();break;case 210:Act210();break;case 211:Act211();break;case 212:Act212();break;case 213:Act213();break;case 214:Act214();break;case 215:Act215();break;case 216:Act216();break;case 217:Act217();break;case 218:Act218();break;case 219:Act219();break;case 259:Act259();break;case 271:Act271();break;case 272:Act272();break;case 334:Act334();break;case 335:Act335();break;case 336:Act336();break;case 347:Act347();break;case 349:Act349();break;case 359:Act359();break;}}
private void Act1()
{
	
	if (Game.Map.Stage.backgroundType == BACKGROUND_TYPE_AUTOSCROLL || Game.Map.Stage.backgroundType == BACKGROUND_TYPE_CLOUDS_WINDY)
	{
		if (this.act_no == 0)
		{
			
			this.act_no = 1;

			
			this.ym = Random(-0x80, 0x80);
			this.xm = Random(0x7F, 0x100);
		}

		
		this.xm -= 8;

		
		if (this.x < 80 * 0x200)
			Remove();

#if FIX_BUGS
		
		if (this.xm < -0x600)
			this.xm = -0x600;
#else
		
		if (this.x < -0x600)
			this.x = -0x600;
#endif

		
		if ((this.flag & 1) != 0)
			this.xm = 0x100;
		if ((this.flag & 2) != 0)
			this.ym = 0x40;
		if ((this.flag & 8) != 0)
			this.ym = -0x40;
	}
	
	else
	{
		if (this.act_no == 0)
		{
			
			this.act_no = 1;
			this.ani_no = Random(0, 4);

			
			this.xm = Random(-0x200, 0x200);
			this.ym = Random(-0x400, 0);

			
			if (Random(0, 1) != 0)
				this.direct = 0;
			else
				this.direct = 2;
		}

		
		if ((this.flag & 0x100) != 0)
			this.ym += 0x15;
		else
			this.ym += 0x2A;

		
		if ((this.flag & 1) != 0 && this.xm < 0)
			this.xm *= -1;
		if ((this.flag & 4) != 0 && this.xm > 0)
			this.xm *= -1;

		
		if ((this.flag & 2) != 0 && this.ym < 0)
			this.ym *= -1;

		
		if ((this.flag & 8) != 0)
		{
			PlaySoundObject(45, SOUND_MODE_PLAY);
			this.ym = -0x280;
			this.xm = 2 * this.xm / 3;
		}

		
		if ((this.flag & 0xD) != 0)
		{
			PlaySoundObject(45, SOUND_MODE_PLAY);
			if (++this.count2 > 2)
				this.y -= 1 * 0x200;
		}
		else
		{
			this.count2 = 0;
		}

		
		if (this.xm < -0x5FF)
			this.xm = -0x5FF;
		if (this.xm > 0x5FF)
			this.xm = 0x5FF;
		if (this.ym < -0x5FF)
			this.ym = -0x5FF;
		if (this.ym > 0x5FF)
			this.ym = 0x5FF;
	}

	
	this.y += this.ym;
	this.x += this.xm;

	
	

	Frame rcNo = new Frame(0, 0, 0, 0);

	
	++this.ani_wait;

	if (this.direct == 0)
	{
		if (this.ani_wait > 2)
		{
			this.ani_wait = 0;

			if (++this.ani_no > 5)
				this.ani_no = 0;
		}
	}
	else
	{
		if (this.ani_wait > 2)
		{
			this.ani_wait = 0;

			if (--this.ani_no < 0)
				this.ani_no = 5;
		}
	}

	this.rect = Frames1_rect[this.ani_no];

	
	if (this.act_no != 0)
	{
		switch (this.exp)
		{
			case 5:
				this.rect.top += 16;
				this.rect.bottom += 16;
				break;

			case 20:
				this.rect.top += 32;
				this.rect.bottom += 32;
				break;
		}

		this.act_no = 1;
	}

	
	if (++this.count1 > 500 && this.ani_no == 5 && this.ani_wait == 2)
		Remove();

	
	if (this.count1 > 400)
		if (this.count1 / 2 % 2 != 0)
			this.rect = rcNo;
}
private void Act2()
{
	
	

	

	
	if ((this.flag & 1) != 0)
		this.direct = 2;
	else if ((this.flag & 4) != 0)
		this.direct = 0;

	switch (this.act_no)
	{
		case 0: 
			if (this.direct == 0)
				this.xm = -0x100;
			else
				this.xm = 0x100;

			if (++this.ani_wait > 8)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 3)
				this.ani_no = 0;

			if (this.shock != 0)
			{
				this.count1 = 0;
				this.act_no = 1;
				this.ani_no = 4;
			}

			break;

		case 1: 
			this.xm = (this.xm * 7) / 8;

			if (++this.count1 > 40)
			{
				if (this.shock != 0)
				{
					this.count1 = 0;
					this.act_no = 2;
					this.ani_no = 6;
					this.ani_wait = 0;
					this.damage = 5;
				}
				else
				{
					this.act_no = 0;
					this.ani_wait = 0;
				}
			}
			break;

		case 2: 
			if (this.direct == 0)
				this.xm = -0x400;
			else
				this.xm = 0x400;

			if (++this.count1 > 200)
			{
				this.act_no = 0;
				this.damage = 1;
			}

			if (++this.ani_wait > 5)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 6)
			{
				this.ani_no = 5;
				
				
				PlaySoundObject(26, SOUND_MODE_PLAY);
				SetNpChar(4, this.x, this.y + (3 * 0x200), 0, 0, 0, null, 0x100);
				SetQuake(8);
			}
			break;
	}

	
	this.ym += 0x40;
	if (this.ym > 0x5FF)
		this.ym = 0x5FF;

	
	this.x += this.xm;
	this.y += this.ym;

	
	if (this.direct == 0)
		this.rect = Frames2_rcLeft[this.ani_no];
	else
		this.rect = Frames2_rcRight[this.ani_no];
}
private void Act4()
{
	

	

	int deg=0;

	if (this.act_no == 0)
	{
		
		if (this.direct == 0 || this.direct == 1)
		{
			deg = Random(0, 0xFF);
			this.xm = GetCos(deg) * Random(0x200, 0x5FF) / 0x200;
			this.ym = GetSin(deg) * Random(0x200, 0x5FF) / 0x200;
		}

		
		this.ani_no = Random(0, 4);
		this.ani_wait = Random(0, 3);
		this.act_no = 1;
	}
	else
	{
		
		this.xm = (this.xm * 20) / 21;
		this.ym = (this.ym * 20) / 21;

		
		this.x += this.xm;
		this.y += this.ym;
	}

	
	if (++this.ani_wait > 4)
	{
		this.ani_wait = 0;
		++this.ani_no;
	}

	
	if (this.ani_no > 7)
	{
		
		Remove();
	}
	else
	{
		if (this.direct == 1)
			this.rect = Frames4_rcUp[this.ani_no];
		if (this.direct == 0)
			this.rect = Frames4_rcLeft[this.ani_no];
		if (this.direct == 2)
			this.rect = Frames4_rcLeft[this.ani_no];
	}
}
private void Act5()
{
	

	

	switch (this.act_no)
	{
		case 0: 
			this.y += 3 * 0x200;
			this.act_no = 1;
			goto case 1;
case 1: 
			
			if (this.x > Game.Player.X)
				this.direct = 0;
			else
				this.direct = 2;

			
			if (this.act_wait >= 8 && this.x - (112 * 0x200) < Game.Player.X && this.x + (112 * 0x200) > Game.Player.X && this.y - (80 * 0x200) < Game.Player.Y && this.y + (80 * 0x200) > Game.Player.Y)
			{
				this.ani_no = 1;
			}
			else
			{
				if (this.act_wait < 8)
					++this.act_wait;

				this.ani_no = 0;
			}

			
			if (this.shock != 0)
			{
				this.act_no = 2;
				this.ani_no = 0;
				this.act_wait = 0;
			}

			
			if (this.act_wait >= 8 && this.x - (48 * 0x200) < Game.Player.X && this.x + (48 * 0x200) > Game.Player.X && this.y - (80 * 0x200) < Game.Player.Y && this.y + (48 * 0x200) > Game.Player.Y)
			{
				this.act_no = 2;
				this.ani_no = 0;
				this.act_wait = 0;
			}

			break;

		case 2: 
			if (++this.act_wait > 8)
			{
				
				this.act_no = 3;
				this.ani_no = 2;

				
				this.ym = -0x5FF;
				PlaySoundObject(30, SOUND_MODE_PLAY);

				
				if (this.direct == 0)
					this.xm = -0x100;
				else
					this.xm = 0x100;
			}

			break;

		case 3: 
			
			if ((this.flag & 8) != 0)
			{
				this.xm = 0;
				this.act_wait = 0;
				this.ani_no = 0;
				this.act_no = 1;
				PlaySoundObject(23, SOUND_MODE_PLAY);
			}

			break;
	}

	
	this.ym += 64;
	if (this.ym > 0x5FF)
		this.ym = 0x5FF;

	
	this.x += this.xm;
	this.y += this.ym;

	
	if (this.direct == 0)
		this.rect = Frames5_rcLeft[this.ani_no];
	else
		this.rect = Frames5_rcRight[this.ani_no];
}
private void Act6()
{
	

	

	switch (this.act_no)
	{
		case 0: 
			this.act_no = 1;

			if (this.direct == 0)
				this.act_no = 1;
			else
				this.act_no = 3;
			break;

		case 1:
			
			this.xm -= 0x10;
			if (this.xm < -0x400)
				this.xm = -0x400;

			
			if (this.shock != 0)
				this.x += this.xm / 2;
			else
				this.x += this.xm;

			
			if (++this.ani_wait > 1)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 2)
				this.ani_no = 1;

			
			if ((this.flag & 1) != 0)
			{
				this.act_no = 2;
				this.act_wait = 0;
				this.ani_no = 0;
				this.xm = 0;
				this.direct = 2;
			}
			break;

		case 2:
			
			if (++this.act_wait > 60)
			{
				this.act_no = 3;
				this.ani_wait = 0;
				this.ani_no = 1;
			}
			break;

		case 3:
			
			this.xm += 0x10;
			if (this.xm > 0x400)
				this.xm = 0x400;

			
			if (this.shock != 0)
				this.x += this.xm / 2;
			else
				this.x += this.xm;

			
			if (++this.ani_wait > 1)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 2)
				this.ani_no = 1;

			
			if ((this.flag & 4) != 0)
			{
				this.act_no = 4;
				this.act_wait = 0;
				this.ani_no = 0;
				this.xm = 0;
				this.direct = 0;
			}
			break;

		case 4:
			
			if (++this.act_wait > 60)
			{
				this.act_no = 1;
				this.ani_wait = 0;
				this.ani_no = 1;
			}
			break;
	}

	
	if (this.direct == 0)
		this.rect = Frames6_rcLeft[this.ani_no];
	else
		this.rect = Frames6_rcRight[this.ani_no];
}
private void Act7()
{
	

	

	switch (this.act_no)
	{
		case 0:
			this.x = Game.Player.X; 

			if (this.direct == 0)
				this.act_no = 1;
			else
				this.act_no = 2;

			break;

		case 1: 
			this.xm -= 0x40;

			
			if (this.x < Game.Player.X - (192 * 0x200))
				this.act_no = 2;

			
			if ((this.flag & 1) != 0)
			{
				this.xm = 0;
				this.act_no = 2;
			}

			break;

		case 2: 
			this.xm += 0x40;

			
			if (this.x > Game.Player.X + (192 * 0x200))
				this.act_no = 1;

			
			if ((this.flag & 4) != 0)
			{
				this.xm = 0;
				this.act_no = 1;
			}

			break;
	}

	
	if (this.xm < 0)
		this.direct = 0;
	else
		this.direct = 2;

	
	if (this.xm > 0x5FF)
		this.xm = 0x5FF;
	if (this.xm < -0x5FF)
		this.xm = -0x5FF;

	
	this.x += this.xm;

	
	if (++this.ani_wait > 1)
	{
		this.ani_wait = 0;
		++this.ani_no;
	}

	
	if (this.ani_no > 2)
		this.ani_no = 0;

	
	if (this.direct == 0)
		this.rect = Frames7_rcLeft[this.ani_no];
	else
		this.rect = Frames7_rcRight[this.ani_no];
}
private void Act8()
{
	

	

	switch (this.act_no)
	{
		case 0:
			if (Game.Player.X < this.x + (16 * 0x200) && Game.Player.X > this.x - (16 * 0x200))
			{
				this.bits |= NPC_SHOOTABLE;
				this.ym = -0x100;
				this.tgt_y = this.y;
				this.act_no = 1;
				this.damage = 2;

				if (this.direct == 0)
				{
					this.x = Game.Player.X + (256 * 0x200);
					this.xm = -0x2FF;
				}
				else
				{
					this.x = Game.Player.X - (256 * 0x200);
					this.xm = 0x2FF;
				}
			}
			else
			{
				this.bits &= ~NPC_SHOOTABLE;
				this.rect.right = 0;
				this.damage = 0;
				this.xm = 0;
				this.ym = 0;
				return;
			}

			break;

		case 1:
			if (this.x > Game.Player.X)
			{
				this.direct = 0;
				this.xm -= 0x10;
			}
			else
			{
				this.direct = 2;
				this.xm += 0x10;
			}

			if (this.xm > 0x2FF)
				this.xm = 0x2FF;
			if (this.xm < -0x2FF)
				this.xm = -0x2FF;

			if (this.y < this.tgt_y)
				this.ym += 8;
			else
				this.ym -= 8;

			if (this.ym > 0x100)
				this.ym = 0x100;
			if (this.ym < -0x100)
				this.ym = -0x100;

			if (this.shock != 0)
			{
				this.x += this.xm / 2;
				this.y += this.ym / 2;
			}
			else
			{
				this.x += this.xm;
				this.y += this.ym;
			}

			break;
	}

	if (++this.ani_wait > 1)
	{
		this.ani_wait = 0;
		++this.ani_no;
	}

	if (this.ani_no > 1)
		this.ani_no = 0;

	if (this.direct == 0)
		this.rect = Frames8_rcLeft[this.ani_no];
	else
		this.rect = Frames8_rcRight[this.ani_no];
}
private void Act9()
{
	int i;

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.ani_no = 2;
			goto case 1;
case 1:
			this.ym += 0x20;

			if (this.count1 < 40)
			{
				++this.count1;
			}
			else
			{
				this.bits &= ~NPC_IGNORE_SOLIDITY;
				this.bits |= NPC_SOLID_SOFT;
			}

			if ((this.flag & 8) != 0)
			{
				for (i = 0; i < 4; ++i)
					SetNpChar(4, this.x + (Random(-12, 12) * 0x200), this.y + (Random(-12, 12) * 0x200), Random(-341, 341), Random(-0x600, 0), 0, null, 0x100);

				this.act_no = 2;
				this.ani_no = 1;
				this.act_wait = 0;
				PlaySoundObject(26, SOUND_MODE_PLAY);
				SetQuake(30);
			}

			break;

		case 2:
			if (++this.act_wait > 16)
			{
				this.act_no = 3;
				this.ani_no = 0;
				this.ani_wait = 0;
			}

			break;
	}

	if (this.ym > 0x5FF)
		this.ym = 0x5FF;
	if (this.ym < -0x5FF)
		this.ym = -0x5FF;

	this.x += this.xm;
	this.y += this.ym;

	

	

	if (this.direct == 0)
		this.rect = Frames9_rect_left[this.ani_no];
	else
		this.rect = Frames9_rect_right[this.ani_no];
}
private void Act11()
{
	if ((this.flag & 0xFF) != 0)
	{
		Remove();
		SetCaret(this.x, this.y, CARET_PROJECTILE_DISSIPATION, DIR_LEFT);
	}

	this.y += this.ym;
	this.x += this.xm;

	

	if (++this.ani_wait > 1)
	{
		this.ani_wait = 0;

		if (++this.ani_no > 2)
			this.ani_no = 0;
	}

	this.rect = Frames11_rect_left[this.ani_no];

	if (++this.count1 > 150)
	{
		SetCaret(this.x, this.y, CARET_PROJECTILE_DISSIPATION, DIR_LEFT);
		Remove();
	}
}
private void Act12()
{
	int i;
	int x, y;

	switch (this.act_no)
	{
		case 0:
			if (this.direct == 4)
			{
				if (this.x > Game.Player.X)
					this.direct = 0;
				else
					this.direct = 2;
			}

			this.act_no = 1;
			this.ani_no = 0;
			goto case 1;
case 1:
			if (Random(0, 100) == 0)
			{
				this.act_no = 2;
				this.act_wait = 0;
				this.ani_no = 1;
			}

			break;

		case 2:
			if (++this.act_wait > 16)
			{
				this.act_no = 1;
				this.ani_no = 0;
			}

			break;

		case 10:
			if (this.direct == 4)
			{
				if (this.x > Game.Player.X)
					this.direct = 0;
				else
					this.direct = 2;
			}

			this.act_no = 11;
			this.ani_no = 2;
			this.act_wait = 0;
			this.tgt_x = 0;
			goto case 11;
case 11:
			if (++this.act_wait > 30)
			{
				this.act_no = 12;
				this.act_wait = 0;
				this.ani_no = 3;
				this.ym = -0x800;
				this.bits |= NPC_IGNORE_SOLIDITY;
			}

			break;

		case 12:
			if ((this.flag & 5) != 0)
				this.xm = 0;

			if (this.y < 0)
			{
				this.code_char = 0;
				PlaySoundObject(26, SOUND_MODE_PLAY);
				SetQuake(30);
			}

			break;

		case 20:
			if (this.direct == 4)
			{
				if (this.x > Game.Player.X)
					this.direct = 0;
				else
					this.direct = 2;
			}

			this.act_no = 21;
			this.ani_no = 5;
			this.act_wait = 0;
			this.count1 = 0;

			for (i = 0; i < 4; ++i)
				SetNpChar(4, this.x + (Random(-12, 12) * 0x200), this.y + (Random(-12, 12) * 0x200), Random(-341, 341), Random(-0x600, 0), 0, null, 0x100);

			PlaySoundObject(72, SOUND_MODE_PLAY);
			goto case 21;
case 21:
			this.tgt_x = 1;

			if ((this.flag & 8) != 0)
				++this.act_wait;

			if (++this.count1 / 2 % 2 != 0)
				this.x += 1 * 0x200;
			else
				this.x -= 1 * 0x200;

			if (this.act_wait > 100)
			{
				this.act_no = 11;
				this.act_wait = 0;
				this.ani_no = 2;
			}

			this.ym += 0x20;
			if (this.ym > 0x5FF)
				this.ym = 0x5FF;

			break;

		case 30:
			this.ani_no = 4;

			if (++this.act_wait > 100)
			{
				this.act_no = 0;
				this.ani_no = 0;
			}

			break;

		case 40:
			if (this.direct == 4)
			{
				if (this.x > Game.Player.X)
					this.direct = 0;
				else
					this.direct = 2;
			}

			this.act_no = 41;
			this.act_wait = 0;
			this.ani_no = 5;
			goto case 41;
case 41:
			if (++this.ani_wait / 2 % 2 != 0)
				this.ani_no = 5;
			else
				this.ani_no = 6;

			break;

		case 42:
			if (this.direct == 4)
			{
				if (this.x > Game.Player.X)
					this.direct = 0;
				else
					this.direct = 2;
			}

			this.act_no = 43;
			this.act_wait = 0;
			this.ani_no = 6;
			goto case 43;
case 43:
			if (++this.ani_wait / 2 % 2 != 0)
				this.ani_no = 7;
			else
				this.ani_no = 6;

			break;

		case 50:
			this.ani_no = 8;
			this.xm = 0;
			break;

		case 60:
			this.act_no = 61;
			this.ani_no = 9;
			this.ani_wait = 0;
			goto case 61;
case 61:
			if (++this.ani_wait > 3)
			{
				this.ani_wait = 0;

				if (++this.ani_no == 10 || this.ani_no == 11)
					PlaySoundObject(23, SOUND_MODE_PLAY);
			}

			if (this.ani_no > 12)
				this.ani_no = 9;

			if (this.direct == 0)
				this.xm = -0x200;
			else
				this.xm = 0x200;

			break;

		case 70:
			this.act_no = 71;
			this.act_wait = 64;
			PlaySoundObject(29, SOUND_MODE_PLAY);
			this.ani_no = 13;
			goto case 71;
case 71:
			if (--this.act_wait == 0)
				Remove();

			break;

		case 80:
			this.count1 = 0;
			this.act_no = 81;
			goto case 81;
case 81:
			if (++this.count1 / 2 % 2 != 0)
				this.x += 1 * 0x200;
			else
				this.x -= 1 * 0x200;

			this.ani_no = 5;
			this.xm = 0;
			this.ym += 0x20;

			break;

		case 100:
			this.act_no = 101;
			this.act_wait = 0;
			this.ani_no = 2;
			goto case 101;
case 101:
			if (++this.act_wait > 20)
			{
				this.act_no = 102;
				this.act_wait = 0;
				this.ani_no = 3;
				this.ym = -0x800;
				this.bits |= NPC_IGNORE_SOLIDITY;
				DeleteNpCharCode(150, false);
				DeleteNpCharCode(117, false);
				SetNpChar(355, 0, 0, 0, 0, 0, this, 0x100);
				SetNpChar(355, 0, 0, 0, 0, 1, this, 0x100);
			}

			break;

		case 102:
		{
			x = this.x / 0x200 / 0x10;
			y = this.y / 0x200 / 0x10;

			if (y >= 0 && y < 35 && ChangeMapParts(x, y, 0))
			{
				ChangeMapParts(x - 1, y, 0);
				ChangeMapParts(x + 1, y, 0);
				PlaySoundObject(44, SOUND_MODE_PLAY);
				SetQuake2(10);
			}

			if (this.y < -32 * 0x200)
			{
				this.code_char = 0;
				SetQuake(30);
			}

			break;
		}
	}

	if (this.tgt_x != 0 && Random(0, 10) == 0)
		SetNpChar(4, this.x + (Random(-12, 12) * 0x200), this.y + (Random(-12, 12) * 0x200), Random(-341, 341), Random(-0x600, 0), 0, null, 0x100);

	if (this.ym > 0x5FF)
		this.ym = 0x5FF;

	this.x += this.xm;
	this.y += this.ym;

	

	

	if (this.direct == 0)
		this.rect = Frames12_rect_left[this.ani_no];
	else
		this.rect = Frames12_rect_right[this.ani_no];

	if (this.act_no == 71)
	{
		this.rect.bottom = this.rect.top + this.act_wait / 2;

		if (this.act_wait % 2 != 0)
			++this.rect.left;
	}
}
private void Act13()
{
	

	if (++this.ani_wait > 0)
	{
		this.ani_wait = 0;
		++this.ani_no;
	}

	if (this.ani_no > 3)
		this.ani_no = 0;

	this.rect = Frames13_rect[this.ani_no];
}
private void Act14()
{
	

	int i;

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;

			if (this.direct == 2)
			{
				this.ym = -0x200;

				for (i = 0; i < 4; ++i)
					SetNpChar(4, this.x + (Random(-12, 12) * 0x200), this.y + (Random(-12, 12) * 0x200), Random(-341, 341), Random(-0x600, 0), 0, null, 0x100);
			}

			break;
	}

	if (++this.ani_wait > 1)
	{
		this.ani_wait = 0;
		++this.ani_no;
	}

	if (this.ani_no > 2)
		this.ani_no = 0;

	this.ym += 0x40;
	if (this.ym > 0x5FF)
		this.ym = 0x5FF;

	this.y += this.ym;

	this.rect = Frames14_rect[this.ani_no];
}
private void Act15()
{
	

	int i;

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.bits |= NPC_INTERACTABLE;

			if (this.direct == 2)
			{
				this.ym = -0x200;

				for (i = 0; i < 4; ++i)
					SetNpChar(4, this.x + (Random(-12, 12) * 0x200), this.y + (Random(-12, 12) * 0x200), Random(-341, 341), Random(-0x600, 0), 0, null, 0x100);
			}

			goto case 1;
case 1:
			this.ani_no = 0;

			if (Random(0, 30) == 0)
				this.act_no = 2;

			break;

		case 2:
			if (++this.ani_wait > 1)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 2)
			{
				this.ani_no = 0;
				this.act_no = 1;
			}

			break;
	}

	this.ym += 0x40;
	if (this.ym > 0x5FF)
		this.ym = 0x5FF;

	this.y += this.ym;

	this.rect = Frames15_rcLeft[this.ani_no];
}
private void Act16()
{
	

	int i;

	switch (this.act_no)
	{
		case 0:
			this.bits |= NPC_INTERACTABLE;
			this.act_no = 1;

			if (this.direct == 2)
			{
				this.bits &= ~NPC_INTERACTABLE;
				this.ym = -0x200;

				for (i = 0; i < 4; ++i)
					SetNpChar(4, this.x + (Random(-12, 12) * 0x200), this.y + (Random(-12, 12) * 0x200), Random(-341, 341), Random(-0x600, 0), 0, null, 0x100);
			}

			goto case 1;
case 1:
			if ((this.flag & 8) != 0)
				this.bits |= NPC_INTERACTABLE;

			break;
	}

	if (++this.ani_wait > 2)
	{
		this.ani_wait = 0;
		++this.ani_no;
	}

	if (this.ani_no > 7)
		this.ani_no = 0;

	this.ym += 0x40;
	if (this.ym > 0x5FF)
		this.ym = 0x5FF;

	this.y += this.ym;

	this.rect = Frames16_rect[this.ani_no];
}
private void Act17()
{
	

	int a;

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;

			if (this.direct == 2)
			{
				this.ym = -0x200;

				for (a = 0; a < 4; ++a)
					SetNpChar(4, this.x + (Random(-12, 12) * 0x200), this.y + (Random(-12, 12) * 0x200), Random(-341, 341), Random(-0x600, 0), 0, null, 0x100);
			}

			goto case 1;
case 1:
			a = Random(0, 30);

			if (a < 10)
				this.act_no = 2;
			else if (a < 25)
				this.act_no = 3;
			else
				this.act_no = 4;

			this.act_wait = Random(0x10, 0x40);
			this.ani_wait = 0;
			break;

		case 2:
			this.rect = Frames17_rect[0];

			if (--this.act_wait == 0)
				this.act_no = 1;

			break;

		case 3:
			if (++this.ani_wait % 2 != 0)
				this.rect = Frames17_rect[0];
			else
				this.rect = Frames17_rect[1];

			if (--this.act_wait == 0)
				this.act_no = 1;

			break;

		case 4:
			this.rect = Frames17_rect[1];

			if (--this.act_wait == 0)
				this.act_no = 1;

			break;
	}

	this.ym += 0x40;

	if (this.ym > 0x5FF)
		this.ym = 0x5FF;

	this.y += this.ym;
}
private void Act18()
{
	int i;

	

	switch (this.act_no)
	{
		case 0:
			if (this.direct == 0)
				this.rect = Frames18_rect[0];
			else
				this.rect = Frames18_rect[1];

			break;

		case 1:
			for (i = 0; i < 4; ++i)
				SetNpChar(4, this.x, this.y, Random(-341, 341), Random(-0x600, 0), 0, null, 0x100);

			this.act_no = 0;
			this.rect = Frames18_rect[0];
			break;
	}
}
private void Act20()
{
	Frame rcLeft = new Frame(288, 16, 320, 40);

	

	if (++this.ani_wait > 3)
	{
		this.ani_wait = 0;
		++this.ani_no;
	}

	if (this.ani_no > 2)
		this.ani_no = 0;

	if (this.direct == 0)
		this.rect = rcLeft;
	else
		this.rect = Frames20_rcRight[this.ani_no];
}
private void Act21()
{
	if (this.act_no == 0)
	{
		this.act_no = 1;

		if (this.direct == 2)
			this.y += 16 * 0x200;
	}

	Frame rect = new Frame(224, 40, 240, 48);

	this.rect = rect;
}
private void Act22()
{
	

	switch (this.act_no)
	{
		case 0:
			this.ani_no = 0;
			break;

		case 1:
			if (++this.ani_no > 1)
				this.ani_no = 0;

			break;
	}

	this.rect = Frames22_rect[this.ani_no];
}
private void Act23()
{
	

	if (++this.ani_wait > 1)
	{
		this.ani_wait = 0;
		++this.ani_no;
	}

	if (this.ani_no > 7)
		this.ani_no = 0;

	this.rect = Frames23_rect[this.ani_no];
}
private void Act24()
{
	

	

	switch (this.act_no)
	{
		case 0:
			this.y += 3 * 0x200;
			this.act_no = 1;
			goto case 1;
case 1:
			if (this.act_wait >= 8 && this.x - (128 * 0x200) < Game.Player.X && this.x + (128 * 0x200) > Game.Player.X && this.y - (128 * 0x200) < Game.Player.Y && this.y + (48 * 0x200) > Game.Player.Y)
			{
				if (this.x > Game.Player.X)
					this.direct = 0;
				else
					this.direct = 2;

				this.ani_no = 1;
			}
			else
			{
				if (this.act_wait < 8)
					++this.act_wait;

				this.ani_no = 0;
			}

			if (this.shock != 0)
			{
				this.act_no = 2;
				this.ani_no = 0;
				this.act_wait = 0;
			}

			if (this.act_wait >= 8 && this.x - (96 * 0x200) < Game.Player.X && this.x + (96 * 0x200) > Game.Player.X && this.y - (96 * 0x200) < Game.Player.Y && this.y + (48 * 0x200) > Game.Player.Y)
			{
				this.act_no = 2;
				this.ani_no = 0;
				this.act_wait = 0;
			}

			break;

		case 2:
			if (++this.act_wait > 8)
			{
				this.act_no = 3;
				this.ani_no = 2;
				this.ym = -0x5FF;
				PlaySoundObject(108, SOUND_MODE_PLAY);

				if (this.x > Game.Player.X)
					this.direct = 0;
				else
					this.direct = 2;

				if (this.direct == 0)
					this.xm = -0x100;
				else
					this.xm = 0x100;
			}

			break;

		case 3:
			if (this.ym > 0x200)
			{
				this.tgt_y = this.y;
				this.act_no = 4;
				this.ani_no = 3;
				this.act_wait = 0;
				this.act_wait = 0;	
			}

			break;

		case 4:
			if (this.x < Game.Player.X)
				this.direct = 2;
			else
				this.direct = 0;

			++this.act_wait;

			if ((this.flag & 7) != 0 || this.act_wait > 100)
			{
				this.damage = 12;
				this.act_no = 5;
				this.ani_no = 2;
				this.xm /= 2;
				break;
			}

			if (this.act_wait % 4 == 1)
				PlaySoundObject(110, SOUND_MODE_PLAY);

			if (++this.ani_wait > 0)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 5)
				this.ani_no = 3;

			break;

		case 5:
			if ((this.flag & 8) != 0)
			{
				this.damage = 2;
				this.xm = 0;
				this.act_wait = 0;
				this.ani_no = 0;
				this.act_no = 1;
				PlaySoundObject(26, SOUND_MODE_PLAY);
				SetQuake(30);
			}

			break;
	}

	if (this.act_no != 4)
	{
		this.ym += 0x20;
		if (this.ym > 0x5FF)
			this.ym = 0x5FF;
	}
	else
	{
		if (this.x < Game.Player.X)
			this.xm += 0x20;
		else
			this.xm -= 0x20;

		if (this.y > this.tgt_y)
			this.ym -= 0x10;
		else
			this.ym += 0x10;

		if (this.ym > 0x200)
			this.ym = 0x200;
		if (this.ym < -0x200)
			this.ym = -0x200;

		if (this.xm > 0x200)
			this.xm = 0x200;
		if (this.xm < -0x200)
			this.xm = -0x200;
	}

	this.x += this.xm;
	this.y += this.ym;

	if (this.direct == 0)
		this.rect = Frames24_rcLeft[this.ani_no];
	else
		this.rect = Frames24_rcRight[this.ani_no];
}
private void Act25()
{
	

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.ani_no = 0;
			this.ani_wait = 0;
			this.x += 8 * 0x200;
			goto case 1;
case 1:
			if (++this.act_wait > 150)
			{
				this.act_wait = 0;
				++this.act_no;
			}

			break;

		case 2:	
			if (++this.act_wait <= 0x40)
			{
				this.y -= 1 * 0x200;
			}
			else
			{
				this.act_wait = 0;
				++this.act_no;
			}

			break;

		case 3:
			if (++this.act_wait > 150)
			{
				this.act_wait = 0;
				++this.act_no;
			}

			break;

		case 4:	
			if (++this.act_wait <= 0x40)
			{
				this.y -= 1 * 0x200;
			}
			else
			{
				this.act_wait = 0;
				++this.act_no;
			}

			break;

		case 5:
			if (++this.act_wait > 150)
			{
				this.act_wait = 0;
				++this.act_no;
			}

			break;

		case 6:
			if (++this.act_wait <= 0x40)
			{
				this.y += 1 * 0x200;
			}
			else
			{
				this.act_wait = 0;
				++this.act_no;
			}

			break;

		case 7:
			if (++this.act_wait > 150)
			{
				this.act_wait = 0;
				++this.act_no;
			}

			break;

		case 8:
			if (++this.act_wait <= 0x40)
			{
				this.y += 1 * 0x200;
			}
			else
			{
				this.act_wait = 0;
				this.act_no = 1;
			}

			break;
	}

	switch (this.act_no)
	{
		case 2:
		case 4:
		case 6:
		case 8:
			if (++this.ani_wait > 1)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 1)
				this.ani_no = 0;

			break;
	}

	this.rect = Frames25_rcLeft[this.ani_no];
}
private void Act26()
{
	int deg=0;

	switch (this.act_no)
	{
		case 0:
			deg = Random(0, 0xFF);
			this.xm = GetCos(deg);
			deg += 0x40;
			this.tgt_x = this.x + (GetCos(deg) * 8);

			deg = Random(0, 0xFF);
			this.ym = GetSin(deg);
			deg += 0x40;
			this.tgt_y = this.y + (GetSin(deg) * 8);

			this.act_no = 1;
			this.count1 = 120;
			goto case 1;
case 1:
			if (Game.Player.X < this.x)
				this.direct = 0;
			else
				this.direct = 2;

			if (this.tgt_x < this.x)
				this.xm -= 0x10;
			if (this.tgt_x > this.x)
				this.xm += 0x10;

			if (this.tgt_y < this.y)
				this.ym -= 0x10;
			if (this.tgt_y > this.y)
				this.ym += 0x10;

			if (this.xm > 0x200)
				this.xm = 0x200;
			if (this.xm < -0x200)
				this.xm = -0x200;

			if (this.ym > 0x200)
				this.ym = 0x200;
			if (this.ym < -0x200)
				this.ym = -0x200;

			if (this.count1 < 120)
			{
				++this.count1;
				break;
			}

			if (this.x - (8 * 0x200) < Game.Player.X && this.x + (8 * 0x200) > Game.Player.X && this.y < Game.Player.Y && this.y + (96 * 0x200) > Game.Player.Y)
			{
				this.xm /= 2;
				this.ym = 0;
				this.act_no = 3;
				this.bits &= ~NPC_IGNORE_SOLIDITY;
			}

			break;

		case 3:
			this.ym += 0x40;
			if (this.ym > 0x5FF)
				this.ym = 0x5FF;

			if ((this.flag & 8) != 0)
			{
				this.ym = 0;
				this.xm *= 2;
				this.count1 = 0;
				this.act_no = 1;
				this.bits |= NPC_IGNORE_SOLIDITY;
			}

			break;
	}

	this.x += this.xm;
	this.y += this.ym;

	

	

	if (this.act_no == 3)
	{
		this.ani_no = 3;
	}
	else
	{
		if (++this.ani_wait > 1)
		{
			this.ani_wait = 0;
			++this.ani_no;
		}

		if (this.ani_no > 2)
			this.ani_no = 0;
	}

	if (this.direct == 0)
		this.rect = Frames26_rect_left[this.ani_no];
	else
		this.rect = Frames26_rect_right[this.ani_no];
}
private void Act27()
{
	

	this.rect = Frames27_rcLeft[this.ani_no];
}
private void Act28()
{
	

	

	switch (this.act_no)
	{
		case 0:
			this.y += 3 * 0x200;
			this.act_no = 1;
			goto case 1;
case 1:
			if (this.act_wait >= 8 && this.x - (128 * 0x200) < Game.Player.X && this.x + (128 * 0x200) > Game.Player.X && this.y - (128 * 0x200) < Game.Player.Y && this.y + (48 * 0x200) > Game.Player.Y)
			{
				if (this.x > Game.Player.X)
					this.direct = 0;
				else
					this.direct = 2;

				this.ani_no = 1;
			}
			else
			{
				if (this.act_wait < 8)
					++this.act_wait;

				this.ani_no = 0;
			}

			if (this.shock != 0)
			{
				this.act_no = 2;
				this.ani_no = 0;
				this.act_wait = 0;
			}

			if (this.act_wait >= 8 && this.x - (96 * 0x200) < Game.Player.X && this.x + (96 * 0x200) > Game.Player.X && this.y - (96 * 0x200) < Game.Player.Y && this.y + (48 * 0x200) > Game.Player.Y)
			{
				this.act_no = 2;
				this.ani_no = 0;
				this.act_wait = 0;
			}

			break;

		case 2:
			if (++this.act_wait > 8)
			{
				this.act_no = 3;
				this.ani_no = 2;
				this.ym = -0x4CC;
				PlaySoundObject(30, SOUND_MODE_PLAY);

				if (this.x > Game.Player.X)
					this.direct = 0;
				else
					this.direct = 2;

				if (this.direct == 0)
					this.xm = -0x100;
				else
					this.xm = 0x100;
			}

			break;

		case 3:
			if (this.ym > 0x100)
			{
				this.tgt_y = this.y;
				this.act_no = 4;
				this.ani_no = 3;
				this.act_wait = 0;
				this.act_wait = 0;	
			}

			break;

		case 4:
			if (this.x < Game.Player.X)
				this.direct = 2;
			else
				this.direct = 0;

			++this.act_wait;

			if ((this.flag & 7) != 0 || this.act_wait > 100)
			{
				this.damage = 3;
				this.act_no = 5;
				this.ani_no = 2;
				this.xm /= 2;
				break;
			}

			if (this.act_wait % 4 == 1)
				PlaySoundObject(109, SOUND_MODE_PLAY);

			if ((this.flag & 8) != 0)
				this.ym = -0x200;

			if (++this.ani_wait > 0)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 5)
				this.ani_no = 3;

			break;

		case 5:
			if ((this.flag & 8) != 0)
			{
				this.damage = 2;
				this.xm = 0;
				this.act_wait = 0;
				this.ani_no = 0;
				this.act_no = 1;
				PlaySoundObject(23, SOUND_MODE_PLAY);
			}

			break;
	}

	if (this.act_no != 4)
	{
		this.ym += 0x40;
		if (this.ym > 0x5FF)
			this.ym = 0x5FF;
	}
	else
	{
		if (this.x < Game.Player.X)
			this.xm += 0x20;
		else
			this.xm -= 0x20;

		if (this.y > this.tgt_y)
			this.ym -= 0x10;
		else
			this.ym += 0x10;

		if (this.ym > 0x200)
			this.ym = 0x200;
		if (this.ym < -0x200)
			this.ym = -0x200;

		if (this.xm > 0x200)
			this.xm = 0x200;
		if (this.xm < -0x200)
			this.xm = -0x200;
	}

	this.x += this.xm;
	this.y += this.ym;

	if (this.direct == 0)
		this.rect = Frames28_rcLeft[this.ani_no];
	else
		this.rect = Frames28_rcRight[this.ani_no];
}
private void Act29()
{
	

	

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.ani_no = 0;
			this.ani_wait = 0;
			goto case 1;
case 1:
			if (this.x - (48 * 0x200) < Game.Player.X && this.x + (48 * 0x200) > Game.Player.X && this.y - (48 * 0x200) < Game.Player.Y && this.y + (16 * 0x200) > Game.Player.Y)
				this.ani_no = 1;
			else
				this.ani_no = 0;

			break;
	}

	if (this.direct == 0)
		this.rect = Frames29_rcLeft[this.ani_no];
	else
		this.rect = Frames29_rcRight[this.ani_no];
}
private void Act31()
{
	

	

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			goto case 1;
case 1:
			if (Random(0, 120) == 10)
			{
				this.act_no = 2;
				this.act_wait = 0;
				this.ani_no = 1;
			}

			if (this.x - (8 * 0x200) < Game.Player.X && this.x + (8 * 0x200) > Game.Player.X && this.y - (8 * 0x200) < Game.Player.Y && this.y + (96 * 0x200) > Game.Player.Y)
			{
				this.ani_no = 0;
				this.act_no = 3;
			}

			break;

		case 2:
			if (++this.act_wait > 8)
			{
				this.act_no = 1;
				this.ani_no = 0;
			}

			break;

		case 3:
			this.ani_no = 0;

			if (this.shock != 0 || this.x - (20 * 0x200) > Game.Player.X || this.x + (20 * 0x200) < Game.Player.X)
			{
				this.ani_no = 1;
				this.ani_wait = 0;
				this.act_no = 4;
				this.act_wait = 0;
			}

			break;

		case 4:
			this.ym += 0x20;
			if (this.ym > 0x5FF)
				this.ym = 0x5FF;

			if (++this.act_wait < 20 && !((this.flag & 8) != 0))
				break;

			if ((this.flag & 8) != 0 || this.y > Game.Player.Y - (16 * 0x200))
			{
				this.ani_wait = 0;
				this.ani_no = 2;
				this.act_no = 5;
				this.tgt_y = this.y;

				if ((this.flag & 8) != 0)
					this.ym = -0x200;
			}

			break;

		case 5:
			if (++this.ani_wait > 1)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 4)
				this.ani_no = 2;

			if (Game.Player.X < this.x)
				this.direct = 0;
			else
				this.direct = 2;

			if (Game.Player.X < this.x)
				this.xm -= 0x10;
			if (Game.Player.X > this.x)
				this.xm += 0x10;

			if (this.tgt_y < this.y)
				this.ym -= 0x10;
			if (this.tgt_y > this.y)
				this.ym += 0x10;

			if (this.xm > 0x200)
				this.xm = 0x200;
			if (this.xm < -0x200)
				this.xm = -0x200;

			if (this.ym > 0x200)
				this.ym = 0x200;
			if (this.ym < -0x200)
				this.ym = -0x200;

			if ((this.flag & 8) != 0)
				this.ym = -0x200;
			if ((this.flag & 2) != 0)
				this.ym = 0x200;

			break;
	}

	this.x += this.xm;
	this.y += this.ym;

	if (this.direct == 0)
		this.rect = Frames31_rcLeft[this.ani_no];
	else
		this.rect = Frames31_rcRight[this.ani_no];
}
private void Act32()
{
	

	if (++this.ani_wait > 2)
	{
		this.ani_wait = 0;
		++this.ani_no;
	}

	if (this.ani_no > 1)
		this.ani_no = 0;

	this.rect = Frames32_rect[this.ani_no];
}
private void Act33()
{
	if ((this.flag & 5) != 0)
	{
		SetCaret(this.x, this.y, CARET_PROJECTILE_DISSIPATION, DIR_LEFT);
		Remove();
	}
	else if ((this.flag & 8) != 0)
	{
		this.ym = -0x400;
	}

	this.ym += 0x2A;

	this.y += this.ym;
	this.x += this.xm;

	

	if (++this.ani_wait > 2)
	{
		this.ani_wait = 0;

		if (++this.ani_no > 1)
			this.ani_no = 0;
	}

	this.rect = Frames33_rect_left[this.ani_no];

	if (++this.act_wait > 250)
	{
		SetCaret(this.x, this.y, CARET_PROJECTILE_DISSIPATION, DIR_LEFT);
		Remove();
	}
}
private void Act34()
{
	Frame rcLeft = new Frame(192, 48, 224, 64);
	Frame rcRight = new Frame(192, 184, 224, 200);

	if (this.direct == 0)
		this.rect = rcLeft;
	else
		this.rect = rcRight;
}
private void Act35()
{
	if (this.act_no < 3 && this.life < 90)
	{
		PlaySoundObject(71, SOUND_MODE_PLAY);
		SetDestroyNpChar(this.x, this.y, this.view.back, 8);
		SetExpObjects(this.x, this.y, this.exp);
		this.act_no = 3;
		this.act_wait = 0;
		this.ani_no = 2;
		this.bits &= ~NPC_SHOOTABLE;
		this.damage = 0;
	}

	switch (this.act_no)
	{
		case 0:
		case 1:
			if (this.shock != 0)
			{
				if (this.direct == 0)
					SetNpChar(103, this.x - (8 * 0x200), this.y + (8 * 0x200), 0, 0, this.direct, null, 0x100);
				else
					SetNpChar(103, this.x + (8 * 0x200), this.y + (8 * 0x200), 0, 0, this.direct, null, 0x100);

				this.ani_no = 1;
				this.act_no = 2;
				this.act_wait = 0;
			}

			break;

		case 2:
			if (++this.act_wait > 20)
			{
				this.act_wait = 0;
				this.act_no = 1;
				this.ani_no = 0;
			}

			break;

		case 3:
			if (++this.act_wait == 50 || this.act_wait == 60)
				this.ani_no = 3;

			if (this.act_wait == 53 || this.act_wait == 63)
				this.ani_no = 2;

			if (this.act_wait > 100)
				this.act_no = 4;

			break;
	}

	

	

	if (this.direct == 0)
		this.rect = Frames35_rcLeft[this.ani_no];
	else
		this.rect = Frames35_rcRight[this.ani_no];
}
private void Act36()
{
	int i;
	int deg=0;
	int xm, ym;

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			goto case 1;
case 1:
			if (++this.act_wait > 12)
			{
				this.act_no = 2;
				this.act_wait = 0;
				this.count1 = 3;
				this.ani_no = 1;
			}

			break;

		case 2:
			if (++this.act_wait > 16)
			{
				--this.count1;
				this.act_wait = 0;

				deg = GetArktan(this.x - Game.Player.X, this.y + (4 * 0x200) - Game.Player.Y);
				deg += Random(-0x10, 0x10);
				ym = GetSin(deg);
				xm = GetCos(deg);

				SetNpChar(11, this.x, this.y + 0x800, xm, ym, 0, null, 0x100);
				PlaySoundObject(39, SOUND_MODE_PLAY);

				if (this.count1 == 0)
				{
					this.act_no = 3;
					this.act_wait = 0;
				}
			}

			break;

		case 3:
			if (++this.act_wait > 3)
			{
				this.act_no = 4;
				this.act_wait = 0;
				this.xm = (Game.Player.X - this.x) / 100;
				this.ym = -0x600;
				this.ani_no = 3;
			}

			break;

		case 4:
			if (this.ym > -0x200)
			{
				if (this.life > 60)
				{
					this.act_no = 5;
					this.ani_no = 4;
					this.ani_wait = 0;
					this.act_wait = 0;
					this.tgt_y = this.y;
				}
				else
				{
					this.act_no = 6;
				}
			}

			break;

		case 5:
			if (++this.ani_wait > 1)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 5)
			{
				this.ani_no = 4;
				PlaySoundObject(47, SOUND_MODE_PLAY);
			}

			if (++this.act_wait > 100)
			{
				this.act_no = 6;
				this.ani_no = 3;
			}

			if (this.y < this.tgt_y)
				this.ym += 0x40;
			else
				this.ym -= 0x40;

			if (this.ym < -0x200)
				this.ym = -0x200;
			if (this.ym > 0x200)
				this.ym = 0x200;

			break;

		case 6:
			if (this.y + (16 * 0x200) < Game.Player.Y)
				this.damage = 10;
			else
				this.damage = 0;

			if ((this.flag & 8) != 0)
			{
				this.act_no = 7;
				this.act_wait = 0;
				this.ani_no = 2;
				PlaySoundObject(26, SOUND_MODE_PLAY);
				PlaySoundObject(25, SOUND_MODE_PLAY);
				SetQuake(30);
				this.damage = 0;

				for (i = 0; i < 8; ++i)
					SetNpChar(4, this.x + (Random(-12, 12) * 0x200), this.y + (Random(-12, 12) * 0x200), Random(-341, 341), Random(-0x600, 0), 0, null, 0x100);

				for (i = 0; i < 8; ++i)
					SetNpChar(33, this.x + (Random(-12, 12) * 0x200), this.y + (Random(-12, 12) * 0x200), Random(-0x400, 0x400), Random(-0x400, 0), 0, null, 0x100);
			}

			break;

		case 7:
			this.xm = 0;

			if (++this.act_wait > 3)
			{
				this.act_no = 1;
				this.act_wait = 0;
			}

			break;
	}

	if (this.act_no != 5)
	{
		this.ym += 0x200 / 10;

		if (this.x < Game.Player.X)
			this.direct = 2;
		else
			this.direct = 0;
	}

	if (this.ym > 0x5FF)
		this.ym = 0x5FF;

	this.x += this.xm;
	this.y += this.ym;

	

	

	if (this.direct == 0)
		this.rect = Frames36_rect_left[this.ani_no];
	else
		this.rect = Frames36_rect_right[this.ani_no];
}
private void Act38()
{
	

	switch (this.act_no)
	{
		case 0:
			if (++this.ani_wait > 3)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 3)
				this.ani_no = 0;

			this.rect = Frames38_rect[this.ani_no];
			break;

		case 10:
			this.act_no = 11;
			SetDestroyNpChar(this.x, this.y, this.view.back, 8);
			goto case 11;
case 11:
			this.rect.left = 0;
			this.rect.right = 0;
			break;
	}
}
private void Act39()
{
	

	if (this.direct == 0)
		this.ani_no = 0;
	else
		this.ani_no = 1;

	this.rect = Frames39_rect[this.ani_no];
}
private void Act40()
{
	

	

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.ani_no = 0;
			this.ani_wait = 0;
			goto case 1;
case 1:
			if (Random(0, 120) == 10)
			{
				this.act_no = 2;
				this.act_wait = 0;
				this.ani_no = 1;
			}

			if (this.x - (32 * 0x200) < Game.Player.X && this.x + (32 * 0x200) > Game.Player.X && this.y - (32 * 0x200) < Game.Player.Y && this.y + (16 * 0x200) > Game.Player.Y)
			{
				if (this.x > Game.Player.X)
					this.direct = 0;
				else
					this.direct = 2;
			}
			break;

		case 2:
			if (++this.act_wait > 8)
			{
				this.act_no = 1;
				this.ani_no = 0;
			}

			break;

		case 3:
			this.act_no = 4;
			this.ani_no = 2;
			this.ani_wait = 0;
			goto case 4;
case 4:
			if (++this.ani_wait > 4)
			{
				this.ani_wait = 0;
				this.ani_no++;
			}

			if (this.ani_no > 5)
				this.ani_no = 2;

			if (this.direct == 0)
				this.x -= 1 * 0x200;
			else
				this.x += 1 * 0x200;

			break;

		case 5:
			this.ani_no = 6;
			break;
	}

	if (this.direct == 0)
		this.rect = Frames40_rcLeft[this.ani_no];
	else
		this.rect = Frames40_rcRight[this.ani_no];
}
private void Act41()
{
	Frame rect = new Frame(0, 80, 48, 112);

	if (this.act_no == 0)
	{
		++this.act_no;
		this.y -= 1 * 0x10 * 0x200;	
	}

	this.rect = rect;
}
private void Act42()
{
	int n;

	

	

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.ani_no = 0;
			this.ani_wait = 0;
			this.xm = 0;
			goto case 1;
case 1:
			if (Random(0, 120) == 10)
			{
				this.act_no = 2;
				this.act_wait = 0;
				this.ani_no = 1;
			}

			break;

		case 2:
			if (++this.act_wait > 8)
			{
				this.act_no = 1;
				this.ani_no = 0;
			}

			break;

		case 3:
			this.act_no = 4;
			this.ani_no = 2;
			this.ani_wait = 0;
			goto case 4;
case 4:
			if (++this.ani_wait > 4)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 5)
				this.ani_no = 2;

			if (this.direct == 0)
				this.xm = -0x200;
			else
				this.xm = 0x200;

			break;

		case 5:
			this.ani_no = 6;
			this.xm = 0;
			break;

		case 6:
			PlaySoundObject(50, SOUND_MODE_PLAY);
			this.act_wait = 0;
			this.act_no = 7;
			this.ani_no = 7;
			goto case 7;
case 7:
			if (++this.act_wait > 10)
				this.act_no = 0;

			break;

		case 8:
			PlaySoundObject(50, SOUND_MODE_PLAY);
			this.act_wait = 0;
			this.act_no = 9;
			this.ani_no = 7;
			this.ym = -0x200;

			if (this.direct == 0)
				this.xm = 0x400;
			else
				this.xm = -0x400;

			goto case 9;
case 9:
			if (++this.act_wait > 3 && (this.flag & 8) != 0)
			{
				this.act_no = 10;

				if (this.direct == 0)
					this.direct = 2;
				else
					this.direct = 0;
			}

			break;

		case 10:
			this.xm = 0;
			this.ani_no = 8;
			break;

		case 11:
			this.act_no = 12;
			this.act_wait = 0;
			this.ani_no = 9;
			this.ani_wait = 0;
			this.xm = 0;
			goto case 12;
case 12:
			if (++this.ani_wait > 8)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 10)
				this.ani_no = 9;

			break;

		case 13:
			this.ani_no = 11;
			this.xm = 0;
			this.ym = 0;
			this.act_no = 14;

			this.pNpc=Game.Actors.Find(a=>a.Alive&&a.Event==501);
            if(this.pNpc==null){this.act_no=0;break;}
            goto case 14;
            case 14:
			if (this.pNpc.direct == 0)
				this.direct = 2;
			else
				this.direct = 0;

			if (this.pNpc.direct == 0)
				this.x = this.pNpc.x - (6 * 0x200);
			else
				this.x = this.pNpc.x + (6 * 0x200);

			this.y = this.pNpc.y + (4 * 0x200);

			if (this.pNpc.ani_no == 2 || this.pNpc.ani_no == 4)
				this.y -= 1 * 0x200;

			break;

		case 15:
			this.act_no = 16;
			SetNpChar(257, this.x + (128 * 0x200), this.y, 0, 0, 0, null, 0);
			SetNpChar(257, this.x + (128 * 0x200), this.y, 0, 0, 2, null, 0x80);
			this.xm = 0;
			this.ani_no = 0;
			goto case 16;
case 16:
			gSuperXpos = this.x - (24 * 0x200);
			gSuperYpos = this.y - (8 * 0x200);
			break;

		case 17:
			this.xm = 0;
			this.ani_no = 12;
			gSuperXpos = this.x;
			gSuperYpos = this.y - (8 * 0x200);
			break;

		case 20:
			this.act_no = 21;
			this.ani_no = 2;
			this.ani_wait = 0;
			goto case 21;
case 21:
			if (++this.ani_wait > 2)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 5)
				this.ani_no = 2;

			if (this.direct == 0)
				this.xm = -0x400;
			else
				this.xm = 0x400;

			if (this.x < Game.Player.X - (8 * 0x200))
			{
				this.direct = 2;
				this.act_no = 0;
			}

			break;

		case 30:
			this.act_no = 31;
			this.ani_no = 2;
			this.ani_wait = 0;
			goto case 31;
case 31:
			if (++this.ani_wait > 2)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 5)
				this.ani_no = 2;

			if (this.direct == 0)
				this.xm = -0x400;
			else
				this.xm = 0x400;

			break;

		case 40:
			this.act_no = 41;
			this.ani_no = 9;
			this.ym = -0x400;
			break;
	}

	if (this.act_no != 14)
	{
		this.ym += 0x40;

		if (this.xm > 0x400)
			this.xm = 0x400;
		if (this.xm < -0x400)
			this.xm = -0x400;

		if (this.ym > 0x5FF)
			this.ym = 0x5FF;

		this.x += this.xm;
		this.y += this.ym;
	}

	if (this.direct == 0)
		this.rect = Frames42_rcLeft[this.ani_no];
	else
		this.rect = Frames42_rcRight[this.ani_no];
}
private void Act43()
{
	Frame rcLeft = new Frame(128, 80, 168, 112);
	Frame rcRight = new Frame(168, 80, 208, 112);

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.y -= 1 * 0x10 * 0x200;
			break;
	}

	if (this.direct == 0)
		this.rect = rcLeft;
	else
		this.rect = rcRight;
}
private void Act44()
{
	
	

	

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			goto case 1;
case 1:
			this.ani_no = 0;

			if (this.direct == 0)
				this.act_no = 8;
			else
				this.act_no = 2;
			goto case 2;
case 2:
			this.ym += 0x20;

			if (this.ym > 0 && (this.flag & 8) != 0)
			{
				this.ym = -0x100;
				this.xm += 0x100;
			}

			if ((this.flag & 4) != 0)
				this.act_no = 3;

			break;

		case 3:
			this.xm += 0x20;

			if (this.xm > 0 && (this.flag & 4) != 0)
			{
				this.xm = -0x100;
				this.ym -= 0x100;
			}

			if ((this.flag & 2) != 0)
				this.act_no = 4;

			break;

		case 4:
			this.ym -= 0x20;

			if (this.ym < 0 && (this.flag & 2) != 0)
			{
				this.ym = 0x100;
				this.xm -= 0x100;
			}

			if ((this.flag & 1) != 0)
				this.act_no = 5;

			break;

		case 5:
			this.xm -= 0x20;

			if (this.xm < 0 && (this.flag & 1) != 0)
			{
				this.xm = 0x100;
				this.ym += 0x100;
			}

			if ((this.flag & 8) != 0)
				this.act_no = 2;

			break;

		case 6:
			this.ym += 0x20;

			if (this.ym > 0 && (this.flag & 8) != 0)
			{
				this.ym = -0x100;
				this.xm -= 0x100;
			}

			if ((this.flag & 1) != 0)
				this.act_no = 7;

			break;

		case 7:
			this.xm -= 0x20;

			if (this.xm < 0 && (this.flag & 1) != 0)
			{
				this.xm = 0x100;
				this.ym -= 0x100;
			}

			if ((this.flag & 2) != 0)
				this.act_no = 8;

			break;

		case 8:
			this.ym -= 0x20;

			if (this.ym < 0 && (this.flag & 2) != 0)
			{
				this.ym = 0x100;
				this.xm += 0x100;
			}

			if ((this.flag & 4) != 0)
				this.act_no = 9;

			break;

		case 9:
			this.xm += 0x20;

			if (this.xm > 0 && (this.flag & 4) != 0)
			{
				this.xm = -0x100;
				this.ym += 0x100;
			}

			if ((this.flag & 8) != 0)
				this.act_no = 6;

			break;
	}

	if (this.life <= 100)
	{
		int i;

		for (i = 0; i < 10; ++i)
			SetNpChar(45, this.x, this.y, 0, 0, 0, null, 0x100);

		SetDestroyNpChar(this.x, this.y, this.view.back, 8);
		PlaySoundObject(25, SOUND_MODE_PLAY);
		Remove();
	}

	if (this.xm > 0x200)
		this.xm = 0x200;
	if (this.xm < -0x200)
		this.xm = -0x200;

	if (this.ym > 0x200)
		this.ym = 0x200;
	if (this.ym < -0x200)
		this.ym = -0x200;

	if (this.shock != 0)
	{
		this.x += this.xm / 2;
		this.y += this.ym / 2;
	}
	else
	{
		this.x += this.xm;
		this.y += this.ym;
	}

	if (this.act_no >= 2 && this.act_no <= 9 && ++this.ani_no > 2)
		this.ani_no = 1;

	if (this.direct == 0)
		this.rect = Frames44_rcLeft[this.ani_no];
	else
		this.rect = Frames44_rcRight[this.ani_no];
}
private void Act45()
{
	

	switch (this.act_no)
	{
		case 0:
			this.act_no = 2;

			if (Random(0, 1)!=0)
				this.xm = Random(-0x200, -0x100);
			else
				this.xm = Random(0x100, 0x200);

			if (Random(0, 1)!=0)
				this.ym = Random(-0x200, -0x100);
			else
				this.ym = Random(0x100, 0x200);

			this.xm2 = this.xm;
			this.ym2 = this.ym;
			goto case 1;
case 1:
		case 2:
			if (++this.ani_no > 2)
				this.ani_no = 1;

			break;
	}

	if (this.xm2 < 0 && (this.flag & 1) != 0)
		this.xm2 *= -1;
	if (this.xm2 > 0 && (this.flag & 4) != 0)
		this.xm2 *= -1;

	if (this.ym2 < 0 && (this.flag & 2) != 0)
		this.ym2 *= -1;
	if (this.ym2 > 0 && (this.flag & 8) != 0)
		this.ym2 *= -1;

	if (this.xm2 > 0x200)
		this.xm2 = 0x200;
	if (this.xm2 < -0x200)
		this.xm2 = -0x200;

	if (this.ym2 > 0x200)
		this.ym2 = 0x200;
	if (this.ym2 < -0x200)
		this.ym2 = -0x200;

	if (this.shock != 0)
	{
		this.x += this.xm2 / 2;
		this.y += this.ym2 / 2;
	}
	else
	{
		this.x += this.xm2;
		this.y += this.ym2;
	}

	this.rect = Frames45_rect[this.ani_no];
}
private void Act46()
{
	Frame rect = new Frame(0, 0, 16, 16);

	this.bits |= NPC_EVENT_WHEN_TOUCHED;

	if (this.direct == 0)
	{
		if (this.x < Game.Player.X)
			this.x += 0x5FF;
		else
			this.x -= 0x5FF;
	}
	else
	{
		if (this.y < Game.Player.Y)
			this.y += 0x5FF;
		else
			this.y -= 0x5FF;
	}

	this.rect = rect;
}
private void Act47()
{
	switch (this.act_no)
	{
		case 0:
			this.ani_no = 0;
			this.act_no = 1;
			this.act_wait = 0;
			this.tgt_y = this.y;
			this.bits &= ~NPC_SHOOTABLE;
			this.bits &= ~NPC_INVULNERABLE;
			this.bits &= ~NPC_SOLID_SOFT;
			this.bits &= ~NPC_IGNORE_SOLIDITY;
			goto case 1;
case 1:
			if (Game.Player.X > this.x - (8 * 0x200) && Game.Player.X < this.x + (8 * 0x200) && Game.Player.Y > this.y && Game.Player.Y < this.y + (8 * 0x200))
			{
				this.act_no = 2;
				this.act_wait = 0;
				PlaySoundObject(102, SOUND_MODE_PLAY);
			}

			if (this.x < Game.Player.X)
				this.x += 2 * 0x200;

			if (this.x > Game.Player.X)
				this.x -= 2 * 0x200;

			break;

		case 2:
			if (++this.ani_wait > 3)
			{
				++this.ani_no;
				this.ani_wait = 0;
			}

			if (this.ani_no == 3)
				this.damage = 10;

			if (this.ani_no == 4)
			{
				this.bits |= NPC_SHOOTABLE;
				this.act_no = 3;
				this.act_wait = 0;
			}

			break;

		case 3:
			this.bits |= NPC_SOLID_SOFT;
			this.damage = 0;
			++this.act_wait;

			if (this.shock != 0)
			{
				this.act_no = 4;
				this.act_wait = 0;
			}

			break;

		case 4:
			this.bits |= NPC_IGNORE_SOLIDITY;
			this.y += 1 * 0x200;

			if (++this.act_wait == 32)
			{
				this.bits &= ~NPC_SOLID_SOFT;
				this.bits &= ~NPC_SHOOTABLE;
				this.act_no = 5;
				this.act_wait = 0;
			}

			break;

		case 5:
			if (this.act_wait < 100)
			{
				++this.act_wait;
			}
			else
			{
				this.y = this.tgt_y;
				this.ani_no = 0;
				this.act_no = 0;
			}

			break;
	}

	

	this.rect = Frames47_rect[this.ani_no];
}
private void Act48()
{
	if ((this.flag & 1) != 0 && this.xm < 0)
	{
		this.xm *= -1;
	}
	else if ((this.flag & 4) != 0 && this.xm > 0)
	{
		this.xm *= -1;
	}
	else if ((this.flag & 8) != 0)
	{
		if (++this.count1 > 2 || this.direct == 2)
		{
			VanishNpChar(this);
			SetCaret(this.x, this.y, CARET_PROJECTILE_DISSIPATION, DIR_LEFT);
		}
		else
		{
			this.ym = -0x100;
		}
	}

	if (this.direct == 2)
	{
		this.bits &= ~NPC_SHOOTABLE;
		this.bits |= NPC_INVULNERABLE;
	}

	this.ym += 5;
	this.y += this.ym;
	this.x += this.xm;

	

	

	if (++this.ani_wait > 2)
	{
		this.ani_wait = 0;
		if (++this.ani_no > 1)
			this.ani_no = 0;
	}

	if (++this.act_wait > 750)
	{
		SetCaret(this.x, this.y, CARET_PROJECTILE_DISSIPATION, DIR_LEFT);
		Remove();
	}

	if (this.direct == 0)
		this.rect = Frames48_rcLeft[this.ani_no];
	else
		this.rect = Frames48_rcRight[this.ani_no];
}
private void Act49()
{
	int deg=0;
	int xm, ym;

	if (this.act_no >= 10 && this.pNpc.code_char == 3)
	{
		this.act_no = 3;
		this.xm = 0;
		this.ym = 0;
		this.count2 = 1;
	}

	if ((this.flag & 1) != 0)
	{
		this.direct = 2;
		this.xm = 0x100;
	}

	if ((this.flag & 4) != 0)
	{
		this.direct = 0;
		this.xm = -0x100;
	}

	switch (this.act_no)
	{
		case 0:
			if (this.pNpc != null)
				this.act_no = 10;
			else
				this.act_no = 1;
			goto case 1;
case 1:
			if (++this.act_wait > 3)
			{
				this.ym = -0x400;
				this.act_no = 3;
				this.ani_no = 2;

				if (this.count2 != 0)
				{
					if (this.direct == 0)
						this.xm = -0x200;
					else
						this.xm = 0x200;
				}
				else
				{
					if (this.direct == 0)
						this.xm = -0x100;
					else
						this.xm = 0x100;
				}
			}

			this.ani_no = 1;
			break;

		case 3:
			if ((this.flag & 8) != 0)
			{
				this.act_no = 1;
				this.act_wait = 0;
				this.xm = 0;
			}

			if ((this.flag & 8) != 0 || this.ym > 0)
				this.ani_no = 1;
			else
				this.ani_no = 2;

			break;

		case 10:
			if (this.count1 < 50)
			{
				++this.count1;
			}
			else
			{
				if (this.x - (128 * 0x200) < Game.Player.X && this.x + (128 * 0x200) > Game.Player.X && this.y - (96 * 0x200) < Game.Player.Y && this.y + (96 * 0x200) > Game.Player.Y)
				{
					this.act_no = 11;
					this.act_wait = 0;
					this.ani_no = 2;
				}
			}

			break;

		case 11:
			if (++this.act_wait == 30 || this.act_wait == 35)
			{
				deg = GetArktan(this.x - Game.Player.X, this.y + (4 * 0x200) - Game.Player.Y);
				ym = GetSin(deg) * 2;
				xm = GetCos(deg) * 2;
				SetNpChar(50, this.x, this.y, xm, ym, 0, null, 0x100);
				PlaySoundObject(39, SOUND_MODE_PLAY);
			}

			if (this.act_wait > 50)
			{
				this.count1 = 0;
				this.act_no = 10;
				this.ani_no = 1;
			}

			break;
	}

	if (this.act_no >= 10)
	{
		this.x = this.pNpc.x;
		this.y = this.pNpc.y + (16 * 0x200);
		this.direct = this.pNpc.direct;
		--this.pNpc.count1;
	}

	this.ym += 0x40;
	if (this.ym > 0x5FF)
		this.ym = 0x5FF;

	this.x += this.xm;
	this.y += this.ym;

	

	

	if (this.direct == 0)
		this.rect = Frames49_rcLeft[this.ani_no];
	else
		this.rect = Frames49_rcRight[this.ani_no];
}
private void Act50()
{
	switch (this.act_no)
	{
		case 0:
			if (this.direct == 2)
				this.act_no = 2;
			goto case 1;
case 1:
			this.x += this.xm;
			this.y += this.ym;

			if ((this.flag & 1) != 0)
			{
				this.act_no = 2;
				this.xm = 0x200;
				++this.count1;
			}

			if ((this.flag & 4) != 0)
			{
				this.act_no = 2;
				this.xm = -0x200;
				++this.count1;
			}

			if ((this.flag & 2) != 0)
			{
				this.act_no = 2;
				this.ym = 0x200;
				++this.count1;
			}

			if ((this.flag & 8) != 0)
			{
				this.act_no = 2;
				this.ym = -0x200;
				++this.count1;
			}

			break;

		case 2:
			this.ym += 0x40;

			this.x += this.xm;
			this.y += this.ym;

			if ((this.flag & 8) != 0)
			{
				if (++this.count1 > 1)
				{
					SetCaret(this.x, this.y, CARET_PROJECTILE_DISSIPATION, DIR_LEFT);
					Remove();
				}
			}

			break;
	}

	if (this.ym > 0x5FF)
		this.ym = 0x5FF;
	if (this.ym < -0x5FF)
		this.ym = -0x5FF;

	

	if (this.direct == 0)
	{
		if (++this.ani_wait > 1)
		{
			this.ani_wait = 0;
			++this.ani_no;
		}

		if (this.ani_no > 3)
			this.ani_no = 0;
	}
	else
	{
		if (++this.ani_wait > 1)
		{
			this.ani_wait = 0;
			--this.ani_no;
		}

		if (this.ani_no < 0)
			this.ani_no = 3;
	}

	this.rect = Frames50_rect[this.ani_no];
}
private void Act51()
{
	switch (this.act_no)
	{
		case 0:
			if (this.x - (((WINDOW_WIDTH / 2) + 160) * 0x200) < Game.Player.X && this.x + (((WINDOW_WIDTH / 2) + 160) * 0x200) > Game.Player.X && this.y - (((WINDOW_HEIGHT / 2) + 200) * 0x200) < Game.Player.Y && this.y + (((WINDOW_HEIGHT / 2) + 200) * 0x200) > Game.Player.Y)
			{
				this.tgt_x = this.x;
				this.tgt_y = this.y;

				if (this.direct == 0)	
					this.ym = 0x400;
				else
					this.ym = 0x400;

				this.act_no = 1;
				SetNpChar(49, 0, 0, 0, 0, 0, this, 0);
			}
			else
			{
				break;
			}

			goto case 1;
case 1:
			if (Game.Player.X < this.x)
				this.direct = 0;
			else
				this.direct = 2;

			if (this.tgt_y < this.y)
				this.ym -= 10;
			if (this.tgt_y > this.y)
				this.ym += 10;

			if (this.ym > 0x200)
				this.ym = 0x200;
			if (this.ym < -0x200)
				this.ym = -0x200;

			if (this.count1 < 10)
				++this.count1;
			else
				this.act_no = 2;

			break;

		case 2:
			if (Game.Player.X < this.x)
				this.direct = 0;
			else
				this.direct = 2;

			if (this.y > Game.Player.Y + (32 * 0x200))
			{
				if (Game.Player.X < this.x)
					this.xm += 0x10;
				if (Game.Player.X > this.x)
					this.xm -= 0x10;
			}
			else
			{
				if (Game.Player.X < this.x)
					this.xm -= 0x10;
				if (Game.Player.X > this.x)
					this.xm += 0x10;
			}

			if (Game.Player.Y < this.y)
				this.ym -= 0x10;
			if (Game.Player.Y > this.y)
				this.ym += 0x10;

			if (this.shock != 0)
			{
				this.ym += 0x20;
				this.xm = 0;
			}

			break;
	}

	if (this.xm < 0 && (this.flag & 1) != 0)
		this.xm = 0x100;
	if (this.xm > 0 && (this.flag & 4) != 0)
		this.xm = -0x100;

	if (this.ym < 0 && (this.flag & 2) != 0)
		this.ym = 0x100;
	if (this.ym > 0 && (this.flag & 8) != 0)
		this.ym = -0x100;

	if (this.xm > 0x400)
		this.xm = 0x400;
	if (this.xm < -0x400)
		this.xm = -0x400;

	if (this.ym > 0x200)
		this.ym = 0x200;
	if (this.ym < -0x200)
		this.ym = -0x200;

	this.x += this.xm;
	this.y += this.ym;

	

	

	if (this.shock != 0)
	{
		this.ani_no = 4;
	}
	else if (this.act_no == 2 && this.y < Game.Player.Y - (32 * 0x200))
	{
		this.ani_no = 0;
	}
	else
	{
		if (this.act_no != 0)
		{
			if (++this.ani_wait > 1)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 1)
				this.ani_no = 0;
		}
	}

	if (this.direct == 0)
		this.rect = Frames51_rect_left[this.ani_no];
	else
		this.rect = Frames51_rect_right[this.ani_no];
}
private void Act52()
{
	Frame rect = new Frame(240, 96, 256, 112);

	this.rect = rect;
}
private void Act53()
{
	int deg=0;

	

	

	if (this.pNpc.code_char == 3)
	{
		VanishNpChar(this);
		SetDestroyNpChar(this.x, this.y, this.view.back, 4);
		return;
	}

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.count1 = 10;
			goto case 1;
case 1:
			if (this.direct == 0 && (this.flag & 0x20) != 0)
			{
				this.pNpc.y -= 2 * 0x200;
				this.pNpc.ym -= 0x100;
			}

			if (this.direct == 2 && (this.flag & 0x10) != 0)
			{
				this.pNpc.y -= 2 * 0x200;
				this.pNpc.ym -= 0x100;
			}

			if ((this.flag & 8) != 0)
			{
				this.pNpc.y -= 2 * 0x200;
				this.pNpc.ym -= 0x100;

				if (this.pNpc.direct == 0)
					this.pNpc.xm -= 0x80;
				else
					this.pNpc.xm += 0x80;
			}

			deg = this.xm + this.pNpc.count2;
			this.x = this.pNpc.x + this.count1 * GetCos(deg);
			this.y = this.pNpc.y + this.count1 * GetSin(deg);

			this.direct = this.pNpc.direct;

			break;
	}

	this.direct = this.pNpc.direct;

	if (deg >= 20 && deg <= 108)
		this.ani_no = 0;
	else
		this.ani_no = 1;

	if (this.direct == 0)
		this.rect = Frames53_rcLeft[this.ani_no];
	else
		this.rect = Frames53_rcRight[this.ani_no];
}
private void Act54()
{
	

	

	int deg=0;

	switch (this.act_no)
	{
		case 0:
			SetNpChar(53, 0, 0, 0, 0, this.direct, this, 0x100);
			SetNpChar(53, 0, 0, 128, 0, this.direct, this, 0);
			this.act_no = 1;
			this.ani_no = 1;
			goto case 1;
case 1:
			deg = this.count2;

			if (this.direct == 0)
				deg -= 6;
			else
				deg += 6;

			this.count2 = deg;

			if ((this.flag & 8) != 0)
			{
				this.xm = (this.xm * 3) / 4;

				if (++this.act_wait > 60)
				{
					this.act_no = 2;
					this.act_wait = 0;
				}
			}
			else
			{
				this.act_wait = 0;
			}

			if (this.direct == 0 && (this.flag & 1) != 0)
			{
				if (++this.count1 > 8)
				{
					this.direct = 2;
					this.xm *= -1;
				}
			}
			else if (this.direct == 2 && (this.flag & 4) != 0)
			{
				if (++this.count1 > 8)
				{
					this.direct = 0;
					this.xm *= -1;
				}
			}
			else
			{
				this.count1 = 0;
			}

			break;

		case 2:
			++this.act_wait;
			this.shock += this.act_wait;

			if (this.act_wait > 50)
			{
				VanishNpChar(this);
				SetDestroyNpChar(this.x, this.y, this.view.back, 8);
				PlaySoundObject(25, SOUND_MODE_PLAY);
			}

			break;
	}

	this.ym += 0x80;

	if (this.xm > 0x2FF)
		this.xm = 0x2FF;
	if (this.xm < -0x2FF)
		this.xm = -0x2FF;

	if (this.ym > 0x2FF)
		this.ym = 0x2FF;
	if (this.ym < -0x2FF)
		this.ym = -0x2FF;

	this.x += this.xm;
	this.y += this.ym;

	if (this.direct == 0)
		this.rect = Frames54_rcLeft[this.ani_no];
	else
		this.rect = Frames54_rcRight[this.ani_no];
}
private void Act55()
{
	

	

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.ani_no = 0;
			this.ani_wait = 0;
			break;

		case 3:
			this.act_no = 4;
			this.ani_no = 1;
			this.ani_wait = 0;
			goto case 4;
case 4:
			if (++this.ani_wait > 4)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 4)
				this.ani_no = 1;

			if (this.direct == 0)
				this.x -= 1 * 0x200;
			else
				this.x += 1 * 0x200;

			break;

		case 5:
			this.ani_no = 5;
			break;
	}

	this.ym += 0x20;
	if (this.ym > 0x5FF)
		this.ym = 0x5FF;

	this.y += this.ym;

	if (this.direct == 0)
		this.rect = Frames55_rcLeft[this.ani_no];
	else
		this.rect = Frames55_rcRight[this.ani_no];
}
private void Act56()
{
	

	

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;

			if (this.direct == 0)
				this.act_no = 1;
			else
				this.act_no = 3;

			break;

		case 1:
			this.xm -= 0x10;

			if (this.xm < -0x400)
				this.xm = -0x400;

			if (this.shock != 0)
				this.x += this.xm / 2;
			else
				this.x += this.xm;

			if (++this.ani_wait > 1)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 2)
				this.ani_no = 1;

			if ((this.flag & 1) != 0)
			{
				this.act_no = 2;
				this.act_wait = 0;
				this.ani_no = 0;
				this.xm = 0;
				this.direct = 2;
			}

			break;

		case 2:
			if (this.x < Game.Player.X && this.x > Game.Player.X - (16 * 0x10 * 0x200) && this.y < Game.Player.Y + (8 * 0x200) && this.y > Game.Player.Y - (8 * 0x200))
			{
				this.act_no = 3;
				this.ani_wait = 0;
				this.ani_no = 1;
			}

			break;

		case 3:
			this.xm += 0x10;

			if (this.xm > 0x400)
				this.xm = 0x400;

			if (this.shock != 0)
				this.x += this.xm / 2;
			else
				this.x += this.xm;

			if (++this.ani_wait > 1)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 2)
				this.ani_no = 1;

			if ((this.flag & 4) != 0)
			{
				this.act_no = 4;
				this.act_wait = 0;
				this.ani_no = 0;
				this.xm = 0;
				this.direct = 0;
			}

			break;

		case 4:
			if (this.x < Game.Player.X + (16 * 0x10 * 0x200) && this.x > Game.Player.X && this.y < Game.Player.Y + (8 * 0x200) && this.y > Game.Player.Y - (8 * 0x200))
			{
				this.act_no = 1;
				this.ani_wait = 0;
				this.ani_no = 1;
			}

			break;
	}

	if (this.direct == 0)
		this.rect = Frames56_rcLeft[this.ani_no];
	else
		this.rect = Frames56_rcRight[this.ani_no];
}
private void Act57()
{
	int deg=0;

	switch (this.act_no)
	{
		case 0:
			deg = Random(0, 0xFF);
			this.xm = GetCos(deg);
			deg += 0x40;
			this.tgt_x = this.x + (GetCos(deg) * 8);

			deg = Random(0, 0xFF);
			this.ym = GetSin(deg);
			deg += 0x40;
			this.tgt_y = this.y + (GetSin(deg) * 8);

			this.act_no = 1;
			this.count1 = 120;
			this.ani_no = Random(0, 1);
			this.ani_wait = Random(0, 4);
			goto case 1;
case 1:
			if (Game.Player.X < this.x)
				this.direct = 0;
			else
				this.direct = 2;

			if (this.tgt_x < this.x)
				this.xm -= 0x10;
			if (this.tgt_x > this.x)
				this.xm += 0x10;

			if (this.tgt_y < this.y)
				this.ym -= 0x10;
			if (this.tgt_y > this.y)
				this.ym += 0x10;

			if (this.xm > 0x200)
				this.xm = 0x200;
			if (this.xm < -0x200)
				this.xm = -0x200;

			if (this.ym > 0x200)
				this.ym = 0x200;
			if (this.ym < -0x200)
				this.ym = -0x200;

			if (this.shock != 0)
			{
				this.act_no = 2;
				this.act_wait = 0;

				if (this.direct == 2)
					this.xm = -0x200;
				else
					this.xm = 0x200;

				this.ym = 0;
			}

			break;

		case 2:
			if (Game.Player.X < this.x)
				this.direct = 0;
			else
				this.direct = 2;

			if (this.y > Game.Player.Y + (48 * 0x200))
			{
				if (Game.Player.X < this.x)
					this.xm += 0x10;
				if (Game.Player.X > this.x)
					this.xm -= 0x10;
			}
			else
			{
				if (Game.Player.X < this.x)
					this.xm -= 0x10;
				if (Game.Player.X > this.x)
					this.xm += 0x10;
			}

			if (Game.Player.Y < this.y)
				this.ym -= 0x10;
			if (Game.Player.Y > this.y)
				this.ym += 0x10;

			if (this.shock != 0)
			{
				this.ym += 0x20;
				this.xm = 0;
			}

			if (this.xm < 0 && (this.flag & 1) != 0)
				this.xm = 0x200;
			if (this.xm > 0 && (this.flag & 4) != 0)
				this.xm = -0x200;

			if (this.ym < 0 && (this.flag & 2) != 0)
				this.ym = 0x200;
			if (this.ym > 0 && (this.flag & 8) != 0)
				this.ym = -0x200;

			if (this.xm > 0x5FF)
				this.xm = 0x5FF;
			if (this.xm < -0x5FF)
				this.xm = -0x5FF;

			if (this.ym > 0x5FF)
				this.ym = 0x5FF;
			if (this.ym < -0x5FF)
				this.ym = -0x5FF;

			break;
	}

	this.x += this.xm;
	this.y += this.ym;

	

	

	if (this.shock != 0)
	{
		this.ani_no = 4;
	}
	else
	{
		if (++this.ani_wait > 1)
		{
			this.ani_wait = 0;
			++this.ani_no;
		}

		if (this.ani_no > 1)
			this.ani_no = 0;
	}

	if (this.direct == 0)
		this.rect = Frames57_rect_left[this.ani_no];
	else
		this.rect = Frames57_rect_right[this.ani_no];
}
private void Act58()
{
	

	

	switch (this.act_no)
	{
		case 0:
			if (Game.Player.X < this.x + (16 * 0x200) && Game.Player.X > this.x - (16 * 0x200))
			{
				this.bits |= NPC_SHOOTABLE;
				this.ym = -0x100;
				this.tgt_x = this.x;
				this.tgt_y = this.y;
				this.act_no = 1;
				this.act_wait = 0;
				this.count1 = this.direct;
				this.count2 = 0;
				this.damage = 6;

				if (this.direct == 0)
				{
					this.x = Game.Player.X + (16 * 0x10 * 0x200);
					this.xm = -0x2FF;
				}
				else
				{
					this.x = Game.Player.X - (16 * 0x10 * 0x200);
					this.xm = 0x2FF;
				}

				return;
			}

			this.rect.right = 0;
			this.damage = 0;
			this.xm = 0;
			this.ym = 0;
			this.bits &= ~NPC_SHOOTABLE;

			return;

		case 1:
			if (this.x > Game.Player.X)
			{
				this.direct = 0;
				this.xm -= 0x10;
			}
			else
			{
				this.direct = 2;
				this.xm += 0x10;
			}

			if ((this.flag & 1) != 0)
				this.xm = 0x200;

			if ((this.flag & 4) != 0)
				this.xm = -0x200;

			if (this.y < this.tgt_y)
				this.ym += 8;
			else
				this.ym -= 8;

			if (this.xm > 0x2FF)
				this.xm = 0x2FF;
			if (this.xm < -0x2FF)
				this.xm = -0x2FF;

			if (this.ym > 0x100)
				this.ym = 0x100;
			if (this.ym < -0x100)
				this.ym = -0x100;

			if (this.shock != 0)
			{
				this.x += this.xm / 2;
				this.y += this.ym / 2;
			}
			else
			{
				this.x += this.xm;
				this.y += this.ym;
			}

			if (Game.Player.X > this.x + (400 * 0x200) || Game.Player.X < this.x - (400 * 0x200))	
			{
				this.act_no = 0;
				this.xm = 0;
				this.direct = this.count1;
				this.x = this.tgt_x;
				this.rect.right = 0;
				this.damage = 0;
				return;
			}

			break;
	}

	if (this.act_no != 0)	
	{
		if (this.act_wait < 150)
			++this.act_wait;

		if (this.act_wait == 150)
		{
			if ((++this.count2 % 8) == 0 && this.x < Game.Player.X + (160 * 0x200) && this.x > Game.Player.X - (160 * 0x200))	
			{
				int deg=0;
				int xm;
				int ym;

				deg = GetArktan(this.x - Game.Player.X, this.y - Game.Player.Y);
				deg += Random(-6, 6);
				ym = GetSin(deg) * 2;
				xm = GetCos(deg) * 2;
				SetNpChar(84, this.x, this.y, xm, ym, 0, null, 0x100);
				PlaySoundObject(39, SOUND_MODE_PLAY);
			}

			if (this.count2 > 8)
			{
				this.act_wait = 0;
				this.count2 = 0;
			}
		}
	}

	if (++this.ani_wait > 1)
	{
		this.ani_wait = 0;
		++this.ani_no;
	}

	if (this.ani_no > 1)
		this.ani_no = 0;

	if (this.act_wait > 120 && this.act_wait / 2 % 2 == 1 && this.ani_no == 1)
		this.ani_no = 2;

	if (this.direct == 0)
		this.rect = Frames58_rcLeft[this.ani_no];
	else
		this.rect = Frames58_rcRight[this.ani_no];
}
private void Act60()
{
	

	

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.ani_no = 0;
			this.ani_wait = 0;
			this.xm = 0;
			goto case 1;
case 1:
			if (Random(0, 120) == 10)
			{
				this.act_no = 2;
				this.act_wait = 0;
				this.ani_no = 1;
			}

			if (this.x - (16 * 0x200) < Game.Player.X && this.x + (16 * 0x200) > Game.Player.X && this.y - (16 * 0x200) < Game.Player.Y && this.y + (16 * 0x200) > Game.Player.Y)
			{
				if (this.x > Game.Player.X)
					this.direct = 0;
				else
					this.direct = 2;
			}

			break;

		case 2:
			if (++this.act_wait > 8)
			{
				this.act_no = 1;
				this.ani_no = 0;
			}

			break;

		case 3:
			this.act_no = 4;
			this.ani_no = 1;
			this.ani_wait = 0;
			goto case 4;
case 4:
			if (++this.ani_wait > 2)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 4)
				this.ani_no = 1;

			if ((this.flag & 1) != 0)
			{
				this.direct = 2;
				this.xm = 0x200;
			}

			if ((this.flag & 4) != 0)
			{
				this.direct = 0;
				this.xm = -0x200;
			}

			if (this.direct == 0)
				this.xm = -0x400;
			else
				this.xm = 0x400;

			break;

		case 6:
			this.act_no = 7;
			this.act_wait = 0;
			this.ani_no = 1;
			this.ani_wait = 0;
			this.ym = -0x400;
			goto case 7;
case 7:
			if (++this.ani_wait > 2)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 4)
				this.ani_no = 1;

			if (this.direct == 0)
				this.xm = -0x100;
			else
				this.xm = 0x100;

			if (this.act_wait++ != 0 && (this.flag & 8) != 0)
				this.act_no = 3;

			break;

		case 8:
			this.ani_no = 1;
			this.act_wait = 0;
			this.act_no = 9;
			this.ym = -0x200;
			goto case 9;
case 9:
			if (this.act_wait++ != 0 && (this.flag & 8) != 0)
				this.act_no = 0;

			break;

		case 10:
			this.act_no = 11;
			this.ani_no = 6;
			this.ym = -0x400;
			PlaySoundObject(50, SOUND_MODE_PLAY);

			if (this.direct == 0)
				this.xm = -0x100;
			else
				this.xm = 0x100;

			break;

		case 11:
			if (this.act_wait++ != 0 && (this.flag & 8) != 0)
			{
				this.act_no = 12;
				this.ani_no = 7;
				this.bits |= NPC_INTERACTABLE;
			}

			break;

		case 12:
			this.xm = 0;
			break;
	}

	this.ym += 0x40;

	if (this.xm > 0x400)
		this.xm = 0x400;
	if (this.xm < -0x400)
		this.xm = -0x400;

	if (this.ym > 0x5FF)
		this.ym = 0x5FF;

	this.x += this.xm;
	this.y += this.ym;

	if (this.direct == 0)
		this.rect = Frames60_rcLeft[this.ani_no];
	else
		this.rect = Frames60_rcRight[this.ani_no];
}
private void Act61()
{
	int i;

	

	

	switch (this.act_no)
	{
		case 0: 
			this.act_no = 1;
			this.ani_no = 0;
			this.ani_wait = 0;
			this.xm = 0;
			goto case 1;
case 1:
			if (Random(0, 120) == 10)
			{
				this.act_no = 2;
				this.act_wait = 0;
				this.ani_no = 1;
			}

			break;

		case 2: 
			if (++this.act_wait > 8)
			{
				this.act_no = 1;
				this.ani_no = 0;
			}

			break;

		case 5: 
			this.ani_no = 3;
			this.xm = 0;
			break;

		case 6: 
			this.act_no = 7;
			this.act_wait = 0;
			this.ani_wait = 0;
			this.ym = -0x400;
			goto case 7;
case 7:
			this.ani_no = 2;

			if (this.direct == 0)
				this.xm = -0x200;
			else
				this.xm = 0x200;

			
			
			if (this.act_wait++ != 0 && (this.flag & 8) != 0)
				this.act_no = 5;

			break;

		case 8: 
			this.act_no = 9;
			this.ani_no = 4;
			this.ani_wait = 0;
			goto case 9;
case 9:
			if (++this.ani_wait > 4)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 7)
				this.ani_no = 4;

			if (this.direct == 0)
				this.xm = -0x200;
			else
				this.xm = 0x200;

			break;

		case 10: 
			this.act_no = 11;
			this.ani_no = 4;
			this.ani_wait = 0;
			goto case 11;
case 11:
			if (++this.ani_wait > 2)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 7)
				this.ani_no = 4;

			if (this.direct == 0)
				this.xm = -0x400;
			else
				this.xm = 0x400;

			break;

		case 20: 
			SetNpChar(NPC_KINGS_SWORD, 0, 0, 0, 0, 2, this, 0x100);
			this.ani_no = 0;
			this.act_no = 0;
			break;

		case 30: 
			this.act_no = 31;
			this.act_wait = 0;
			this.ani_wait = 0;
			this.ym = 0;
			goto case 31;
case 31:
			this.ani_no = 2;

			if (this.direct == 0)
				this.xm = -0x600;
			else
				this.xm = 0x600;

			if ((this.flag & 1) != 0)
			{
				this.direct = 2;
				this.act_no = 7;
				this.act_wait = 0;
				this.ani_wait = 0;
				this.ym = -0x400;
				this.xm = 0x200;
				PlaySoundObject(71, SOUND_MODE_PLAY);
				SetDestroyNpChar(this.x, this.y, 0x800, 4);
			}

			break;

		case 40: 
			this.act_no = 42;
			this.act_wait = 0;
			this.ani_no = 8;
			PlaySoundObject(29, SOUND_MODE_PLAY);
			goto case 42;
case 42:
			if (++this.ani_no > 9)
				this.ani_no = 8;

			if (++this.act_wait > 100)
			{
				for (i = 0; i < 4; ++i)
					SetNpChar(NPC_SMOKE, this.x + (Random(-12, 12) * 0x200), this.y + (Random(-12, 12) * 0x200), Random(-341, 341), Random(-0x600, 0), 0, null, 0x100);

				this.act_no = 50;
				sheet="Items";
				this.ani_no = 10;
			}

			break;

		case 60: 
			this.ani_no = 6;
			this.act_no = 61;
			this.ym = -0x5FF;
			this.xm = 0x400;
			this.count2 = 1;
			break;

		case 61: 
			this.ym += 0x40;

			if ((this.flag & 8) != 0)
			{
				this.act_no = 0;
				this.count2 = 0;
				this.xm = 0;
			}

			break;
	}

	
	if (this.act_no < 30 || this.act_no >= 40)
	{
		this.ym += 0x40;

		if (this.xm > 0x400)
			this.xm = 0x400;
		if (this.xm < -0x400)
			this.xm = -0x400;

		if (this.ym > 0x5FF)
			this.ym = 0x5FF;
	}

	this.x += this.xm;
	this.y += this.ym;

	if (this.direct == 0)
		this.rect = Frames61_rcLeft[this.ani_no];
	else
		this.rect = Frames61_rcRight[this.ani_no];
}
private void Act63()
{
	

	

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.act_wait = 0;
			this.ani_wait = 0;
			this.ym = -0x400;
			goto case 1;
case 1:
			if (this.ym > 0)
				this.bits &= ~NPC_IGNORE_SOLIDITY;

			if (++this.ani_wait > 2)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 3)
				this.ani_no = 0;

			if (this.direct == 0)
				this.xm = -0x100;
			else
				this.xm = 0x100;

			if (this.act_wait++ != 0 && (this.flag & 8) != 0)
				this.act_no = 2;

			break;

		case 2:
			this.act_no = 3;
			this.act_wait = 0;
			this.ani_no = 0;
			this.ani_wait = 0;
			goto case 3;
case 3:
			if (++this.ani_wait > 2)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 3)
				this.ani_no = 0;

			if (++this.act_wait > 50)
			{
				this.act_wait = 40;
				this.xm *= -1;

				if (this.direct == 0)
					this.direct = 2;
				else
					this.direct = 0;
			}

			if (this.act_wait > 35)
				this.bits |= NPC_SHOOTABLE;

			if (this.direct == 0)
				this.xm -= 0x40;
			else
				this.xm += 0x40;

			if (this.shock != 0)
			{
				this.act_no = 4;
				this.ani_no = 4;
				this.ym = -0x400;
				this.bits &= ~NPC_SHOOTABLE;
				this.damage = 0;
			}

			break;

		case 4:
			if (this.direct == 0)
				this.xm = -0x100;
			else
				this.xm = 0x100;

			if (this.act_wait++ != 0 && (this.flag & 8) != 0)
			{
				this.act_no = 5;
				this.bits |= NPC_INTERACTABLE;
			}

			break;

		case 5:
			this.xm = 0;
			this.ani_no = 5;
			break;
	}

	this.ym += 0x40;

	if (this.xm > 0x400)
		this.xm = 0x400;
	if (this.xm < -0x400)
		this.xm = -0x400;

	if (this.ym > 0x5FF)
		this.ym = 0x5FF;

	this.x += this.xm;
	this.y += this.ym;

	if (this.direct == 0)
		this.rect = Frames63_rcLeft[this.ani_no];
	else
		this.rect = Frames63_rcRight[this.ani_no];
}
private void Act66()
{
	

	switch (this.act_no)
	{
		case 0:
			this.pNpc=Game.Actors.Find(a=>a.Alive&&a.Event==1000);
            if(this.pNpc==null){Remove();return;}
            this.tgt_x=this.pNpc.x;this.tgt_y=this.pNpc.y;
            int deg=0;
			deg = GetArktan(this.x - this.tgt_x, this.y - this.tgt_y);
			this.xm = GetCos(deg) * 2;
			this.ym = GetSin(deg) * 2;

			this.act_no = 1;
			goto case 1;
case 1:
			if (++this.ani_wait > 1)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 1)
				this.ani_no = 0;

			if (this.x - (3 * 0x200) < this.tgt_x && this.x + (3 * 0x200) > this.tgt_x && this.y - (3 * 0x200) < this.tgt_y && this.y + (3 * 0x200) > this.tgt_y)
			{
				this.act_no = 2;
				this.ani_no = 2;
				this.pNpc.Remove();
				PlaySoundObject(21, SOUND_MODE_PLAY);
			}

			break;

		case 2:
			this.xm -= 0x20;
			this.ym -= 0x20;

			if (this.xm < -0x5FF)
				this.xm = -0x5FF;
			if (this.ym < -0x5FF)
				this.ym = -0x5FF;

			if (this.y < -8 * 0x200)
				Remove();

			if (++this.ani_wait > 3)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 3)
				this.ani_no = 2;

			break;
	}

	this.x += this.xm;
	this.y += this.ym;

	this.rect = Frames66_rect[this.ani_no];
}
private void Act67()
{
	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.tgt_x = this.x;
			this.tgt_y = this.y;
			this.ani_no = 0;
			PlaySoundObject(29, SOUND_MODE_PLAY);
			goto case 1;
case 1:
			this.x = this.tgt_x + (Random(-1, 1) * 0x200);

			if (++this.act_wait == 0x20)
				this.act_no = 10;

			break;

		case 10:
			this.act_no = 11;
			this.act_wait = 0;
			this.ani_no = 0;
			this.ym = 0x200;
			goto case 11;
case 11:
			if (this.tgt_y < this.y)
				this.ym -= 0x10;
			if (this.tgt_y > this.y)
				this.ym += 0x10;

			if (this.ym > 0x100)
				this.ym = 0x100;
			if (this.ym < -0x100)
				this.ym = -0x100;

			break;

		case 13:
			this.ani_no = 1;

			this.ym += 0x40;
			if (this.ym > 0x5FF)
				this.ym = 0x5FF;

			if ((this.flag & 8) != 0)
			{
				PlaySoundObject(23, SOUND_MODE_PLAY);
				this.ym = 0;
				this.act_no = 14;
				this.bits |= NPC_IGNORE_SOLIDITY;
				this.ani_no = 2;
			}

			break;

		case 15:
			this.act_no = 16;
			this.act_wait = 0;
			this.ani_no = 4;
			goto case 16;
case 16:
			if (++this.act_wait == 30)
			{
				PlaySoundObject(21, SOUND_MODE_PLAY);
				SetNpChar(66, this.x, this.y - (16 * 0x200), 0, 0, 0, this, 0);
			}

			if (this.act_wait == 50)
				this.act_no = 14;

			break;

		case 20:
			this.act_no = 21;
			this.ani_no = 0;
			this.ym = 0;
			this.bits |= NPC_IGNORE_SOLIDITY;
			goto case 21;
case 21:
			this.ym -= 0x20;

			if (this.y < -8 * 0x200)
				Remove();

			break;

		case 25:
			this.act_no = 26;
			this.act_wait = 0;
			this.ani_no = 5;
			this.ani_wait = 0;
			goto case 26;
case 26:
			if (++this.ani_no > 7)
				this.ani_no = 5;

			if (++this.act_wait == 30)
			{
				PlaySoundObject(101, SOUND_MODE_PLAY);
				SetFlash(0, 0, FLASH_MODE_FLASH);
				this.act_no = 27;
				this.ani_no = 7;
			}

			break;

		case 27:
			if (++this.act_wait == 50)
				this.act_no = 14;

			break;
	}

	this.x += this.xm;
	this.y += this.ym;

	

	

	if (this.act_no == 11)
	{
		if (this.ani_wait != 0)
		{
			--this.ani_wait;
			this.ani_no = 1;
		}
		else
		{
			if (Random(0, 100) == 1)
				this.ani_wait = 30;

			this.ani_no = 0;
		}
	}

	if (this.act_no == 14)
	{
		if (this.ani_wait != 0)
		{
			--this.ani_wait;
			this.ani_no = 3;
		}
		else
		{
			if (Random(0, 100) == 1)
				this.ani_wait = 30;

			this.ani_no = 2;
		}
	}

	if (this.direct == 0)
		this.rect = Frames67_rcLeft[this.ani_no];
	else
		this.rect = Frames67_rcRight[this.ani_no];

	if (this.act_no == 1 && this.ani_wait < 32)
		this.rect.bottom = (++this.ani_wait / 2) + this.rect.bottom - 16;
}
private void Act68()
{
	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.ani_no = 0;
			this.act_wait = 30;

			if (this.x > Game.Player.X)
				this.direct = 0;
			else
				this.direct = 2;
			goto case 1;
case 1:
			if (--this.act_wait != 0)
				break;

			this.act_no = 2;
			++this.count1;

			break;

		case 2:
			this.act_no = 3;
			this.act_wait = 0;
			this.ani_no = 1;
			this.ani_wait = 0;
			goto case 3;
case 3:
			if (++this.ani_wait > 3)
			{
				this.ani_wait = 0;

				if (++this.ani_no == 2 || this.ani_no == 4)
					PlaySoundObject(23, SOUND_MODE_PLAY);
			}

			if (this.ani_no > 4)
				this.ani_no = 1;

			if (this.direct == 0)
				this.xm -= 0x10;
			else
				this.xm += 0x10;

			if (this.act_wait >= 8 && this.x - (12 * 0x200) < Game.Player.X && this.x + (12 * 0x200) > Game.Player.X && this.y - (12 * 0x200) < Game.Player.Y && this.y + (8 * 0x200) > Game.Player.Y)
			{
				this.act_no = 10;
				this.ani_no = 5;
				Game.Captured=true;
				DamageMyChar(2);
				break;
			}

			++this.act_wait;

			if ((this.flag & 5) != 0 || this.act_wait > 75)
			{
				this.act_no = 9;
				this.ani_no = 0;
				break;
			}

			if ((this.count1 % 3) == 0 && this.act_wait > 25)
			{
				this.act_no = 4;
				this.ani_no = 7;
				this.ym = -0x400;
				break;
			}

			break;

		case 4:
			if ((this.flag & 8) != 0)
			{
				this.act_no = 9;
				this.ani_no = 8;
				SetQuake(30);
				PlaySoundObject(26, SOUND_MODE_PLAY);
			}

			if (this.act_wait >= 8 && this.x - (12 * 0x200) < Game.Player.X && this.x + (12 * 0x200) > Game.Player.X && this.y - (12 * 0x200) < Game.Player.Y && this.y + (8 * 0x200) > Game.Player.Y)
			{
				this.act_no = 10;
				this.ani_no = 5;
				Game.Captured=true;
				DamageMyChar(2);
			}

			break;

		case 9:
			this.xm = (this.xm * 4) / 5;

			if (this.xm != 0)
				break;

			this.act_no = 0;

			break;

		case 10:
			Game.Player.X = this.x;
			Game.Player.Y = this.y;

			this.xm = (this.xm * 4) / 5;

			if (this.xm != 0)
				break;

			this.act_no = 11;
			this.act_wait = 0;
			this.ani_no = 5;
			this.ani_wait = 0;

			break;

		case 11:
			Game.Player.X = this.x;
			Game.Player.Y = this.y;

			if (++this.ani_wait > 2)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 6)
				this.ani_no = 5;

			if (++this.act_wait > 100)
				this.act_no = 20;

			break;

		case 20:
			PlaySoundObject(25, SOUND_MODE_PLAY);
			Game.Captured=false;

			if (this.direct == 0)
			{
				Game.Player.X += 4 * 0x200;
				Game.Player.Y -= 8 * 0x200;
				Game.Player.VX = 0x5FF;
				Game.Player.VY = -0x200;
				Game.Player.Direction = 2;
				this.direct = 2;
			}
			else
			{
				Game.Player.X -= 4 * 0x200;
				Game.Player.Y -= 8 * 0x200;
				Game.Player.VX = -0x5FF;
				Game.Player.VY = -0x200;
				Game.Player.Direction = 0;
				this.direct = 0;
			}

			this.act_no = 21;
			this.act_wait = 0;
			this.ani_no = 7;
			goto case 21;
case 21:
			if (++this.act_wait < 50)
				break;

			this.act_no = 0;
			break;
	}

	this.ym += 0x20;

	if (this.xm < -0x400)
		this.xm = -0x400;
	if (this.xm > 0x400)
		this.xm = 0x400;

	if (this.ym > 0x5FF)
		this.ym = 0x5FF;

	this.x += this.xm;
	this.y += this.ym;

	

	

	if (this.direct == 0)
		this.rect = Frames68_rect_left[this.ani_no];
	else
		this.rect = Frames68_rect_right[this.ani_no];
}
private void Act69()
{
	

	

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.ani_no = 0;
			this.ani_wait = 0;
			this.xm = 0;
			goto case 1;
case 1:
			if (Random(0, 100) == 1)
			{
				this.act_no = 2;
				this.act_wait = 0;
				this.ani_no = 1;
				break;
			}

			if (Random(0, 150) == 1)
			{
				if (this.direct == 0)
					this.direct = 2;
				else
					this.direct = 0;
			}

			if (Random(0, 150) == 1)
			{
				this.act_no = 3;
				this.act_wait = 50;
				this.ani_no = 0;
				break;
			}

			break;

		case 2:
			if (++this.act_wait > 8)
			{
				this.act_no = 1;
				this.ani_no = 0;
			}

			break;

		case 3:
			this.act_no = 4;
			this.ani_no = 2;
			this.ani_wait = 0;
			goto case 4;
case 4:
			if (--this.act_wait == 0)
				this.act_no = 0;

			if (++this.ani_wait > 2)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 4)
				this.ani_no = 2;

			if ((this.flag & 1) != 0)
			{
				this.direct = 2;
				this.xm = 0x200;
			}

			if ((this.flag & 4) != 0)
			{
				this.direct = 0;
				this.xm = -0x200;
			}

			if (this.direct == 0)
				this.xm = -0x100;
			else
				this.xm = 0x100;

			break;

		case 5:
			if ((this.flag & 8) != 0)
				this.act_no = 0;

			break;
	}

	switch (this.act_no)
	{
		case 1:
		case 2:
		case 4:
			if (this.shock != 0)
			{
				this.ym = -0x200;
				this.ani_no = 5;
				this.act_no = 5;
			}

			break;
	}

	this.ym += 0x40;
	if (this.ym > 0x5FF)
		this.ym = 0x5FF;

	this.x += this.xm;
	this.y += this.ym;

	if (this.direct == 0)
		this.rect = Frames69_rcLeft[this.ani_no];
	else
		this.rect = Frames69_rcRight[this.ani_no];
}
private void Act70()
{
	

	if (++this.ani_wait > 3)
	{
		this.ani_wait = 0;
		++this.ani_no;
	}

	if (this.ani_no > 3)
		this.ani_no = 0;

	this.rect = Frames70_rect[this.ani_no];
}
private void Act73()
{
	

	this.ym += 0x20;
	this.ani_no = Random(0, 4);

	if (this.ym > 0x5FF)
		this.ym = 0x5FF;

	this.x += this.xm;
	this.y += this.ym;

	this.rect = Frames73_rect[this.ani_no];

	if (this.direct == 2)
	{
		this.rect.top += 2;
		this.rect.bottom += 2;
	}

	if (++this.act_wait > 10)
	{
		if ((this.flag & 1) != 0)
			Remove();
		if ((this.flag & 4) != 0)
			Remove();
		if ((this.flag & 8) != 0)
			Remove();
		if ((this.flag & 0x100) != 0)
			Remove();
	}

	if (this.y > Game.Map.Data.Height * 0x200 * 0x10)
		Remove();
}
private void Act74()
{
	

	

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.ani_no = 0;
			this.ani_wait = 0;
			this.xm = 0;
			goto case 1;
case 1:
			if (Random(0, 120) == 10)
			{
				this.act_no = 2;
				this.act_wait = 0;
				this.ani_no = 1;
			}

			break;

		case 2:
			if (++this.act_wait > 8)
			{
				this.act_no = 1;
				this.ani_no = 0;
			}

			break;

		case 8:
			this.act_no = 9;
			this.ani_no = 2;
			this.ani_wait = 0;
			goto case 9;
case 9:
			if (++this.ani_wait > 4)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 5)
				this.ani_no = 2;

			if (this.direct == 0)
				this.xm = -0x200;
			else
				this.xm = 0x200;

			break;
	}

	this.ym += 0x40;

	if (this.xm > 0x400)
		this.xm = 0x400;
	if (this.xm < -0x400)
		this.xm = -0x400;

	if (this.ym > 0x5FF)
		this.ym = 0x5FF;

	this.x += this.xm;
	this.y += this.ym;

	if (this.direct == 0)
		this.rect = Frames74_rcLeft[this.ani_no];
	else
		this.rect = Frames74_rcRight[this.ani_no];
}
private void Act75()
{
	

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.ani_no = 0;
			this.ani_wait = 0;
			goto case 1;
case 1:
			if (this.x - (48 * 0x200) < Game.Player.X && this.x + (48 * 0x200) > Game.Player.X && this.y - (48 * 0x200) < Game.Player.Y && this.y + (16 * 0x200) > Game.Player.Y)
				this.ani_no = 1;
			else
				this.ani_no = 0;

			break;
	}

	this.rect = Frames75_rcLeft[this.ani_no];
}
private void Act78()
{
	

	if (this.direct == 0)
		this.rect = Frames78_rc[0];
	else
		this.rect = Frames78_rc[1];
}
private void Act79()
{
	

	

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.ani_no = 2;
			this.ani_wait = 0;
			break;

		case 2:
			this.ani_no = 0;

			if (Random(0, 120) == 10)
			{
				this.act_no = 3;
				this.act_wait = 0;
				this.ani_no = 1;
			}

			if (this.x - (32 * 0x200) < Game.Player.X && this.x + (32 * 0x200) > Game.Player.X && this.y - (32 * 0x200) < Game.Player.Y && this.y + (16 * 0x200) > Game.Player.Y)
			{
				if (this.x > Game.Player.X)
					this.direct = 0;
				else
					this.direct = 2;
			}

			break;

		case 3:
			if (++this.act_wait > 8)
			{
				this.act_no = 2;
				this.ani_no = 0;
			}

			break;
	}

	this.ym += 0x40;
	if (this.ym > 0x5FF)
		this.ym = 0x5FF;

	this.y += this.ym;

	if (this.direct == 0)
		this.rect = Frames79_rcLeft[this.ani_no];
	else
		this.rect = Frames79_rcRight[this.ani_no];
}
private void Act80()
{
	

	

	switch (this.act_no)
	{
		case 0:
			this.bits &= ~NPC_SHOOTABLE;
			this.act_no = 1;
			this.damage = 0;
			this.hit.front = 4 * 0x200;
			goto case 1;
case 1:
			this.ani_no = 0;

			if (this.x - (128 * 0x200) < Game.Player.X && this.x + (128 * 0x200) > Game.Player.X && this.y - (48 * 0x200) < Game.Player.Y && this.y + (32 * 0x200) > Game.Player.Y)
			{
				this.ani_wait = 0;
				this.act_no = 2;
			}

			if (this.shock != 0)
			{
				this.ani_no = 1;
				this.ani_wait = 0;
				this.act_no = 2;
				this.bits &= ~NPC_SHOOTABLE;
			}

			if (Game.Player.X < this.x)
				this.direct = 0;
			else
				this.direct = 2;

			break;

		case 2:
			if (++this.ani_wait > 6)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 3)
				this.ani_no = 0;

			if (this.x - (16 * 0x200) < Game.Player.X && this.x + (16 * 0x200) > Game.Player.X)
			{
				this.hit.front = (18 * 0x200);
				this.act_wait = 0;
				this.act_no = 3;
				this.bits |= NPC_SHOOTABLE;
				PlaySoundObject(34, SOUND_MODE_PLAY);

				if (this.direct == 0)
					this.xm = -0x400;
				else
					this.xm = 0x400;
			}

			if (Game.Player.X < this.x)
			{
				this.direct = 0;
				this.xm = -0x100;
			}
			else
			{
				this.direct = 2;
				this.xm = 0x100;
			}

			break;

		case 3:
			this.xm = 0;

			if (++this.act_wait > 40)
			{
				this.act_wait = 0;
				this.act_no = 4;
				PlaySoundObject(106, SOUND_MODE_PLAY);
			}

			this.ani_no = 4;
			break;

		case 4:
			this.damage = 10;

			if (++this.act_wait > 2)
			{
				this.act_wait = 0;
				this.act_no = 5;
			}

			this.ani_no = 5;
			break;

		case 5:
			this.ani_no = 6;

			if (++this.act_wait > 60)
				this.act_no = 0;

			break;
	}

	if (this.xm < 0 && (this.flag & 1) != 0)
		this.xm = 0;
	if (this.xm > 0 && (this.flag & 4) != 0)
		this.xm = 0;

	this.ym += 0x20;

	if (this.xm > 0x400)
		this.xm = 0x400;
	if (this.xm < -0x400)
		this.xm = -0x400;

#if FIX_BUGS
	if (this.ym > 0x5FF)
		this.ym = 0x5FF;
	if (this.ym < -0x5FF)
		this.ym = -0x5FF;
#else
	
	if (this.ym > 0x5FF)
		this.xm = 0x5FF;
	if (this.ym < -0x5FF)
		this.xm = -0x5FF;
#endif

	this.x += this.xm;
	this.y += this.ym;

	if (this.direct == 0)
		this.rect = Frames80_rcLeft[this.ani_no];
	else
		this.rect = Frames80_rcRight[this.ani_no];
}
private void Act81()
{
	

	

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.ani_no = 0;
			this.ani_wait = 0;
			this.xm = 0;
			goto case 1;
case 1:
			if (Random(0, 100) == 1)
			{
				this.act_no = 2;
				this.act_wait = 0;
				this.ani_no = 1;
				break;
			}

			if (Random(0, 150) == 1)
			{
				if (this.direct == 0)
					this.direct = 2;
				else
					this.direct = 0;
			}

			if (Random(0, 150) == 1)
			{
				this.act_no = 3;
				this.act_wait = 50;
				this.ani_no = 0;
				break;
			}

			break;

		case 2:
			if (++this.act_wait > 8)
			{
				this.act_no = 1;
				this.ani_no = 0;
			}

			break;

		case 3:
			this.act_no = 4;
			this.ani_no = 2;
			this.ani_wait = 0;
			goto case 4;
case 4:
			if (--this.act_wait == 0)
				this.act_no = 0;

			if (++this.ani_wait > 2)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 4)
				this.ani_no = 2;

			if ((this.flag & 1) != 0)
			{
				this.direct = 2;
				this.xm = 0x200;
			}

			if ((this.flag & 4) != 0)
			{
				this.direct = 0;
				this.xm = -0x200;
			}

			if (this.direct == 0)
				this.xm = -0x100;
			else
				this.xm = 0x100;

			break;

		case 5:
			if ((this.flag & 8) != 0)
				this.act_no = 0;

			break;
	}

	switch (this.act_no)
	{
		case 1:
		case 2:
		case 4:
			if (this.shock != 0)
			{
				this.ym = -0x200;
				this.ani_no = 5;
				this.act_no = 5;

				if (this.x < Game.Player.X)
					this.xm = 0x100;
				else
					this.xm = -0x100;
			}

			break;
	}

	this.ym += 0x40;
	if (this.ym > 0x5FF)
		this.ym = 0x5FF;

	this.x += this.xm;
	this.y += this.ym;

	if (this.direct == 0)
		this.rect = Frames81_rcLeft[this.ani_no];
	else
		this.rect = Frames81_rcRight[this.ani_no];
}
private void Act82()
{
	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.ani_no = 2;
			goto case 1;
case 1:
			if (Random(0, 120) == 10)
			{
				this.act_no = 2;
				this.act_wait = 0;
				this.ani_no = 3;
			}

			break;

		case 2:
			if (++this.act_wait > 8)
			{
				this.act_no = 1;
				this.ani_no = 2;
			}

			break;

		case 15:
			this.act_no = 16;
			this.act_wait = 0;
			this.ani_no = 4;
			goto case 16;
case 16:
			if (++this.act_wait == 30)
			{
				PlaySoundObject(21, SOUND_MODE_PLAY);
				SetNpChar(66, this.x, this.y - (16 * 0x200), 0, 0, 0, this, 0);
			}

			if (this.act_wait == 50)
				this.act_no = 14;

			break;

		case 20:
			this.act_no = 21;
			this.ani_no = 0;
			this.ym = 0;
			this.bits |= NPC_IGNORE_SOLIDITY;
			goto case 21;
case 21:
			this.ym -= 0x20;

			if (this.y < -8 * 0x200)
				Remove();

			break;

		case 25:
			this.act_no = 26;
			this.act_wait = 0;
			this.ani_no = 5;
			this.ani_wait = 0;
			goto case 26;
case 26:
			if (++this.ani_no > 7)
				this.ani_no = 5;

			if (++this.act_wait == 30)
			{
				PlaySoundObject(101, SOUND_MODE_PLAY);
				SetFlash(0, 0, FLASH_MODE_FLASH);
				this.act_no = 27;
				this.ani_no = 7;
			}

			break;

		case 27:
			if (++this.act_wait == 50)
			{
				this.act_no = 0;
				this.ani_no = 0;
			}

			break;

		case 30:
			this.act_no = 31;
			this.ani_no = 3;
			this.ani_wait = 0;
			goto case 31;
case 31:
			if (++this.ani_wait > 10)
			{
				this.act_no = 32;
				this.ani_no = 4;
				this.ani_wait = 0;
			}

			break;

		case 32:
			if (++this.ani_wait > 100)
			{
				this.act_no = 1;
				this.ani_no = 2;
			}

			break;

		case 40:
			this.act_no = 41;
			this.act_wait = 0;
			goto case 41;
case 41:
			this.ani_no = 4;

			switch (++this.act_wait)
			{
				case 30:
				case 40:
				case 50:
					SetNpChar(11, this.x + (8 * 0x200), this.y - (8 * 0x200), 0x600, Random(-0x200, 0), 0, null, 0x100);
					PlaySoundObject(33, SOUND_MODE_PLAY);
					break;
			}

			if (this.act_wait > 50)
				this.act_no = 0;

			break;

		case 50:
			this.ani_no = 8;
			break;
	}

	this.x += this.xm;
	this.y += this.ym;

	

	

	if (this.act_no == 11)
	{
		if (this.ani_wait != 0)
		{
			--this.ani_wait;
			this.ani_no = 1;
		}
		else
		{
			if (Random(0, 100) == 1)
				this.ani_wait = 30;

			this.ani_no = 0;
		}
	}

	if (this.act_no == 14)
	{
		if (this.ani_wait != 0)
		{
			--this.ani_wait;
			this.ani_no = 3;
		}
		else
		{
			if (Random(0, 100) == 1)
				this.ani_wait = 30;

			this.ani_no = 2;
		}
	}

	if (this.direct == 0)
		this.rect = Frames82_rcLeft[this.ani_no];
	else
		this.rect = Frames82_rcRight[this.ani_no];
}
private void Act83()
{
	

	

	switch (this.act_no)
	{
		case 0:
			this.xm = 0;
			this.act_no = 1;
			this.ani_no = 0;
			this.ani_wait = 0;
			goto case 1;
case 1:
			if (++this.ani_wait > 5)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 1)
				this.ani_no = 0;

			break;

		case 2:
			this.act_no = 3;
			this.ani_no = 2;
			this.ani_wait = 0;
			goto case 3;
case 3:
			if (++this.ani_wait > 3)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 5)
				this.ani_no = 2;

			if (this.direct == 0)
				this.xm = -0x200;
			else
				this.xm = 0x200;

			break;

		case 4:
			this.xm = 0;
			this.act_no = 5;
			this.act_wait = 0;
			this.ani_no = 6;
			goto case 5;
case 5:
			if (++this.act_wait > 10)
			{
				this.act_wait = 0;
				this.act_no = 6;
				this.ani_no = 7;
				PlaySoundObject(70, SOUND_MODE_PLAY);
			}

			break;

		case 6:
			if (++this.act_wait > 8)
			{
				this.act_no = 0;
				this.ani_no = 0;
			}

			break;

		case 7:
			this.act_no = 1;
			break;
	}

	this.ym += 0x40;
	if (this.ym > 0x5FF)
		this.ym = 0x5FF;

	this.x += this.xm;
	this.y += this.ym;

	if (this.direct == 0)
		this.rect = Frames83_rcLeft[this.ani_no];
	else
		this.rect = Frames83_rcRight[this.ani_no];
}
private void Act84()
{
	if ((this.flag & 0xFF) != 0)
	{
		SetCaret(this.x, this.y, CARET_PROJECTILE_DISSIPATION, DIR_LEFT);
		Remove();
	}

	this.y += this.ym;
	this.x += this.xm;

	

	if (++this.ani_wait > 2)
	{
		this.ani_wait = 0;
		++this.ani_no;
	}

	if (this.ani_no > 3)
		this.ani_no = 0;

	this.rect = Frames84_rect_left[this.ani_no];

	if (++this.count1 > 300)
	{
		SetCaret(this.x, this.y, CARET_PROJECTILE_DISSIPATION, DIR_LEFT);
		Remove();
	}
}
private void Act85()
{
	

	

	switch(this.act_no)
	{
		case 0:
			this.ani_no = 0;

			if (this.x - (8 * 0x200) < Game.Player.X && this.x + (8 * 0x200) > Game.Player.X && this.y - (16 * 0x200) < Game.Player.Y && this.y + (8 * 0x200) > Game.Player.Y)
			{
				PlaySoundObject(43, SOUND_MODE_PLAY);
				this.act_no = 1;
			}

			break;

		case 1:
			if (++this.ani_no > 2)
				this.ani_no = 1;

			break;
	}

	if (this.direct == 0)
		this.rect = Frames85_rcLeft[this.ani_no];
	else
		this.rect = Frames85_rcRight[this.ani_no];
}
private void Act86()
{
	

	

	Frame rcLast = new Frame(16, 0, 32, 16);

	if (this.direct == 0)
	{
		if (++this.ani_wait > 2)
		{
			this.ani_wait = 0;
			++this.ani_no;
		}

		if (this.ani_no > 1)
			this.ani_no = 0;
	}

	if (Game.Map.Stage.backgroundType == BACKGROUND_TYPE_AUTOSCROLL || Game.Map.Stage.backgroundType == BACKGROUND_TYPE_CLOUDS_WINDY)
	{
		if (this.act_no == 0)
		{
			this.act_no = 1;
			this.ym = Random(-0x20, 0x20);
			this.xm = Random(0x7F, 0x100);
		}

		this.xm -= 8;

		if (this.x < 80 * 0x200)
			Remove();

		if (this.x < -3 * 0x200)
			this.x = -3 * 0x200;

		if ((this.flag & 1) != 0)
			this.xm = 0x100;

		if ((this.flag & 2) != 0)
			this.ym = 0x40;

		if ((this.flag & 8) != 0)
			this.ym = -0x40;

		this.x += this.xm;
		this.y += this.ym;
	}

	switch (this.exp)
	{
		case 1:
			this.rect = Frames86_rect1[this.ani_no];
			break;

		case 3:
			this.rect = Frames86_rect3[this.ani_no];
			break;
	}

	if (this.direct == 0)
		++this.count1;

	if (this.count1 > 550)
		Remove();

	if (this.count1 > 500 && this.count1 / 2 % 2 != 0)
		this.rect.right = 0;

	if (this.count1 > 547)
		this.rect = rcLast;
}
private void Act87()
{
	

	

	Frame rcLast = new Frame(16, 0, 32, 16);

	if (this.direct == 0)
	{
		if (++this.ani_wait > 2)
		{
			this.ani_wait = 0;
			++this.ani_no;
		}

		if (this.ani_no > 1)
			this.ani_no = 0;
	}

	if (Game.Map.Stage.backgroundType == BACKGROUND_TYPE_AUTOSCROLL || Game.Map.Stage.backgroundType == BACKGROUND_TYPE_CLOUDS_WINDY)
	{
		if (this.act_no == 0)
		{
			this.act_no = 1;
			this.ym = Random(-0x20, 0x20);
			this.xm = Random(0x7F, 0x100);
		}

		this.xm -= 8;

		if (this.x < 80 * 0x200)
			Remove();

		if (this.x < -3 * 0x200)
			this.x = -3 * 0x200;

		if ((this.flag & 1) != 0)
			this.xm = 0x100;

		if ((this.flag & 2) != 0)
			this.ym = 0x40;

		if ((this.flag & 8) != 0)
			this.ym = -0x40;

		this.x += this.xm;
		this.y += this.ym;
	}

	switch (this.exp)
	{
		case 2:
			this.rect = Frames87_rect2[this.ani_no];
			break;

		case 6:
			this.rect = Frames87_rect6[this.ani_no];
			break;
	}

	if (this.direct == 0)
		++this.count1;

	if (this.count1 > 550)
		Remove();

	if (this.count1 > 500 && this.count1 / 2 % 2 != 0)
		this.rect.right = 0;

	if (this.count1 > 547)
		this.rect = rcLast;
}
private void Act88()
{
	int i;
	int deg=0;
	int xm, ym;

	

	

	switch (this.act_no)
	{
		case 0:
			this.xm = 0;
			this.act_no = 1;
			this.ani_no = 0;
			this.ani_wait = 0;
			goto case 1;
case 1:
			if (++this.ani_wait > 5)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 1)
				this.ani_no = 0;

			if (++this.act_wait > 50)
				this.act_no = 2;

			break;

		case 2:
			this.act_no = 3;
			this.act_wait = 0;
			this.ani_no = 2;
			this.ani_wait = 0;

			if (++this.count1 < 3 || this.life > 150)
			{
				this.count2 = 0;

				if (Game.Player.X < this.x)
					this.direct = 0;
				else
					this.direct = 2;
			}
			else
			{
				this.count2 = 1;

				if (Game.Player.X < this.x)
					this.direct = 2;
				else
					this.direct = 0;
			}
			goto case 3;
case 3:
			++this.act_wait;

			if (++this.ani_wait > 3)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 5)
				this.ani_no = 2;

			if (this.direct == 0)
				this.xm = -0x200;
			else
				this.xm = 0x200;

			if (this.count2 != 0)
			{
				if (this.act_wait > 16)
				{
					this.act_no = 9;
					this.xm = 0;
					this.ani_no = 10;
					break;
				}
			}
			else if (this.act_wait > 50)
			{
				this.ani_no = 8;
				this.ym = -0x400;
				this.act_no = 7;
				this.act_wait = 0;
				this.xm = (this.xm * 3) / 2;
				this.damage = 2;
				break;
			}
			else
			{
				if (this.direct == 0)
				{
					if (this.x - (24 * 0x200) < Game.Player.X)
						this.act_no = 4;
				}
				else
				{
					if (this.x + (24 * 0x200) > Game.Player.X)
						this.act_no = 4;
				}
			}

			break;

		case 4:
			this.xm = 0;
			this.act_no = 5;
			this.act_wait = 0;
			this.ani_no = 6;
			goto case 5;
case 5:
			if (++this.act_wait > 12)
			{
				this.act_wait = 0;
				this.act_no = 6;
				this.ani_no = 7;
				PlaySoundObject(70, SOUND_MODE_PLAY);
				this.damage = 5;
				this.hit.front = 24 * 0x200;
				this.hit.top = 1;
			}

			break;

		case 6:
			if (++this.act_wait > 10)
			{
				this.act_no = 0;
				this.ani_no = 0;
				this.damage = 0;
				this.hit.front = 8 * 0x200;
				this.hit.top = 16 * 0x200;
			}

			break;

		case 7:
			if ((this.flag & 8) != 0)
			{
				this.act_no = 8;
				this.ani_no = 9;
				PlaySoundObject(26, SOUND_MODE_PLAY);
				SetQuake(30);
				this.damage = 0;

				for (i = 0; i < 4; ++i)
					SetNpChar(4, this.x + (Random(-12, 12) * 0x200), this.y + (Random(-12, 12) * 0x200), Random(-341, 341), Random(-0x600, 0), 0, null, 0x100);
			}

			break;

		case 8:
			this.xm = 0;

			if (++this.act_wait > 10)
			{
				this.act_no = 0;
				this.ani_no = 0;
				this.damage = 0;
			}

			break;

		case 9:
			this.act_no = 10;
			this.act_wait = 0;

			if (Game.Player.X < this.x)
				this.direct = 0;
			else
				this.direct = 2;

			goto case 10;
case 10:
			if (++this.act_wait > 100 && this.act_wait % 6 == 1)
			{
				if (this.direct == 0)
					deg = 0x88;
				else
					deg = 0xF8;

				deg += Random(-0x10, 0x10);
				ym = GetSin(deg) * 3;
				xm = GetCos(deg) * 3;
				SetNpChar(11, this.x, this.y + (4 * 0x200), xm, ym, 0, null, 0x100);

				PlaySoundObject(12, SOUND_MODE_PLAY);
			}

			if (this.act_wait > 50 && this.act_wait / 2 % 2 != 0)
				this.ani_no = 11;
			else
				this.ani_no = 10;

			if (this.act_wait > 132)
			{
				this.act_no = 0;
				this.ani_no = 0;
				this.count1 = 0;
			}

			break;
	}

	this.ym += 0x40;
	if (this.ym > 0x5FF)
		this.ym = 0x5FF;

	this.x += this.xm;
	this.y += this.ym;

	if (this.direct == 0)
		this.rect = Frames88_rcLeft[this.ani_no];
	else
		this.rect = Frames88_rcRight[this.ani_no];
}
private void Act89()
{
	int i;

	

	

	switch (this.act_no)
	{
		case 0:
			PlaySoundObject(72, SOUND_MODE_PLAY);

			if (this.x > Game.Player.X)
				this.direct = 0;
			else
				this.direct = 2;

			for (i = 0; i < 8; ++i)
				SetNpChar(4, this.x + (Random(-12, 12) * 0x200), this.y + (Random(-12, 12) * 0x200), Random(-341, 341), Random(-0x600, 0), 0, null, 0x100);

			this.act_no = 1;
			goto case 1;
case 1:
			if (++this.act_wait > 100)
			{
				this.act_wait = 0;
				this.act_no = 2;
			}

			if (this.act_wait % 5 == 0)
				SetNpChar(4, this.x + (Random(-12, 12) * 0x200), this.y + (Random(-12, 12) * 0x200), Random(-341, 341), Random(-0x600, 0), 0, null, 0x100);

			if (this.direct == 0)
				this.rect = Frames89_rcLeft[0];
			else
				this.rect = Frames89_rcRight[0];

			if (this.act_wait / 2 % 2 != 0)
				--this.rect.left;

			break;

		case 2:
			if (++this.act_wait / 2 % 2 != 0 && this.act_wait < 100)
			{
				this.ani_no = 0;
				this.view.back = 20 * 0x200;
				this.view.front = 20 * 0x200;
				this.view.top = 20 * 0x200;
			}
			else
			{
				this.ani_no = 1;
				this.view.back = 12 * 0x200;
				this.view.front = 12 * 0x200;
				this.view.top = 8 * 0x200;
			}

			if (this.act_wait > 150)
			{
				this.act_wait = 0;
				this.act_no = 3;
				this.ani_no = 1;
			}

			if (this.act_wait % 9 == 0)
				SetNpChar(4, this.x + (Random(-12, 12) * 0x200), this.y + (Random(-12, 12) * 0x200), Random(-341, 341), Random(-0x600, 0), 0, null, 0x100);

			if (this.direct == 0)
				this.rect = Frames89_rcLeft[this.ani_no];
			else
				this.rect = Frames89_rcRight[this.ani_no];

			break;

		case 3:
			if (++this.ani_wait > 50)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no == 3)
				this.act_no = 4;

			if (this.direct == 0)
				this.rect = Frames89_rcLeft[this.ani_no];
			else
				this.rect = Frames89_rcRight[this.ani_no];

			break;
	}

	this.ym += 0x40;
	if (this.ym > 0x5FF)
		this.ym = 0x5FF;

	this.x += this.xm;
	this.y += this.ym;
}
private void Act90()
{
	Frame rect = new Frame(280, 80, 296, 104);

	this.rect = rect;
}
private void Act91()
{
	Frame rect = new Frame(96, 88, 128, 112);

	if (this.act_no == 0)
	{
		++this.act_no;
		this.y += 16 * 0x200;
	}

	this.rect = rect;
}
private void Act92()
{
	

	switch (this.act_no)
	{
		case 0:
			this.x -= 4 * 0x200;
			this.y += 16 * 0x200;
			this.act_no = 1;
			this.ani_no = 0;
			this.ani_wait = 0;
			goto case 1;
case 1:
			if (++this.ani_wait > 2)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 1)
				this.ani_no = 0;

			if (Random(0, 80) == 1)
			{
				this.act_no = 2;
				this.act_wait = 0;
				this.ani_no = 1;
			}

			if (Random(0, 120) == 10)
			{
				this.act_no = 3;
				this.act_wait = 0;
				this.ani_no = 2;
			}

			break;

		case 2:
			if (++this.act_wait > 40)
			{
				this.act_no = 3;
				this.act_wait = 0;
				this.ani_no = 2;
			}

			break;

		case 3:
			if (++this.act_wait > 80)
			{
				this.act_no = 1;
				this.ani_no = 0;
			}

			break;
	}

	this.rect = Frames92_rcLeft[this.ani_no];
}
private void Act93()
{
	

	

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.ani_no = 0;
			this.ani_wait = 0;
			goto case 1;
case 1:
			if (Random(0, 120) == 10)
			{
				this.act_no = 2;
				this.act_wait = 0;
				this.ani_no = 1;
			}

			if (this.x - (32 * 0x200) < Game.Player.X && this.x + (32 * 0x200) > Game.Player.X && this.y - (32 * 0x200) < Game.Player.Y && this.y + (16 * 0x200) > Game.Player.Y)
			{
				if (this.x > Game.Player.X)
					this.direct = 0;
				else
					this.direct = 2;
			}

			break;

		case 2:
			if (++this.act_wait > 8)
			{
				this.act_no = 1;
				this.ani_no = 0;
			}

			break;

		case 3:
			this.act_no = 4;
			this.ani_no = 2;
			this.ani_wait = 0;
			goto case 4;
case 4:
			if (++this.ani_wait > 4)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 5)
				this.ani_no = 2;

			if (this.direct == 0)
				this.x -= 1 * 0x200;
			else
				this.x += 1 * 0x200;

			break;

		case 10:
			this.ani_no = 6;

			if (++this.act_wait > 200)
			{
				this.act_wait = 0;
				SetCaret(this.x, this.y, CARET_ZZZ, DIR_LEFT);
			}

			break;
	}

	if (this.direct == 0)
		this.rect = Frames93_rcLeft[this.ani_no];
	else
		this.rect = Frames93_rcRight[this.ani_no];
}
private void Act94()
{
	

	switch (this.act_no)
	{
		case 0:
			this.ani_no = 4;

			if (this.shock != 0)
			{
				this.ani_no = 0;
				this.act_no = 10;
				this.act_wait = 0;
			}

			break;

		case 10:
			this.bits |= NPC_SHOOTABLE;
			this.bits &= ~NPC_INVULNERABLE;

			if (++this.act_wait > 40)
			{
				this.act_wait = 0;
				this.ani_wait = 0;
				this.act_no = 11;
			}

			break;

		case 11:
			if (++this.ani_wait > 5)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 2)
			{
				this.act_no = 12;
				this.ani_no = 3;
			}

			break;

		case 12:
			this.ym = -0x155;

			if (++this.act_wait > 20)
			{
				this.act_wait = 0;
				this.act_no = 10;
				this.ani_no = 0;
			}

			break;

		case 20:
			this.xm /= 2;
			this.ym += 0x20;

			if (this.shock == 0)
			{
				this.act_wait = 30;
				this.act_no = 10;
				this.ani_no = 0;
			}

			break;
	}

	if (this.shock != 0)
	{
		if (++this.count2 > 12)
		{
			this.act_no = 20;
			this.ani_no = 4;
			this.bits &= ~NPC_SHOOTABLE;
			this.bits |= NPC_INVULNERABLE;
		}
	}
	else
	{
		this.count2 = 0;
	}

	if (this.act_no >= 10)
	{
		if ((this.flag & 1) != 0)
		{
			this.count1 = 50;
			this.direct = 2;
		}

		if ((this.flag & 4) != 0)
		{
			this.count1 = 50;
			this.direct = 0;
		}

		if (this.count1 != 0)
		{
			--this.count1;

			if (this.direct == 0)
				this.xm -= 0x80;
			else
				this.xm += 0x80;
		}
		else
		{
			this.count1 = 50;

			if (this.x > Game.Player.X)
				this.direct = 0;
			else
				this.direct = 2;
		}

		this.ym += 0x10;

		if ((this.flag & 8) != 0)
			this.ym = -0x400;
	}

	if (this.xm > 0x100)
		this.xm = 0x100;
	if (this.xm < -0x100)
		this.xm = -0x100;

	if (this.ym > 0x300)
		this.ym = 0x300;
	if (this.ym < -0x300)
		this.ym = -0x300;

	this.x += this.xm;
	this.y += this.ym;

	this.rect = Frames94_rect[this.ani_no];
}
private void Act95()
{
	

	

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.act_wait = Random(0, 50);
			this.tgt_y = this.y;
			this.tgt_x = this.x;

			if (this.direct == 0)
				this.xm = 0x200;
			else
				this.xm = -0x200;
			goto case 1;
case 1:
			if (--this.act_wait > 0)
				break;

			this.act_no = 10;
			goto case 10;
case 10:
			if (++this.act_wait > 10)
			{
				this.act_wait = 0;
				this.ani_wait = 0;
				this.act_no = 11;
			}

			break;

		case 11:
			if (++this.ani_wait > 5)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no == 2)
			{
				if (this.direct == 0)
					this.xm -= 0x100;
				else
					this.xm += 0x100;

				this.ym -= 0x200;
			}

			if (this.ani_no > 2)
			{
				this.act_no = 12;
				this.ani_no = 3;
			}

			break;

		case 12:
			++this.act_wait;

			if (this.y > this.tgt_y && this.act_wait > 10)
			{
				this.act_wait = 0;
				this.act_no = 10;
				this.ani_no = 0;
			}

			break;
	}

	if (this.x > this.tgt_x)
		this.direct = 0;
	else
		this.direct = 2;

	if ((this.flag & 1) != 0)
	{
		this.count1 = 50;
		this.direct = 2;
	}

	if ((this.flag & 4) != 0)
	{
		this.count1 = 50;
		this.direct = 0;
	}

	this.ym += 0x20;

	if ((this.flag & 8) != 0)
		this.ym = -0x400;

	if (this.xm > 0x100)
		this.xm = 0x100;
	if (this.xm < -0x100)
		this.xm = -0x100;

	if (this.ym > 0x200)
		this.ym = 0x200;
	if (this.ym < -0x200)
		this.ym = -0x200;

	if (this.shock != 0)
	{
		this.x += this.xm / 2;
		this.y += this.ym / 2;
	}
	else
	{
		this.x += this.xm;
		this.y += this.ym;
	}

	if (this.direct == 0)
		this.rect = Frames95_rcLeft[this.ani_no];
	else
		this.rect = Frames95_rcRight[this.ani_no];
}
private void Act96()
{
	

	switch (this.act_no)
	{
		case 0:
			if (this.direct == 2)
				this.act_no = 2;
			else
				this.ani_no = 1;

			goto case 1;
case 1:
			this.ani_no = 0;
			break;

		case 2:
			if (++this.ani_wait > 0)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 2)
				this.ani_no = 0;

			if (Game.Player.X > this.x - (((WINDOW_WIDTH / 2) + 160) * 0x200) && Game.Player.X < this.x + (((WINDOW_WIDTH / 2) + 160) * 0x200) && Game.Player.Y > this.y - (((WINDOW_HEIGHT / 2) + 120) * 0x200) && Game.Player.Y < this.y + (((WINDOW_HEIGHT / 2) + 120) * 0x200))
			{
				if (Random(0, 5) == 1)
					SetNpChar(199, this.x, this.y + (Random(-8, 8) * 0x200), 0, 0, 0, null, 0x100);
			}

			if (Game.Player.Y < this.y + (8 * 0x200) && Game.Player.Y > this.y - (8 * 0x200) && Game.Player.X < this.x && Game.Player.X > this.x - (96 * 0x200))
			{
				Game.Player.VX -= 0x88;
				Game.WindPush=true;
			}

			break;
	}

	this.rect = Frames96_rc[this.ani_no];
}
private void Act97()
{
	

	switch (this.act_no)
	{
		case 0:
			if (this.direct == 2)
				this.act_no = 2;
			else
				this.ani_no = 1;

			goto case 1;
case 1:
			this.ani_no = 0;
			break;

		case 2:
			if (++this.ani_wait > 0)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 2)
				this.ani_no = 0;

			if (Game.Player.X > this.x - (((WINDOW_WIDTH / 2) + 160) * 0x200) && Game.Player.X < this.x + (((WINDOW_WIDTH / 2) + 160) * 0x200) && Game.Player.Y > this.y - (((WINDOW_HEIGHT / 2) + 120) * 0x200) && Game.Player.Y < this.y + (((WINDOW_HEIGHT / 2) + 120) * 0x200))
			{
				if (Random(0, 5) == 1)
					SetNpChar(199, this.x + (Random(-8, 8) * 0x200), this.y, 0, 0, 1, null, 0x100);
			}

			if (Game.Player.X < this.x + (8 * 0x200) && Game.Player.X > this.x - (8 * 0x200) && Game.Player.Y < this.y && Game.Player.Y > this.y - (96 * 0x200))
				Game.Player.VY -= 0x88;

			break;
	}

	this.rect = Frames97_rc[this.ani_no];
}
private void Act98()
{
	

	switch (this.act_no)
	{
		case 0:
			if (this.direct == 2)
				this.act_no = 2;
			else
				this.ani_no = 1;

			goto case 1;
case 1:
			this.ani_no = 0;
			break;

		case 2:
			if (++this.ani_wait > 0)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 2)
				this.ani_no = 0;

			if (Game.Player.X > this.x - (((WINDOW_WIDTH / 2) + 160) * 0x200) && Game.Player.X < this.x + (((WINDOW_WIDTH / 2) + 160) * 0x200) && Game.Player.Y > this.y - (((WINDOW_HEIGHT / 2) + 120) * 0x200) && Game.Player.Y < this.y + (((WINDOW_HEIGHT / 2) + 120) * 0x200))
			{
				if (Random(0, 5) == 1)
					SetNpChar(199, this.x, this.y + (Random(-8, 8) * 0x200), 0, 0, 2, null, 0x100);
			}

			if (Game.Player.Y < this.y + (8 * 0x200) && Game.Player.Y > this.y - (8 * 0x200) && Game.Player.X < this.x + (96 * 0x200) && Game.Player.X > this.x)
			{
				Game.Player.VX += 0x88;
				Game.WindPush=true;
			}

			break;
	}

	this.rect = Frames98_rc[this.ani_no];
}
private void Act99()
{
	

	switch (this.act_no)
	{
		case 0:
			if (this.direct == 2)
				this.act_no = 2;
			else
				this.ani_no = 1;

			goto case 1;
case 1:
			this.ani_no = 0;
			break;

		case 2:
			if (++this.ani_wait > 0)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 2)
				this.ani_no = 0;

			if (Game.Player.X > this.x - (((WINDOW_WIDTH / 2) + 160) * 0x200) && Game.Player.X < this.x + (((WINDOW_WIDTH / 2) + 160) * 0x200) && Game.Player.Y > this.y - (((WINDOW_HEIGHT / 2) + 120) * 0x200) && Game.Player.Y < this.y + (((WINDOW_HEIGHT / 2) + 120) * 0x200))
			{
				if (Random(0, 5) == 1)
					SetNpChar(199, this.x + (Random(-8, 8) * 0x200), this.y, 0, 0, 3, null, 0x100);
			}

			if (Game.Player.X < this.x + (8 * 0x200) && Game.Player.X > this.x - (8 * 0x200) && Game.Player.Y < this.y + (96 * 0x200) && Game.Player.Y > this.y)
				Game.Player.VY += 0x88;

			break;
	}

	this.rect = Frames99_rc[this.ani_no];
}
private void Act100()
{
	

	switch (this.act_no)
	{
		case 0:
			this.y += 16 * 0x200;
			this.act_no = 1;
			break;
	}

	if (this.direct == 0)
		this.rect = Frames100_rc[0];
	else
		this.rect = Frames100_rc[1];
}
private void Act101()
{
	

	if (++this.ani_wait > 3)
	{
		this.ani_wait = 0;
		++this.ani_no;
	}

	if (this.ani_no > 2)
		this.ani_no = 0;

	this.rect = Frames101_rect[this.ani_no];
}
private void Act102()
{
	

	if (this.act_no == 0)
	{
		this.act_no = 1;
		this.y += 8 * 0x200;
	}

	if (++this.ani_wait > 0)
	{
		this.ani_wait = 0;
		++this.ani_no;
	}

	if (this.ani_no > 3)
		this.ani_no = 0;

	this.rect = Frames102_rect[this.ani_no];
}
private void Act103()
{
	

	

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			goto case 1;
case 1:
			if (this.direct == 0)
				this.xm -= 0x20;
			else
				this.xm += 0x20;

			if (++this.ani_wait > 0)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 2)
				this.ani_no = 0;

			break;
	}

	this.x += this.xm;

	if (this.direct == 0)
		this.rect = Frames103_rcLeft[this.ani_no];
	else
		this.rect = Frames103_rcRight[this.ani_no];

	if (++this.count1 > 100)
		Remove();

	if (this.count1 % 4 == 1)
		PlaySoundObject(46, SOUND_MODE_PLAY);
}
private void Act104()
{
	bool bJump;

	

	

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.act_wait = 0;
			this.xm = 0;
			this.ym = 0;

			if (this.direct == 4)
			{
				if (Random(0, 1)!=0)
					this.direct = 0;
				else
					this.direct = 2;

				this.bits |= NPC_IGNORE_SOLIDITY;
				this.ani_no = 2;
				this.act_no = 3;
				break;
			}

			this.bits &= ~NPC_IGNORE_SOLIDITY;
			goto case 1;
case 1:
			++this.act_wait;

			if (Random(0, 50) == 1)
			{
				this.act_no = 2;
				this.act_wait = 0;
				this.ani_no = 0;
				this.ani_wait = 0;
				break;
			}

			break;

		case 2:
			++this.act_wait;

			if (++this.ani_wait > 2)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 1)
				this.ani_no = 0;

			if (this.act_wait > 18)
			{
				this.act_no = 1;
				this.act_no = 1;	
			}

			break;

		case 3:
			if (++this.act_wait > 40)
				this.bits &= ~NPC_IGNORE_SOLIDITY;

			if ((this.flag & 8) != 0)
			{
				this.act_no = 0;
				this.ani_no = 0;
				this.act_wait = 0;
			}

			break;

		case 10:
			this.act_no = 11;
			goto case 11;
case 11:
			if ((this.flag & 1) != 0 && this.xm < 0)
			{
				this.xm *= -1;
				this.direct = 2;
			}

			if ((this.flag & 4) != 0 && this.xm > 0)
			{
				this.xm *= -1;
				this.direct = 0;
			}

			if ((this.flag & 8) != 0)
			{
				this.act_no = 0;
				this.ani_no = 0;
				this.act_wait = 0;
			}

			break;
	}

	bJump = false;

	if (this.act_no < 10 && this.act_no != 3 && this.act_wait > 10)
	{
		if (this.shock != 0)
			bJump = true;

		if (this.x < Game.Player.X - (160 * 0x200) || this.x > Game.Player.X + (160 * 0x200) || this.y < Game.Player.Y - (64 * 0x200) || this.y > Game.Player.Y + (64 * 0x200))
		{
			
			
		}
		else
		{
			if (Random(0, 50) == 2)
				bJump = true;
		}
	}

	if (bJump)
	{
		if (this.x < Game.Player.X)
			this.direct = 2;
		else
			this.direct = 0;

		this.act_no = 10;
		this.ani_no = 2;
		this.ym = -0x5FF;

		if (!Game.Captured)
			PlaySoundObject(30, SOUND_MODE_PLAY);

		if (this.direct == 0)
			this.xm = -0x200;
		else
			this.xm = 0x200;
	}

	this.ym += 0x80;
	if (this.ym > 0x5FF)
		this.ym = 0x5FF;

	this.x += this.xm;
	this.y += this.ym;

	if (this.direct == 0)
		this.rect = Frames104_rcLeft[this.ani_no];
	else
		this.rect = Frames104_rcRight[this.ani_no];
}
private void Act105()
{
	

	if (++this.act_wait > 30)
		Remove();

	if (this.act_wait < 5)
		this.y -= 1 * 0x200;

	this.rect = Frames105_rect[this.ani_no];
}
private void Act106()
{
	switch (this.act_no)
	{
		case 0:
			SetNpChar(105, this.x, this.y - (8 * 0x200), 0, 0, 0, null, 0x180);
			this.act_no = 1;
			break;
	}
}
private void Act107()
{
	int i;

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;

			if (this.direct == 2)
				this.ani_no = 5;

			break;

		case 10:
			this.act_no = 11;
			this.act_wait = 0;
			this.ani_wait = 0;

			for (i = 0; i < 4; ++i)
				SetNpChar(4, this.x, this.y, Random(-341, 341), Random(-0x600, 0), 0, null, 0x100);

			goto case 11;
case 11:
			if (++this.ani_wait > 1)
			{
				PlaySoundObject(43, SOUND_MODE_PLAY);
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 1)
				this.ani_no = 0;

			if (++this.act_wait > 100)
				this.act_no = 12;

			break;

		case 12:
			this.act_no = 13;
			this.act_wait = 0;
			this.ani_no = 1;
			goto case 13;
case 13:
			if (++this.act_wait > 50)
				this.act_no = 14;

			break;

		case 14:
			this.act_no = 15;
			this.act_wait = 0;
			goto case 15;
case 15:
			if (this.act_wait / 2 % 2 != 0)
			{
				this.x += 1 * 0x200;
				PlaySoundObject(11, SOUND_MODE_PLAY);
			}
			else
			{
				this.x -= 1 * 0x200;
			}

			if (++this.act_wait > 50)
				this.act_no = 16;

			break;

		case 16:
			this.act_no = 17;
			this.act_wait = 0;
			this.ani_no = 2;
			PlaySoundObject(12, SOUND_MODE_PLAY);

			for (i = 0; i < 8; ++i)
				SetNpChar(4, this.x, this.y, Random(-341, 341), Random(-0x600, 0), 0, null, 0x100);

			goto case 17;
case 17:
			if (++this.act_wait > 150)
				this.act_no = 18;

			break;

		case 18:
			this.act_no = 19;
			this.act_wait = 0;
			this.ani_no = 3;
			this.ani_wait = 0;
			goto case 19;
case 19:
			if (++this.ani_wait > 3)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 4)
			{
				PlaySoundObject(11, SOUND_MODE_PLAY);
				this.ani_no = 3;
			}

			if (++this.act_wait > 100)
			{
				this.act_no = 20;
				PlaySoundObject(12, SOUND_MODE_PLAY);

				for (i = 0; i < 4; ++i)
					SetNpChar(4, this.x, this.y, Random(-341, 341), Random(-0x600, 0), 0, null, 0x100);
			}

			break;

		case 20:
			this.ani_no = 4;
			break;

		case 21:
			this.act_no = 22;
			this.ani_no = 5;
			PlaySoundObject(51, SOUND_MODE_PLAY);
			break;

		case 100:
			this.act_no = 101;
			this.ani_no = 6;
			this.ani_wait = 0;
			goto case 101;
case 101:
			if (++this.ani_wait > 4)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 9)
				this.ani_no = 6;

			break;

		case 110:
			SetDestroyNpChar(this.x, this.y, 0x2000, 16);
			Remove();
			break;
	}

	

	this.rect = Frames107_rcPoweron[this.ani_no];
}
private void Act108()
{
	if ((this.flag & 0xFF) != 0)
	{
		SetCaret(this.x, this.y, CARET_PROJECTILE_DISSIPATION, DIR_LEFT);
		Remove();
	}

	this.y += this.ym;
	this.x += this.xm;

	

	if (++this.ani_wait > 1)
	{
		this.ani_wait = 0;
		++this.ani_no;
	}

	if (this.ani_no > 2)
		this.ani_no = 0;

	this.rect = Frames108_rect_left[this.ani_no];

	if (++this.count1 > 300)
	{
		SetCaret(this.x, this.y, CARET_PROJECTILE_DISSIPATION, DIR_LEFT);
		Remove();
	}
}
private void Act109()
{
	int i;

	

	

	switch (this.act_no)
	{
		case 0:
			if (--this.act_wait != 0)
				this.act_no = 1;

			this.ani_no = 0;
			this.ani_wait = 0;
			goto case 1;
case 1:
			if (Random(0, 120) == 10)
			{
				this.act_no = 2;
				this.act_wait = 0;
				this.ani_no = 1;
			}

			if (this.x - (32 * 0x200) < Game.Player.X && this.x + (32 * 0x200) > Game.Player.X && this.y - (32 * 0x200) < Game.Player.Y && this.y + (16 * 0x200) > Game.Player.Y)
			{
				if (this.x > Game.Player.X)
					this.direct = 0;
				else
					this.direct = 2;
			}

			break;

		case 2:
			if (++this.act_wait > 8)
			{
				this.act_no = 1;
				this.ani_no = 0;
			}

			break;

		case 10:
			this.act_no = 0;
			PlaySoundObject(12, SOUND_MODE_PLAY);

			for (i = 0; i < 8; ++i)
				SetNpChar(4, this.x, this.y, Random(-341, 341), Random(-0x600, 0), 0, null, 0x100);

			break;
	}

	this.ym += 0x40;
	if (this.ym > 0x5FF)
		this.ym = 0x5FF;

	this.y += this.ym;

	if (this.direct == 0)
		this.rect = Frames109_rcLeft[this.ani_no];
	else
		this.rect = Frames109_rcRight[this.ani_no];
}
private void Act110()
{
	bool bJump;

	

	

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.act_wait = 0;
			this.xm = 0;
			this.ym = 0;

			if (this.direct == 4)
			{
				if (Random(0, 1)!=0)
					this.direct = 0;
				else
					this.direct = 2;

				this.bits |= NPC_IGNORE_SOLIDITY;
				this.ani_no = 2;
				this.act_no = 3;

				break;
			}

			this.bits &= ~NPC_IGNORE_SOLIDITY;
			goto case 1;
case 1:
			++this.act_wait;

			if (Random(0, 50) == 1)
			{
				this.act_no = 2;
				this.act_wait = 0;
				this.ani_no = 0;
				this.ani_wait = 0;
				break;
			}

			break;

		case 2:
			++this.act_wait;

			if (++this.ani_wait > 2)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 1)
				this.ani_no = 0;

			if (this.act_wait > 18)
			{
				this.act_no = 1;
				this.act_no = 1;	
			}

			break;

		case 3:
			if (++this.act_wait > 40)
				this.bits &= ~NPC_IGNORE_SOLIDITY;

			if ((this.flag & 8) != 0)
			{
				this.act_no = 0;
				this.ani_no = 0;
				this.act_wait = 0;
			}

			break;

		case 10:
			this.act_no = 11;
			goto case 11;
case 11:
			if ((this.flag & 1) != 0 && this.xm < 0)
			{
				this.xm *= -1;
				this.direct = 2;
			}

			if ((this.flag & 4) != 0 && this.xm > 0)
			{
				this.xm *= -1;
				this.direct = 0;
			}

			if ((this.flag & 8) != 0)
			{
				this.act_no = 0;
				this.ani_no = 0;
				this.act_wait = 0;
			}

			break;
	}

	bJump = false;

	if (this.act_no < 10 && this.act_no != 3 && this.act_wait > 10)
	{
		if (this.shock != 0)
			bJump = true;

		if (this.x < Game.Player.X - (160 * 0x200) || this.x > Game.Player.X + (160 * 0x200) || this.y < Game.Player.Y - (64 * 0x200) || this.y > Game.Player.Y + (64 * 0x200))
		{
			
			
		}
		else
		{
			if (Random(0, 50) == 2)
				bJump = true;
		}
	}

	if (bJump)
	{
		if (this.x < Game.Player.X)
			this.direct = 2;
		else
			this.direct = 0;

		this.act_no = 10;
		this.ani_no = 2;
		this.ym = -0x2FF;
		PlaySoundObject(6, SOUND_MODE_PLAY);

		if (this.direct == 0)
			this.xm = -0x100;
		else
			this.xm = 0x100;
	}

	this.ym += 0x80;
	if (this.ym > 0x5FF)
		this.ym = 0x5FF;

	this.x += this.xm;
	this.y += this.ym;

	if (this.direct == 0)
		this.rect = Frames110_rcLeft[this.ani_no];
	else
		this.rect = Frames110_rcRight[this.ani_no];
}
private void Act111()
{
	

	

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.ani_no = 0;
			this.y -= 16 * 0x200;
			break;

		case 1:
			if (++this.act_wait > 20)
			{
				this.act_wait = 0;
				this.act_no = 2;
				this.ani_no = 1;
				this.ym = -0x2FF;
			}

			break;

		case 2:
			if (this.ym > 0)
				this.hit.bottom = 16 * 0x200;

			if ((this.flag & 8) != 0)
			{
				this.act_no = 3;
				this.act_wait = 0;
				this.ani_no = 0;
			}

			break;

		case 3:
			if (++this.act_wait > 40)
			{
				this.act_no = 4;
				this.act_wait = 64;
				PlaySoundObject(29, SOUND_MODE_PLAY);
			}

			break;

		case 4:
			--this.act_wait;
			this.ani_no = 0;

			if (this.act_wait == 0)
				Remove();

			break;
	}

	this.ym += 0x40;
	this.y += this.ym;

	if (this.direct == 0)
		this.rect = Frames111_rcLeft[this.ani_no];
	else
		this.rect = Frames111_rcRight[this.ani_no];

	
	if ((Game.Equipment & EQUIP_MIMIGA_MASK)!=0)
	{
		this.rect.top += 32;
		this.rect.bottom += 32;
	}

	if (this.act_no == 4)
	{
		this.rect.bottom = this.rect.top + (this.act_wait / 4);

		if (this.act_wait / 2 % 2 != 0)
			++this.rect.left;
	}
}
private void Act112()
{
	

	

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.ani_no = 0;
			this.ani_wait = 0;
			this.x += 16 * 0x200;
			this.y += 8 * 0x200;
			PlaySoundObject(29, SOUND_MODE_PLAY);
			goto case 1;
case 1:
			if (++this.act_wait == 64)
			{
				this.act_no = 2;
				this.act_wait = 0;
			}

			break;

		case 2:
			if (++this.act_wait > 20)
			{
				this.act_no = 3;
				this.ani_no = 1;
				this.hit.bottom = 8 * 0x200;
			}

			break;

		case 3:
			if ((this.flag & 8) != 0)
			{
				this.act_no = 4;
				this.act_wait = 0;
				this.ani_no = 0;
			}

			break;
	}

	this.ym += 0x40;
	this.y += this.ym;

	if (this.direct == 0)
		this.rect = Frames112_rcLeft[this.ani_no];
	else
		this.rect = Frames112_rcRight[this.ani_no];

	
	if ((Game.Equipment & EQUIP_MIMIGA_MASK)!=0)
	{
		this.rect.top += 32;
		this.rect.bottom += 32;
	}

	if (this.act_no == 1)
	{
		this.rect.bottom = this.rect.top + (this.act_wait / 4);

		if (this.act_wait / 2 % 2 != 0)
			++this.rect.left;
	}
}
private void Act113()
{
	

	

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.ani_no = 0;
			this.ani_wait = 0;
			goto case 1;
case 1:
			if (Random(0, 120) == 10)
			{
				this.act_no = 2;
				this.act_wait = 0;
				this.ani_no = 1;
			}

			break;

		case 2:
			if (++this.act_wait > 8)
			{
				this.act_no = 1;
				this.ani_no = 0;
			}

			break;

		case 3:
			this.act_no = 4;
			this.ani_no = 2;
			this.ani_wait = 0;
			goto case 4;
case 4:
			if (++this.ani_wait > 4)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 5)
				this.ani_no = 2;

			if (this.direct == 0)
				this.x -= 1 * 0x200;
			else
				this.x += 1 * 0x200;

			break;

		case 5:
			this.ani_no = 6;
			break;

		case 30:
			this.act_no = 31;
			this.ani_no = 0;
			this.ani_wait = 0;
			this.hit.bottom = 16 * 0x200;
			this.x -= 16 * 0x200;
			this.y += 8 * 0x200;
			PlaySoundObject(29, SOUND_MODE_PLAY);
			goto case 31;
case 31:
			if (++this.act_wait == 64)
			{
				this.act_no = 32;
				this.act_wait = 0;
			}

			break;

		case 32:
			if (++this.act_wait > 20)
			{
				this.act_no = 33;
				this.ani_no = 1;
				this.hit.bottom = 8 * 0x200;
			}

			break;

		case 33:
			if ((this.flag & 8) != 0)
			{
				this.act_no = 34;
				this.act_wait = 0;
				this.ani_no = 0;
			}

			break;
	}

	this.ym += 0x40;
	this.y += this.ym;

	if (this.direct == 0)
		this.rect = Frames113_rcLeft[this.ani_no];
	else
		this.rect = Frames113_rcRight[this.ani_no];

	if (this.act_no == 31)
	{
		this.rect.bottom = this.rect.top + (this.act_wait / 4);

		if (this.act_wait / 2 % 2 != 0)
			++this.rect.left;
	}
}
private void Act114()
{
	

	int i;

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.y -= 4 * 0x200;
			goto case 1;
case 1:
			if ((this.flag & 8) != 0)
			{
				
			}
			else
			{
				this.act_no = 10;
				this.ani_wait = 0;
				this.ani_no = 1;
			}

			break;

		case 10:
			if (++this.ani_wait > 2)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 2)
				this.ani_no = 2;

			if (Game.Player.Y > this.y)
			{
				this.bits &= ~NPC_SOLID_HARD;
				this.damage = 0x7F;
			}
			else
			{
				this.bits |= NPC_SOLID_HARD;
				this.damage = 0;
			}

			if ((this.flag & 8) != 0)
			{
				if (this.ani_no > 1)
				{
					for (i = 0; i < 4; ++i)
						SetNpChar(4, this.x, this.y, Random(-341, 341), Random(-0x600, 0), 0, null, 0x100);

					PlaySoundObject(26, SOUND_MODE_PLAY);
					SetQuake(10);
				}

				this.act_no = 1;
				this.ani_no = 0;
				this.damage = 0;
				this.bits |= NPC_SOLID_HARD;
			}

			break;
	}

	this.ym += 0x20;
	if (this.ym > 0x5FF)
		this.ym = 0x5FF;

	this.y += this.ym;

	this.rect = Frames114_rcLeft[this.ani_no];
}
private void Act115()
{
	int i;

	

	

	switch (this.act_no)
	{
		case 0:
			this.xm = 0;
			this.act_no = 1;
			this.act_wait = 0;
			this.count1 = 0;
			goto case 1;
case 1:
			if (Game.Player.X < this.x + (96 * 0x200) && Game.Player.X > this.x - (96 * 0x200) && Game.Player.Y < this.y + (32 * 0x200) && Game.Player.Y > this.y - (96 * 0x200))
				this.act_no = 10;

			if (this.shock != 0)
				this.act_no = 10;

			break;

		case 10:
			if (Game.Player.X < this.x)
				this.direct = 0;
			else
				this.direct = 2;

			this.ani_no = 1;

			if (++this.act_wait > 20)
			{
				this.act_wait = 0;
				this.act_no = 20;
			}

			break;

		case 20:
			this.damage = 0;
			this.xm = 0;

			if (++this.ani_wait > 2)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 2)
			{
				if (this.x > Game.Player.X)
					this.direct = 0;
				else
					this.direct = 2;

				if (this.direct == 0)
					this.xm = -0x200;
				else
					this.xm = 0x200;

				if (++this.count1 > 2)
				{
					this.count1 = 0;
					this.ani_no = 4;
					this.act_no = 21;
					this.ym = -0x400;
					this.xm *= 2;
					this.damage = 5;
					PlaySoundObject(102, SOUND_MODE_PLAY);
				}
				else
				{
					this.act_no = 21;
					this.ym = -0x400;
					PlaySoundObject(30, SOUND_MODE_PLAY);
				}
			}

			break;

		case 21:
			if ((this.flag & 8) != 0)
			{
				PlaySoundObject(23, SOUND_MODE_PLAY);
				this.act_no = 20;
				this.ani_no = 1;
				this.ani_wait = 0;
				this.damage = 0;

				if (Game.Player.X > this.x + (144 * 0x200) || Game.Player.X < this.x - (144 * 0x200) || Game.Player.Y > this.y + (48 * 0x200) || Game.Player.Y < this.y - (144 * 0x200))
					this.act_no = 0;
			}

			break;

		case 30:
			for (i = 0; i < 8; ++i)
				SetNpChar(4, this.x + (Random(-12, 12) * 0x200), this.y + (Random(-12, 12) * 0x200), Random(-341, 341), Random(-0x600, 0), 0, null, 0x100);

			this.ani_no = 0;
			this.act_no = 0;

			break;

		case 50:
			this.act_no = 51;
			this.ani_no = 4;
			this.damage = 0;
			this.ym = -0x200;
			this.bits &= ~(NPC_SOLID_SOFT | NPC_SHOOTABLE);
			PlaySoundObject(51, SOUND_MODE_PLAY);
			goto case 51;
case 51:
			if ((this.flag & 8) != 0)
			{
				PlaySoundObject(23, SOUND_MODE_PLAY);
				this.act_no = 52;
				this.ani_no = 5;
				this.xm = 0;
			}

			break;
	}

	if (this.act_no > 50)
		this.ym += 0x20;
	else
		this.ym += 0x40;

	if (this.ym > 0x5FF)
		this.ym = 0x5FF;

	this.x += this.xm;
	this.y += this.ym;

	if (this.direct == 0)
		this.rect = Frames115_rcLeft[this.ani_no];
	else
		this.rect = Frames115_rcRight[this.ani_no];
}
private void Act116()
{
	Frame rc = new Frame(272, 184, 320, 200);

	this.rect = rc;
}
private void Act117()
{
	

	

	switch (this.act_no)
	{
		case 0:
			if (this.direct == 4)
			{
				if (this.x > Game.Player.X)
					this.direct = 0;
				else
					this.direct = 2;
			}

			this.act_no = 1;
			this.ani_no = 0;
			this.ani_wait = 0;
			goto case 1;
case 1:
			this.xm = 0;
			this.ym += 0x40;
			break;

		case 3:
			if (false)
			{
				
				
				
			}

			if (false)
			{
				
			}

			this.act_no = 4;
			this.ani_no = 1;
			this.ani_wait = 0;
			goto case 4;
case 4:
			if (++this.ani_wait > 4)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 4)
				this.ani_no = 1;

			this.ym += 0x40;

			if (this.direct == 0)
				this.xm = -0x200;
			else
				this.xm = 0x200;

			break;

		case 5:
			this.act_no = 6;
			this.ani_no = 5;
			SetDestroyNpChar(this.x, this.y, this.view.back, 8);
			break;

		case 6:
			if (false)
			{
				
				
				
			}

			this.ani_no = 5;
			break;

		case 10:
			this.act_no = 11;
			this.ani_no = 1;
			this.ani_wait = 0;

			if (this.x > Game.Player.X)
				this.direct = 0;
			else
				this.direct = 2;

			goto case 11;
case 11:
			if (++this.ani_wait > 4)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 4)
				this.ani_no = 1;

			if (this.direct == 0)
				this.x -= 1 * 0x200;
			else
				this.x += 1 * 0x200;

			if (Game.Player.X < this.x + (20 * 0x200) && Game.Player.X > this.x - (20 * 0x200))
				this.act_no = 0;

			break;

		case 20:
			this.xm = 0;
			this.ani_no = 6;
			break;

		case 21:
			this.xm = 0;
			this.ani_no = 9;
			break;

		case 30:
			this.act_no = 31;
			this.act_wait = 0;
			this.ym = -0x400;
			goto case 31;
case 31:
			this.ani_no = 7;

			if (this.direct == 0)
				this.xm = 0x200;
			else
				this.xm = -0x200;

			this.ym += 0x40;

			if (this.act_wait++ != 0 && (this.flag & 8) != 0)
				this.act_no = 32;

			break;

		case 32:
			this.ym += 0x40;
			this.ani_no = 8;
			this.xm = 0;
			break;

		case 70:
			this.act_no = 71;
			this.act_wait = 0;
			this.ani_no = 1;
			this.ani_wait = 0;
			goto case 71;
case 71:
			if (this.direct == 0)
				this.x += 0x100;
			else
				this.x -= 0x100;

			if (++this.ani_wait > 8)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 4)
				this.ani_no = 1;

			break;
	}

	if (this.ym > 0x5FF)
		this.ym = 0x5FF;

	this.x += this.xm;
	this.y += this.ym;

	if (this.direct == 0)
		this.rect = Frames117_rcLeft[this.ani_no];
	else
		this.rect = Frames117_rcRight[this.ani_no];
}
private void Act118()
{
	bool bUpper;

	

	

	bUpper = false;

	if (this.direct == 0 && this.x < Game.Player.X)
		bUpper = true;
	if (this.direct == 2 && this.x > Game.Player.X)
		bUpper = true;

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.ani_no = 0;
			this.ani_wait = 0;
			break;

		case 10:
			this.act_no = 11;
			this.act_wait = Random(50, 100);
			this.ani_no = 0;

			if (this.x > Game.Player.X)
				this.direct = 0;
			else
				this.direct = 2;

			this.bits |= NPC_SHOOTABLE;
			this.bits &= ~NPC_INVULNERABLE;
			goto case 11;
case 11:
			if (this.act_wait != 0)
				--this.act_wait;
			else
				this.act_no = 13;

			break;

		case 13:
			this.act_no = 14;
			this.ani_no = 3;
			this.act_wait = Random(50, 100);

			if (this.x > Game.Player.X)
				this.direct = 0;
			else
				this.direct = 2;
			goto case 14;
case 14:
			if (++this.ani_wait > 2)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 6)
				this.ani_no = 3;

			if (this.direct == 0)
				this.xm -= 0x40;
			else
				this.xm += 0x40;

			if (this.act_wait != 0)
			{
				--this.act_wait;
			}
			else
			{
				this.bits |= NPC_SHOOTABLE;
				this.act_no = 20;
				this.act_wait = 0;
				PlaySoundObject(103, SOUND_MODE_PLAY);
			}

			break;

		case 20:
			if (this.x > Game.Player.X)
				this.direct = 0;
			else
				this.direct = 2;

			this.xm = (this.xm * 8) / 9;

			if (++this.ani_no > 1)
				this.ani_no = 0;

			if (++this.act_wait > 50)
			{
				this.act_no = 21;
				this.act_wait = 0;
			}

			break;

		case 21:
			if (++this.act_wait % 4 == 1)
			{
				if (this.direct == 0)
				{
					if (bUpper)
					{
						this.ani_no = 2;
						SetNpChar(123, this.x, this.y - (8 * 0x200), 0, 0, 1, null, 0x100);
					}
					else
					{
						this.ani_no = 0;
						SetNpChar(123, this.x - (8 * 0x200), this.y + (4 * 0x200), 0, 0, 0, null, 0x100);
						this.x += 1 * 0x200;
					}
				}
				else
				{
					if (bUpper)
					{
						this.ani_no = 2;
						SetNpChar(123, this.x, this.y - (8 * 0x200), 0, 0, 1, null, 0x100);
					}
					else
					{
						this.ani_no = 0;
						SetNpChar(123, this.x + (8 * 0x200), this.y + (4 * 0x200), 0, 0, 2, null, 0x100);
						this.x -= 1 * 0x200;
					}
				}
			}

			if (this.act_wait > 30)
				this.act_no = 10;

			break;

		case 30:
			if (++this.ani_no > 8)
				this.ani_no = 7;

			if (++this.act_wait > 30)
			{
				this.act_no = 10;
				this.ani_no = 0;
			}

			break;
	}

	if (this.act_no > 10 && this.act_no < 30 && CountArmsBullet(6)>0)
	{
		this.act_wait = 0;
		this.act_no = 30;
		this.ani_no = 7;
		this.bits &= ~NPC_SHOOTABLE;
		this.bits |= NPC_INVULNERABLE;
		this.xm = 0;
	}

	this.ym += 0x20;

	if (this.xm > 0x1FF)
		this.xm = 0x1FF;
	if (this.xm < -0x1FF)
		this.xm = -0x1FF;

	if (this.ym > 0x5FF)
		this.ym = 0x5FF;

	this.y += this.ym;
	this.x += this.xm;

	if (this.direct == 0)
		this.rect = Frames118_rcLeft[this.ani_no];
	else
		this.rect = Frames118_rcRight[this.ani_no];
}
private void Act120()
{
	

	if (this.direct == 0)
		this.rect = Frames120_rect[0];
	else
		this.rect = Frames120_rect[1];
}
private void Act121()
{
	

	if (this.direct == 0)
	{
		switch (this.act_no)
		{
			case 0:
				this.act_no = 1;
				this.ani_no = 0;
				this.ani_wait = 0;
				goto case 1;
case 1:
				if (Random(0, 120) == 10)
				{
					this.act_no = 2;
					this.act_wait = 0;
					this.ani_no = 1;
				}
				break;

			case 2:
				if (++this.act_wait > 8)
				{
					this.act_no = 1;
					this.ani_no = 0;
				}

				break;
		}

		this.rect = Frames121_rect[this.ani_no];
	}
	else
	{
		this.rect = Frames121_rect[2];

		if (++this.act_wait > 100)
		{
			this.act_wait = 0;
			SetCaret(this.x, this.y, CARET_ZZZ, DIR_LEFT);
		}
	}
}
private void Act122()
{
	

	

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.ani_no = 0;
			this.ani_wait = 0;
			goto case 1;
case 1:
			if (Random(0, 120) == 10)
			{
				this.act_no = 2;
				this.act_wait = 0;
				this.ani_no = 1;
			}

			if (this.x - (32 * 0x200) < Game.Player.X && this.x + (32 * 0x200) > Game.Player.X && this.y - (32 * 0x200) < Game.Player.Y && this.y + (16 * 0x200) > Game.Player.Y)
			{
				if (this.x > Game.Player.X)
					this.direct = 0;
				else
					this.direct = 2;
			}

			break;

		case 2:
			if (++this.act_wait > 8)
			{
				this.act_no = 1;
				this.ani_no = 0;
			}

			break;

		case 10:
			this.life = 1000;
			this.act_no = 11;
			this.act_wait = Random(0, 50);
			this.ani_no = 0;
			this.damage = 0;
			goto case 11;
case 11:
			if (this.act_wait != 0)
				--this.act_wait;
			else
				this.act_no = 13;

			break;

		case 13:
			this.act_no = 14;
			this.act_wait = Random(0, 50);

			if (this.x > Game.Player.X)
				this.direct = 0;
			else
				this.direct = 2;
			goto case 14;
case 14:
			if (++this.ani_wait > 2)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 5)
				this.ani_no = 2;

			if (this.direct == 0)
				this.xm -= 0x40;
			else
				this.xm += 0x40;

			if (this.act_wait != 0)
			{
				--this.act_wait;
			}
			else
			{
				this.bits |= NPC_SHOOTABLE;
				this.act_no = 15;
				this.ani_no = 2;
				this.ym = -0x200;
				this.damage = 2;
			}

			break;

		case 15:
			if ((this.flag & 8) != 0)
			{
				this.bits |= NPC_SHOOTABLE;
				this.xm = 0;
				this.act_no = 10;
				this.damage = 0;
			}

			break;

		case 20:
			if ((this.flag & 8) != 0)
			{
				this.xm = 0;
				this.act_no = 21;
				this.damage = 0;

				if (this.ani_no == 6)
					this.ani_no = 8;
				else
					this.ani_no = 9;

				this.act_wait = Random(300, 400);
			}

			break;

		case 21:
			if (this.act_wait!=0)
			{
				--this.act_wait;
			}
			else
			{
				this.bits |= NPC_SHOOTABLE;
				this.life = 1000;
				this.act_no = 11;
				this.act_wait = Random(0, 50);
				this.ani_no = 0;
			}

			break;
	}

	if (this.act_no > 10 && this.act_no < 20 && this.life != 1000)
	{
		this.act_no = 20;
		this.ym = -0x200;
		this.ani_no = Random(6, 7);
		this.bits &= ~NPC_SHOOTABLE;
	}

	this.ym += 0x20;

	if (this.xm > 0x1FF)
		this.xm = 0x1FF;
	if (this.xm < -0x1FF)
		this.xm = -0x1FF;

	if (this.ym > 0x5FF)
		this.ym = 0x5FF;

	this.y += this.ym;
	this.x += this.xm;

	if (this.direct == 0)
		this.rect = Frames122_rcLeft[this.ani_no];
	else
		this.rect = Frames122_rcRight[this.ani_no];
}
private void Act123()
{
	

	bool bBreak = false;

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			SetCaret(this.x, this.y, CARET_SHOOT, DIR_LEFT);
			PlaySoundObject(32, SOUND_MODE_PLAY);

			switch (this.direct)
			{
				case 0:
					this.xm = -0x1000;
					this.ym = Random(-0x80, 0x80);
					break;

				case 1:
					this.ym = -0x1000;
					this.xm = Random(-0x80, 0x80);
					break;

				case 2:
					this.xm = 0x1000;
					this.ym = Random(-0x80, 0x80);
					break;

				case 3:
					this.ym = 0x1000;
					this.xm = Random(-0x80, 0x80);
					break;
			}

			break;

		case 1:
			switch (this.direct)
			{
				case 0:
					if ((this.flag & 1) != 0)
						bBreak = true;
					break;

				case 1:
					if ((this.flag & 2) != 0)
						bBreak = true;
					break;

				case 2:
					if ((this.flag & 4) != 0)
						bBreak = true;
					break;

				case 3:
					if ((this.flag & 8) != 0)
						bBreak = true;
					break;
			}

			this.x += this.xm;
			this.y += this.ym;

			break;
	}

	if (bBreak)
	{
		SetCaret(this.x, this.y, CARET_PROJECTILE_DISSIPATION, DIR_RIGHT);
		PlaySoundObject(28, SOUND_MODE_PLAY);
		Remove();
	}

	this.rect = Frames123_rect[this.direct];
}
private void Act124()
{
	

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.x += 8 * 0x200;
			this.y += 8 * 0x200;
			goto case 1;
case 1:
			this.bits &= ~NPC_IGNORE_SOLIDITY;
			this.ani_no = 0;
			break;

		case 10:
			this.act_no = 11;
			this.ani_no = 1;
			this.act_wait = 0;
			this.bits |= NPC_IGNORE_SOLIDITY;
			goto case 11;
case 11:
			switch (this.direct)
			{
				case 0:
					this.x -= 0x80;
					break;

				case 1:
					this.y -= 0x80;
					break;

				case 2:
					this.x += 0x80;
					break;

				case 3:
					this.y += 0x80;
					break;
			}
			if (++this.act_wait % 8 == 0)
				PlaySoundObject(26, SOUND_MODE_PLAY);

			SetQuake(20);
			break;
	}

	this.rect = Frames124_rect[this.ani_no];
}
private void Act125()
{
	if (this.life < 990)
	{
		SetDestroyNpChar(this.x, this.y, this.view.back, 8);
		PlaySoundObject(70, SOUND_MODE_PLAY);

		if (this.direct == 0)
			SetNpChar(87, this.x, this.y, 0, 0, 2, null, 0);
		else
			SetNpChar(86, this.x, this.y, 0, 0, 2, null, 0);

		Remove();
	}

	

	if (this.direct == 0)
		this.rect = Frames125_rc[0];
	else
		this.rect = Frames125_rc[1];
}
private void Act126()
{
	

	

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.ani_no = 0;
			this.ani_wait = 0;
			goto case 1;
case 1:
			if (Random(0, 120) == 10)
			{
				this.act_no = 2;
				this.act_wait = 0;
				this.ani_no = 1;
			}

			if (this.x - (96 * 0x200) < Game.Player.X && this.x + (96 * 0x200) > Game.Player.X && this.y - (32 * 0x200) < Game.Player.Y && this.y + (16 * 0x200) > Game.Player.Y)
			{
				if (this.x > Game.Player.X)
					this.direct = 0;
				else
					this.direct = 2;
			}

			if (this.x - (32 * 0x200) < Game.Player.X && this.x + (32 * 0x200) > Game.Player.X && this.y - (32 * 0x200) < Game.Player.Y && this.y + (16 * 0x200) > Game.Player.Y)
			{
				if (this.x > Game.Player.X)
					this.direct = 2;
				else
					this.direct = 0;

				this.act_no = 10;
			}

			break;

		case 2:
			if (++this.act_wait > 8)
			{
				this.act_no = 1;
				this.ani_no = 0;
			}

			break;

		case 10:
			this.act_no = 11;
			this.ani_no = 4;
			this.ani_wait = 0;
			goto case 11;
case 11:
			if ((this.flag & 8) != 0)
			{
				if (++this.ani_wait > 2)
				{
					this.ani_wait = 0;
					++this.ani_no;
				}

				if (this.ani_no > 5)
					this.ani_no = 4;
			}
			else
			{
				this.ani_no = 5;
				this.ani_wait = 0;
			}

			if (this.xm < 0 && (this.flag & 1) != 0)
			{
				this.xm /= -2;
				this.direct = 2;
			}

			if (this.xm > 0 && (this.flag & 4) != 0)
			{
				this.xm /= -2;
				this.direct = 0;
			}

			if (this.direct == 0)
				this.xm -= 0x40;
			else
				this.xm += 0x40;

			if (this.xm > 0x5FF)
				this.xm = 0x400;

			if (this.xm < -0x5FF)
				this.xm = -0x400;

			break;
	}

	if (Game.InteractPressed)
		this.bits |= NPC_INTERACTABLE;
	else
		this.bits &= ~NPC_INTERACTABLE;

	this.ym += 0x40;
	if (this.ym > 0x5FF)
		this.ym = 0x5FF;

	this.x += this.xm;
	this.y += this.ym;

	if (this.direct == 0)
		this.rect = Frames126_rcLeft[this.ani_no];
	else
		this.rect = Frames126_rcRight[this.ani_no];
}
private void Act127()
{
	

	

	if (++this.ani_wait > 0)
	{
		this.ani_wait = 0;

		if (++this.ani_no > 2)
		{
			Remove();
		#if true
			return;	
		#endif
		}
	}

	if (this.direct == 0)
		this.rect = Frames127_rcH[this.ani_no];
	else
		this.rect = Frames127_rcV[this.ani_no];
}
private void Act128()
{
	

	

	

	

	if (this.act_no == 0)
	{
		this.act_no = 1;

		if (this.direct == 0 || this.direct == 2)
		{
			this.view.front = 4 * 0x200;
			this.view.top = 8 * 0x200;
		}
		else
		{
			this.view.front = 8 * 0x200;
			this.view.top = 4 * 0x200;
		}
	}

	if (++this.ani_no > 4)
	{
		Remove();
	#if true
		return;	
	#endif
	}

	switch (this.direct)
	{
		case 0:
			this.rect = Frames128_rcLeft[this.ani_no];
			break;

		case 1:
			this.rect = Frames128_rcUp[this.ani_no];
			break;

		case 2:
			this.rect = Frames128_rcRight[this.ani_no];
			break;

		case 3:
			this.rect = Frames128_rcDown[this.ani_no];
			break;
	}
}
private void Act129()
{
	

	if (++this.ani_wait > 1)
	{
		this.ani_wait = 0;

		if (++this.ani_no > 2)
		{
			Remove();
		#if true
			return;	
		#endif
		}
	}

	this.y += this.ym;

	this.rect = Frames129_rect[(this.direct * 3) + this.ani_no];
}
private void Act130()
{
	

	

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.ani_no = 0;
			this.ani_wait = 0;
			this.bits |= NPC_INTERACTABLE;
			goto case 1;
case 1:
			if (Random(0, 120) == 10)
			{
				this.act_no = 2;
				this.act_wait = 0;
				this.ani_no = 1;
			}

			if (this.x - (64 * 0x200) < Game.Player.X && this.x + (64 * 0x200) > Game.Player.X && this.y - (32 * 0x200) < Game.Player.Y && this.y + (16 * 0x200) > Game.Player.Y)
			{
				if (++this.ani_wait > 3)
				{
					this.ani_wait = 0;
					++this.ani_no;
				}

				if (this.ani_no > 3)
					this.ani_no = 2;
			}

			if (this.x - (96 * 0x200) < Game.Player.X && this.x + (96 * 0x200) > Game.Player.X && this.y - (32 * 0x200) < Game.Player.Y && this.y + (16 * 0x200) > Game.Player.Y)
			{
				if (this.x > Game.Player.X)
					this.direct = 0;
				else
					this.direct = 2;
			}

			break;

		case 2:
			if (++this.act_wait > 8)
			{
				this.act_no = 1;
				this.ani_no = 0;
			}

			break;
	}

	this.ym += 0x40;
	if (this.ym > 0x5FF)
		this.ym = 0x5FF;

	this.x += this.xm;
	this.y += this.ym;

	if (this.direct == 0)
		this.rect = Frames130_rcLeft[this.ani_no];
	else
		this.rect = Frames130_rcRight[this.ani_no];
}
private void Act131()
{
	

	

	if (++this.act_wait > 100)
	{
		this.act_wait = 0;
		SetCaret(this.x, this.y, CARET_ZZZ, DIR_LEFT);
	}

	if (this.direct == 0)
		this.rect = Frames131_rcLeft[this.ani_no];
	else
		this.rect = Frames131_rcRight[this.ani_no];
}
private void Act132()
{
	

	

	if (this.act_no < 100)
	{
		if (Game.Player.X < this.x)
			this.direct = 0;
		else
			this.direct = 2;
	}

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.ani_no = 0;
			this.ani_wait = 0;
			goto case 1;
case 1:
			if (Random(0, 120) == 10)
			{
				this.act_no = 2;
				this.act_wait = 0;
				this.ani_no = 1;
			}

			if (this.x - (64 * 0x200) < Game.Player.X && this.x + (64 * 0x200) > Game.Player.X && this.y - (16 * 0x200) < Game.Player.Y && this.y + (16 * 0x200) > Game.Player.Y)
			{
				if (++this.ani_wait > 4)
				{
					this.ani_wait = 0;
					++this.ani_no;
				}

				if (this.ani_no > 4)
					this.ani_no = 2;

				if (this.ani_no == 4 && this.ani_wait == 0)
					PlaySoundObject(105, SOUND_MODE_PLAY);
			}
			else
			{
				if (this.ani_no == 4)
					this.ani_no = 2;
			}

			break;

		case 2:
			if (++this.act_wait > 8)
			{
				this.act_no = 1;
				this.ani_no = 0;
			}

			break;

		case 10:
			this.act_no = 11;
			this.ani_no = 0;
			this.ani_wait = 0;
			goto case 11;
case 11:
			if (Random(0, 120) == 10)
			{
				this.act_no = 12;
				this.act_wait = 0;
				this.ani_no = 1;
			}

			break;

		case 12:
			if (++this.act_wait > 8)
			{
				this.act_no = 11;
				this.ani_no = 0;
			}

			break;

		case 100:
			this.act_no = 101;
			this.count1 = 0;
			goto case 101;
case 101:
			if (++this.ani_wait > 4)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 4)
			{
				if (this.count1 < 3)
				{
					this.ani_no = 2;
					++this.count1;
				}
				else
				{
					this.ani_no = 0;
					this.count1 = 0;
				}
			}

			if (this.ani_no == 4 && this.ani_wait == 0)
				PlaySoundObject(105, SOUND_MODE_PLAY);

			break;

		case 120:
			this.ani_no = 0;
			break;
	}

	this.ym += 0x40;
	if (this.ym > 0x5FF)
		this.ym = 0x5FF;

	this.x += this.xm;
	this.y += this.ym;

	if (this.direct == 0)
		this.rect = Frames132_rcLeft[this.ani_no];
	else
		this.rect = Frames132_rcRight[this.ani_no];
}
private void Act133()
{
	

	

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.ani_no = 0;
			this.ani_wait = 0;
			goto case 1;
case 1:
			if (Random(0, 120) == 10)
			{
				this.act_no = 2;
				this.act_wait = 0;
				this.ani_no = 1;
			}

			break;

		case 2:
			if (++this.act_wait > 8)
			{
				this.act_no = 1;
				this.ani_no = 0;
			}

			break;
	}

	if (this.direct == 0)
		this.rect = Frames133_rcLeft[this.ani_no];
	else
		this.rect = Frames133_rcRight[this.ani_no];
}
private void Act134()
{
	

	

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.ani_no = 2;
			this.bits &= ~NPC_SHOOTABLE;
			this.bits |= NPC_INVULNERABLE;
			goto case 1;
case 1:
			if (Game.Player.X > this.x - (320 * 0x200) && Game.Player.X < this.x + (320 * 0x200) && Game.Player.Y > this.y - (160 * 0x200) && Game.Player.Y < this.y + (64 * 0x200))	
			{
				this.act_no = 10;
				this.bits |= NPC_SHOOTABLE;
				this.bits &= ~NPC_INVULNERABLE;
			}

			break;

		case 10:
			if (++this.ani_wait > 4)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 1)
				this.ani_no = 0;

			if (this.direct == 0 && (this.flag & 1) != 0)
				this.direct = 2;
			if (this.direct == 2 && (this.flag & 4) != 0)
				this.direct = 0;

			if (this.direct == 0)
				this.x -= 0x100;
			else
				this.x += 0x100;

			if (CountArmsBullet(6)>0)
			{
				this.act_no = 20;
				this.act_wait = 0;
				this.ani_no = 2;
				this.bits &= ~NPC_SHOOTABLE;
				this.bits |= NPC_INVULNERABLE;
			}

			break;

		case 20:
			if (++this.act_wait > 100)
			{
				this.act_no = 10;
				this.ani_no = 0;
				this.ani_wait = 0;
				this.bits |= NPC_SHOOTABLE;
				this.bits &= ~NPC_INVULNERABLE;
			}

			break;
	}

	this.ym += 0x40;
	if (this.ym > 0x5FF)
		this.ym = 0x5FF;

	this.y += this.ym;

	if (this.direct == 0)
		this.rect = Frames134_rcLeft[this.ani_no];
	else
		this.rect = Frames134_rcRight[this.ani_no];
}
private void Act135()
{
	int deg=0;
	int xm, ym;

	

	

	if (Game.Player.X < this.x - (352 * 0x200) || Game.Player.X > this.x + (352 * 0x200) || Game.Player.Y < this.y - (160 * 0x200) || Game.Player.Y > this.y + (64 * 0x200))
		this.act_no = 0;

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.xm = 0;
			goto case 1;
case 1:
			if (Game.Player.X > this.x - (320 * 0x200) && Game.Player.X < this.x + (320 * 0x200) && Game.Player.Y > this.y - (160 * 0x200) && Game.Player.Y < this.y + (64 * 0x200))
				this.act_no = 10;

			if ((this.flag & 8) != 0)
				this.ani_no = 0;

			break;

		case 10:
			this.xm = 0;
			this.act_no = 11;
			this.act_wait = 0;
			this.ani_no = 0;
			goto case 11;
case 11:
			if (++this.act_wait >= 5 && (this.flag & 8) != 0)
			{
				this.act_no = 20;
				this.ani_no = 1;
				this.count1 = 0;
				this.ym = -0x200 * Random(1, 3);

				if (this.shock != 0)
				{
					if (this.x < Game.Player.X)
						this.xm -= 0x100;
					else
						this.xm += 0x100;
				}
				else
				{
					if (this.x < Game.Player.X)
						this.xm += 0x100;
					else
						this.xm -= 0x100;
				}
			}

			break;

		case 20:
			if (this.ym > 0 && this.count1 == 0)
			{
				++this.count1;
				deg = GetArktan(this.x - Game.Player.X, this.y + (4 * 0x200) - Game.Player.Y);
				ym = GetSin(deg) * 2;
				xm = GetCos(deg) * 2;
				SetNpChar(50, this.x, this.y, xm, ym, 0, null, 0x180);
				PlaySoundObject(39, SOUND_MODE_PLAY);
			}

			if ((this.flag & 8) != 0)
			{
				this.act_no = 10;
				this.ani_no = 0;
			}

			break;
	}

	if (this.act_no >= 10)
	{
		if (this.x > Game.Player.X)
			this.direct = 0;
		else
			this.direct = 2;
	}

	this.ym += 0x200 / 10;
	if (this.ym > 0x5FF)
		this.ym = 0x5FF;

	if (this.xm > 0x5FF)
		this.xm = 0x5FF;
	if (this.xm < -0x5FF)
		this.xm = -0x5FF;

	this.y += this.ym;
	this.x += this.xm;

	if (this.direct == 0)
		this.rect = Frames135_rcLeft[this.ani_no];
	else
		this.rect = Frames135_rcRight[this.ani_no];
}
private void Act136()
{
	

	

	switch (this.act_no)
	{
		case 0:
			this.bits &= ~NPC_INTERACTABLE;
			this.act_no = 1;
			this.ani_no = 0;
			this.ani_wait = 0;
			goto case 1;
case 1:
			if (Random(0, 120) == 10)
			{
				this.act_no = 2;
				this.act_wait = 0;
				this.ani_no = 1;
			}

			break;

		case 2:
			if (++this.act_wait > 8)
			{
				this.act_no = 1;
				this.ani_no = 0;
			}

			break;
	}

	if (Game.Player.Direction == 0)
		this.direct = 0;
	else
		this.direct = 2;

	this.y = Game.Player.Y - (10 * 0x200);

	if (this.direct == 0)
	{
		this.x = Game.Player.X + (4 * 0x200);
		this.rect = Frames136_rcLeft[this.ani_no];
	}
	else
	{
		this.x = Game.Player.X - (4 * 0x200);
		this.rect = Frames136_rcRight[this.ani_no];
	}

	if (Game.PlayerAnimation % 2 != 0)
		++this.rect.top;
}
private void Act137()
{
	Frame rc = new Frame(96, 136, 128, 188);

	this.rect = rc;
}
private void Act138()
{
	Frame rcLeft = new Frame(96, 112, 112, 136);
	Frame rcRight = new Frame(112, 112, 128, 136);

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;

			if (this.direct == 0)
			{
				this.rect = rcLeft;
				this.x += 8 * 0x200;
			}
			else
			{
				this.rect = rcRight;
				this.x -= 8 * 0x200;
			}

			this.tgt_x = this.x;
			break;

		case 10:
			this.act_no = 11;
			this.ani_no = 1;
			this.act_wait = 0;
			this.bits |= NPC_IGNORE_SOLIDITY;
			goto case 11;
case 11:
			if (++this.act_wait % 8 == 0)
				PlaySoundObject(26, SOUND_MODE_PLAY);

			if (this.direct == 0)
			{
				this.rect = rcLeft;
				this.rect.left += this.act_wait / 8;
			}
			else
			{
				this.x = this.tgt_x + ((this.act_wait / 8) * 0x200);
				this.rect = rcRight;
				this.rect.right -= this.act_wait / 8;
			}

			if (this.act_wait == 104)
				Remove();

			break;
	}
}
private void Act139()
{
	

	

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.xm = 0;
			this.ym = 0;
			this.y -= 8 * 0x200;
			goto case 1;
case 1:
			if ((this.flag & 8) != 0)
				this.ani_no = 0;
			else
				this.ani_no = 2;

			this.ym += 0x40;
			break;

		case 10:
			this.act_no = 11;
			this.ani_no = 1;
			this.ani_wait = 0;
			this.count1 = 0;
			goto case 11;
case 11:
			if (++this.ani_wait > 6)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 1)
			{
				this.ani_no = 0;
				++this.count1;
			}

			if (this.count1 > 8)
			{
				this.ani_no = 0;
				this.act_no = 1;
			}

			break;

		case 20:
			this.act_no = 21;
			this.act_wait = 0;
			this.ani_no = 2;
			this.tgt_y = this.y - (32 * 0x200);
			goto case 21;
case 21:
			if (this.y < this.tgt_y)
				this.ym += 0x20;
			else
				this.ym -= 0x20;

			if (this.ym > 0x200)
				this.ym = 0x200;
			if (this.ym < -0x200)
				this.ym = -0x200;

			break;

		case 30:
			this.act_no = 31;
			this.xm = 0;
			this.ym = 0;
			this.act_wait = (this.rect.bottom - this.rect.top) * 2;
			PlaySoundObject(29, SOUND_MODE_PLAY);
			goto case 31;
case 31:
			--this.act_wait;
			this.ani_no = 0;

			if (this.act_wait == 0)
				Remove();

			break;

		case 40:
			this.act_no = 41;
			this.act_wait = 0;
			this.xm = 0;
			this.ym = 0;
			PlaySoundObject(29, SOUND_MODE_PLAY);
			goto case 41;
case 41:
			this.ani_no = 2;

			if (++this.act_wait < 64)
				break;

			this.act_no = 20;
			break;
	}

	this.x += this.xm;
	this.y += this.ym;

	if (this.direct == 0)
		this.rect = Frames139_rcLeft[this.ani_no];
	else
		this.rect = Frames139_rcRight[this.ani_no];

	if (this.act_no == 31 || this.act_no == 41)
	{
		this.rect.bottom = this.rect.top + (this.act_wait / 2);

		if (this.act_wait / 2 % 2 != 0)
			++this.rect.left;
	}
}
private void Act140()
{
	int i;

	

	

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.ani_no = 9;
			this.act_wait = 0;
			this.bits &= ~NPC_INTERACTABLE;
			goto case 1;
case 1:
			if (++this.act_wait > 50)
			{
				this.act_no = 2;
				this.act_wait = 0;
				this.ani_no = 8;
			}

			break;

		case 2:
			if (++this.ani_no > 10)
				this.ani_no = 9;

			if (++this.act_wait > 50)
			{
				this.act_no = 3;
				this.act_wait = 0;
				this.ani_no = 0;
			}

			break;

		case 3:
			if (++this.act_wait > 50)
			{
				this.act_no = 10;
				this.bits |= NPC_SHOOTABLE;
			}

			break;

		case 10:
			this.bits = this.bits;	
			this.act_no = 11;
			this.ani_no = 0;
			this.ani_wait = 0;
			this.act_wait = Random(20, 130);
			this.xm = 0;
			goto case 11;
case 11:
			if (this.x > Game.Player.X)
				this.direct = 0;
			else
				this.direct = 2;

			if (++this.ani_wait > 4)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 1)
				this.ani_no = 0;

			if (CountArmsBullet(6)>0 || CountArmsBullet(3) > 3)
				this.act_no = 20;

			if (this.act_wait != 0)
			{
				--this.act_wait;
			}
			else
			{
				if (Random(0, 99) % 2 != 0)
					this.act_no = 20;
				else
					this.act_no = 50;
			}

			break;

		case 20:
			this.act_no = 21;
			this.ani_no = 2;
			this.act_wait = 0;
			goto case 21;
case 21:
			if (++this.act_wait > 10)
			{
				this.act_no = 22;
				this.act_wait = 0;
				this.ani_no = 3;
				this.ym = -0x5FF;

				if (this.direct == 0)
					this.xm = -0x200;
				else
					this.xm = 0x200;
			}

			break;

		case 22:
			if (++this.act_wait > 10)
			{
				this.act_no = 23;
				this.act_wait = 0;
				this.ani_no = 6;
				SetNpChar(141, 0, 0, 0, 0, 0, this, 0);
			}

			break;

		case 23:
			if (++this.act_wait > 30)
			{
				this.act_no = 24;
				this.act_wait = 0;
				this.ani_no = 7;
			}

			if (this.x > Game.Player.X)
				this.direct = 0;
			else
				this.direct = 2;

			break;

		case 24:
			if (++this.act_wait > 3)
			{
				this.act_no = 25;
				this.ani_no = 3;
			}

			break;

		case 25:
			if ((this.flag & 8) != 0)
			{
				this.act_no = 26;
				this.act_wait = 0;
				this.ani_no = 2;
				PlaySoundObject(26, SOUND_MODE_PLAY);
				SetQuake(20);
			}

			break;

		case 26:
			this.xm = (this.xm * 8) / 9;

			if (++this.act_wait > 20)
			{
				this.act_no = 10;
				this.ani_no = 0;
			}

			break;

		case 50:
			this.act_no = 51;
			this.act_wait = 0;
			this.ani_no = 4;
			SetNpChar(141, 0, 0, 0, 0, 0, this, 0);
			goto case 51;
case 51:
			if (++this.act_wait > 30)
			{
				this.act_no = 52;
				this.act_wait = 0;
				this.ani_no = 5;
			}

			if (this.x > Game.Player.X)
				this.direct = 0;
			else
				this.direct = 2;

			break;

		case 52:
			if (++this.act_wait > 3)
			{
				this.act_no = 10;
				this.ani_no = 0;
			}

			break;

		case 100:
			this.ani_no = 3;
			this.act_no = 101;
			this.bits &= ~NPC_SHOOTABLE;
			this.damage = 0;

			for (i = 0; i < 8; ++i)
				SetNpChar(4, this.x + (Random(-12, 12) * 0x200), this.y + (Random(-12, 12) * 0x200), Random(-341, 341), Random(-0x600, 0), 0, null, 0x100);

			break;

		case 101:
			if ((this.flag & 8) != 0)
			{
				this.act_no = 102;
				this.act_wait = 0;
				this.ani_no = 2;
				PlaySoundObject(26, SOUND_MODE_PLAY);
				SetQuake(20);
			}

			break;

		case 102:
			this.xm = (this.xm * 8) / 9;

			if (++this.act_wait > 50)
			{
				this.act_no = 103;
				this.act_wait = 0;
				this.ani_no = 10;
			}

			break;

		case 103:
			if (++this.act_wait > 50)
			{
				this.ani_no = 9;
				this.act_no = 104;
				this.act_wait = 0;
			}

			break;

		case 104:
			if (++this.ani_no > 10)
				this.ani_no = 9;

			if (++this.act_wait > 100)
			{
				this.act_wait = 0;
				this.ani_no = 9;
				this.act_no = 105;
			}

			break;

		case 105:
			if (++this.act_wait > 50)
			{
				this.ani_wait = 0;
				this.act_no = 106;
				this.ani_no = 11;
			}

			break;

		case 106:
			if (++this.ani_wait > 50)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 12)
				this.ani_no = 12;

			break;

		case 140:
			this.act_no = 141;
			this.act_wait = 0;
			this.ani_no = 12;
			PlaySoundObject(29, SOUND_MODE_PLAY);
			goto case 141;
case 141:
			if (++this.ani_no > 13)
				this.ani_no = 12;

			if (++this.act_wait > 100)
			{
				for (i = 0; i < 4; ++i)
					SetNpChar(4, this.x + (Random(-12, 12) * 0x200), this.y + (Random(-12, 12) * 0x200), Random(-341, 341), Random(-0x600, 0), 0, null, 0x100);

				Remove();
			}

			break;
	}

	if (this.act_no > 100 && this.act_no < 105 && this.act_wait % 9 == 0)
		SetNpChar(4, this.x + (Random(-12, 12) * 0x200), this.y + (Random(-12, 12) * 0x200), Random(-341, 341), Random(-0x600, 0), 0, null, 0x100);

	this.ym += 0x20;

	if (this.ym > 0x5FF)
		this.ym = 0x5FF;
	if (this.ym < -0x5FF)
		this.ym = -0x5FF;

	this.x += this.xm;
	this.y += this.ym;

	if (this.direct == 0)
		this.rect = Frames140_rcLeft[this.ani_no];
	else
		this.rect = Frames140_rcRight[this.ani_no];
}
private void Act141()
{
	int i;
	int deg=0;

	

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.act_wait = 0;
			goto case 1;
case 1:
			if (this.pNpc.direct == 0)
				this.x = this.pNpc.x + (10 * 0x200);
			else
				this.x = this.pNpc.x - (10 * 0x200);

			this.y = this.pNpc.y - (8 * 0x200);

			if (this.pNpc.act_no == 24 || this.pNpc.act_no == 52)
			{
				this.act_no = 10;

				if (this.pNpc.direct == 0)
					this.x = this.pNpc.x - (16 * 0x200);
				else
					this.x = this.pNpc.x + (16 * 0x200);

				this.y = this.pNpc.y;

				deg = GetArktan(this.x - Game.Player.X, this.y - Game.Player.Y);
				this.ym = GetSin(deg) * 4;
				this.xm = GetCos(deg) * 4;

				PlaySoundObject(39, SOUND_MODE_PLAY);
			}

			break;

		case 10:
			if ((this.flag & 0xF) != 0)
			{
				this.act_no = 20;
				this.act_wait = 0;
				SetCaret(this.x, this.y, CARET_PROJECTILE_DISSIPATION, DIR_LEFT);
				PlaySoundObject(12, SOUND_MODE_PLAY);

				for (i = 0; i < 4; ++i)
					SetNpChar(4, this.x, this.y, Random(-0x200, 0x200), Random(-0x200, 0x200), 0, null, 0x100);

				break;
			}

			this.x += this.xm;
			this.y += this.ym;

			break;

		case 20:
			this.x += this.xm;
			this.y += this.ym;

			if (++this.act_wait > 4)
			{
				for (i = 0; i < 4; ++i)
					SetNpChar(4, this.x, this.y, Random(-0x200, 0x200), Random(-0x200, 0x200), 0, null, 0x100);

				this.code_char = 142;
				this.ani_no = 0;
				this.act_no = 20;
				this.xm = 0;
				this.bits &= ~NPC_INVULNERABLE;
				this.bits |= NPC_SHOOTABLE;
				this.damage = 1;
			}

			break;
	}

	if (++this.ani_no > 1)
		this.ani_no = 0;

	this.rect = Frames141_rect[this.ani_no];
}
private void Act142()
{
	

	switch (this.act_no)
	{
		case 10:
			this.act_no = 11;
			this.ani_no = 0;
			this.act_wait = 0;
			goto case 11;
case 11:
			if (++this.act_wait > 30)
			{
				this.act_no = 12;
				this.ani_no = 1;
				this.ani_wait = 0;
			}

			break;

		case 12:
			if (++this.ani_wait > 8)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no == 3)
			{
				this.act_no = 20;
				this.ym = -0x200;

				if (Game.Player.X < this.x)
					this.xm = -0x200;
				else
					this.xm = 0x200;
			}

			break;

		case 20:
			if (this.ym > -0x80)
				this.ani_no = 4;
			else
				this.ani_no = 3;

			if ((this.flag & 8) != 0)
			{
				this.ani_no = 2;
				this.act_no = 21;
				this.act_wait = 0;
				this.xm = 0;
				PlaySoundObject(23, SOUND_MODE_PLAY);
			}

			break;

		case 21:
			if (++this.act_wait > 10)
			{
				this.act_no = 10;
				this.ani_no = 0;
			}

			break;
	}

	this.ym += 0x40;

	if (this.ym > 0x5FF)
		this.ym = 0x5FF;
	if (this.ym < -0x5FF)
		this.ym = -0x5FF;

	this.x += this.xm;
	this.y += this.ym;

	this.rect = Frames142_rect[this.ani_no];
}
private void Act143()
{
	

	

	if (this.direct == 0)
		this.rect = Frames143_rcLeft[this.ani_no];
	else
		this.rect = Frames143_rcRight[this.ani_no];
}
private void Act144()
{
	

	

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.ani_no = 0;
			this.ani_wait = 0;
			this.tgt_x = this.x;
			PlaySoundObject(29, SOUND_MODE_PLAY);
			goto case 1;
case 1:
			if (++this.act_wait == 64)
			{
				this.act_no = 2;
				this.act_wait = 0;
			}

			break;

		case 2:
			if (++this.ani_wait > 2)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 3)
				this.ani_no = 2;

			if ((this.flag & 8) != 0)
			{
				this.act_no = 4;
				this.act_wait = 0;
				this.ani_no = 4;
				PlaySoundObject(23, SOUND_MODE_PLAY);
			}

			break;

		case 10:
			this.act_no = 11;
			this.ani_no = 0;
			this.ani_wait = 0;
			goto case 11;
case 11:
			if (Random(0, 120) == 10)
			{
				this.act_no = 12;
				this.act_wait = 0;
				this.ani_no = 1;
			}

			break;

		case 12:
			if (++this.act_wait > 8)
			{
				this.act_no = 11;
				this.ani_no = 0;
			}

			break;
	}

	if (this.act_no > 1)
	{
		this.ym += 0x20;
		if (this.ym > 0x5FF)
			this.ym = 0x5FF;

		this.y += this.ym;
	}

	if (this.direct == 0)
		this.rect = Frames144_rcLeft[this.ani_no];
	else
		this.rect = Frames144_rcRight[this.ani_no];

	if (this.act_no == 1)
	{
		this.rect.bottom = this.rect.top + this.act_wait / 4;

		if (this.act_wait / 2 % 2 != 0)
			this.x = this.tgt_x;
		else
			this.x = this.tgt_x + (1 * 0x200);
	}
}
private void Act145()
{
	

	

	switch (this.act_no)
	{
		case 0:
			if (this.pNpc.count2 == 0)
			{
				if (this.pNpc.direct == 0)
					this.direct = 0;
				else
					this.direct = 2;
			}
			else
			{
				if (this.pNpc.direct == 0)
					this.direct = 2;
				else
					this.direct = 0;
			}

			if (this.direct == 0)
				this.x = this.pNpc.x - (10 * 0x200);
			else
				this.x = this.pNpc.x + (10 * 0x200);

			this.y = this.pNpc.y;

			break;
	}

	if (this.direct == 0)
		this.rect = Frames145_rcLeft[this.ani_no];
	else
		this.rect = Frames145_rcRight[this.ani_no];
}
private void Act146()
{
	

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;

			if (this.direct == 2)
				SetFlash(0, 0, FLASH_MODE_FLASH);
			goto case 1;
case 1:
			if (++this.act_wait > 10)
			{
				this.act_no = 2;
				PlaySoundObject(101, SOUND_MODE_PLAY);
			}

			break;

		case 2:
			if (++this.ani_wait > 2)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no == 2)
				this.damage = 10;

			if (this.ani_no > 4)
			{
				SetDestroyNpChar(this.x, this.y, 0x1000, 8);
				Remove();
			#if true
				return;	
			#endif
			}

			break;
	}

	this.rect = Frames146_rect[this.ani_no];
}
private void Act147()
{
	int xm, ym;
	int deg=0;

	

	

	switch (this.act_no)
	{
		case 0:
			this.y += 3 * 0x200;
			this.act_no = 1;
			goto case 1;
case 1:
			if (this.act_wait >= 8 && this.x - (96 * 0x200) < Game.Player.X && this.x + (96 * 0x200) > Game.Player.X && this.y - (96 * 0x200) < Game.Player.Y && this.y + (32 * 0x200) > Game.Player.Y)
			{
				if (this.x > Game.Player.X)
					this.direct = 0;
				else
					this.direct = 2;

				this.ani_no = 1;
			}
			else
			{
				if (this.act_wait < 8)
					++this.act_wait;

				this.ani_no = 0;
			}

			if (this.shock != 0)
			{
				this.act_no = 2;
				this.ani_no = 0;
				this.act_wait = 0;
			}

			if (this.act_wait >= 8 && this.x - (48 * 0x200) < Game.Player.X && this.x + (48 * 0x200) > Game.Player.X && this.y - (96 * 0x200) < Game.Player.Y && this.y + (32 * 0x200) > Game.Player.Y)
			{
				this.act_no = 2;
				this.ani_no = 0;
				this.act_wait = 0;
			}

			break;

		case 2:
			if (++this.act_wait > 8)
			{
				this.act_no = 3;
				this.ani_no = 2;
				this.ym = -0x5FF;
				PlaySoundObject(30, SOUND_MODE_PLAY);

				if (this.x > Game.Player.X)
					this.direct = 0;
				else
					this.direct = 2;
			}

			break;

		case 3:
			if (this.ym > 0x100)
			{
				this.tgt_y = this.y;
				this.act_no = 4;
				this.ani_no = 3;
				this.act_wait = 0;
				this.act_wait = 0;	
			}

			break;

		case 4:
			if (this.x < Game.Player.X)
				this.direct = 2;
			else
				this.direct = 0;

			++this.act_wait;

			if ((this.flag & 7) != 0 || this.act_wait > 60)
			{
				this.damage = 3;
				this.act_no = 5;
				this.ani_no = 2;
				break;
			}

			if (this.act_wait % 4 == 1)
				PlaySoundObject(109, SOUND_MODE_PLAY);

			if ((this.flag & 8) != 0)
				this.ym = -0x200;

			if (this.act_wait % 30 == 6)
			{
				deg = GetArktan(this.x - Game.Player.X, this.y - Game.Player.Y);
				deg += Random(-6, 6);
				ym = GetSin(deg) * 3;
				xm = GetCos(deg) * 3;

				SetNpChar(148, this.x, this.y, xm, ym, 0, null, 0x100);
				PlaySoundObject(39, SOUND_MODE_PLAY);
			}

			if (++this.ani_wait > 0)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 5)
				this.ani_no = 3;

			break;

		case 5:
			if ((this.flag & 8) != 0)
			{
				this.damage = 2;
				this.xm = 0;
				this.act_wait = 0;
				this.ani_no = 0;
				this.act_no = 1;
				PlaySoundObject(23, SOUND_MODE_PLAY);
			}

			break;
	}

	if (this.act_no != 4)
	{
		this.ym += 0x20;
		if (this.ym > 0x5FF)
			this.ym = 0x5FF;
	}
	else
	{
		if (this.y > this.tgt_y)
			this.ym -= 0x10;
		else
			this.ym += 0x10;

		if (this.ym > 0x200)
			this.ym = 0x200;
		if (this.ym < -0x200)
			this.ym = -0x200;

		if (this.xm > 0x200)
			this.xm = 0x200;
		if (this.xm < -0x200)
			this.xm = -0x200;
	}

	this.x += this.xm;
	this.y += this.ym;

	if (this.direct == 0)
		this.rect = Frames147_rcLeft[this.ani_no];
	else
		this.rect = Frames147_rcRight[this.ani_no];
}
private void Act148()
{
	if ((this.flag & 0xFF) != 0)
	{
		SetCaret(this.x, this.y, CARET_PROJECTILE_DISSIPATION, DIR_LEFT);
		Remove();
	}

	this.y += this.ym;
	this.x += this.xm;

	

	if (++this.ani_no > 1)
		this.ani_no = 0;

	this.rect = Frames148_rect_left[this.ani_no];

	if (++this.count1 > 300)
	{
		SetCaret(this.x, this.y, CARET_PROJECTILE_DISSIPATION, DIR_LEFT);
		Remove();
	}
}
private void Act149()
{
	int i;

	switch (this.act_no)
	{
		case 0:
			this.x += 8 * 0x200;
			this.y += 8 * 0x200;

			if (this.direct == 0)
				this.act_no = 10;
			else
				this.act_no = 20;

			this.xm = 0;
			this.ym = 0;

			this.bits |= NPC_SOLID_HARD;
			break;

		case 10:
			this.bits &= ~NPC_REAR_AND_TOP_DONT_HURT;
			this.damage = 0;

			if (Game.Player.X < this.x + (25 * 0x200) && Game.Player.X > this.x - (25 * 0x10 * 0x200) && Game.Player.Y < this.y + (25 * 0x200) && Game.Player.Y > this.y - (25 * 0x200))
			{
				this.act_no = 11;
				this.act_wait = 0;
			}

			break;

		case 11:
			if (++this.act_wait % 10 == 6)
				PlaySoundObject(107, SOUND_MODE_PLAY);

			if ((this.flag & 1) != 0)
			{
				this.xm = 0;
				this.direct = 2;
				this.act_no = 20;
				SetQuake(10);
				PlaySoundObject(26, SOUND_MODE_PLAY);

				for (i = 0; i < 4; ++i)
					SetNpChar(4, this.x - (16 * 0x200), this.y + (Random(-12, 12) * 0x200), Random(-341, 341), Random(-0x600, 0), 0, null, 0x100);

				break;
			}

			if ((Game.Player.Flags & 1)!=0)
			{
				this.bits |= NPC_REAR_AND_TOP_DONT_HURT;
				this.damage = 100;
			}
			else
			{
				this.bits &= ~NPC_REAR_AND_TOP_DONT_HURT;
				this.damage = 0;
			}

			this.xm -= 0x20;

			break;

		case 20:
			this.bits &= ~NPC_REAR_AND_TOP_DONT_HURT;
			this.damage = 0;

			if (Game.Player.X > this.x - (25 * 0x200) && Game.Player.X < this.x + (25 * 0x10 * 0x200) && Game.Player.Y < this.y + (25 * 0x200) && Game.Player.Y > this.y - (25 * 0x200))
			{
				this.act_no = 21;
				this.act_wait = 0;
			}

			break;

		case 21:
			if (++this.act_wait % 10 == 6)
				PlaySoundObject(107, SOUND_MODE_PLAY);

			if ((this.flag & 4) != 0)
			{
				this.xm = 0;
				this.direct = 0;
				this.act_no = 10;
				SetQuake(10);
				PlaySoundObject(26, SOUND_MODE_PLAY);

				for (i = 0; i < 4; ++i)
					SetNpChar(4, this.x + (16 * 0x200), this.y + (Random(-12, 12) * 0x200), Random(-341, 341), Random(-0x600, 0), 0, null, 0x100);

				break;
			}

			if ((Game.Player.Flags & 4)!=0)
			{
				this.bits |= NPC_REAR_AND_TOP_DONT_HURT;
				this.damage = 100;
			}
			else
			{
				this.bits &= ~NPC_REAR_AND_TOP_DONT_HURT;
				this.damage = 0;
			}

			this.xm += 0x20;

			break;
	}

	if (this.xm > 0x200)
		this.xm = 0x200;
	if (this.xm < -0x200)
		this.xm = -0x200;

	this.x += this.xm;

	Frame rect = new Frame(16, 0, 48, 32);
	this.rect = rect;
}
private void Act150()
{
	int i;

	

	

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.ani_no = 0;

			if (this.direct > 10)
			{
				this.x = Game.Player.X;
				this.y = Game.Player.Y;
				this.direct -= 10;
			}
			break;

		case 2:
			this.ani_no = 1;
			break;

		case 10:
			this.act_no = 11;

			for (i = 0; i < 4; ++i)
				SetNpChar(4, this.x, this.y, Random(-0x155, 0x155), Random(-0x600, 0), 0, null, 0x100);

			PlaySoundObject(71, SOUND_MODE_PLAY);
			goto case 11;
case 11:
			this.ani_no = 2;
			break;

		case 20:
			this.act_no = 21;
			this.act_wait = 64;
			PlaySoundObject(29, SOUND_MODE_PLAY);
			goto case 21;
case 21:
			if (--this.act_wait == 0)
				Remove();

			break;

		case 50:
			this.act_no = 51;
			this.ani_no = 3;
			this.ani_wait = 0;
			goto case 51;
case 51:
			if (++this.ani_wait > 4)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 6)
				this.ani_no = 3;

			if (this.direct == 0)
				this.x -= 1 * 0x200;
			else
				this.x += 1 * 0x200;

			break;

		case 60:
			this.act_no = 61;
			this.ani_no = 7;
			this.tgt_x = this.x;
			this.tgt_y = this.y;
			goto case 61;
case 61:
			this.tgt_y += 0x100;
			this.x = this.tgt_x + (Random(-1, 1) * 0x200);
			this.y = this.tgt_y + (Random(-1, 1) * 0x200);
			break;

		case 70:
			this.act_no = 71;
			this.act_wait = 0;
			this.ani_no = 3;
			this.ani_wait = 0;
			goto case 71;
case 71:
			if (this.direct == 0)
				this.x += 0x100;
			else
				this.x -= 0x100;

			if (++this.ani_wait > 8)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 6)
				this.ani_no = 3;

			break;

		case 80:
			this.ani_no = 8;
			break;

		case 99:
		case 100:
			this.act_no = 101;
			this.ani_no = 3;
			this.ani_wait = 0;
			goto case 101;
case 101:
			this.ym += 0x40;

			if (this.ym > 0x5FF)
				this.ym = 0x5FF;

			if ((this.flag & 8) != 0)
			{
				this.ym = 0;
				this.act_no = 102;
			}

			this.y += this.ym;
			break;

		case 102:
			if (++this.ani_wait > 8)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 6)
				this.ani_no = 3;

			break;
	}

	if (this.direct == 0)
		this.rect = Frames150_rcLeft[this.ani_no];
	else
		this.rect = Frames150_rcRight[this.ani_no];

	if (this.act_no == 21)
	{
		this.rect.bottom = this.rect.top + (this.act_wait / 4);

		if (this.act_wait / 2 % 2 != 0)
			++this.rect.left;
	}

	
	if ((Game.Equipment & EQUIP_MIMIGA_MASK)!=0)
	{
		this.rect.top += 32;
		this.rect.bottom += 32;
	}
}
private void Act151()
{
	

	

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.ani_no = 0;
			this.ani_wait = 0;
			goto case 1;
case 1:
			if (Random(0, 100) == 0)
			{
				this.act_no = 2;
				this.act_wait = 0;
				this.ani_no = 1;
			}

			break;

		case 2:
			if (++this.act_wait > 16)
			{
				this.act_no = 1;
				this.ani_no = 0;
			}

			break;
	}

	if (this.direct == 0)
		this.rect = Frames151_rcLeft[this.ani_no];
	else
		this.rect = Frames151_rcRight[this.ani_no];
}
private void Act152()
{
	Frame rc = new Frame(0, 0, 0, 0);

	switch (this.act_no)
	{
		case 0:
			if (this.direct == 2)
				this.y += 16 * 0x200;

			this.act_no = 1;
			break;
	}

	this.rect = rc;
}
private void Act153()
{
	if (this.x > Game.Player.X + (((WINDOW_WIDTH / 2) + 160) * 0x200) || this.x < Game.Player.X - (((WINDOW_WIDTH / 2) + 160) * 0x200) || this.y > Game.Player.Y + (((WINDOW_HEIGHT / 2) + 120) * 0x200) || this.y < Game.Player.Y - (((WINDOW_HEIGHT / 2) + 120) * 0x200))
		return;

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.xm = 0;
			this.ani_no = 0;
			this.y += 3 * 0x200;
			goto case 1;
case 1:
			if (Random(0, 100) == 1)
			{
				this.act_no = 2;
				this.ani_no = 1;
				this.act_wait = 0;
			}

			if (Random(0, 100) == 1)
			{
				if (this.direct == 0)
					this.direct = 2;
				else
					this.direct = 0;
			}

			if (Random(0, 100) == 1)
				this.act_no = 10;

			break;

		case 2:
			if (++this.act_wait > 20)
			{
				this.act_no = 1;
				this.ani_no = 0;
			}

			break;

		case 10:
			this.act_no = 11;
			this.act_wait = Random(25, 100);
			this.ani_no = 2;
			this.ani_wait = 0;
			goto case 11;
case 11:
			if (++this.ani_wait > 3)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 5)
				this.ani_no = 2;

			if (this.direct == 0)
				this.xm = -0x200;
			else
				this.xm = 0x200;

			if (this.act_wait != 0)
			{
				--this.act_wait;
			}
			else
			{
				this.act_no = 1;
				this.ani_no = 0;
				this.xm = 0;
			}

			if (this.direct == 0 && (this.flag & 1) != 0)
			{
				this.ani_no = 2;
				this.ym = -0x5FF;
				this.act_no = 20;

				if (!Game.Captured)
					PlaySoundObject(30, SOUND_MODE_PLAY);
			}
			else if (this.direct == 2 && (this.flag & 4) != 0)
			{
				this.ani_no = 2;
				this.ym = -0x5FF;
				this.act_no = 20;

				if (!Game.Captured)
					PlaySoundObject(30, SOUND_MODE_PLAY);
			}

			break;

		case 20:
			if (this.direct == 0 && (this.flag & 1) != 0)
				++this.count1;
			else if (this.direct == 2 && (this.flag & 4) != 0)
				++this.count1;
			else
				this.count1 = 0;

			if (this.count1 > 10)
			{
				if (this.direct == 0)
					this.direct = 2;
				else
					this.direct = 0;
			}

			if (this.direct == 0)
				this.xm = -0x100;
			else
				this.xm = 0x100;

			if ((this.flag & 8) != 0)
			{
				this.act_no = 21;
				this.ani_no = 20;
				this.act_wait = 0;
				this.xm = 0;

				if (!Game.Captured)
					PlaySoundObject(23, SOUND_MODE_PLAY);
			}

			break;

		case 21:
			if (++this.act_wait > 10)
			{
				this.act_no = 1;
				this.ani_no = 0;
			}

			break;
	}

	this.ym += 0x40;
	if (this.ym > 0x5FF)
		this.ym = 0x5FF;

	this.x += this.xm;
	this.y += this.ym;

	if (this.direct == 0)
		this.rect = grcKitL[this.ani_no];
	else
		this.rect = grcKitR[this.ani_no];

	if (this.life <= 985)
	{
		this.code_char = 154;
		this.act_no = 0;
	}
}
private void Act154()
{
	switch (this.act_no)
	{
		case 0:
			this.bits &= ~NPC_SHOOTABLE;
			this.bits &= ~NPC_IGNORE_SOLIDITY;
			this.damage = 0;
			this.act_no = 1;
			this.ani_no = 9;
			this.ym = -0x200;

			if (this.direct == 0)
				this.xm = 0x100;
			else
				this.xm = -0x100;

			PlaySoundObject(53, SOUND_MODE_PLAY);
			break;

		case 1:
			if ((this.flag & 8) != 0)
			{
				this.ani_no = 10;
				this.ani_wait = 0;
				this.act_no = 2;
				this.act_wait = 0;
			}

			break;

		case 2:
			this.xm = (this.xm * 8) / 9;

			if (++this.ani_wait > 3)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 11)
				this.ani_no = 10;

			if (++this.act_wait > 50)
				this.cond |= 8;

			break;
	}

	this.ym += 0x20;
	if (this.ym > 0x5FF)
		this.ym = 0x5FF;

	this.x += this.xm;
	this.y += this.ym;

	if (this.direct == 0)
		this.rect = grcKitL[this.ani_no];
	else
		this.rect = grcKitR[this.ani_no];
}
private void Act155()
{
	int deg=0;
	int xm, ym;

	if (this.x > Game.Player.X + (((WINDOW_WIDTH / 2) + 160) * 0x200) || this.x < Game.Player.X - (((WINDOW_WIDTH / 2) + 160) * 0x200) || this.y > Game.Player.Y + (((WINDOW_HEIGHT / 2) + 120) * 0x200) || this.y < Game.Player.Y - (((WINDOW_HEIGHT / 2) + 120) * 0x200))
		return;

	switch (this.act_no)
	{
		case 0:
			deg = Random(0, 0xFF);
			this.xm = GetCos(deg);
			deg += 0x40;
			this.tgt_x = this.x + (GetCos(deg) * 8);

			deg = Random(0, 0xFF);
			this.ym = GetSin(deg);
			deg += 0x40;
			this.tgt_y = this.y + (GetSin(deg) * 8);

			this.act_no = 1;
			this.count1 = 120;
			this.act_wait = Random(70, 150);
			this.ani_no = 14;
			goto case 1;
case 1:
			if (++this.ani_no > 15)
				this.ani_no = 14;

			if (this.act_wait != 0)
			{
				--this.act_wait;
			}
			else
			{
				this.act_no = 2;
				this.ani_no = 18;
			}

			break;

		case 2:
			if (++this.ani_no > 19)
				this.ani_no = 18;

			if (++this.act_wait > 30)
			{
				deg = GetArktan(this.x - Game.Player.X, this.y - Game.Player.Y);
				deg += Random(-6, 6);
				ym = GetSin(deg) * 3;
				xm = GetCos(deg) * 3;
				SetNpChar(156, this.x, this.y, xm, ym, 0, null, 0x100);

				if (!Game.Captured)
					PlaySoundObject(39, SOUND_MODE_PLAY);

				this.act_no = 1;
				this.act_wait = Random(70, 150);
				this.ani_no = 14;
				this.ani_wait = 0;
			}

			break;
	}

	if (Game.Player.X < this.x)
		this.direct = 0;
	else
		this.direct = 2;

	if (this.tgt_x < this.x)
		this.xm -= 0x10;
	if (this.tgt_x > this.x)
		this.xm += 0x10;

	if (this.tgt_y < this.y)
		this.ym -= 0x10;
	if (this.tgt_y > this.y)
		this.ym += 0x10;

	if (this.xm > 0x200)
		this.xm = 0x200;
	if (this.xm < -0x200)
		this.xm = -0x200;

	if (this.ym > 0x200)
		this.ym = 0x200;
	if (this.ym < -0x200)
		this.ym = -0x200;

	this.x += this.xm;
	this.y += this.ym;

	if (this.direct == 0)
		this.rect = grcKitL[this.ani_no];
	else
		this.rect = grcKitR[this.ani_no];

	if (this.life <= 985)
	{
		this.code_char = 154;
		this.act_no = 0;
	}
}
private void Act156()
{
	if ((this.flag & 0xFF) != 0)
	{
		SetCaret(this.x, this.y, CARET_PROJECTILE_DISSIPATION, DIR_LEFT);
		Remove();
	}

	this.y += this.ym;
	this.x += this.xm;

	

	if (++this.ani_no > 2)
		this.ani_no = 0;

	this.rect = Frames156_rect_left[this.ani_no];

	if (++this.count1 > 300)
	{
		SetCaret(this.x, this.y, CARET_PROJECTILE_DISSIPATION, DIR_LEFT);
		Remove();
	}
}
private void Act157()
{
	int i;

	switch (this.act_no)
	{
		case 0:
			this.x += 8 * 0x200;
			this.y += 8 * 0x200;

			if (this.direct == 0)
				this.act_no = 10;
			else
				this.act_no = 20;

			this.xm = 0;
			this.ym = 0;
			this.bits |= NPC_SOLID_HARD;

			break;

		case 10:
			this.bits &= ~NPC_REAR_AND_TOP_DONT_HURT;
			this.damage = 0;

			if (Game.Player.Y < this.y + (25 * 0x200) && Game.Player.Y > this.y - (25 * 0x10 * 0x200) && Game.Player.X < this.x + (25 * 0x200) && Game.Player.X > this.x - (25 * 0x200))
			{
				this.act_no = 11;
				this.act_wait = 0;
			}

			break;

		case 11:
			if (++this.act_wait % 10 == 6)
				PlaySoundObject(107, SOUND_MODE_PLAY);

			if ((this.flag & 2) != 0)
			{
				this.ym = 0;
				this.direct = 2;
				this.act_no = 20;
				SetQuake(10);
				PlaySoundObject(26, SOUND_MODE_PLAY);

				for (i = 0; i < 4; ++i)
					SetNpChar(4, this.x + (Random(-12, 12) * 0x200), this.y - (16 * 0x200), Random(-341, 341), Random(-0x600, 0), 0, null, 0x100);

				break;
			}

			if ((Game.Player.Flags & 2)!=0)
			{
				this.bits |= NPC_REAR_AND_TOP_DONT_HURT;
				this.damage = 100;
			}
			else
			{
				this.bits &= ~NPC_REAR_AND_TOP_DONT_HURT;
				this.damage = 0;
			}

			this.ym -= 0x20;

			break;

		case 20:
			this.bits &= ~NPC_REAR_AND_TOP_DONT_HURT;
			this.damage = 0;

			if (Game.Player.Y > this.y - (25 * 0x200) && Game.Player.Y < this.y + (25 * 0x10 * 0x200) && Game.Player.X < this.x + (25 * 0x200) && Game.Player.X > this.x - (25 * 0x200))
			{
				this.act_no = 21;
				this.act_wait = 0;
			}

			break;

		case 21:
			if (++this.act_wait % 10 == 6)
				PlaySoundObject(107, SOUND_MODE_PLAY);

			if ((this.flag & 8) != 0)
			{
				this.ym = 0;
				this.direct = 0;
				this.act_no = 10;
				SetQuake(10);
				PlaySoundObject(26, SOUND_MODE_PLAY);

				for (i = 0; i < 4; ++i)
					SetNpChar(4, this.x + (Random(-12, 12) * 0x200), this.y + (16 * 0x200), Random(-341, 341), Random(-0x600, 0), 0, null, 0x100);

				break;
			}

			if ((Game.Player.Flags & 8)!=0)
			{
				this.bits |= NPC_REAR_AND_TOP_DONT_HURT;
				this.damage = 100;
			}
			else
			{
				this.bits &= ~NPC_REAR_AND_TOP_DONT_HURT;
				this.damage = 0;
			}

			this.ym += 0x20;

			break;
	}

	if (this.ym > 0x200)
		this.ym = 0x200;
	if (this.ym < -0x200)
		this.ym = -0x200;

	this.y += this.ym;

	Frame rect = new Frame(16, 0, 48, 32);
	this.rect = rect;
}
private void Act158()
{
	int dir;

	

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;

			switch (this.direct)
			{
				case 0:
					this.count1 = 0xA0;
					break;

				case 1:
					this.count1 = 0xE0;
					break;

				case 2:
					this.count1 = 0x20;
					break;

				case 3:
					this.count1 = 0x60;
					break;
			}
			goto case 1;
case 1:
			this.xm = 2 * GetCos(this.count1);
			this.ym = 2 * GetSin(this.count1);
			this.y += this.ym;
			this.x += this.xm;
			dir = GetArktan(this.x - Game.Player.X, this.y - Game.Player.Y);

			if (dir < this.count1)
			{
				if (this.count1 - dir < 0x80)
					--this.count1;
				else
					++this.count1;
			}
			else
			{
				if (dir - this.count1 < 0x80)
					++this.count1;
				else
					--this.count1;
			}

			if (this.count1 > 0xFF)
				this.count1 -= 0x100;
			if (this.count1 < 0)
				this.count1 += 0x100;

			break;
	}

	if (++this.ani_wait > 2)
	{
		this.ani_wait = 0;
		SetCaret(this.x, this.y, CARET_EXHAUST, DIR_AUTO);
	}

	this.ani_no = (this.count1 + 0x10) / 0x20;

	if (this.ani_no > 7)
		this.ani_no = 7;

	this.rect = Frames158_rect[this.ani_no];
}
private void Act159()
{
	int i;

	Frame rect = new Frame(144, 128, 192, 200);

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;

			for (i = 0; i < 8; ++i)
				SetNpChar(4, this.x + (Random(-16, 16) * 0x200), this.y + (Random(-16, 16) * 0x200), Random(-341, 341), Random(-341, 341), 0, null, 0x100);
			goto case 1;
case 1:
			if (++this.act_wait > 50)
			{
				this.act_no = 2;
				this.xm = -0x100;
			}

			if (this.act_wait / 2 % 2 != 0)
				this.x += 0x200;
			else
				this.x -= 0x200;

			break;

		case 2:
			++this.act_wait;
			this.ym += 0x40;

			if (this.y > 40 * 0x10 * 0x200)
				Remove();

			break;
	}

	this.y += this.ym;
	this.x += this.xm;

	this.rect = rect;

	if (this.act_wait % 8 == 1)
		SetNpChar(4, this.x + (Random(-16, 16) * 0x200), this.y + (Random(-16, 16) * 0x200), Random(-341, 341), Random(-341, 341), 0, null, 0x100);
}
private void Act160()
{
	int i;

	switch (this.act_no)
	{
		case 0:
			this.bits &= ~NPC_SOLID_SOFT;
			this.act_no = 1;
			goto case 1;
case 1:
			if (this.x < Game.Player.X)
				this.direct = 2;
			else
				this.direct = 0;

			this.ym = 0xA00;

			if (this.y < 128 * 0x200)
			{
				++this.count1;
			}
			else
			{
				this.bits &= ~NPC_IGNORE_SOLIDITY;
				this.act_no = 2;
			}

			break;

		case 2:
			this.ym = 0xA00;

			if ((this.flag & 8) != 0)
			{
				DeleteNpCharCode(161, true);

				for (i = 0; i < 4; ++i)
					SetNpChar(4, this.x + (Random(-12, 12) * 0x200), this.y + (Random(-12, 12) * 0x200), Random(-341, 341), Random(-0x600, 0), 0, null, 0x100);

				this.act_no = 3;
				this.act_wait = 0;
				SetQuake(30);
				PlaySoundObject(26, SOUND_MODE_PLAY);
				PlaySoundObject(72, SOUND_MODE_PLAY);
			}

			if (this.y < Game.Player.Y && (Game.Player.Flags & 8)!=0)
				this.damage = 20;
			else
				this.damage = 0;

			break;

		case 3:
			this.damage = 20;	
			this.damage = 0;

			if (++this.act_wait > 24)
			{
				this.act_no = 4;
				this.count1 = 0;
				this.count2 = 0;
			}

			break;

		case 4:
			gSuperXpos = this.x;
			gSuperYpos = this.y;

			if (this.shock % 2 == 1)
			{
				SetNpChar(161, this.x + (Random(-12, 12) * 0x200), this.y + (Random(-12, 12) * 0x200), Random(-0x600, 0x600), Random(-0x600, 0x600), 0, null, 0x100);

				if (++this.count1 > 30)
				{
					this.count1 = 0;
					this.act_no = 5;
					this.ym = -0xC00;
					this.bits |= NPC_IGNORE_SOLIDITY;
				}
			}

			break;

		case 5:
			gSuperXpos = this.x;
			gSuperYpos = this.y;

			if (++this.count1 > 60)
			{
				this.count1 = 0;
				this.act_no = 6;
			}

			break;

		case 6:
			gSuperXpos = Game.Player.X;
			gSuperYpos = 400 * 0x10 * 0x200;

			if (++this.count1 > 110)
			{
				this.count1 = 10;
				this.x = Game.Player.X;
				this.y = 0;
				this.ym = 0x5FF;
				this.act_no = 1;
			}

			break;
	}

	this.y += this.ym;

	switch (this.act_no)
	{
		case 0:
		case 1:
			this.ani_no = 3;
			break;

		case 2:
			this.ani_no = 3;
			break;

		case 3:
			this.ani_no = 2;
			break;

		case 4:
			this.ani_no = 0;
			break;

		case 5:
			this.ani_no = 3;
			break;

		case 6:
			this.ani_no = 3;
			break;
	}

	

	

	if (this.direct == 0)
		this.rect = Frames160_rect_left[this.ani_no];
	else
		this.rect = Frames160_rect_right[this.ani_no];
}
private void Act161()
{
	this.exp = 0;

	if (this.x < gSuperXpos)
		this.xm += 0x40;
	else
		this.xm -= 0x40;

	if (this.y < gSuperYpos)
		this.ym += 0x40;
	else
		this.ym -= 0x40;

	if (this.xm < -4605)
		this.xm = -4605;
	if (this.xm > 4605)
		this.xm = 4605;

	if (this.ym < -4605)
		this.ym = -4605;
	if (this.ym > 4605)
		this.ym = 4605;

	if (this.life < 100)
	{
		this.bits &= ~NPC_SHOOTABLE;
		this.bits &= ~NPC_INVULNERABLE;
		this.damage = 0;
		this.ani_no = 2;
	}

	this.x += this.xm;
	this.y += this.ym;

	if (this.ani_no < 2)
	{
		if (Random(0, 10) == 2)
			this.ani_no = 0;
		else
			this.ani_no = 1;
	}

	

	this.rect = Frames161_rect[this.ani_no];
}
private void Act162()
{
	int i;

	Frame rect_left = new Frame(40, 0, 80, 24);
	Frame rect_right = new Frame(40, 24, 80, 48);
	Frame rect_end = new Frame(0, 0, 0, 0);

	switch (this.act_no)
	{
		case 0:
			DeleteNpCharCode(161, true);
			PlaySoundObject(72, SOUND_MODE_PLAY);

			for (i = 0; i < 10; ++i)
				SetNpChar(4, this.x + (Random(-12, 12) * 0x200), this.y + (Random(-12, 12) * 0x200), Random(-0x600, 0x600), Random(-0x600, 0x600), 0, null, 0x100);

			if (this.x > Game.Player.X)
				this.direct = 0;
			else
				this.direct = 2;

			if (this.direct == 0)
				this.rect = rect_left;
			else
				this.rect = rect_right;

			this.count1 = 0;
			this.act_no = 1;
			goto case 1;
case 1:
			++this.count1;

			if (this.count1 % 4 == 0)
				SetNpChar(161, this.x + (Random(-12, 12) * 0x200), this.y + (Random(-12, 12) * 0x200), 0, 0, 0, null, 0x100);

			if (this.count1 > 160)
			{
				this.count1 = 0;
				this.act_no = 2;
				this.tgt_y = this.y;
			}

			break;

		case 2:
			SetQuake(2);

			++this.count1;

			if (this.count1 <= 240)
			{
				if (this.direct == 0)
					this.rect = rect_left;
				else
					this.rect = rect_right;

				this.rect.top += this.count1 / 8;
				this.y = this.tgt_y + ((this.count1 / 8) * 0x200);
				this.rect.left -= (this.count1 / 2) % 2;
			}
			else
			{
				this.rect = rect_end;

				this.count1 = 0;
				this.act_no = 3;
			}

			if (this.count1 % 3 == 2)
				SetNpChar(161, this.x + (Random(-12, 12) * 0x200), this.y - (12 * 0x200), Random(-0x200, 0x200), 0x100, 0, null, 0x100);

			if (this.count1 % 4 == 2)
				PlaySoundObject(21, SOUND_MODE_PLAY);

			break;

		case 3:
			if (++this.count1 < 60)
				break;

			DeleteNpCharCode(161, true);
			Remove();

			break;

	}

	gSuperXpos = this.x;
	gSuperYpos = -1000 * 0x200;
}
private void Act163()
{
	

	

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.ani_no = 0;
			this.ani_wait = 0;
			goto case 1;
case 1:
			if (Random(0, 120) == 10)
			{
				this.act_no = 2;
				this.act_wait = 0;
				this.ani_no = 1;
			}

			break;

		case 2:
			if (++this.act_wait > 8)
			{
				this.act_no = 1;
				this.ani_no = 0;
			}

			break;
	}

	if (this.direct == 0)
		this.rect = Frames163_rcLeft[this.ani_no];
	else
		this.rect = Frames163_rcRight[this.ani_no];
}
private void Act164()
{
	

	

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.ani_no = 0;
			this.ani_wait = 0;
			goto case 1;
case 1:
			if (Random(0, 120) == 10)
			{
				this.act_no = 2;
				this.act_wait = 0;
				this.ani_no = 1;
			}

			break;

		case 2:
			if (++this.act_wait > 8)
			{
				this.act_no = 1;
				this.ani_no = 0;
			}

			break;
	}

	if (this.direct == 0)
		this.rect = Frames164_rcLeft[this.ani_no];
	else
		this.rect = Frames164_rcRight[this.ani_no];
}
private void Act165()
{
	

	Frame rcLeft = new Frame(144, 96, 160, 112);

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.y += 10 * 0x200;
			goto case 1;
case 1:
			if (this.direct == 2 && Game.Player.X > this.x - (32 * 0x200) && Game.Player.X < this.x + (32 * 0x200) && Game.Player.Y > this.y - (16 * 0x200) && Game.Player.Y < this.y + (16 * 0x200))
				this.ani_no = 1;
			else
				this.ani_no = 0;

			break;
	}

	if (this.direct == 0)
		this.rect = rcLeft;
	else
		this.rect = Frames165_rcRight[this.ani_no];
}
private void Act166()
{
	

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.ani_no = 0;
			this.ani_wait = 0;
			goto case 1;
case 1:
			if (Random(0, 120) == 10)
			{
				this.act_no = 2;
				this.act_wait = 0;
				this.ani_no = 1;
			}

			break;

		case 2:
			if (++this.act_wait > 8)
			{
				this.act_no = 1;
				this.ani_no = 0;
			}

			break;
	}

	this.rect = Frames166_rcLeft[this.ani_no];
}
private void Act167()
{
	int i;

	

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.ani_no = 1;
			break;

		case 10:
			this.ani_no = 0;

			this.ym += 0x40;
			if (this.ym > 0x5FF)
				this.ym = 0x5FF;

			this.y += this.ym;
			break;

		case 20:
			this.act_no = 21;
			this.act_wait = 0;
			this.ani_no = 0;
			PlaySoundObject(29, SOUND_MODE_PLAY);
			goto case 21;
case 21:
			if (++this.ani_no > 2)
				this.ani_no = 1;

			if (++this.act_wait > 100)
			{
				for (i = 0; i < 4; ++i)
					SetNpChar(4, this.x + (Random(-12, 12) * 0x200), this.y + (Random(-12, 12) * 0x200), Random(-341, 341), Random(-0x600, 0), 0, null, 0x100);

				Remove();
			}

			break;
	}

	this.rect = Frames167_rect[this.ani_no];
}
private void Act168()
{
	Frame rect = new Frame(264, 56, 320, 96);

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			break;

		case 10:
			this.act_no = 11;
			this.act_wait = 0;
			this.tgt_x = this.x;
			goto case 11;
case 11:
			++this.act_wait;
			this.x = this.tgt_x;

			if (this.act_wait / 3 % 2 != 0)
				this.x += 1 * 0x200;

			break;

		case 20:
			this.act_no = 21;
			this.act_wait = 0;
			this.ym = -0x400;
			this.xm = 0x100;
			PlaySoundObject(25, SOUND_MODE_PLAY);
			goto case 21;
case 21:
			this.ym += 0x10;

			this.x += this.xm;
			this.y += this.ym;

			if (this.act_wait!=0 && (this.flag & 8) != 0)
			{
				PlaySoundObject(35, SOUND_MODE_PLAY);
				SetQuake(40);
				this.act_no = 0;
			}

			if (this.act_wait == 0)
				++this.act_wait;

			break;
	}

	this.rect = rect;
}
private void Act169()
{
	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.ani_no = 0;
			this.act_wait = 30;

			if (this.x > Game.Player.X)
				this.direct = 0;
			else
				this.direct = 2;
			goto case 1;
case 1:
			if (--this.act_wait != 0)
				break;

			this.act_no = 2;
			++this.count1;
			break;

		case 2:
			this.act_no = 3;
			this.act_wait = 0;
			this.ani_no = 1;
			this.ani_wait = 0;
			goto case 3;
case 3:
			++this.ani_wait;

			if (this.ani_wait > 3)
			{
				this.ani_wait = 0;
				++this.ani_no;

				if (this.ani_no == 2 || this.ani_no == 4)
					PlaySoundObject(23, SOUND_MODE_PLAY);
			}

			if (this.ani_no > 4)
				this.ani_no = 1;

			if (this.direct == 0)
				this.xm -= 0x20;
			else
				this.xm += 0x20;

			if (this.act_wait >= 8 && this.x - (12 * 0x200) < Game.Player.X && this.x + (12 * 0x200) > Game.Player.X && this.y - (12 * 0x200) < Game.Player.Y && this.y + (8 * 0x200) > Game.Player.Y)
			{
				this.act_no = 10;
				this.ani_no = 5;
				Game.Captured=true;
				DamageMyChar(5);
				break;
			}

			++this.act_wait;

			if (this.act_wait > 75)
			{
				this.act_no = 9;
				this.ani_no = 0;
				break;
			}

			if ((this.flag & 5) != 0)
			{
				if (this.count2 < 5)
				{
					++this.count2;
				}
				else
				{
					this.act_no = 4;
					this.act_wait = 0;
					this.ani_no = 7;
					this.ym = -0x5FF;
				}
			}
			else
			{
				this.count2 = 0;
			}

			if (this.count1 % 2 == 0 && this.act_wait > 25)
			{
				this.act_no = 4;
				this.act_wait = 0;
				this.ani_no = 7;
				this.ym = -0x5FF;
				break;
			}

			break;

		case 4:
			if (this.x > Game.Player.X)
				this.direct = 0;
			else
				this.direct = 2;

			++this.act_wait;

			if (this.act_wait < 30 && this.act_wait % 6 == 1)
			{
				PlaySoundObject(39, SOUND_MODE_PLAY);
				SetNpChar(170, this.x, this.y, 0, 0, this.direct, null, 0x100);
			}

			if ((this.flag & 8) != 0)
			{
				this.act_no = 9;
				this.ani_no = 8;
				SetQuake(30);
				PlaySoundObject(26, SOUND_MODE_PLAY);
			}

			if (this.act_wait >= 8 && this.x - (12 * 0x200) < Game.Player.X && this.x + (12 * 0x200) > Game.Player.X && this.y - (12 * 0x200) < Game.Player.Y && this.y + (8 * 0x200) > Game.Player.Y)
			{
				this.act_no = 10;
				this.ani_no = 5;
				Game.Captured=true;
				DamageMyChar(10);
			}

			break;

		case 9:
			this.xm = (this.xm * 4) / 5;

			if (this.xm != 0)
				break;

			this.act_no = 0;
			break;

		case 10:
			Game.Player.X = this.x;
			Game.Player.Y = this.y;

			this.xm = (this.xm * 4) / 5;

			if (this.xm != 0)
				break;

			this.act_no = 11;
			this.act_wait = 0;
			this.ani_no = 5;
			this.ani_wait = 0;
			break;

		case 11:
			Game.Player.X = this.x;
			Game.Player.Y = this.y;

			++this.ani_wait;

			if (this.ani_wait > 2)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 6)
				this.ani_no = 5;

			++this.act_wait;

			if (this.act_wait > 100)
				this.act_no = 20;

			break;

		case 20:
			PlaySoundObject(25, SOUND_MODE_PLAY);
			Game.Captured=false;

			if (this.direct == 0)
			{
				Game.Player.X += 4 * 0x200;
				Game.Player.Y -= 8 * 0x200;
				Game.Player.VX = 0x5FF;
				Game.Player.VY = -0x200;
				Game.Player.Direction = 2;
				this.direct = 2;
			}
			else
			{
				Game.Player.X -= 4 * 0x200;
				Game.Player.Y -= 8 * 0x200;
				Game.Player.VX = -0x5FF;
				Game.Player.VY = -0x200;
				Game.Player.Direction = 0;
				this.direct = 0;
			}

			this.act_no = 21;
			this.act_wait = 0;
			this.ani_no = 7;
			goto case 21;
case 21:
			++this.act_wait;

			if (this.act_wait < 50)
				break;

			this.act_no = 0;
			break;
	}

	this.ym += 0x20;

	if (this.xm < -0x300)
		this.xm = -0x300;
	if (this.xm > 0x300)
		this.xm = 0x300;

	if (this.ym > 0x5FF)
		this.ym = 0x5FF;

	this.x += this.xm;
	this.y += this.ym;

	

	

	if (this.direct == 0)
		this.rect = Frames169_rect_left[this.ani_no];
	else
		this.rect = Frames169_rect_right[this.ani_no];
}
private void Act170()
{
	

	

	bool bHit = false;

	if (this.direct == 0 && (this.flag & 1) != 0)
		bHit = true;
	if (this.direct == 2 && (this.flag & 4) != 0)
		bHit = true;

	if (bHit)
	{
		PlaySoundObject(44, SOUND_MODE_PLAY);
		SetDestroyNpChar(this.x, this.y, 0, 3);
		VanishNpChar(this);
		return;
	}

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;

			if (this.direct == 0)
				this.xm = Random(1, 2) * 0x200;
			else
				this.xm = Random(-2, -1) * 0x200;

			this.ym = Random(-2, 0) * 0x200;
			goto case 1;
case 1:
			++this.count1;

			if (this.direct == 0)
			{
				this.xm -= 0x20;

				if (this.count1 % 3 == 1)
					SetCaret(this.x + (8 * 0x200), this.y, CARET_EXHAUST, DIR_RIGHT);
			}
			else
			{
				this.xm += 0x20;

				if (this.count1 % 3 == 1)
					SetCaret(this.x - (8 * 0x200), this.y, CARET_EXHAUST, DIR_LEFT);
			}

			if (this.count1 < 50)
			{
				if (this.y < Game.Player.Y)
					this.ym += 0x20;
				else
					this.ym -= 0x20;
			}
			else
			{
				this.ym = 0;
			}

			if (++this.ani_no > 1)
				this.ani_no = 0;

			break;
	}

	if (this.xm < -0x400)
		this.xm = -0x600;
	if (this.xm > 0x400)
		this.xm = 0x600;

	this.x += this.xm;
	this.y += this.ym;

	if (this.direct == 0)
		this.rect = Frames170_rcLeft[this.ani_no];
	else
		this.rect = Frames170_rcRight[this.ani_no];
}
private void Act171()
{
	

	

	if (this.x > Game.Player.X)
		this.direct = 0;
	else
		this.direct = 2;

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.act_wait = Random(0, 50);
			this.tgt_y = this.y;
			goto case 1;
case 1:
			if (this.act_wait != 0)
			{
				--this.act_wait;
			}
			else
			{
				this.act_no = 10;
				this.ym = 0x200;
			}
			goto case 10;
case 10:
			if (++this.ani_wait > 0)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 1)
				this.ani_no = 0;

			if (this.y < this.tgt_y)
				this.ym += 0x10;
			else
				this.ym -= 0x10;

			if (this.ym > 0x200)
				this.ym = 0x200;
			if (this.ym < -0x200)
				this.ym = -0x200;

			this.y += this.ym;

			if (this.direct == 0)
			{
				if (Game.Player.Y < this.y + (80 * 0x200) && Game.Player.Y > this.y - (80 * 0x200) && Game.Player.X < this.x && Game.Player.X > this.x - (160 * 0x200))
					++this.count1;
			}
			else
			{
				if (Game.Player.Y < this.y + (80 * 0x200) && Game.Player.Y > this.y - (80 * 0x200) && Game.Player.X < this.x + (160 * 0x200) && Game.Player.X > this.x)
					++this.count1;
			}

			if (this.count1 > 20)
			{
				SetNpChar(172, this.x, this.y, 0, 0, this.direct, null, 0x100);
				this.count1 = -100;
				gCurlyShoot_wait = Random(80, 100);
				gCurlyShoot_x = this.x;
				gCurlyShoot_y = this.y;
			}

			break;
	}

	if (this.direct == 0)
		this.rect = Frames171_rcLeft[this.ani_no];
	else
		this.rect = Frames171_rcRight[this.ani_no];
}
private void Act172()
{
	

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			goto case 1;
case 1:
			if (++this.ani_wait > 1)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 2)
				this.ani_no = 0;

			if (this.direct == 0)
				this.x -= 1 * 0x200;
			else
				this.x += 1 * 0x200;

			if ((this.flag & 1) != 0 || (this.flag & 4) != 0)
			{
				SetCaret(this.x, this.y, CARET_PROJECTILE_DISSIPATION, DIR_LEFT);
				VanishNpChar(this);
				return;
			}

			break;
	}

	this.rect = Frames172_rect[this.ani_no];
}
private void Act173()
{
	int deg=0;
	int xm, ym;

	

	

	if (this.x > Game.Player.X + (((WINDOW_WIDTH / 2) + 160) * 0x200) || this.x < Game.Player.X - (((WINDOW_WIDTH / 2) + 160) * 0x200) || this.y > Game.Player.Y + (((WINDOW_HEIGHT / 2) + 120) * 0x200) || this.y < Game.Player.Y - (((WINDOW_HEIGHT / 2) + 120) * 0x200))
		return;

	switch (this.act_no)
	{
		case 0:
			this.tgt_x = this.x;
			this.act_no = 1;
			goto case 1;
case 1:
			this.ani_no = 0;
			this.xm = 0;

			if (this.act_wait < 5)
			{
				++this.act_wait;
			}
			else
			{
				if (this.x - (192 * 0x200) < Game.Player.X && this.x + (192 * 0x200) > Game.Player.X && this.y - (160 * 0x200) < Game.Player.Y && this.y + (160 * 0x200) > Game.Player.Y)
				{
					this.act_no = 10;
					this.act_wait = 0;
					this.ani_no = 1;
				}
			}

			break;

		case 10:
			if (++this.act_wait > 3)
			{
				if (++this.count1 == 3)
				{
					PlaySoundObject(30, SOUND_MODE_PLAY);
					this.count1 = 0;
					this.act_no = 25;
					this.act_wait = 0;
					this.ani_no = 2;
					this.ym = -0x600;

					if (this.x < this.tgt_x)
						this.xm = 0x80;
					else
						this.xm = -0x80;
				}
				else
				{
					PlaySoundObject(30, SOUND_MODE_PLAY);
					this.act_no = 20;
					this.ani_no = 2;
					this.ym = -0x200;

					if (this.x < this.tgt_x)
						this.xm = 0x200;
					else
						this.xm = -0x200;
				}
			}

			break;

		case 20:
			++this.act_wait;

			if ((this.flag & 8) != 0)
			{
				PlaySoundObject(23, SOUND_MODE_PLAY);
				this.ani_no = 1;
				this.act_no = 30;
				this.act_wait = 0;
			}

			break;

		case 25:
			if (++this.act_wait == 30 || this.act_wait == 40)
			{
				deg = GetArktan(this.x - Game.Player.X, this.y - Game.Player.Y);
				deg += Random(-6, 6);
				ym = GetSin(deg) * 3;
				xm = GetCos(deg) * 3;

				SetNpChar(174, this.x, this.y, xm, ym, 0, null, 0x100);

				PlaySoundObject(39, SOUND_MODE_PLAY);
				this.ani_no = 3;

				gCurlyShoot_wait = Random(80, 100);
				gCurlyShoot_x = this.x;
				gCurlyShoot_y = this.y;
			}

			if (this.act_wait == 35 || this.act_wait == 45)
				this.ani_no = 2;

			if ((this.flag & 8) != 0)
			{
				PlaySoundObject(23, SOUND_MODE_PLAY);
				this.ani_no = 1;
				this.act_no = 30;
				this.act_wait = 0;
			}

			break;

		case 30:
			this.xm = 7 * this.xm / 8;

			if (++this.act_wait > 3)
			{
				this.ani_no = 0;
				this.act_no = 1;
				this.act_wait = 0;
			}

			break;
	}

	this.ym += 51;

	if (Game.Player.X < this.x)
		this.direct = 0;
	else
		this.direct = 2;

	if (this.ym > 0x5FF)
		this.ym = 0x5FF;
	if (this.ym < -0x5FF)
		this.ym = 0x5FF;

	this.x += this.xm;
	this.y += this.ym;

	if (this.direct == 0)
		this.rect = Frames173_rcLeft[this.ani_no];
	else
		this.rect = Frames173_rcRight[this.ani_no];

	if (this.life <= 985)
	{
		SetDestroyNpChar(this.x, this.y, 0, 2);
		this.code_char = 154;
		this.act_no = 0;
	}
}
private void Act174()
{
	bool bHit;

	switch (this.act_no)
	{
		case 0:
			if (this.direct == 2)
				this.act_no = 2;
			goto case 1;
case 1:
			this.x += this.xm;
			this.y += this.ym;

			bHit = false;

			if ((this.flag & 1) != 0)
			{
				bHit = true;
				this.xm = 0x200;
			}

			if ((this.flag & 4) != 0)
			{
				bHit = true;
				this.xm = -0x200;
			}

			if ((this.flag & 2) != 0)
			{
				bHit = true;
				this.ym = 0x200;
			}

			if ((this.flag & 8) != 0)
			{
				bHit = true;
				this.ym = -0x200;
			}

			if (bHit)
			{
				this.act_no = 2;
				++this.count1;
				PlaySoundObject(31, SOUND_MODE_PLAY);
			}

			break;

		case 2:
			this.ym += 0x40;

			this.x += this.xm;
			this.y += this.ym;

			if ((this.flag & 8) != 0)
			{
				if (++this.count1 > 1)
				{
					SetCaret(this.x, this.y, CARET_PROJECTILE_DISSIPATION, DIR_LEFT);
					Remove();
				}
			}

			break;
	}

	if (this.ym > 0x5FF)
		this.ym = 0x5FF;
	if (this.ym < -0x5FF)
		this.ym = -0x5FF;

	

	if (++this.ani_no > 2)
		this.ani_no = 0;

	this.rect = Frames174_rect_left[this.ani_no];
}
private void Act175()
{
	

	

	if (this.act_no < 3 && this.life < 90)
	{
		LoseNpChar(this, false);
		this.act_no = 10;
		this.ani_no = 1;
		this.bits &= ~NPC_SHOOTABLE;
		this.damage = 0;
	}

	switch (this.act_no)
	{
		case 0:
			this.ani_no = 0;
			this.act_no = 1;
			break;
	}

	if (this.direct == 0)
		this.ym += 0x20;
	else
		this.ym -= 0x20;

	if (this.ym < -0x5FF)
		this.ym = -0x5FF;
	if (this.ym > 0x5FF)
		this.ym = 0x5FF;

	this.y += this.ym;

	if (this.direct == 0)
		this.rect = Frames175_rcLeft[this.ani_no];
	else
		this.rect = Frames175_rcRight[this.ani_no];
}
private void Act176()
{
	

	

	if (this.act_no < 3 && this.life < 940)
	{
		LoseNpChar(this, false);
		this.act_no = 10;
		this.ani_no = 2;
		this.bits &= ~NPC_SHOOTABLE;
		this.damage = 0;
	}

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.ani_no = 0;
			this.ani_wait = 0;
			goto case 1;
case 1:
			if (this.direct == 0)
			{
				if (this.x < Game.Player.X + (160 * 0x200) && this.x > Game.Player.X - (160 * 0x200) && this.y < Game.Player.Y + (160 * 0x200) && this.y > Game.Player.Y - (16 * 0x200))
					++this.count1;
			}
			else
			{
				if (this.x < Game.Player.X + (160 * 0x200) && this.x > Game.Player.X - (160 * 0x200) && this.y < Game.Player.Y + (16 * 0x200) && this.y > Game.Player.Y - (160 * 0x200))
					++this.count1;
			}

			if (this.count1 > 10)
			{
				this.act_no = 2;
				this.act_wait = 0;
			}

			break;

		case 2:
			if (++this.ani_wait > 3)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 1)
				this.ani_no = 0;

			if (++this.act_wait > 10)
			{
				if (++this.count2 > 2)
				{
					this.count2 = 0;
					this.count1 = -90;
				}
				else
				{
					this.count1 = -10;
				}

				if (this.direct == 0)
					SetNpChar(177, this.x, this.y - (8 * 0x200), 0, 0, 0, null, 0x100);
				else
					SetNpChar(177, this.x, this.y + (8 * 0x200), 0, 0, 2, null, 0x100);

				PlaySoundObject(39, SOUND_MODE_PLAY);

				this.act_no = 0;
				this.ani_no = 0;

				gCurlyShoot_wait = Random(80, 100);
				gCurlyShoot_x = this.x;
				gCurlyShoot_y = this.y;
			}

			break;
	}

	if (this.direct == 0)
		this.rect = Frames176_rcLeft[this.ani_no];
	else
		this.rect = Frames176_rcRight[this.ani_no];
}
private void Act177()
{
	

	if ((this.flag & 0xFF) != 0)
	{
		SetCaret(this.x, this.y, CARET_SHOOT, DIR_LEFT);
		Remove();
		return;
	}

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;

			if (this.direct == 0)
				this.ym = -0x600;
			else
				this.ym = 0x600;
			goto case 1;
case 1:
			if (this.y < Game.Player.Y + (16 * 0x200) && this.y > Game.Player.Y - (16 * 0x200))
			{
				this.act_no = 10;

				this.tgt_x = this.x;
				this.tgt_y = this.y;

				if (this.x > Game.Player.X)
					this.direct = 0;
				else
					this.direct = 2;

				this.xm = ((Random(0, 1) * 0x200) - 0x100) * 2;
				this.ym = ((Random(0, 1) * 0x200) - 0x100) * 2;
			}

			break;

		case 10:
			if (this.x < this.tgt_x)
				this.xm += 0x20;
			else
				this.xm -= 0x20;

			if (this.y < this.tgt_y)
				this.ym += 0x20;
			else
				this.ym -= 0x20;

			if (++this.act_wait > 300)
			{
				SetCaret(this.x, this.y, CARET_SHOOT, DIR_LEFT);
				Remove();
				return;
			}

			if (this.direct == 0)
				this.tgt_x -= 1 * 0x200;
			else
				this.tgt_x += 1 * 0x200;

			break;
	}

	if (this.xm > 0x400)
		this.xm = 0x400;
	if (this.xm < -0x400)
		this.xm = -0x400;

	if (this.ym > 0x400)
		this.ym = 0x400;
	if (this.ym < -0x400)
		this.ym = -0x400;

	this.x += this.xm;
	this.y += this.ym;

	if (++this.ani_wait > 6)
	{
		this.ani_wait = 0;
		++this.ani_no;
	}

	if (this.ani_no > 1)
		this.ani_no = 0;

	this.rect = Frames177_rc[this.ani_no];
}
private void Act178()
{
	if ((this.flag & 0xFF) != 0)
	{
		SetCaret(this.x, this.y, CARET_PROJECTILE_DISSIPATION, DIR_LEFT);
		Remove();
	}

	if ((this.flag & 0x100) != 0)
	{
		this.y += this.ym / 2;
		this.x += this.xm / 2;
	}
	else
	{
		this.y += this.ym;
		this.x += this.xm;
	}

	

	if (++this.ani_wait > 1)
	{
		this.ani_wait = 0;
		++this.ani_no;
	}

	if (this.ani_no > 2)
		this.ani_no = 0;

	this.rect = Frames178_rect_left[this.ani_no];

	if (++this.count1 > 150)
	{
		VanishNpChar(this);
		SetCaret(this.x, this.y, CARET_PROJECTILE_DISSIPATION, DIR_LEFT);
	}
}
private void Act179()
{
	if ((this.flag & 0xFF) != 0)
	{
		Remove();
		SetCaret(this.x, this.y, CARET_PROJECTILE_DISSIPATION, DIR_LEFT);
	}

	this.xm -= 0x20;
	this.ym = 0;

	if (this.xm < -0x400)
		this.xm = -0x400;

	this.y += this.ym;
	this.x += this.xm;

	

	if (++this.ani_wait > 1)
	{
		this.ani_wait = 0;
		++this.ani_no;
	}

	if (this.ani_no > 2)
		this.ani_no = 0;

	this.rect = Frames179_rect_left[this.ani_no];

	if (++this.count1 > 300)
	{
		VanishNpChar(this);
		SetCaret(this.x, this.y, CARET_PROJECTILE_DISSIPATION, DIR_LEFT);
	}
}
private void Act180()
{
	int xx, yy;

	

	

	if (this.y < Game.Player.Y - (10 * 0x10 * 0x200))
	{
		if (this.y < 16 * 0x10 * 0x200)
		{
			this.tgt_x = 320 * 0x10 * 0x200;
			this.tgt_y = this.y;
		}
		else
		{
			this.tgt_x = 0;
			this.tgt_y = this.y;
		}
	}
	else
	{
		if (gCurlyShoot_wait != 0)
		{
			this.tgt_x = gCurlyShoot_x;
			this.tgt_y = gCurlyShoot_y;
		}
		else
		{
			this.tgt_x = Game.Player.X;
			this.tgt_y = Game.Player.Y;
		}
	}

	if (this.xm < 0 && (this.flag & 1) != 0)
		this.xm = 0;
	if (this.xm > 0 && (this.flag & 4) != 0)
		this.xm = 0;

	switch (this.act_no)
	{
		case 20:
			this.x = Game.Player.X;
			this.y = Game.Player.Y;
			this.act_no = 100;
			this.ani_no = 0;
			SetNpChar(183, 0, 0, 0, 0, 0, this, 0x100);

			if (GetNPCFlag(563))
				SetNpChar(182, 0, 0, 0, 0, 0, this, 0x100);
			else
				SetNpChar(181, 0, 0, 0, 0, 0, this, 0x100);

			break;

		case 40:
			this.act_no = 41;
			this.act_wait = 0;
			this.ani_no = 10;
			goto case 41;
case 41:
			if (++this.act_wait == 750)
			{
				this.bits &= ~NPC_INTERACTABLE;
				this.ani_no = 0;
			}

			if (this.act_wait > 1000)
			{
				this.act_no = 100;
				this.ani_no = 0;
				SetNpChar(183, 0, 0, 0, 0, 0, this, 0x100);

				if (GetNPCFlag(563))
					SetNpChar(182, 0, 0, 0, 0, 0, this, 0x100);
				else
					SetNpChar(181, 0, 0, 0, 0, 0, this, 0x100);
			}

			break;

		case 100:
			this.ani_no = 0;
			this.xm = (this.xm * 7) / 8;
			this.count1 = 0;

			if (this.x > this.tgt_x + (16 * 0x200))
			{
				this.act_no = 200;
				this.ani_no = 1;
				this.direct = 0;
				this.act_wait = Random(20, 60);
			}
			else if (this.x < this.tgt_x - (16 * 0x200))
			{
				this.act_no = 300;
				this.ani_no = 1;
				this.direct = 2;
				this.act_wait = Random(20, 60);
			}

			break;

		case 200:
			this.xm -= 0x20;
			this.direct = 0;

			if ((this.flag & 1) != 0)
				++this.count1;
			else
				this.count1 = 0;

			break;

		case 210:
			this.xm -= 0x20;
			this.direct = 0;

			if ((this.flag & 8) != 0)
				this.act_no = 100;

			break;

		case 300:
			this.xm += 0x20;
			this.direct = 2;

			if ((this.flag & 4) != 0)
				++this.count1;
			else
				this.count1 = 0;

			break;

		case 310:
			this.xm += 0x20;
			this.direct = 2;

			if ((this.flag & 8) != 0)
				this.act_no = 100;

			break;
	}

	if (gCurlyShoot_wait != 0)
		--gCurlyShoot_wait;

	if (gCurlyShoot_wait == 70)
		this.count2 = 10;

	if (gCurlyShoot_wait == 60 && (this.flag & 8) != 0 && Random(0, 2)!=0)
	{
		this.count1 = 0;
		this.ym = -0x600;
		this.ani_no = 1;
		PlaySoundObject(15, SOUND_MODE_PLAY);

		if (this.x > this.tgt_x)
			this.act_no = 210;
		else
			this.act_no = 310;
	}

	xx = this.x - this.tgt_x;
	yy = this.y - this.tgt_y;

	if (xx < 0)
		xx *= -1;

	if (this.act_no == 100)
	{
		if (xx + (2 * 0x200) < yy)
			this.ani_no = 5;
		else
			this.ani_no = 0;
	}

	if (this.act_no == 210 || this.act_no == 310)
	{
		if (xx + (2 * 0x200) < yy)
			this.ani_no = 6;
		else
			this.ani_no = 1;
	}

	if (this.act_no == 200 || this.act_no == 300)
	{
		++this.ani_wait;

		if (xx + (2 * 0x200) < yy)
			this.ani_no = 6 + (this.ani_wait / 4 % 4);
		else
			this.ani_no = 1 + (this.ani_wait / 4 % 4);

		if (this.act_wait!=0)
		{
			--this.act_wait;

#if FIX_BUGS
			
			if ((this.flag & 8) != 0 && this.count1 > 10)
#else
			if (this.flag!=0 && true && this.count1 > 10)
#endif
			{
				this.count1 = 0;
				this.ym = -0x600;
				this.act_no += 10;
				this.ani_no = 1;
				PlaySoundObject(15, SOUND_MODE_PLAY);
			}
		}
		else
		{
			this.act_no = 100;
			this.ani_no = 0;
		}
	}

	if (this.act_no >= 100 && this.act_no < 500)
	{
		if (this.x < Game.Player.X - (80 * 0x200) || this.x > Game.Player.X + (80 * 0x200))
		{
#if FIX_BUGS
			if ((this.flag & 5) != 0)
#else
			if (this.flag!=0 && true)
#endif
				this.ym += 0x200 / 32;
			else
				this.ym += 0x200 / 10;
		}
		else
		{
			this.ym += 0x200 / 10;
		}
	}

	if (this.xm > 0x300)
		this.xm = 0x300;
	if (this.xm < -0x300)
		this.xm = -0x300;

	if (this.ym > 0x5FF)
		this.ym = 0x5FF;

	this.x += this.xm;
	this.y += this.ym;

	if (this.act_no >= 100 && !((this.flag & 8) != 0))
	{
		switch (this.ani_no)
		{
			case 1000:
				break;

			default:
				if (xx + (2 * 0x200) < yy)
					this.ani_no = 6;
				else
					this.ani_no = 1;

				break;
		}
	}

	if (this.direct == 0)
		this.rect = Frames180_rcLeft[this.ani_no];
	else
		this.rect = Frames180_rcRight[this.ani_no];
}
private void Act181()
{
	

	

	if (this.pNpc == null)
		return;

	if (this.pNpc.ani_no < 5)
	{
		if (this.pNpc.direct == 0)
		{
			this.direct = 0;
			this.x = this.pNpc.x - (8 * 0x200);
		}
		else
		{
			this.direct = 2;
			this.x = this.pNpc.x + (8 * 0x200);
		}

		this.y = this.pNpc.y;
		this.ani_no = 0;
	}
	else
	{
		if (this.pNpc.direct == 0)
		{
			this.direct = 0;
			this.x = this.pNpc.x;
		}
		else
		{
			this.direct = 2;
			this.x = this.pNpc.x;
		}

		this.y = this.pNpc.y - (10 * 0x200);
		this.ani_no = 1;
	}

	if (this.pNpc.ani_no == 1 || this.pNpc.ani_no == 3 || this.pNpc.ani_no == 6 || this.pNpc.ani_no == 8)
		this.y -= 1 * 0x200;

	switch (this.act_no)
	{
		case 0:
			if (this.pNpc.count2 == 10)
			{
				this.pNpc.count2 = 0;
				this.act_no = 10;
				this.act_wait = 0;
			}

			break;

		case 10:
			if (++this.act_wait % 6 == 1)
			{
				if (this.ani_no == 0)
				{
					if (this.direct == 0)
					{
						SetBullet(12, this.x - (4 * 0x200), this.y + (3 * 0x200), 0);
						SetCaret(this.x - (4 * 0x200), this.y + (3 * 0x200), CARET_SHOOT, DIR_LEFT);
					}
					else
					{
						SetBullet(12, this.x + (4 * 0x200), this.y + (3 * 0x200), 2);
						SetCaret(this.x + (4 * 0x200), this.y + (3 * 0x200), CARET_SHOOT, DIR_LEFT);
					}
				}
				else
				{
					if (this.direct == 0)
					{
						SetBullet(12, this.x - (2 * 0x200), this.y - (4 * 0x200), 1);
						SetCaret(this.x - (2 * 0x200), this.y - (4 * 0x200), CARET_SHOOT, DIR_LEFT);
					}
					else
					{
						SetBullet(12, this.x + (2 * 0x200), this.y - (4 * 0x200), 1);
						SetCaret(this.x + (2 * 0x200), this.y - (4 * 0x200), CARET_SHOOT, DIR_LEFT);
					}
				}
			}

			if (this.act_wait == 60)
				this.act_no = 0;

			break;
	}

	if (this.direct == 0)
		this.rect = Frames181_rcLeft[this.ani_no];
	else
		this.rect = Frames181_rcRight[this.ani_no];
}
private void Act182()
{
	

	

	if (this.pNpc == null)
		return;

	if (this.pNpc.ani_no < 5)
	{
		if (this.pNpc.direct == 0)
		{
			this.direct = 0;
			this.x = this.pNpc.x - (8 * 0x200);
		}
		else
		{
			this.direct = 2;
			this.x = this.pNpc.x + (8 * 0x200);
		}

		this.y = this.pNpc.y;
		this.ani_no = 0;
	}
	else
	{
		if (this.pNpc.direct == 0)
		{
			this.direct = 0;
			this.x = this.pNpc.x;
		}
		else
		{
			this.direct = 2;
			this.x = this.pNpc.x;
		}

		this.y = this.pNpc.y - (10 * 0x200);
		this.ani_no = 1;
	}

	if (this.pNpc.ani_no == 1 || this.pNpc.ani_no == 3 || this.pNpc.ani_no == 6 || this.pNpc.ani_no == 8)
		this.y -= 1 * 0x200;

	switch (this.act_no)
	{
		case 0:
			if (this.pNpc.count2 == 10)
			{
				this.pNpc.count2 = 0;
				this.act_no = 10;
				this.act_wait = 0;
			}

			break;

		case 10:
			if (++this.act_wait % 12 == 1)
			{
				if (this.ani_no == 0)
				{
					if (this.direct == 0)
					{
						SetBullet(6, this.x - (4 * 0x200), this.y + (3 * 0x200), 0);
						SetCaret(this.x - (4 * 0x200), this.y + (3 * 0x200), CARET_SHOOT, DIR_LEFT);
					}
					else
					{
						SetBullet(6, this.x + (4 * 0x200), this.y + (3 * 0x200), 2);
						SetCaret(this.x + (4 * 0x200), this.y + (3 * 0x200), CARET_SHOOT, DIR_LEFT);
					}
				}
				else
				{
					if (this.direct == 0)
					{
						SetBullet(6, this.x - (2 * 0x200), this.y - (4 * 0x200), 1);
						SetCaret(this.x - (2 * 0x200), this.y - (4 * 0x200), CARET_SHOOT, DIR_LEFT);
					}
					else
					{
						SetBullet(6, this.x + (2 * 0x200), this.y - (4 * 0x200), 1);
						SetCaret(this.x + (2 * 0x200), this.y - (4 * 0x200), CARET_SHOOT, DIR_LEFT);
					}
				}
			}

			if (this.act_wait == 60)
				this.act_no = 0;

			break;
	}

	if (this.direct == 0)
		this.rect = Frames182_rcLeft[this.ani_no];
	else
		this.rect = Frames182_rcRight[this.ani_no];
}
private void Act183()
{
	

	if (this.pNpc == null)
		return;

	switch (this.act_no)
	{
		case 0:
			this.x = this.pNpc.x;
			this.y = this.pNpc.y;
			this.act_no = 1;
			break;
	}

	this.x += (this.pNpc.x - this.x) / 2;
	this.y += (this.pNpc.y - this.y) / 2;

	if (++this.ani_wait > 1)
	{
		this.ani_wait = 0;
		++this.ani_no;
	}

	if (this.ani_no > 1)
		this.ani_no = 0;

	if ((this.pNpc.flag & 0x100)!=0)
		this.rect = Frames183_rect[this.ani_no];
	else
		this.rect.right = 0;
}
private void Act184()
{
	int i;

	

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.x += 8 * 0x200;
			this.y += 8 * 0x200;
			break;

		case 10:
			this.act_no = 11;
			this.ani_no = 1;
			this.act_wait = 0;
			this.bits |= NPC_IGNORE_SOLIDITY;
			goto case 11;
case 11:
			switch (this.direct)
			{
				case 0:
					this.x -= 0x80;
					break;

				case 1:
					this.y -= 0x80;
					break;

				case 2:
					this.x += 0x80;
					break;

				case 3:
					this.y += 0x80;
					break;
			}

			if ((++this.act_wait % 8) == 0)
				PlaySoundObject(26, SOUND_MODE_PLAY);

			SetQuake(20);
			break;

		case 20:
			for (i = 0; i < 4; ++i)
				SetNpChar(4, this.x + (Random(-12, 12) * 0x200), this.y + (16 * 0x200), Random(-0x155, 0x155), Random(-0x600, 0), 0, null, 0x100);

			this.act_no = 1;
			break;
	}

	if (++this.ani_wait > 10)
	{
		this.ani_wait = 0;
		++this.ani_no;
	}

	if (this.ani_no > 3)
		this.ani_no = 0;

	this.rect = Frames184_rc[this.ani_no];
}
private void Act185()
{
	Frame rc = new Frame(96, 64, 112, 96);

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.y += 8 * 0x200;
			break;

		case 10:
			this.act_no = 11;
			this.ani_no = 1;
			this.act_wait = 0;
			this.bits |= NPC_IGNORE_SOLIDITY;
			goto case 11;
case 11:
			switch (this.direct)
			{
				case 0:
					this.x -= 0x80;
					break;

				case 1:
					this.y -= 0x80;
					break;

				case 2:
					this.x += 0x80;
					break;

				case 3:
					this.y += 0x80;
					break;
			}

			++this.act_wait;
			break;

		case 20:
			this.y -= 24 * 0x200;
			this.act_no = 1;
			break;
	}

	this.rect = rc;
}
private void Act186()
{
	

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			goto case 1;
case 1:
			break;

		case 10:
			this.act_no = 11;
			this.ani_no = 1;
			this.act_wait = 0;
			this.bits |= NPC_IGNORE_SOLIDITY;
			goto case 11;
case 11:
			switch (this.direct)
			{
				case 0:
					this.x -= 0x80;
					break;

				case 1:
					this.y -= 0x80;
					break;

				case 2:
					this.x += 0x80;
					break;

				case 3:
					this.y += 0x80;
					break;
			}

			++this.act_wait;
			break;
	}

	if (++this.ani_wait > 10)
	{
		this.ani_wait = 0;
		++this.ani_no;
	}

	if (this.ani_no > 3)
		this.ani_no = 0;

	this.rect = Frames186_rc[this.ani_no];
}
private void Act187()
{
	int i;

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.tgt_x = this.x;
			this.tgt_y = this.y;
			this.count1 = 120;
			this.act_wait = Random(0, 50);

			for (i = 0; i < 5; ++i)
				SetNpChar(188, 0, 0, 0, 0, 51 * i, this, 0x100);
			goto case 1;
case 1:
			if (++this.act_wait < 50)
				break;

			this.act_wait = 0;
			this.act_no = 2;
			this.ym = 0x300;
			break;

		case 2:
			this.count1 += 4;

			if (Game.Player.X < this.x)
				this.direct = 0;
			else
				this.direct = 2;

			if (this.tgt_y < this.y)
				this.ym -= 0x10;
			if (this.tgt_y > this.y)
				this.ym += 0x10;

			if (this.ym > 0x355)
				this.ym = 0x355;
			if (this.ym < -0x355)
				this.ym = -0x355;

			break;
	}

	this.x += this.xm;
	this.y += this.ym;

	

	

	if (++this.ani_wait > 2)
	{
		this.ani_wait = 0;
		++this.ani_no;
	}

	if (this.ani_no > 1)
		this.ani_no = 0;

	if (this.direct == 0)
		this.rect = Frames187_rect_left[this.ani_no];
	else
		this.rect = Frames187_rect_right[this.ani_no];
}
private void Act188()
{
	int deg=0;

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.count1 = this.direct;
			goto case 1;
case 1:
			if (this.pNpc.code_char == 187 && (this.pNpc.cond & 0x80)!=0)
			{
				deg = (this.pNpc.count1 + this.count1) % 0x100;
				this.x = this.pNpc.x + (GetSin(deg) * 20);
				this.y = this.pNpc.y + (GetCos(deg) * 0x20);
			}
			else
			{
				this.xm = Random(-0x200, 0x200);
				this.ym = Random(-0x200, 0x200);
				this.act_no = 10;
			}

			break;

		case 10:
			if (Game.Player.X < this.x)
				this.xm -= 0x20;
			else
				this.xm += 0x20;

			if (Game.Player.Y < this.y)
				this.ym -= 0x20;
			else
				this.ym += 0x20;

			if (this.xm > 0x800)
				this.xm = 0x800;
			if (this.xm < -0x800)
				this.xm = -0x800;

			if (this.ym > 0x200)
				this.ym = 0x200;
			if (this.ym < -0x200)
				this.ym = -0x200;

			this.x += this.xm;
			this.y += this.ym;

			break;
	}

	if (Game.Player.X < this.x)
		this.direct = 0;
	else
		this.direct = 2;

	if (++this.ani_wait > 2)
	{
		this.ani_wait = 0;
		++this.ani_no;
	}

	if (this.ani_no > 1)
		this.ani_no = 0;

	

	

	if (this.direct == 0)
		this.rect = Frames188_rect_left[this.ani_no];
	else
		this.rect = Frames188_rect_right[this.ani_no];
}
private void Act189()
{
	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.xm = -0x40;
			goto case 1;
case 1:
			this.y += this.ym;

			if (++this.act_wait > 0x100)
				this.act_no = 10;

			break;

		case 10:
			if (Game.Player.X < this.x)
				this.xm -= 8;
			else
				this.xm += 8;

			if (Game.Player.Y < this.y)
				this.ym -= 8;
			else
				this.ym += 8;

			if (this.xm > 0x400)
				this.xm = 0x400;
			if (this.xm < -0x400)
				this.xm = -0x400;

			if (this.ym > 0x400)
				this.ym = 0x400;
			if (this.ym < -0x400)
				this.ym = -0x400;

			this.x += this.xm;
			this.y += this.ym;

			break;
	}

	if (Game.Player.X < this.x)
		this.direct = 0;
	else
		this.direct = 2;

	if (++this.ani_wait > 2)
	{
		this.ani_wait = 0;
		++this.ani_no;
	}

	if (this.ani_no > 2)
		this.ani_no = 0;

	

	this.rect = Frames189_rect[this.ani_no];
}
private void Act190()
{
	

	int i;

	switch (this.act_no)
	{
		case 0:
			this.ani_no = 0;
			break;

		case 10:
			PlaySoundObject(72, SOUND_MODE_PLAY);

			for (i = 0; i < 8; ++i)
				SetNpChar(4, this.x, this.y + (Random(-8, 8) * 0x200), Random(-8, -2) * 0x200, Random(-3, 3) * 0x200, 0, null, 0x100);

			Remove();
			break;

		case 20:
			if (++this.ani_wait > 10)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 1)
				this.ani_no = 0;

			break;
	}

	this.rect = Frames190_rect[this.ani_no];
}
private void Act191()
{
	switch (this.act_no)
	{
		case 0:
			this.act_no = 10;
			this.tgt_y = this.y;
			this.ym = 0x200;
			goto case 10;
case 10:
			if (this.y < this.tgt_y)
				this.ym += 4;
			else
				this.ym -= 4;

			if (this.ym < -0x100)
				this.ym = -0x100;
			if (this.ym > 0x100)
				this.ym = 0x100;

			this.y += this.ym;
			break;

		case 20:
			this.act_no = 21;
			this.act_wait = 0;
			goto case 21;
case 21:
			if (this.y < this.tgt_y)
				this.ym += 4;
			else
				this.ym -= 4;

			if (this.ym < -0x200)
				this.ym = -0x200;
			if (this.ym > 0x200)
				this.ym = 0x200;

			this.y += this.ym;

			if (++this.act_wait > 1000)
				this.act_no = 22;

			break;

		case 22:
			if (this.y < 0)
				this.ym += 4;
			else
				this.ym -= 4;

			if (this.ym < -0x200)
				this.ym = -0x200;
			if (this.ym > 0x200)
				this.ym = 0x200;

			this.y += this.ym;

			if (this.y < 64 * 0x200 || gSuperYpos != 0)
			{
				this.act_no = 21;
				this.act_wait = 0;
			}
			break;

		case 30:
			if (this.y < 0)
				this.ym += 4;
			else
				this.ym -= 4;

			if (this.ym < -0x200)
				this.ym = -0x200;
			if (this.ym > 0x100)
				this.ym = 0x100;

			this.y += this.ym;
			break;
	}

	gWaterY = this.y;

	this.rect.right = 0;
	this.rect.bottom = 0;
}
private void Act192()
{
	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.view.back = 16 * 0x200;
			this.view.front = 16 * 0x200;
			this.view.top = 8 * 0x200;
			this.view.bottom = 8 * 0x200;
			break;

		case 10:
			this.act_no = 11;
			this.ani_no = 1;
			this.view.top = 16 * 0x200;
			this.view.bottom = 16 * 0x200;
			this.y -= 5 * 0x200;
			break;

		case 20:
			this.act_no = 21;
			this.act_wait = 1;
			this.tgt_x = this.x;
			this.tgt_y = this.y;
			goto case 21;
case 21:
			this.x = this.tgt_x + (Random(-1, 1) * 0x200);
			this.y = this.tgt_y + (Random(-1, 1) * 0x200);

			if (++this.act_wait > 30)
				this.act_no = 30;

			break;

		case 30:
			this.act_no = 31;
			this.act_wait = 1;
			this.xm = -0x800;
			this.x = this.tgt_x;
			this.y = this.tgt_y;
			PlaySoundObject(44, SOUND_MODE_PLAY);
			goto case 31;
case 31:
			this.xm += 0x20;
			this.x += this.xm;
			++this.act_wait;
			this.y = this.tgt_y + (Random(-1, 1) * 0x200);

			if (this.act_wait > 10)
				this.direct = 2;

			if (this.act_wait > 200)
				this.act_no = 40;

			break;

		case 40:
			this.act_no = 41;
			this.act_wait = 2;
			this.direct = 0;
			this.y -= 48 * 0x200;
			this.xm = -0x1000;
			goto case 41;
case 41:
			this.x += this.xm;
			this.y += this.ym;

			this.act_wait += 2;

			if (this.act_wait > 1200)
				Remove();

			break;
	}

	if (this.act_wait % 4 == 0 && this.act_no >= 20)
	{
		PlaySoundObject(34, SOUND_MODE_PLAY);

		if (this.direct == 0)
			SetCaret(this.x + (10 * 0x200), this.y + (10 * 0x200), CARET_EXHAUST, DIR_RIGHT);
		else
			SetCaret(this.x - (10 * 0x200), this.y + (10 * 0x200), CARET_EXHAUST, DIR_LEFT);
	}

	

	

	if (this.direct == 0)
		this.rect = Frames192_rcLeft[this.ani_no];
	else
		this.rect = Frames192_rcRight[this.ani_no];
}
private void Act193()
{
	Frame rc = new Frame(256, 96, 320, 112);

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.y = this.y;	
			this.x += 24 * 0x200;
			break;
	}

	this.rect = rc;
}
private void Act194()
{
	Frame rc = new Frame(192, 120, 224, 128);

	if (this.act_no == 0)
	{
		this.act_no = 1;
		this.y += 4 * 0x200;
	}

	this.rect = rc;
}
private void Act195()
{
	Frame rc = new Frame(112, 64, 128, 80);
	this.rect = rc;
}
private void Act196()
{
	Frame rcLeft = new Frame(112, 64, 144, 80);
	Frame rcRight = new Frame(112, 80, 144, 96);

	this.x -= 6 * 0x200;

	if (this.x <= 19 * 0x10 * 0x200)
		this.x += 22 * 0x10 * 0x200;

	if (this.direct == 0)
		this.rect = rcLeft;
	else
		this.rect = rcRight;
}
private void Act197()
{
	

	switch (this.act_no)
	{
		case 0:
			this.act_no = 10;
			this.ani_wait = 0;
			this.ym = Random(-0x200, 0x200);
			this.xm = 0x800;
			goto case 10;
case 10:
			if (++this.ani_wait > 2)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 1)
				this.ani_no = 0;

			if (this.xm < 0)
			{
				this.damage = 3;
				this.act_no = 20;
			}

			break;

		case 20:
			this.damage = 3;

			if (++this.ani_wait > 0)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 3)
				this.ani_no = 2;

			if (this.x < 48 * 0x200)
			{
				this.destroy_voice = 0;
				LoseNpChar(this, true);
			}

			break;
	}

	if ((this.flag & 2) != 0)
		this.ym = 0x200;
	if ((this.flag & 8) != 0)
		this.ym = -0x200;

	this.xm -= 12;

	this.x += this.xm;
	this.y += this.ym;

	this.rect = Frames197_rc[this.ani_no];
}
private void Act198()
{
	

	switch (this.act_no)
	{
		case 0:
			if (++this.act_wait > 20)
			{
				this.act_no = 1;
				this.xm = 0;
				this.ym = 0;
				this.count1 = 0;
			}

			break;

		case 1:
			this.xm += 0x20;
			break;
	}

	if (++this.ani_wait > 0)
	{
		this.ani_wait = 0;
		++this.ani_no;
	}

	if (this.ani_no > 2)
		this.ani_no = 0;

	this.x += this.xm;
	this.y += this.ym;

	this.rect = Frames198_rcRight[this.ani_no];

	if (++this.count1 > 100)
		Remove();

	if (this.count1 % 4 == 1)
		PlaySoundObject(46, SOUND_MODE_PLAY);
}
private void Act199()
{
	

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.ani_no = Random(0, 2);

			switch (this.direct)
			{
				case 0:
					this.xm = -1;
					break;

				case 1:
					this.ym = -1;
					break;

				case 2:
					this.xm = 1;
					break;

				case 3:
					this.ym = 1;
					break;
			}

			this.xm *= (Random(4, 8) * 0x200) / 2;
			this.ym *= (Random(4, 8) * 0x200) / 2;
			break;
	}

	if (++this.ani_wait > 6)
	{
		this.ani_wait = 0;
		++this.ani_no;
	}

	if (this.ani_no > 4)
	{
		Remove();
	#if true
		return;	
	#endif
	}

	this.x += this.xm;
	this.y += this.ym;

	this.rect = Frames199_rect[this.ani_no];
}
private void Act200()
{
	int deg=0;
	int xm, ym;

	

	

	if (this.act_no < 100 && this.life < 950)
	{
		PlaySoundObject(72, SOUND_MODE_PLAY);
		SetDestroyNpChar(this.x, this.y, this.view.back, 8);
		SetExpObjects(this.x, this.y, this.exp);
		this.act_no = 100;
		this.bits &= ~NPC_SHOOTABLE;
		this.damage = 0;
	}

	switch (this.act_no)
	{
		case 0:
			this.act_no = 10;
			this.count1 = 0;
			goto case 10;
case 10:
			if (++this.ani_wait > 30)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 1)
				this.ani_no = 0;

			if (this.count1!=0)
				--this.count1;

			if (this.count1 == 0 && Game.Player.X > this.x - (112 * 0x200) && Game.Player.X < this.x + (112 * 0x200))
				this.act_no = 20;

			break;

		case 20:
			this.act_no = 21;
			this.act_wait = 0;
			goto case 21;
case 21:
			if (++this.act_wait / 2 % 2 != 0)
				this.ani_no = 2;
			else
				this.ani_no = 3;

			if (this.act_wait > 30)
				this.act_no = 30;

			if (Game.Player.X < this.x)
				this.direct = 0;
			else
				this.direct = 2;

			break;

		case 30:
			this.act_no = 31;
			this.act_wait = 0;
			this.ani_no = 4;
			this.tgt_x = Game.Player.X;
			this.tgt_y = Game.Player.Y;
			goto case 31;
case 31:
			if (++this.act_wait < 40 && this.act_wait % 8 == 1)
			{
				if (this.direct == 0)
					deg = GetArktan(this.x - (14 * 0x200) - this.tgt_x, this.y - this.tgt_y);
				else
					deg = GetArktan(this.x + (14 * 0x200) - this.tgt_x, this.y - this.tgt_y);

				deg += Random(-6, 6);

				ym = GetSin(deg) * 3;
				xm = GetCos(deg) * 3;

				if (this.direct == 0)
					SetNpChar(202, this.x - (14 * 0x200), this.y, xm, ym, 0, null, 0x100);
				else
					SetNpChar(202, this.x + (14 * 0x200), this.y, xm, ym, 0, null, 0x100);

				if (!Game.Captured)
					PlaySoundObject(33, SOUND_MODE_PLAY);
			}

			if (this.act_wait > 60)
			{
				this.act_no = 10;
				this.count1 = Random(100, 200);
				this.ani_wait = 0;
			}

			break;

		case 100:
			this.ani_no = 5;
			break;
	}

	if (this.direct == 0)
		this.rect = Frames200_rcLeft[this.ani_no];
	else
		this.rect = Frames200_rcRight[this.ani_no];
}
private void Act201()
{
	

	

	if (this.direct == 0)
		this.rect = Frames201_rcLeft[this.ani_no];
	else
		this.rect = Frames201_rcRight[this.ani_no];
}
private void Act202()
{
	if ((this.flag & 0xFF) != 0)
	{
		Remove();
		SetCaret(this.x, this.y, CARET_PROJECTILE_DISSIPATION, DIR_LEFT);
	}

	this.y += this.ym;
	this.x += this.xm;

	

	if (++this.ani_wait > 1)
	{
		this.ani_wait = 0;
		++this.ani_no;
	}

	if (this.ani_no > 2)
		this.ani_no = 0;

	this.rect = Frames202_rect_left[this.ani_no];

	if (++this.count1 > 300)
	{
		Remove();
		SetCaret(this.x, this.y, CARET_PROJECTILE_DISSIPATION, DIR_LEFT);
	}
}
private void Act203()
{
	

	

	switch (this.act_no)
	{
		case 0:
			this.y += 3 * 0x200;
			this.act_no = 1;
			goto case 1;
case 1:
			if (this.x > Game.Player.X)
				this.direct = 0;
			else
				this.direct = 2;

			if (this.act_wait >= 8 && this.x - (112 * 0x200) < Game.Player.X && this.x + (112 * 0x200) > Game.Player.X && this.y - (80 * 0x200) < Game.Player.Y && this.y + (80 * 0x200) > Game.Player.Y)
			{
				this.ani_no = 1;
			}
			else
			{
				if (this.act_wait < 8)
					++this.act_wait;

				this.ani_no = 0;
			}

			if (this.shock != 0)
			{
				this.act_no = 2;
				this.ani_no = 0;
				this.act_wait = 0;
			}

			if (this.act_wait >= 8 && this.x - (48 * 0x200) < Game.Player.X && this.x + (48 * 0x200) > Game.Player.X && this.y - (80 * 0x200) < Game.Player.Y && this.y + (48 * 0x200) > Game.Player.Y)
			{
				this.act_no = 2;
				this.ani_no = 0;
				this.act_wait = 0;
			}

			break;

		case 2:
			if (++this.act_wait > 8)
			{
				this.act_no = 3;
				this.ani_no = 2;
				this.ym = -0x5FF;

				if (!Game.Captured)
					PlaySoundObject(30, SOUND_MODE_PLAY);

				if (this.direct == 0)
					this.xm = -0x100;
				else
					this.xm = 0x100;
			}

			break;

		case 3:
			if ((this.flag & 8) != 0)
			{
				this.xm = 0;
				this.act_wait = 0;
				this.ani_no = 0;
				this.act_no = 1;

				if (!Game.Captured)
					PlaySoundObject(23, SOUND_MODE_PLAY);
			}

			break;
	}

	this.ym += 0x40;
	if (this.ym > 0x5FF)
		this.ym = 0x5FF;

	this.x += this.xm;
	this.y += this.ym;

	if (this.direct == 0)
		this.rect = Frames203_rcLeft[this.ani_no];
	else
		this.rect = Frames203_rcRight[this.ani_no];
}
private void Act204()
{
	

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.tgt_x = this.x;
			goto case 1;
case 1:
			if (Game.Player.X > this.x - (12 * 0x200) && Game.Player.X < this.x + (12 * 0x200) && Game.Player.Y > this.y)
				this.act_no = 2;

			break;

		case 2:
			if (++this.act_wait / 6 % 2 != 0)
				this.x = this.tgt_x - (1 * 0x200);
			else
				this.x = this.tgt_x;

			if (this.act_wait > 30)
			{
				this.act_no = 3;
				this.ani_no = 1;
			}

			break;

		case 3:
			this.ym += 0x20;

			if ((this.flag & 0xFF) != 0)
			{
				if (!Game.Captured)
					PlaySoundObject(12, SOUND_MODE_PLAY);

				SetDestroyNpChar(this.x, this.y, this.view.back, 4);
				Remove();
				return;
			}

			break;
	}

	if (this.ym > 0xC00)
		this.ym = 0xC00;

	this.y += this.ym;

	this.rect = Frames204_rc[this.ani_no];
}
private void Act205()
{
	

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.tgt_x = this.x;
			this.y += 4 * 0x200;
			goto case 1;
case 1:
			if (Game.Player.X > this.x - (12 * 0x200) && Game.Player.X < this.x + (12 * 0x200) && Game.Player.Y > this.y)
				this.act_no = 2;

			break;

		case 2:
			if (++this.act_wait / 6 % 2 != 0)
				this.x = this.tgt_x - (1 * 0x200);
			else
				this.x = this.tgt_x;

			if (this.act_wait > 30)
			{
				this.act_no = 3;
				this.ani_no = 1;
				this.act_wait = 0;
			}

			break;

		case 3:
			this.ym += 0x20;

			if (Game.Player.Y > this.y)
			{
				this.bits &= ~NPC_SOLID_HARD;
				this.damage = 0x7F;
			}
			else
			{
				this.bits |= NPC_SOLID_HARD;
				this.damage = 0;
			}

			if (++this.act_wait > 8 && (this.flag & 0xFF) != 0)
			{
				this.bits |= NPC_SOLID_HARD;
				this.act_no = 4;
				this.act_wait = 0;
				this.ym = 0;
				this.damage = 0;
				PlaySoundObject(12, SOUND_MODE_PLAY);
				SetDestroyNpChar(this.x, this.y, this.view.back, 4);
				SetBullet(24, this.x, this.y, 0);
				return;
			}

			break;

		case 4:
			if (++this.act_wait > 4)
			{
				this.act_no = 5;
				this.bits |= NPC_SHOOTABLE;
			}

			break;
	}

	if (this.ym > 0xC00)
		this.ym = 0xC00;

	this.y += this.ym;

	this.rect = Frames205_rc[this.ani_no];
}
private void Act206()
{
	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.tgt_x = this.x;
			this.tgt_y = this.y;
			this.count1 = 120;
			this.act_wait = Random(0, 50);
			goto case 1;
case 1:
			if (++this.act_wait < 50)
				break;

			this.act_wait = 0;
			this.act_no = 2;
			this.ym = 0x300;
			break;

		case 2:
			if (Game.Player.X > this.x - (80 * 0x200) && Game.Player.X < this.x + (80 * 0x200))
			{
				this.act_wait = 0;
				this.act_no = 3;
			}

			if (this.shock != 0)
			{
				this.act_wait = 0;
				this.act_no = 3;
			}

			break;

		case 3:
			switch (this.act_wait)
			{
				
				
				case 60 * 0:
					SetNpChar(207, this.x + (16 * 0x200), this.y + (4 * 0x200), 0, 0, 0, null, 0x100);
					break;

				case 60 * 1:
					SetNpChar(207, this.x + (16 * 0x200), this.y + (4 * 0x200), 0, 0, 1, null, 0x100);
					break;

				case 60 * 2:
					SetNpChar(207, this.x + (16 * 0x200), this.y + (4 * 0x200), 0, 0, 2, null, 0x100);
					break;

				case 60 * 3:
					SetNpChar(207, this.x + (16 * 0x200), this.y + (4 * 0x200), 0, 0, 3, null, 0x100);
					break;

				case 60 * 4:
					SetNpChar(207, this.x + (16 * 0x200), this.y + (4 * 0x200), 0, 0, 4, null, 0x100);
					break;

				case 60 * 5:
					this.hit.back = 128 * 0x200;
					this.hit.front = 128 * 0x200;
					this.hit.top = 100 * 0x200;
					this.hit.bottom = 100 * 0x200;
					this.damage = 30;
					PlaySoundObject(35, SOUND_MODE_PLAY);
					SetDestroyNpChar(this.x, this.y, 0x10000, 100);
					SetQuake(20);
					this.cond |= 8;
					break;
			}

			++this.act_wait;
			break;
	}

	if (this.act_no > 1)
	{
		if (this.tgt_y < this.y)
			this.ym -= 0x10;
		if (this.tgt_y > this.y)
			this.ym += 0x10;

		if (this.ym > 0x100)
			this.ym = 0x100;
		if (this.ym < -0x100)
			this.ym = -0x100;
	}

	this.x += this.xm;
	this.y += this.ym;

	

	if (++this.ani_wait > 4)
	{
		this.ani_wait = 0;
		++this.ani_no;
	}

	if (this.ani_no > 2)
		this.ani_no = 0;

	this.rect = Frames206_rect_left[this.ani_no];
}
private void Act207()
{
	

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.ani_no = this.direct;
			PlaySoundObject(43, SOUND_MODE_PLAY);
			goto case 1;
case 1:
			this.x += 1 * 0x200;

			if (++this.act_wait > 8)
			{
				this.act_wait = 0;
				this.act_no = 2;
			}

			break;

		case 2:
			if (++this.act_wait > 30)
			{
				Remove();
				return;
			}

			break;
	}

	this.rect = Frames207_rc[this.ani_no];
}
private void Act208()
{
	

	

	switch (this.act_no)
	{
		case 0:
			if (Game.Player.X < this.x + (16 * 0x200) && Game.Player.X > this.x - (16 * 0x200))
			{
				this.bits |= NPC_SHOOTABLE;
				this.ym = -0x200;
				this.tgt_x = this.x;
				this.tgt_y = this.y;
				this.act_no = 1;
				this.act_wait = 0;
				this.count1 = this.direct;
				this.count2 = 0;
				this.damage = 6;

				if (this.direct == 0)
				{
					this.x = Game.Player.X + (256 * 0x200);
					this.xm = -0x2FF;
				}
				else
				{
					this.x = Game.Player.X - (256 * 0x200);
					this.xm = 0x2FF;
				}

				return;
			}

			this.rect.right = 0;
			this.damage = 0;
			this.xm = 0;
			this.ym = 0;
			this.bits &= ~NPC_SHOOTABLE;
			return;

		case 1:
			if (this.x > Game.Player.X)
			{
				this.direct = 0;
				this.xm -= 0x10;
			}
			else
			{
				this.direct = 2;
				this.xm += 0x10;
			}

			if ((this.flag & 1) != 0)
				this.xm = 0x200;
			if ((this.flag & 4) != 0)
				this.xm = -0x200;

			if (this.y < this.tgt_y)
				this.ym += 8;
			else
				this.ym -= 8;

			if (this.xm > 0x2FF)
				this.xm = 0x2FF;
			if (this.xm < -0x2FF)
				this.xm = -0x2FF;

			if (this.ym > 0x200)
				this.ym = 0x200;
			if (this.ym < -0x200)
				this.ym = -0x200;

			if (this.shock != 0)
			{
				this.x += this.xm / 2;
				this.y += this.ym / 2;
			}
			else
			{
				this.x += this.xm;
				this.y += this.ym;
			}

			if (Game.Player.X > this.x + (400 * 0x200) || Game.Player.X < this.x - (400 * 0x200))
			{
				this.act_no = 0;
				this.xm = 0;
				this.direct = this.count1;
				this.x = this.tgt_x;
				this.rect.right = 0;
				this.damage = 0;
				return;
			}

			break;
	}

	if (this.act_no != 0)
	{
		if (this.act_wait < 150)
			++this.act_wait;

		if (this.act_wait == 150)
		{
			if (++this.count2 % 8 == 0 && this.x < Game.Player.X + (160 * 0x200) && this.x > Game.Player.X - (160 * 0x200))
			{
				int deg=0;
				int xm;
				int ym;

				deg = GetArktan(this.x - Game.Player.X, this.y - Game.Player.Y);
				deg += Random(-6, 6);
				ym = GetSin(deg) * 3;
				xm = GetCos(deg) * 3;
				SetNpChar(209, this.x, this.y, xm, ym, 0, null, 0x100);
				PlaySoundObject(39, SOUND_MODE_PLAY);
			}

			if (this.count2 > 16)
			{
				this.act_wait = 0;
				this.count2 = 0;
			}
		}
	}

	if (++this.ani_wait > 1)
	{
		this.ani_wait = 0;
		++this.ani_no;
	}

	if (this.ani_no > 1)
		this.ani_no = 0;

	if (this.act_wait > 120 && this.act_wait / 2 % 2 == 1 && this.ani_no == 1)
		this.ani_no = 2;

	if (this.direct == 0)
		this.rect = Frames208_rcLeft[this.ani_no];
	else
		this.rect = Frames208_rcRight[this.ani_no];
}
private void Act209()
{
	if ((this.flag & 0xFF) != 0)
	{
		Remove();
		SetCaret(this.x, this.y, CARET_PROJECTILE_DISSIPATION, DIR_LEFT);
	}

	this.y += this.ym;
	this.x += this.xm;

	

	if (++this.ani_wait > 2)
	{
		this.ani_wait = 0;
		++this.ani_no;
	}

	if (this.ani_no > 3)
		this.ani_no = 0;

	this.rect = Frames209_rect_left[this.ani_no];

	if (++this.count1 > 300)
	{
		Remove();
		SetCaret(this.x, this.y, CARET_PROJECTILE_DISSIPATION, DIR_LEFT);
	}
}
private void Act210()
{
	

	

	switch (this.act_no)
	{
		case 0:
			if (Game.Player.X < this.x + (16 * 0x200) && Game.Player.X > this.x - (16 * 0x200))
			{
				this.bits |= NPC_SHOOTABLE;
				this.ym = -0x200;
				this.tgt_y = this.y;
				this.act_no = 1;
				this.damage = 2;

				if (this.direct == 0)
				{
					this.x = Game.Player.X + (256 * 0x200);
					this.xm = -0x2FF;
				}
				else
				{
					this.x = Game.Player.X - (256 * 0x200);
					this.xm = 0x2FF;
				}
			}
			else
			{
				this.bits &= ~NPC_SHOOTABLE;
				this.rect.right = 0;
				this.damage = 0;
				this.xm = 0;
				this.ym = 0;
				return;
			}

			break;

		case 1:
			if (this.x > Game.Player.X)
			{
				this.direct = 0;
				this.xm -= 0x10;
			}
			else
			{
				this.direct = 2;
				this.xm += 0x10;
			}

			if (this.xm > 0x2FF)
				this.xm = 0x2FF;
			if (this.xm < -0x2FF)
				this.xm = -0x2FF;

			if (this.y < this.tgt_y)
				this.ym += 8;
			else
				this.ym -= 8;

			if (this.ym > 0x200)
				this.ym = 0x200;
			if (this.ym < -0x200)
				this.ym = -0x200;

			if (this.shock != 0)
			{
				this.x += this.xm / 2;
				this.y += this.ym / 2;
			}
			else
			{
				this.x += this.xm;
				this.y += this.ym;
			}

			break;
	}

	if (++this.ani_wait > 1)
	{
		this.ani_wait = 0;
		++this.ani_no;
	}

	if (this.ani_no > 1)
		this.ani_no = 0;

	if (this.direct == 0)
		this.rect = Frames210_rcLeft[this.ani_no];
	else
		this.rect = Frames210_rcRight[this.ani_no];
}
private void Act211()
{
	

	this.rect = Frames211_rects[this.code_event];
}
private void Act212()
{
	

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.y -= 4 * 0x200;
			goto case 1;
case 1:
			if (++this.ani_wait > 30)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 1)
				this.ani_no = 0;

			break;

		case 10:
			this.act_no = 11;
			this.ani_no = 2;
			this.ani_wait = 0;
			this.tgt_y = this.y - (16 * 0x200);
			this.tgt_x = this.x - (6 * 0x200);
			this.ym = 0;
			this.bits |= NPC_IGNORE_SOLIDITY;
			goto case 11;
case 11:
			if (this.x < this.tgt_x)
				this.xm += 8;
			else
				this.xm -= 8;

			if (this.y < this.tgt_y)
				this.ym += 8;
			else
				this.ym -= 8;

			this.x += this.xm;
			this.y += this.ym;

			if (++this.ani_wait > 5)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 3)
				this.ani_no = 2;

			break;

		case 20:
			this.act_no = 21;
			this.bits |= NPC_IGNORE_SOLIDITY;
			goto case 21;
case 21:
			if (this.y < this.tgt_y)
				this.ym += 0x10;
			else
				this.ym -= 0x10;

			this.xm += 0x20;

			if (this.xm > 0x600)
				this.xm = 0x600;
			if (this.xm < -0x600)
				this.xm = -0x600;

			this.x += this.xm;
			this.y += this.ym;

			if (++this.ani_wait > 2)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 3)
				this.ani_no = 2;

			break;

		case 30:
			this.act_no = 31;
			SetNpChar(297, 0, 0, 0, 0, 0, this, 0x100);
			break;
	}

	this.rect = Frames212_rcRight[this.ani_no];

	
	if ((Game.Equipment & EQUIP_MIMIGA_MASK)!=0)
	{
		if (this.ani_no > 1)
		{
			this.rect.top += 40;
			this.rect.bottom += 40;
		}
	}
}
private void Act213()
{
	

	switch (this.act_no)
	{
		case 0:
			this.ani_no = 0;
			this.tgt_x = this.x;
			this.tgt_y = this.y;
			goto case 1;
case 1:
			if (Game.Player.Y > this.y - (8 * 0x200) && Game.Player.Y < this.y + (8 * 0x200))
			{
				if (this.direct == 0)
					this.y -= 240 * 0x200;
				else
					this.y += 240 * 0x200;

				this.act_no = 10;
				this.act_wait = 0;
				this.ani_no = 1;
				this.ym = 0;
				this.bits |= NPC_SHOOTABLE;
			}

			break;

		case 10:
			if (++this.ani_wait > 2)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 3)
				this.ani_no = 1;

			if (++this.act_wait > 200)
			{
				this.act_no = 20;
				this.act_wait = 0;
				this.ani_no = 4;
			}

			break;

		case 20:
			if (++this.ani_wait > 2)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 6)
				this.ani_no = 4;

			if (++this.act_wait > 50)
			{
				this.act_no = 30;
				this.act_wait = 0;
				this.ani_no = 7;
			}

			break;

		case 30:
			if (++this.ani_wait > 2)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 9)
				this.ani_no = 7;

			if (++this.act_wait % 5 == 1)
			{
				SetNpChar(214, this.x, this.y, (Random(2, 12) * 0x200) / 4, Random(-0x200, 0x200), 0, null, 0x100);
				PlaySoundObject(21, SOUND_MODE_PLAY);
			}

			if (this.act_wait > 50)
			{
				this.act_no = 10;
				this.act_wait = 0;
				this.ani_no = 1;
			}

			break;

		case 40:
			if (this.y < this.tgt_y)
				this.ym += 0x40;
			else
				this.ym -= 0x40;

			if (this.ym < -0x400)
				this.ym = -0x400;
			if (this.ym > 0x400)
				this.ym = 0x400;

			if (this.shock != 0)
				this.y += this.ym / 2;
			else
				this.y += this.ym;

			if (++this.ani_wait > 2)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 6)
				this.ani_no = 4;

			if (Game.Player.Y < this.tgt_y + (240 * 0x200) && Game.Player.Y > this.tgt_y - (240 * 0x200))
			{
				this.act_no = 20;
				this.act_wait = 0;
				this.ani_no = 4;
			}

			break;
	}

	if (this.act_no >= 10 && this.act_no <= 30)
	{
		if (this.y < Game.Player.Y)
			this.ym += 25;
		else
			this.ym -= 25;

		if (this.ym < -0x400)
			this.ym = -0x400;
		if (this.ym > 0x400)
			this.ym = 0x400;

		if ((this.flag & 2) != 0)
			this.ym = 0x200;
		if ((this.flag & 8) != 0)
			this.ym = -0x200;

		if (this.shock != 0)
			this.y += this.ym / 2;
		else
			this.y += this.ym;

		if (Game.Player.Y > this.tgt_y + (240 * 0x200) || Game.Player.Y < this.tgt_y - (240 * 0x200))
			this.act_no = 40;
	}

	this.rect = Frames213_rect[this.ani_no];
}
private void Act214()
{
	

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.bits |= NPC_IGNORE_SOLIDITY;
			goto case 1;
case 1:
			if (++this.ani_wait > 2)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 2)
				this.ani_no = 0;

			this.xm -= 25;

			this.x += this.xm;
			this.y += this.ym;

			if (this.xm < 0)
				this.bits &= ~NPC_IGNORE_SOLIDITY;

			if ((this.flag & 0xFF) != 0)
			{
				SetDestroyNpChar(this.x, this.y, this.view.back, 4);
				PlaySoundObject(28, SOUND_MODE_PLAY);
				Remove();
			}

			break;
	}

	this.rect = Frames214_rect[this.ani_no];
}
private void Act215()
{
	switch (this.act_no)
	{
		case 0:
			this.ani_no = 0;
			this.act_no = 1;
			this.act_wait = 0;
			this.tgt_y = this.y;
			this.bits &= ~NPC_SHOOTABLE;
			this.bits &= ~NPC_INVULNERABLE;
			this.bits &= ~NPC_SOLID_SOFT;
			this.bits &= ~NPC_IGNORE_SOLIDITY;
			goto case 1;
case 1:
			if (Game.Player.X > this.x - (12 * 0x200) && Game.Player.X < this.x + (12 * 0x200) && Game.Player.Y > this.y && Game.Player.Y < this.y + (8 * 0x200))
			{
				this.act_no = 15;
				this.act_wait = 0;
			}

			break;

		case 15:
			if (++this.act_wait > 10)
			{
				PlaySoundObject(102, SOUND_MODE_PLAY);
				this.act_no = 20;
			}

			break;

		case 20:
			if (++this.ani_wait > 3)
			{
				++this.ani_no;
				this.ani_wait = 0;
			}

			if (this.ani_no == 3)
				this.damage = 15;

			if (this.ani_no == 4)
			{
				this.bits |= NPC_SHOOTABLE;
				this.act_no = 30;
				this.act_wait = 0;
			}

			break;

		case 30:
			this.bits |= NPC_SOLID_SOFT;
			this.damage = 0;
			++this.act_wait;

			if (this.shock != 0)
			{
				this.act_no = 40;
				this.act_wait = 0;
			}

			break;

		case 40:
			this.bits |= NPC_IGNORE_SOLIDITY;
			this.y += 1 * 0x200;

			if (++this.act_wait == 32)
			{
				this.bits &= ~NPC_SOLID_SOFT;
				this.bits &= ~NPC_SHOOTABLE;
				this.act_no = 50;
				this.act_wait = 0;
			}

			break;

		case 50:
			if (this.act_wait < 100)
			{
				++this.act_wait;
			}
			else
			{
				this.y = this.tgt_y;
				this.ani_no = 0;
				this.act_no = 0;
			}

			break;
	}

	

	this.rect = Frames215_rect[this.ani_no];
}
private void Act216()
{
	Frame rect = new Frame(256, 192, 272, 216);

	this.rect = rect;
}
private void Act217()
{
	

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.ani_no = 0;
			this.ani_wait = 0;
			this.xm = 0;
			goto case 1;
case 1:
			if (Random(0, 120) == 10)
			{
				this.act_no = 2;
				this.act_wait = 0;
				this.ani_no = 1;
			}

			break;

		case 2:
			if (++this.act_wait > 8)
			{
				this.act_no = 1;
				this.ani_no = 0;
			}

			break;

		case 10:
			this.ani_no = 2;
			this.xm = 0;
			break;

		case 20:
			this.act_no = 21;
			this.ani_no = 2;
			this.xm += 0x200;
			this.ym -= 0x400;
			break;

		case 21:
			if ((this.flag & 8) != 0)
			{
				this.ani_no = 3;
				this.act_no = 30;
				this.act_wait = 0;
				this.xm = 0;
				this.tgt_x = this.x;
			}

			break;

		case 30:
			this.ani_no = 3;

			if (++this.act_wait / 2 % 2 != 0)
				this.x = this.tgt_x + (1 * 0x200);
			else
				this.x = this.tgt_x;

			break;

		case 40:
			this.act_no = 41;
			this.ym = -0x200;
			this.ani_no = 2;
			goto case 41;
case 41:
			if ((this.flag & 8) != 0)
			{
				this.act_no = 42;
				this.ani_no = 4;
			}

			break;

		case 42:
			this.xm = 0;
			this.ani_no = 4;
			break;

		case 50:
			this.act_no = 51;
			this.act_wait = 0;
			goto case 51;
case 51:
			if (++this.act_wait > 32)
				this.act_no = 42;

			this.xm = 0x200;

			if (++this.ani_wait > 3)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 7)
				this.ani_no = 4;

			break;
	}

	this.ym += 0x40;
	if (this.ym > 0x5FF)
		this.ym = 0x5FF;

	this.x += this.xm;
	this.y += this.ym;

	this.rect = Frames217_rect[this.ani_no];
}
private void Act218()
{
	

	this.x += this.xm;
	this.y += this.ym;

	if (++this.act_wait > 200)
		Remove();

	if (++this.ani_wait > 2)
	{
		this.ani_wait = 0;
		++this.ani_no;
	}

	if (this.ani_no > 1)
		this.ani_no = 0;

	this.rect = Frames218_rc[this.ani_no];
}
private void Act219()
{
	Frame rc = new Frame(0, 0, 0, 0);

	if (this.direct == 0)
	{
		if (Random(0, 40) == 1)
			SetNpChar(4, this.x + (Random(-20, 20) * 0x200), this.y, 0, -0x200, 0, null, 0x100);
	}
	else
	{
		SetNpChar(199, this.x + (Random(-0xA0, 0xA0) * 0x200), this.y + (Random(-0x80, 0x80) * 0x200), 0, 0, 2, null, 0x100);
	}

	this.rect = rc;
}
private void Act259()
{
	Frame rcLeft = new Frame(224, 96, 240, 112);
	Frame rcRight = new Frame(224, 112, 240, 128);

	switch (this.act_no)
	{
		case 0:
			this.bits &= ~NPC_INTERACTABLE;
			this.act_no = 1;
			goto case 1;
case 1:
			if (Game.Player.Direction == 0)
				this.direct = 0;
			else
				this.direct = 2;

			this.y = Game.Player.Y - (4 * 0x200);

			if (this.direct == 0)
			{
				this.x = Game.Player.X + (3 * 0x200);
				this.rect = rcLeft;
			}
			else
			{
				this.x = Game.Player.X - (3 * 0x200);
				this.rect = rcRight;
			}

			if (Game.PlayerAnimation % 2 != 0)
				++this.rect.top;

			break;

		case 10:
			this.act_no = 11;
			this.xm = 0x40;
			this.ym = -0x20;

			this.rect = rcLeft;
			break;

		case 11:
			if (this.y < (64 * 0x200))
				this.ym = 0x20;

			this.x += this.xm;
			this.y += this.ym;
			break;

		case 20:
			VanishNpChar(this);
			SetDestroyNpCharUp(this.x, this.y, 0x2000, 0x40);
			break;
	}
}
private void Act271()
{
	int a;

	if (this.xm < 0 && this.x < -16 * 0x200)
	{
		VanishNpChar(this);
		return;
	}

	if (this.xm > 0 && this.x > (Game.Map.Data.Width * 0x200 * 0x10) + (1 * 0x200 * 0x10))
	{
		VanishNpChar(this);
		return;
	}

	if (this.act_no == 0)
	{
		this.act_no = 1;

		a = Random(0, 9);

		if (a == 9)
		{
			this.rect.left = 0;
			this.rect.right = 0x20;
			this.rect.top = 0x40;
			this.rect.bottom = 0x60;

			this.view.front = 16 * 0x200;
			this.view.back = 16 * 0x200;
			this.view.top = 16 * 0x200;
			this.view.bottom = 16 * 0x200;

			this.hit.front = 12 * 0x200;
			this.hit.back = 12 * 0x200;
			this.hit.top = 12 * 0x200;
			this.hit.bottom = 12 * 0x200;
		}
		else
		{
			this.rect.left = ((a % 3) * 16) + (7 * 16);
			this.rect.top = (a / 3) * 16;
			this.rect.right = this.rect.left + 16;
			this.rect.bottom = this.rect.top + 16;
		}

		if (this.direct == 0)
			this.xm = Random(0x100, 0x200) * -2;
		else
			this.xm = Random(0x100, 0x200) * 2;

		this.ym = Random(-0x200, 0x200);
	}

	if (this.ym < 0 && this.y - this.hit.top < 8 * 0x200)
	{
		this.ym *= -1;
		SetCaret(this.x, this.y - (8 * 0x200), CARET_TINY_PARTICLES, DIR_LEFT);
		SetCaret(this.x, this.y - (8 * 0x200), CARET_TINY_PARTICLES, DIR_LEFT);
	}

	if (this.ym > 0 && this.y + this.hit.bottom > 232 * 0x200)
	{
		this.ym *= -1;
		SetCaret(this.x, this.y + (8 * 0x200), CARET_TINY_PARTICLES, DIR_LEFT);
		SetCaret(this.x, this.y + (8 * 0x200), CARET_TINY_PARTICLES, DIR_LEFT);
	}

	this.x += this.xm;
	this.y += this.ym;
}
private void Act272()
{
	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.act_wait = Random(0, 200);
			goto case 1;
case 1:
			if (this.act_wait!=0)
			{
				--this.act_wait;
			}
			else
			{
				this.act_no = 0;
				SetNpChar(271, this.x, this.y + (Random(-32, 32) * 0x200), 0, 0, this.direct, null, 0x100);
			}

			break;
	}
}
private void Act334()
{
	

	

	switch (this.act_no)
	{
		case 0:
			this.act_no = 10;

			if (this.direct == 0)
			{
				this.x += 10 * 0x200;
				this.y -= 18 * 0x200;
			}
			else
			{
				this.x = Game.Player.X - (10 * 0x200);
				this.y = Game.Player.Y - (2 * 0x200);
			}
			goto case 10;
case 10:
			if (++this.act_wait / 8 % 2 != 0)
				this.ani_no = 0;
			else
				this.ani_no = 1;

			if (this.act_wait >= 64)
				Remove();

			break;
	}

	if (this.direct == 0)
		this.rect = Frames334_rcLeft[this.ani_no];
	else
		this.rect = Frames334_rcRight[this.ani_no];
}
private void Act335()
{
	

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.act_wait = Random(3, 20);
			goto case 1;
case 1:
			if (--this.act_wait <= 0)
			{
				this.act_no = 2;
				this.act_wait = Random(10, 50);
				this.ani_no = 1;
				this.xm = 0x600;
			}

			break;

		case 2:
			if (--this.act_wait <= 0)
			{
				this.act_no = 3;
				this.act_wait = Random(40, 50);
				this.ani_no = 2;
				this.ym = Random(-0x100, 0x100);
			}

			break;

		case 3:
			if (--this.act_wait <= 0)
			{
				this.act_no = 1;
				this.act_wait = 0;
				this.ani_no = 0;
			}

			break;
	}

	this.xm -= 0x10;

	this.x += this.xm;
	this.y += this.ym;

	this.rect = Frames335_rc[this.ani_no];
}
private void Act336()
{
	int y;

	switch (this.act_no)
	{
		case 0:
			if (Game.PlayerInvincible)
				Remove();

			break;

		case 10:
			if (++this.act_wait % 4 == 1)
			{
				y = this.y + (Random(0, 13) * 0x200 * 0x10);
				SetNpChar(335, this.x, y, 0, 0, 0, null, 0);
			}

			break;
	}
}
private void Act347()
{
	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			goto case 1;
case 1:
			this.ani_no = 0;

			if (Game.Player.Y < this.y + (128 * 0x200) && Game.Player.Y > this.y - (128 * 0x200))
			{
				this.act_no = 10;
				this.act_wait = 0;
				this.ani_no = 1;
			}

			break;

		case 10:
			if (++this.act_wait == 4)
				this.ani_no = 2;

			if (this.act_wait > 12)
			{
				this.act_no = 12;
				this.xm = 0x700;
				PlaySoundObject(6, SOUND_MODE_PLAY);
				this.ani_no = 3;
			}

			break;

		case 12:
			if (Game.Player.Y < this.y)
				this.ym = -0xAA;
			else
				this.ym = 0xAA;

			if ((this.flag & 1) != 0)
			{
				this.act_no = 13;
				this.act_wait = 0;
				this.ani_no = 2;
				this.xm = 0;
				this.ym = 0;
				break;
			}

			this.xm -= 42;

			if (this.xm < -0x5FF)
				this.xm = -0x5FF;

			this.x += this.xm;
			this.y += this.ym;
			break;

		case 13:
			++this.act_wait;

			if (this.act_wait == 2)
				this.ani_no = 1;

			if (this.act_wait == 6)
				this.ani_no = 0;

			if (this.act_wait > 16)
				this.act_no = 1;

			break;
	}

	

	this.rect = Frames347_rc[this.ani_no];
}
private void Act349()
{
	Frame rect = new Frame(0, 0, 16, 16);

	if (this.act_no == 0)
	{
		this.act_no = 1;

		if (this.direct == 0)
			this.x += 8 * 0x200;
		if (this.direct == 2)
			this.y += 16 * 0x200;
	}

	this.rect = rect;
}
private void Act359()
{
	int x;

	if (Game.Player.X < this.x + (((WINDOW_WIDTH / 2) + 160) * 0x200) && Game.Player.X > this.x - (((WINDOW_WIDTH / 2) + 160) * 0x200) && Game.Player.Y < this.y + (((WINDOW_HEIGHT / 2) + 200) * 0x200) && Game.Player.Y > this.y - (((WINDOW_HEIGHT / 2) + 40) * 0x200) && Random(0, 100) == 2)
	{
		x = this.x + (Random(-6, 6) * 0x200);
		SetNpChar(73, x, this.y - (7 * 0x200), 0, 0, 0, null, 0);
	}
}}}
