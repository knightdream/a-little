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
private static readonly Frame[] Frames10_rect_left={new Frame(0, 0, 40, 24),new Frame(40, 0, 80, 24),new Frame(80, 0, 120, 24),new Frame(120, 0, 160, 24)};
private static readonly Frame[] Frames10_rect_right={new Frame(0, 24, 40, 48),new Frame(40, 24, 80, 48),new Frame(80, 24, 120, 48),new Frame(120, 24, 160, 48)};
private static readonly Frame[] Frames11_rect_left={new Frame(208, 104, 224, 120),new Frame(224, 104, 240, 120),new Frame(240, 104, 256, 120)};
private static readonly Frame[] Frames12_rect_left={new Frame(0, 0, 40, 24),new Frame(160, 0, 200, 24),new Frame(80, 0, 120, 24),new Frame(120, 0, 160, 24),new Frame(240, 0, 280, 24),new Frame(200, 0, 240, 24),new Frame(280, 0, 320, 24),new Frame(0, 0, 0, 0),new Frame(80, 48, 120, 72),new Frame(0, 48, 40, 72),new Frame(0, 0, 40, 24),new Frame(40, 48, 80, 72),new Frame(0, 0, 40, 24),new Frame(280, 0, 320, 24)};
private static readonly Frame[] Frames12_rect_right={new Frame(0, 24, 40, 48),new Frame(160, 24, 200, 48),new Frame(80, 24, 120, 48),new Frame(120, 24, 160, 48),new Frame(240, 24, 280, 48),new Frame(200, 24, 240, 48),new Frame(280, 24, 320, 48),new Frame(0, 0, 0, 0),new Frame(80, 72, 120, 96),new Frame(0, 72, 40, 96),new Frame(0, 24, 40, 48),new Frame(40, 72, 80, 96),new Frame(0, 24, 40, 48),new Frame(280, 24, 320, 48)};
private static readonly Frame[] Frames13_rect={new Frame(128, 0, 144, 16),new Frame(144, 0, 160, 16),new Frame(160, 0, 176, 16),new Frame(176, 0, 192, 16)};
private static readonly Frame[] Frames14_rect={new Frame(192, 0, 208, 16),new Frame(208, 0, 224, 16),new Frame(224, 0, 240, 16)};
private static readonly Frame[] Frames15_rcLeft={new Frame(240, 0, 256, 16),new Frame(256, 0, 272, 16),new Frame(272, 0, 288, 16)};
private static readonly Frame[] Frames16_rect={new Frame(96, 16, 112, 32),new Frame(112, 16, 128, 32),new Frame(128, 16, 144, 32),new Frame(144, 16, 160, 32),new Frame(160, 16, 176, 32),new Frame(176, 16, 192, 32),new Frame(192, 16, 208, 32),new Frame(208, 16, 224, 32)};
private static readonly Frame[] Frames17_rect={new Frame(288, 0, 304, 16),new Frame(304, 0, 320, 16)};
private static readonly Frame[] Frames18_rect={new Frame(224, 16, 240, 40),new Frame(192, 112, 208, 136)};
private static readonly Frame[] Frames19_rect_left={new Frame(0, 0, 40, 24),new Frame(160, 0, 200, 24),new Frame(80, 0, 120, 24),new Frame(120, 0, 160, 24)};
private static readonly Frame[] Frames19_rect_right={new Frame(0, 24, 40, 48),new Frame(160, 24, 200, 48),new Frame(80, 24, 120, 48),new Frame(120, 24, 160, 48)};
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
private static readonly Frame[] Frames30_rc={new Frame(48, 0, 64, 16),new Frame(48, 16, 64, 32),new Frame(0, 32, 16, 48)};
private static readonly Frame[] Frames31_rcLeft={new Frame(0, 80, 16, 96),new Frame(16, 80, 32, 96),new Frame(32, 80, 48, 96),new Frame(48, 80, 64, 96),new Frame(64, 80, 80, 96)};
private static readonly Frame[] Frames31_rcRight={new Frame(0, 96, 16, 112),new Frame(16, 96, 32, 112),new Frame(32, 96, 48, 112),new Frame(48, 96, 64, 112),new Frame(64, 96, 80, 112)};
private static readonly Frame[] Frames32_rect={new Frame(32, 96, 48, 112),new Frame(48, 96, 64, 112)};
private static readonly Frame[] Frames33_rect_left={new Frame(240, 64, 256, 80),new Frame(240, 80, 256, 96)};
private static readonly Frame[] Frames35_rcLeft={new Frame(96, 64, 120, 96),new Frame(120, 64, 144, 96),new Frame(144, 64, 168, 96),new Frame(168, 64, 192, 96)};
private static readonly Frame[] Frames35_rcRight={new Frame(96, 96, 120, 128),new Frame(120, 96, 144, 128),new Frame(144, 96, 168, 128),new Frame(168, 96, 192, 128)};
private static readonly Frame[] Frames36_rect_left={new Frame(0, 0, 40, 24),new Frame(40, 0, 80, 24),new Frame(80, 0, 120, 24),new Frame(120, 0, 160, 24),new Frame(160, 48, 200, 72),new Frame(200, 48, 240, 72)};
private static readonly Frame[] Frames36_rect_right={new Frame(0, 24, 40, 48),new Frame(40, 24, 80, 48),new Frame(80, 24, 120, 48),new Frame(120, 24, 160, 48),new Frame(160, 72, 200, 96),new Frame(200, 72, 240, 96)};
private static readonly Frame[] Frames37_rect={new Frame(192, 64, 208, 80),new Frame(208, 64, 224, 80)};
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
private static readonly Frame[] Frames59_rcLeft={new Frame(224, 16, 240, 40),new Frame(208, 80, 224, 104),new Frame(224, 80, 240, 104),new Frame(240, 80, 256, 104)};
private static readonly Frame[] Frames60_rcLeft={new Frame(0, 64, 16, 80),new Frame(16, 64, 32, 80),new Frame(32, 64, 48, 80),new Frame(16, 64, 32, 80),new Frame(48, 64, 64, 80),new Frame(16, 64, 32, 80),new Frame(112, 64, 128, 80),new Frame(128, 64, 144, 80)};
private static readonly Frame[] Frames60_rcRight={new Frame(0, 80, 16, 96),new Frame(16, 80, 32, 96),new Frame(32, 80, 48, 96),new Frame(16, 80, 32, 96),new Frame(48, 80, 64, 96),new Frame(16, 80, 32, 96),new Frame(112, 80, 128, 96),new Frame(128, 80, 144, 96)};
private static readonly Frame[] Frames61_rcLeft={new Frame(224, 32, 240, 48),new Frame(240, 32, 256, 48),new Frame(256, 32, 272, 48),new Frame(272, 32, 288, 48),new Frame(288, 32, 304, 48),new Frame(224, 32, 240, 48),new Frame(304, 32, 320, 48),new Frame(224, 32, 240, 48),new Frame(272, 32, 288, 48),new Frame(0, 0, 0, 0),new Frame(112, 32, 128, 48)};
private static readonly Frame[] Frames61_rcRight={new Frame(224, 48, 240, 64),new Frame(240, 48, 256, 64),new Frame(256, 48, 272, 64),new Frame(272, 48, 288, 64),new Frame(288, 48, 304, 64),new Frame(224, 48, 240, 64),new Frame(304, 48, 320, 64),new Frame(224, 48, 240, 64),new Frame(272, 48, 288, 64),new Frame(0, 0, 0, 0),new Frame(112, 32, 128, 48)};
private static readonly Frame[] Frames62_rcLeft={new Frame(272, 192, 288, 216),new Frame(288, 192, 304, 216),new Frame(304, 192, 320, 216)};
private static readonly Frame[] Frames63_rcLeft={new Frame(64, 64, 80, 80),new Frame(80, 64, 96, 80),new Frame(64, 64, 80, 80),new Frame(96, 64, 112, 80),new Frame(112, 64, 128, 80),new Frame(128, 64, 144, 80)};
private static readonly Frame[] Frames63_rcRight={new Frame(64, 80, 80, 96),new Frame(80, 80, 96, 96),new Frame(64, 80, 80, 96),new Frame(96, 80, 112, 96),new Frame(112, 80, 128, 96),new Frame(128, 80, 144, 96)};
private static readonly Frame[] Frames64_rcLeft={new Frame(0, 0, 16, 16),new Frame(16, 0, 32, 16),new Frame(32, 0, 48, 16)};
private static readonly Frame[] Frames64_rcRight={new Frame(0, 16, 16, 32),new Frame(16, 16, 32, 32),new Frame(32, 16, 48, 32)};
private static readonly Frame[] Frames65_rect_left={new Frame(32, 32, 48, 48),new Frame(48, 32, 64, 48),new Frame(64, 32, 80, 48),new Frame(80, 32, 96, 48)};
private static readonly Frame[] Frames65_rect_right={new Frame(32, 48, 48, 64),new Frame(48, 48, 64, 64),new Frame(64, 48, 80, 64),new Frame(80, 48, 96, 64)};
private static readonly Frame[] Frames66_rect={new Frame(32, 192, 56, 216),new Frame(56, 192, 80, 216),new Frame(32, 216, 56, 240),new Frame(56, 216, 80, 240)};
private static readonly Frame[] Frames67_rcLeft={new Frame(80, 0, 96, 16),new Frame(96, 0, 112, 16),new Frame(112, 0, 128, 16),new Frame(128, 0, 144, 16),new Frame(144, 0, 160, 16),new Frame(160, 0, 176, 16),new Frame(176, 0, 192, 16),new Frame(144, 0, 160, 16)};
private static readonly Frame[] Frames67_rcRight={new Frame(80, 16, 96, 32),new Frame(96, 16, 112, 32),new Frame(112, 16, 128, 32),new Frame(128, 16, 144, 32),new Frame(144, 16, 160, 32),new Frame(160, 16, 176, 32),new Frame(176, 16, 192, 32),new Frame(144, 16, 160, 32)};
private static readonly Frame[] Frames68_rect_left={new Frame(0, 0, 40, 24),new Frame(0, 48, 40, 72),new Frame(0, 0, 40, 24),new Frame(40, 48, 80, 72),new Frame(0, 0, 40, 24),new Frame(80, 48, 120, 72),new Frame(120, 48, 160, 72),new Frame(120, 0, 160, 24),new Frame(80, 0, 120, 24)};
private static readonly Frame[] Frames68_rect_right={new Frame(0, 24, 40, 48),new Frame(0, 72, 40, 96),new Frame(0, 24, 40, 48),new Frame(40, 72, 80, 96),new Frame(0, 24, 40, 48),new Frame(80, 72, 120, 96),new Frame(120, 72, 160, 96),new Frame(120, 24, 160, 48),new Frame(80, 24, 120, 48)};
private static readonly Frame[] Frames69_rcLeft={new Frame(48, 0, 64, 16),new Frame(64, 0, 80, 16),new Frame(80, 0, 96, 16),new Frame(96, 0, 112, 16),new Frame(48, 0, 64, 16),new Frame(112, 0, 128, 16)};
private static readonly Frame[] Frames69_rcRight={new Frame(48, 16, 64, 32),new Frame(64, 16, 80, 32),new Frame(80, 16, 96, 32),new Frame(96, 16, 112, 32),new Frame(48, 16, 64, 32),new Frame(112, 16, 128, 32)};
private static readonly Frame[] Frames70_rect={new Frame(96, 48, 112, 64),new Frame(112, 48, 128, 64),new Frame(128, 48, 144, 64),new Frame(144, 48, 160, 64)};
private static readonly Frame[] Frames71_rcLeft={new Frame(64, 32, 80, 48),new Frame(80, 32, 96, 48),new Frame(96, 32, 112, 48)};
private static readonly Frame[] Frames71_rcRight={new Frame(64, 48, 80, 64),new Frame(80, 48, 96, 64),new Frame(96, 48, 112, 64)};
private static readonly Frame[] Frames72_rect={new Frame(224, 48, 240, 64),new Frame(240, 48, 256, 64)};
private static readonly Frame[] Frames73_rect={new Frame(72, 16, 74, 18),new Frame(74, 16, 76, 18),new Frame(76, 16, 78, 18),new Frame(78, 16, 80, 18),new Frame(80, 16, 82, 18)};
private static readonly Frame[] Frames74_rcLeft={new Frame(64, 0, 80, 16),new Frame(80, 0, 96, 16),new Frame(96, 0, 112, 16),new Frame(64, 0, 80, 16),new Frame(112, 0, 128, 16),new Frame(64, 0, 80, 16)};
private static readonly Frame[] Frames74_rcRight={new Frame(64, 16, 80, 32),new Frame(80, 16, 96, 32),new Frame(96, 16, 112, 32),new Frame(64, 16, 80, 32),new Frame(112, 16, 128, 32),new Frame(64, 16, 80, 32)};
private static readonly Frame[] Frames75_rcLeft={new Frame(272, 32, 296, 56),new Frame(296, 32, 320, 56)};
private static readonly Frame[] Frames77_rc={new Frame(0, 16, 48, 48),new Frame(48, 16, 96, 48),new Frame(96, 16, 144, 48)};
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
private static readonly Frame[] Frames220_rcLeft={new Frame(0, 64, 16, 80),new Frame(16, 64, 32, 80)};
private static readonly Frame[] Frames220_rcRight={new Frame(0, 80, 16, 96),new Frame(16, 80, 32, 96)};
private static readonly Frame[] Frames221_rcLeft={new Frame(0, 64, 16, 80),new Frame(16, 64, 32, 80),new Frame(32, 64, 48, 80),new Frame(0, 64, 16, 80),new Frame(48, 64, 64, 80),new Frame(0, 64, 16, 80)};
private static readonly Frame[] Frames221_rcRight={new Frame(0, 80, 16, 96),new Frame(16, 80, 32, 96),new Frame(32, 80, 48, 96),new Frame(0, 80, 16, 96),new Frame(48, 80, 64, 96),new Frame(0, 80, 16, 96)};
private static readonly Frame[] Frames223_rcLeft={new Frame(80, 192, 96, 216),new Frame(96, 192, 112, 216),new Frame(112, 192, 128, 216)};
private static readonly Frame[] Frames223_rcRight={new Frame(80, 216, 96, 240),new Frame(96, 216, 112, 240),new Frame(112, 216, 128, 240)};
private static readonly Frame[] Frames224_rcLeft={new Frame(112, 32, 128, 48),new Frame(128, 32, 144, 48)};
private static readonly Frame[] Frames224_rcRight={new Frame(112, 48, 128, 64),new Frame(128, 48, 144, 64)};
private static readonly Frame[] Frames225_rcLeft={new Frame(64, 64, 80, 80),new Frame(80, 64, 96, 80)};
private static readonly Frame[] Frames225_rcRight={new Frame(64, 80, 80, 96),new Frame(80, 80, 96, 96)};
private static readonly Frame[] Frames226_rcRight={new Frame(256, 56, 272, 80),new Frame(272, 56, 288, 80),new Frame(288, 56, 304, 80),new Frame(256, 56, 272, 80),new Frame(304, 56, 320, 80),new Frame(256, 56, 272, 80),new Frame(240, 56, 256, 80)};
private static readonly Frame[] Frames228_rcLeft={new Frame(0, 0, 32, 40),new Frame(32, 0, 64, 40),new Frame(64, 0, 96, 40),new Frame(96, 0, 128, 40)};
private static readonly Frame[] Frames228_rcRight={new Frame(0, 40, 32, 80),new Frame(32, 40, 64, 80),new Frame(64, 40, 96, 80),new Frame(96, 40, 128, 80)};
private static readonly Frame[] Frames229_rc={new Frame(0, 96, 48, 112),new Frame(0, 112, 48, 128)};
private static readonly Frame[] Frames230_rc={new Frame(48, 96, 96, 128),new Frame(96, 96, 144, 128)};
private static readonly Frame[] Frames231_rc={new Frame(176, 32, 208, 48),new Frame(176, 48, 208, 64)};
private static readonly Frame[] Frames232_rcLeft={new Frame(128, 0, 160, 32),new Frame(160, 0, 192, 32),new Frame(192, 0, 224, 32)};
private static readonly Frame[] Frames232_rcRight={new Frame(128, 32, 160, 64),new Frame(160, 32, 192, 64),new Frame(192, 32, 224, 64)};
private static readonly Frame[] Frames233_rcLeft={new Frame(256, 0, 272, 16),new Frame(272, 0, 288, 16),new Frame(288, 0, 304, 16),new Frame(304, 0, 320, 16)};
private static readonly Frame[] Frames233_rcRight={new Frame(256, 16, 272, 32),new Frame(272, 16, 288, 32),new Frame(288, 16, 304, 32),new Frame(304, 16, 320, 32)};
private static readonly Frame[] Frames234_rc={new Frame(144, 96, 192, 112),new Frame(144, 112, 192, 128)};
private static readonly Frame[] Frames235_rcLeft={new Frame(192, 96, 208, 112),new Frame(208, 96, 224, 112),new Frame(224, 96, 240, 112),new Frame(192, 96, 208, 112)};
private static readonly Frame[] Frames235_rcRight={new Frame(192, 112, 208, 128),new Frame(208, 112, 224, 128),new Frame(224, 112, 240, 128),new Frame(192, 112, 208, 128)};
private static readonly Frame[] Frames236_rcLeft={new Frame(128, 64, 152, 88),new Frame(152, 64, 176, 88),new Frame(176, 64, 200, 88),new Frame(200, 64, 224, 88),new Frame(224, 64, 248, 88),new Frame(248, 64, 272, 88)};
private static readonly Frame[] Frames236_rcRight={new Frame(128, 88, 152, 112),new Frame(152, 88, 176, 112),new Frame(176, 88, 200, 112),new Frame(200, 88, 224, 112),new Frame(224, 88, 248, 112),new Frame(248, 88, 272, 112)};
private static readonly Frame[] Frames238_rc={new Frame(184, 200, 208, 216),new Frame(208, 200, 232, 216),new Frame(232, 200, 256, 216)};
private static readonly Frame[] Frames240_rcLeft={new Frame(160, 64, 176, 80),new Frame(176, 64, 192, 80),new Frame(192, 64, 208, 80),new Frame(160, 64, 176, 80),new Frame(208, 64, 224, 80),new Frame(160, 64, 176, 80)};
private static readonly Frame[] Frames240_rcRight={new Frame(160, 80, 176, 96),new Frame(176, 80, 192, 96),new Frame(192, 80, 208, 96),new Frame(160, 80, 176, 96),new Frame(208, 80, 224, 96),new Frame(160, 80, 176, 96)};
private static readonly Frame[] Frames241_rcLeft={new Frame(0, 0, 16, 16),new Frame(16, 0, 32, 16),new Frame(32, 0, 48, 16)};
private static readonly Frame[] Frames241_rcRight={new Frame(0, 16, 16, 32),new Frame(16, 16, 32, 32),new Frame(32, 16, 48, 32)};
private static readonly Frame[] Frames242_rect_left={new Frame(32, 32, 48, 48),new Frame(48, 32, 64, 48),new Frame(64, 32, 80, 48),new Frame(80, 32, 96, 48)};
private static readonly Frame[] Frames242_rect_right={new Frame(32, 48, 48, 64),new Frame(48, 48, 64, 64),new Frame(64, 48, 80, 64),new Frame(80, 48, 96, 64)};
private static readonly Frame[] Frames245_rc={new Frame(0, 0, 0, 0),new Frame(104, 0, 112, 16),new Frame(112, 0, 120, 16),new Frame(120, 0, 128, 16)};
private static readonly Frame[] Frames246_rcLeft={new Frame(144, 112, 160, 136),new Frame(160, 112, 176, 136),new Frame(176, 112, 192, 136)};
private static readonly Frame[] Frames247_rcLeft={new Frame(0, 0, 16, 16),new Frame(16, 0, 32, 16),new Frame(32, 0, 48, 16),new Frame(48, 0, 64, 16),new Frame(64, 0, 80, 16),new Frame(80, 0, 96, 16),new Frame(96, 0, 112, 16),new Frame(0, 0, 0, 0),new Frame(112, 0, 128, 16)};
private static readonly Frame[] Frames247_rcRight={new Frame(0, 16, 16, 32),new Frame(16, 16, 32, 32),new Frame(32, 16, 48, 32),new Frame(48, 16, 64, 32),new Frame(64, 16, 80, 32),new Frame(80, 16, 96, 32),new Frame(96, 16, 112, 32),new Frame(0, 0, 0, 0),new Frame(112, 16, 128, 32)};
private static readonly Frame[] Frames248_rect_left={new Frame(0, 48, 16, 64),new Frame(16, 48, 32, 64),new Frame(32, 48, 48, 64)};
private static readonly Frame[] Frames249_rc={new Frame(48, 48, 64, 64),new Frame(64, 48, 80, 64)};
private static readonly Frame[] Frames250_rc={new Frame(0, 32, 16, 48),new Frame(16, 32, 32, 48),new Frame(32, 32, 48, 48)};
private static readonly Frame[] Frames251_rc={new Frame(80, 32, 96, 64),new Frame(96, 32, 112, 64)};
private static readonly Frame[] Frames252_rcLeft={new Frame(48, 32, 64, 48),new Frame(112, 32, 128, 48),new Frame(128, 32, 144, 48),new Frame(144, 32, 160, 48)};
private static readonly Frame[] Frames252_rcRight={new Frame(48, 32, 64, 48),new Frame(112, 48, 128, 64),new Frame(128, 48, 144, 64),new Frame(144, 48, 160, 64)};
private static readonly Frame[] Frames253_rc={new Frame(0, 64, 16, 80),new Frame(16, 64, 32, 80)};
private static readonly Frame[] Frames254_rc={new Frame(0, 0, 128, 64),new Frame(0, 64, 128, 128)};
private static readonly Frame[] Frames255_rcLeft={new Frame(128, 0, 240, 16),new Frame(128, 16, 240, 32),new Frame(128, 32, 240, 48),new Frame(128, 16, 240, 32)};
private static readonly Frame[] Frames255_rcRight={new Frame(240, 0, 320, 16),new Frame(240, 16, 320, 32),new Frame(240, 32, 320, 48),new Frame(240, 16, 320, 32)};
private static readonly Frame[] Frames256_rcLeft={new Frame(48, 160, 72, 192),new Frame(72, 160, 96, 192),new Frame(0, 128, 24, 160),new Frame(24, 128, 48, 160),new Frame(0, 160, 24, 192),new Frame(24, 160, 48, 192)};
private static readonly Frame[] Frames257_rc={new Frame(176, 32, 184, 48),new Frame(184, 32, 192, 48),new Frame(0, 0, 0, 0)};
private static readonly Frame[] Frames260_rcLeft={new Frame(128, 64, 144, 80),new Frame(144, 64, 160, 80),new Frame(224, 64, 240, 80)};
private static readonly Frame[] Frames260_rcRight={new Frame(128, 80, 144, 96),new Frame(144, 80, 160, 96),new Frame(224, 80, 240, 96)};
private static readonly Frame[] Frames261_rcLeft={new Frame(112, 32, 128, 48),new Frame(128, 32, 144, 48)};
private static readonly Frame[] Frames261_rcRight={new Frame(112, 48, 128, 64),new Frame(128, 48, 144, 64)};
private static readonly Frame[] Frames262_rcLeft={new Frame(128, 0, 144, 16),new Frame(144, 0, 160, 16)};
private static readonly Frame[] Frames262_rcRight={new Frame(128, 16, 144, 32),new Frame(144, 16, 160, 32)};
private static readonly Frame[] Frames263_rcLeft={new Frame(0, 0, 24, 32),new Frame(24, 0, 48, 32),new Frame(48, 0, 72, 32),new Frame(0, 0, 0, 0),new Frame(72, 0, 96, 32),new Frame(96, 0, 120, 32),new Frame(120, 0, 144, 32),new Frame(144, 0, 168, 32),new Frame(264, 0, 288, 32)};
private static readonly Frame[] Frames263_rcRight={new Frame(0, 32, 24, 64),new Frame(24, 32, 48, 64),new Frame(48, 32, 72, 64),new Frame(0, 0, 0, 0),new Frame(72, 32, 96, 64),new Frame(96, 32, 120, 64),new Frame(120, 32, 144, 64),new Frame(144, 32, 168, 64),new Frame(264, 32, 288, 64)};
private static readonly Frame[] Frames265_rc={new Frame(288, 16, 304, 32),new Frame(288, 32, 304, 48),new Frame(288, 48, 304, 64)};
private static readonly Frame[] Frames266_rc={new Frame(304, 16, 320, 32),new Frame(304, 32, 320, 48)};
private static readonly Frame[] Frames267_rcLeft={new Frame(0, 0, 0, 0),new Frame(0, 64, 40, 112),new Frame(40, 64, 80, 112),new Frame(80, 64, 120, 112),new Frame(120, 64, 160, 112),new Frame(160, 64, 200, 112),new Frame(200, 64, 240, 112),new Frame(240, 64, 280, 112),new Frame(280, 64, 320, 112),new Frame(0, 160, 40, 208)};
private static readonly Frame[] Frames267_rcRight={new Frame(0, 0, 0, 0),new Frame(0, 112, 40, 160),new Frame(40, 112, 80, 160),new Frame(80, 112, 120, 160),new Frame(120, 112, 160, 160),new Frame(160, 112, 200, 160),new Frame(200, 112, 240, 160),new Frame(240, 112, 280, 160),new Frame(280, 112, 320, 160),new Frame(40, 160, 80, 208)};
private static readonly Frame[] Frames268_rcLeft={new Frame(0, 0, 40, 40),new Frame(40, 0, 80, 40),new Frame(80, 0, 120, 40),new Frame(0, 0, 40, 40),new Frame(120, 0, 160, 40),new Frame(0, 0, 40, 40),new Frame(40, 80, 80, 120),new Frame(0, 80, 40, 120),new Frame(240, 0, 280, 40),new Frame(280, 0, 320, 40)};
private static readonly Frame[] Frames268_rcRight={new Frame(0, 40, 40, 80),new Frame(40, 40, 80, 80),new Frame(80, 40, 120, 80),new Frame(0, 40, 40, 80),new Frame(120, 40, 160, 80),new Frame(0, 40, 40, 80),new Frame(160, 80, 200, 120),new Frame(120, 80, 160, 120),new Frame(240, 40, 280, 80),new Frame(280, 40, 320, 80)};
private static readonly Frame[] Frames269_rcLeft={new Frame(232, 0, 248, 16),new Frame(248, 0, 264, 16),new Frame(248, 16, 264, 32)};
private static readonly Frame[] Frames269_rcRight={new Frame(232, 32, 248, 48),new Frame(248, 32, 264, 48),new Frame(248, 48, 264, 64)};
private static readonly Frame[] Frames270_rc={new Frame(170, 34, 174, 38),new Frame(170, 42, 174, 46)};
private static readonly Frame[] Frames273_rc={new Frame(248, 40, 272, 64),new Frame(272, 40, 296, 64),new Frame(296, 40, 320, 64)};
private static readonly Frame[] Frames274_rcLeft={new Frame(0, 0, 32, 40),new Frame(32, 0, 64, 40),new Frame(64, 0, 96, 40),new Frame(64, 80, 96, 120),new Frame(96, 80, 128, 120),new Frame(96, 0, 128, 40)};
private static readonly Frame[] Frames274_rcRight={new Frame(0, 40, 32, 80),new Frame(32, 40, 64, 80),new Frame(64, 40, 96, 80),new Frame(64, 120, 96, 160),new Frame(96, 120, 128, 160),new Frame(96, 40, 128, 80)};
private static readonly Frame[] Frames275_rcRight={new Frame(272, 80, 288, 96),new Frame(288, 80, 304, 96),new Frame(272, 80, 288, 96),new Frame(304, 80, 320, 96)};
private static readonly Frame[] Frames276_rcLeft={new Frame(0, 64, 32, 104),new Frame(32, 64, 64, 104),new Frame(64, 64, 96, 104),new Frame(96, 64, 128, 104),new Frame(128, 64, 160, 104),new Frame(160, 64, 192, 104),new Frame(192, 64, 224, 104),new Frame(224, 64, 256, 104),new Frame(256, 64, 288, 104)};
private static readonly Frame[] Frames276_rcRight={new Frame(0, 104, 32, 144),new Frame(32, 104, 64, 144),new Frame(64, 104, 96, 144),new Frame(96, 104, 128, 144),new Frame(128, 104, 160, 144),new Frame(160, 104, 192, 144),new Frame(192, 104, 224, 144),new Frame(224, 104, 256, 144),new Frame(256, 104, 288, 144)};
private static readonly Frame[] Frames277_rc={new Frame(128, 0, 152, 24),new Frame(152, 0, 176, 24),new Frame(176, 0, 200, 24)};
private static readonly Frame[] Frames278_rcPapa={new Frame(0, 120, 8, 128),new Frame(8, 120, 16, 128)};
private static readonly Frame[] Frames278_rcMama={new Frame(16, 120, 24, 128),new Frame(24, 120, 32, 128)};
private static readonly Frame[] Frames278_rcKodomo={new Frame(32, 120, 40, 128),new Frame(40, 120, 48, 128)};
private static readonly Frame[] Frames279_rc={new Frame(0, 16, 32, 48),new Frame(16, 0, 32, 16)};
private static readonly Frame[] Frames280_rcLeft={new Frame(112, 32, 128, 48),new Frame(144, 32, 160, 48)};
private static readonly Frame[] Frames280_rcRight={new Frame(112, 48, 128, 64),new Frame(144, 48, 160, 64)};
private static readonly Frame[] Frames282_tc={new Frame(256, 80, 320, 120),new Frame(256, 0, 320, 40),new Frame(256, 120, 320, 160)};
private static readonly Frame[] Frames283_rcLeft={new Frame(0, 64, 32, 96),new Frame(32, 64, 64, 96),new Frame(64, 64, 96, 96),new Frame(96, 64, 128, 96),new Frame(128, 64, 160, 96),new Frame(160, 64, 192, 96),new Frame(192, 64, 224, 96),new Frame(224, 64, 256, 96),new Frame(0, 0, 0, 0),new Frame(256, 64, 288, 96),new Frame(288, 64, 320, 96)};
private static readonly Frame[] Frames283_rcRight={new Frame(0, 96, 32, 128),new Frame(32, 96, 64, 128),new Frame(64, 96, 96, 128),new Frame(96, 96, 128, 128),new Frame(128, 96, 160, 128),new Frame(160, 96, 192, 128),new Frame(192, 96, 224, 128),new Frame(224, 96, 256, 128),new Frame(0, 0, 0, 0),new Frame(256, 96, 288, 128),new Frame(288, 96, 320, 128)};
private static readonly Frame[] Frames284_rcLeft={new Frame(0, 128, 32, 160),new Frame(32, 128, 64, 160),new Frame(64, 128, 96, 160),new Frame(96, 128, 128, 160),new Frame(128, 128, 160, 160),new Frame(160, 128, 192, 160),new Frame(192, 128, 224, 160),new Frame(224, 128, 256, 160),new Frame(0, 0, 0, 0),new Frame(256, 128, 288, 160),new Frame(288, 128, 320, 160),new Frame(224, 64, 256, 96),new Frame(208, 32, 224, 48)};
private static readonly Frame[] Frames284_rcRight={new Frame(0, 160, 32, 192),new Frame(32, 160, 64, 192),new Frame(64, 160, 96, 192),new Frame(96, 160, 128, 192),new Frame(128, 160, 160, 192),new Frame(160, 160, 192, 192),new Frame(192, 160, 224, 192),new Frame(224, 160, 256, 192),new Frame(0, 0, 0, 0),new Frame(256, 160, 288, 192),new Frame(288, 160, 320, 192),new Frame(224, 96, 256, 128),new Frame(208, 48, 224, 64)};
private static readonly Frame[] Frames286_rc={new Frame(232, 120, 248, 136),new Frame(232, 136, 248, 152),new Frame(232, 152, 248, 168)};
private static readonly Frame[] Frames287_rcLeft={new Frame(0, 224, 16, 240),new Frame(16, 224, 32, 240),new Frame(32, 224, 48, 240),new Frame(48, 224, 64, 240),new Frame(64, 224, 80, 240),new Frame(80, 224, 96, 240),new Frame(96, 224, 112, 240)};
private static readonly Frame[] Frames288_rc={new Frame(232, 72, 248, 88),new Frame(232, 88, 248, 104),new Frame(232, 0, 256, 24),new Frame(232, 24, 256, 48),new Frame(232, 48, 256, 72)};
private static readonly Frame[] Frames289_rcLeft={new Frame(160, 32, 176, 48),new Frame(176, 32, 192, 48),new Frame(192, 32, 208, 48)};
private static readonly Frame[] Frames289_rcRight={new Frame(160, 48, 176, 64),new Frame(176, 48, 192, 64),new Frame(192, 48, 208, 64)};
private static readonly Frame[] Frames290_rcLeft={new Frame(112, 32, 128, 48),new Frame(128, 32, 144, 48),new Frame(144, 32, 160, 48)};
private static readonly Frame[] Frames290_rcRight={new Frame(112, 48, 128, 64),new Frame(128, 48, 144, 64),new Frame(144, 48, 160, 64)};
private static readonly Frame[] Frames291_tc={new Frame(256, 80, 320, 120),new Frame(256, 0, 320, 40)};
private static readonly Frame[] Frames293_rect={new Frame(240, 200, 280, 240),new Frame(280, 200, 320, 240)};
private static readonly Frame[] Frames295_rc={new Frame(0, 0, 208, 64),new Frame(32, 64, 144, 96),new Frame(32, 96, 104, 0x80),new Frame(104, 96, 144, 0x80)};
private static readonly Frame[] Frames298_rc={new Frame(72, 0x80, 88, 160),new Frame(88, 0x80, 104, 160),new Frame(104, 0x80, 120, 160),new Frame(72, 0x80, 88, 160),new Frame(120, 0x80, 136, 160),new Frame(72, 0x80, 88, 160),new Frame(104, 160, 120, 192),new Frame(120, 160, 136, 192)};
private static readonly Frame[] Frames299_rc={new Frame(0, 0, 48, 48),new Frame(48, 0, 96, 48)};
private static readonly Frame[] Frames301_rect={new Frame(144, 0, 160, 16),new Frame(160, 0, 176, 16),new Frame(176, 0, 192, 16),new Frame(192, 0, 208, 16),new Frame(144, 16, 160, 32),new Frame(160, 16, 176, 32),new Frame(176, 16, 192, 32),new Frame(192, 16, 208, 32)};
private static readonly Frame[] Frames303_rcLeft={new Frame(216, 152, 232, 168),new Frame(232, 152, 248, 168)};
private static readonly Frame[] Frames303_rcRight={new Frame(216, 168, 232, 184),new Frame(232, 168, 248, 184)};
private static readonly Frame[] Frames304_rc={new Frame(0, 176, 24, 192),new Frame(24, 176, 48, 192),new Frame(48, 176, 72, 192),new Frame(72, 176, 96, 192)};
private static readonly Frame[] Frames305_rcLeft={new Frame(160, 144, 176, 160),new Frame(176, 144, 192, 160)};
private static readonly Frame[] Frames305_rcRight={new Frame(160, 160, 176, 176),new Frame(176, 160, 192, 176)};
private static readonly Frame[] Frames306_rcLeft={new Frame(240, 96, 280, 128),new Frame(280, 96, 320, 128)};
private static readonly Frame[] Frames306_rcRight={new Frame(160, 152, 200, 184),new Frame(200, 152, 240, 184)};
private static readonly Frame[] Frames307_rcLeft={new Frame(0, 32, 16, 48),new Frame(16, 32, 32, 48)};
private static readonly Frame[] Frames307_rcRight={new Frame(0, 48, 16, 64),new Frame(16, 48, 32, 64)};
private static readonly Frame[] Frames308_rcLeft={new Frame(128, 112, 144, 128),new Frame(144, 112, 160, 128)};
private static readonly Frame[] Frames308_rcRight={new Frame(128, 128, 144, 144),new Frame(144, 128, 160, 144)};
private static readonly Frame[] Frames309_rcLeft={new Frame(0, 0, 16, 16),new Frame(16, 0, 32, 16)};
private static readonly Frame[] Frames309_rcRight={new Frame(0, 16, 16, 32),new Frame(16, 16, 32, 32)};
private static readonly Frame[] Frames310_rcLeft={new Frame(32, 0, 56, 16),new Frame(56, 0, 80, 16),new Frame(80, 0, 104, 16),new Frame(104, 0, 128, 16),new Frame(128, 0, 152, 16)};
private static readonly Frame[] Frames310_rcRight={new Frame(32, 16, 56, 32),new Frame(56, 16, 80, 32),new Frame(80, 16, 104, 32),new Frame(104, 16, 128, 32),new Frame(128, 16, 152, 32)};
private static readonly Frame[] Frames311_rcLeft={new Frame(0, 32, 24, 56),new Frame(24, 32, 48, 56),new Frame(48, 32, 72, 56),new Frame(72, 32, 96, 56),new Frame(96, 32, 120, 56),new Frame(120, 32, 144, 56),new Frame(144, 32, 168, 56)};
private static readonly Frame[] Frames311_rcRight={new Frame(0, 56, 24, 80),new Frame(24, 56, 48, 80),new Frame(48, 56, 72, 80),new Frame(72, 56, 96, 80),new Frame(96, 56, 120, 80),new Frame(120, 56, 144, 80),new Frame(144, 56, 168, 80)};
private static readonly Frame[] Frames312_rcLeft={new Frame(0, 160, 16, 176),new Frame(16, 160, 32, 176),new Frame(32, 160, 48, 176),new Frame(48, 160, 64, 176),new Frame(64, 160, 80, 176)};
private static readonly Frame[] Frames312_rcRight={new Frame(0, 176, 16, 192),new Frame(16, 176, 32, 192),new Frame(32, 176, 48, 192),new Frame(48, 176, 64, 192),new Frame(64, 176, 80, 192)};
private static readonly Frame[] Frames313_rcLeft={new Frame(128, 0, 144, 16),new Frame(144, 0, 160, 16),new Frame(160, 0, 176, 16),new Frame(176, 0, 192, 16),new Frame(192, 0, 208, 16),new Frame(208, 0, 224, 16),new Frame(224, 0, 240, 16),new Frame(240, 0, 256, 16),new Frame(256, 0, 272, 16),new Frame(272, 0, 288, 16),new Frame(288, 0, 304, 16),new Frame(128, 0, 144, 16),new Frame(176, 0, 192, 16),new Frame(304, 0, 320, 16)};
private static readonly Frame[] Frames313_rcRight={new Frame(128, 16, 144, 32),new Frame(144, 16, 160, 32),new Frame(160, 16, 176, 32),new Frame(176, 16, 192, 32),new Frame(192, 16, 208, 32),new Frame(208, 16, 224, 32),new Frame(224, 16, 240, 32),new Frame(240, 16, 256, 32),new Frame(256, 16, 272, 32),new Frame(272, 16, 288, 32),new Frame(288, 16, 304, 32),new Frame(128, 16, 144, 32),new Frame(176, 16, 192, 32),new Frame(304, 16, 320, 32)};
private static readonly Frame[] Frames314_rc={new Frame(64, 64, 80, 80),new Frame(80, 64, 96, 80),new Frame(96, 64, 112, 80)};
private static readonly Frame[] Frames315_rcLeft={new Frame(128, 0, 144, 16),new Frame(160, 0, 176, 16),new Frame(176, 0, 192, 16),new Frame(192, 0, 208, 16)};
private static readonly Frame[] Frames315_rcRight={new Frame(128, 16, 144, 32),new Frame(160, 16, 176, 32),new Frame(176, 16, 192, 32),new Frame(192, 16, 208, 32)};
private static readonly Frame[] Frames316_rcLeft={new Frame(248, 32, 272, 56),new Frame(272, 32, 296, 56),new Frame(296, 32, 320, 56)};
private static readonly Frame[] Frames316_rcRight={new Frame(248, 56, 272, 80),new Frame(272, 56, 296, 80),new Frame(296, 56, 320, 80)};
private static readonly Frame[] Frames317_rcLeft={new Frame(0, 80, 32, 120),new Frame(32, 80, 64, 120),new Frame(64, 80, 96, 120),new Frame(96, 80, 128, 120)};
private static readonly Frame[] Frames317_rcRight={new Frame(0, 120, 32, 160),new Frame(32, 120, 64, 160),new Frame(64, 120, 96, 160),new Frame(96, 120, 128, 160)};
private static readonly Frame[] Frames318_rcLeft={new Frame(224, 80, 256, 120),new Frame(256, 80, 288, 120),new Frame(288, 80, 320, 120)};
private static readonly Frame[] Frames318_rcRight={new Frame(224, 120, 256, 160),new Frame(256, 120, 288, 160),new Frame(288, 120, 320, 160)};
private static readonly Frame[] Frames319_rc={new Frame(16, 0, 32, 16),new Frame(16, 0, 32, 16),new Frame(96, 80, 112, 96)};
private static readonly Frame[] Frames320_rcLeft={new Frame(16, 96, 32, 112),new Frame(48, 96, 64, 112),new Frame(96, 96, 112, 112)};
private static readonly Frame[] Frames320_rcRight={new Frame(16, 112, 32, 128),new Frame(48, 112, 64, 128),new Frame(96, 112, 112, 128)};
private static readonly Frame[] Frames321_rcLeft={new Frame(136, 152, 152, 168),new Frame(152, 152, 168, 168),new Frame(168, 152, 184, 168)};
private static readonly Frame[] Frames321_rcRight={new Frame(136, 168, 152, 184),new Frame(152, 168, 168, 184),new Frame(168, 168, 184, 184)};
private static readonly Frame[] Frames322_rc={new Frame(272, 216, 296, 240),new Frame(296, 216, 320, 240),new Frame(160, 216, 184, 240)};
private static readonly Frame[] Frames323_rc={new Frame(216, 32, 232, 56),new Frame(232, 32, 248, 56),new Frame(216, 56, 232, 80),new Frame(232, 56, 248, 80)};
private static readonly Frame[] Frames325_rc={new Frame(240, 96, 272, 128),new Frame(272, 96, 304, 128),new Frame(240, 128, 272, 160),new Frame(240, 0, 256, 96),new Frame(256, 0, 272, 96),new Frame(272, 0, 288, 96),new Frame(288, 0, 304, 96)};
private static readonly Frame[] Frames326_rcItoh={new Frame(0, 128, 16, 152),new Frame(16, 128, 32, 152),new Frame(32, 128, 48, 152),new Frame(48, 128, 64, 152),new Frame(64, 128, 80, 152),new Frame(80, 128, 96, 152),new Frame(96, 128, 112, 152),new Frame(112, 128, 128, 152)};
private static readonly Frame[] Frames326_rcSu={new Frame(128, 128, 144, 152),new Frame(144, 128, 160, 152),new Frame(160, 128, 176, 152),new Frame(176, 128, 192, 152),new Frame(192, 128, 208, 152),new Frame(208, 128, 224, 152),new Frame(224, 128, 240, 152),new Frame(32, 152, 48, 176)};
private static readonly Frame[] Frames327_rc={new Frame(240, 80, 256, 96),new Frame(256, 80, 272, 96)};
private static readonly Frame[] Frames329_rc={new Frame(48, 0, 64, 16),new Frame(64, 0, 80, 16)};
private static readonly Frame[] Frames330_rc={new Frame(144, 136, 160, 152),new Frame(160, 136, 176, 152),new Frame(176, 136, 192, 152)};
private static readonly Frame[] Frames331_rc={new Frame(288, 80, 304, 96),new Frame(304, 80, 320, 96),new Frame(288, 96, 304, 112),new Frame(304, 96, 320, 112)};
private static readonly Frame[] Frames332_rc={new Frame(144, 96, 168, 120),new Frame(168, 96, 192, 120),new Frame(192, 96, 216, 120)};
private static readonly Frame[] Frames333_rc={new Frame(80, 120, 104, 144),new Frame(104, 120, 128, 144)};
private static readonly Frame[] Frames334_rcLeft={new Frame(160, 184, 168, 200),new Frame(168, 184, 176, 200)};
private static readonly Frame[] Frames334_rcRight={new Frame(176, 184, 184, 200),new Frame(184, 184, 192, 200)};
private static readonly Frame[] Frames335_rc={new Frame(0, 16, 16, 32),new Frame(16, 16, 32, 32),new Frame(32, 16, 48, 32)};
private static readonly Frame[] Frames337_rcLeft={new Frame(256, 112, 288, 152),new Frame(288, 112, 320, 152)};
private static readonly Frame[] Frames338_rcLeft={new Frame(288, 0, 304, 16),new Frame(304, 0, 320, 16)};
private static readonly Frame[] Frames338_rcRight={new Frame(288, 16, 304, 32),new Frame(304, 16, 320, 32)};
private static readonly Frame[] Frames340_rcLeft={new Frame(0, 0, 48, 40),new Frame(48, 0, 96, 40),new Frame(96, 0, 144, 40),new Frame(144, 0, 192, 40),new Frame(192, 0, 240, 40),new Frame(240, 0, 288, 40),new Frame(0, 80, 48, 120),new Frame(48, 80, 96, 120),new Frame(96, 80, 144, 120),new Frame(144, 80, 192, 120),new Frame(192, 80, 240, 120)};
private static readonly Frame[] Frames340_rcRight={new Frame(0, 40, 48, 80),new Frame(48, 40, 96, 80),new Frame(96, 40, 144, 80),new Frame(144, 40, 192, 80),new Frame(192, 40, 240, 80),new Frame(240, 40, 288, 80),new Frame(0, 120, 48, 160),new Frame(48, 120, 96, 160),new Frame(96, 120, 144, 160),new Frame(144, 120, 192, 160),new Frame(192, 120, 240, 160)};
private static readonly Frame[] Frames341_rc={new Frame(288, 32, 320, 48),new Frame(288, 48, 320, 64),new Frame(288, 64, 320, 80)};
private static readonly Frame[] Frames342_rc={new Frame(240, 48, 280, 88),new Frame(240, 88, 280, 128),new Frame(280, 48, 320, 88)};
private static readonly Frame[] Frames344_rc={new Frame(272, 0, 296, 16),new Frame(296, 0, 320, 16)};
private static readonly Frame[] Frames345_rc={new Frame(128, 176, 144, 192),new Frame(144, 176, 160, 192),new Frame(160, 176, 176, 192),new Frame(176, 176, 192, 192)};
private static readonly Frame[] Frames347_rc={new Frame(256, 48, 272, 64),new Frame(272, 48, 288, 64),new Frame(288, 48, 304, 64),new Frame(304, 48, 320, 64)};
private static readonly Frame[] Frames348_rc={new Frame(128, 152, 160, 176),new Frame(160, 152, 192, 176)};
private static readonly Frame[] Frames350_rcLeft={new Frame(0, 160, 24, 184),new Frame(24, 160, 48, 184),new Frame(48, 160, 72, 184),new Frame(72, 160, 96, 184),new Frame(96, 160, 120, 184),new Frame(120, 160, 144, 184),new Frame(144, 160, 168, 184)};
private static readonly Frame[] Frames350_rcRight={new Frame(0, 184, 24, 208),new Frame(24, 184, 48, 208),new Frame(48, 184, 72, 208),new Frame(72, 184, 96, 208),new Frame(96, 184, 120, 208),new Frame(120, 184, 144, 208),new Frame(144, 184, 168, 208)};
private static readonly Frame[] Frames351_rc={new Frame(0, 96, 32, 136),new Frame(32, 96, 64, 136),new Frame(64, 96, 96, 136),new Frame(96, 96, 128, 136),new Frame(128, 96, 160, 136),new Frame(0, 176, 32, 216),new Frame(32, 176, 64, 216),new Frame(64, 176, 96, 216),new Frame(96, 176, 128, 216)};
private static readonly Frame[] Frames352_rc={new Frame(304, 48, 320, 64),new Frame(224, 48, 240, 64),new Frame(32, 80, 48, 96),new Frame(0, 80, 16, 96),new Frame(224, 216, 240, 240),new Frame(192, 216, 208, 240),new Frame(48, 16, 64, 32),new Frame(0, 16, 16, 32),new Frame(112, 192, 128, 216),new Frame(80, 192, 96, 216),new Frame(304, 0, 320, 16),new Frame(224, 0, 240, 16),new Frame(176, 32, 192, 48),new Frame(176, 32, 192, 48),new Frame(240, 16, 256, 32),new Frame(224, 16, 240, 32),new Frame(208, 16, 224, 32),new Frame(192, 16, 208, 32),new Frame(280, 128, 320, 152),new Frame(280, 152, 320, 176),new Frame(32, 112, 48, 128),new Frame(0, 112, 16, 128),new Frame(80, 0, 96, 16),new Frame(112, 0, 128, 16),new Frame(16, 152, 32, 176),new Frame(0, 152, 16, 176),new Frame(48, 16, 64, 32),new Frame(48, 0, 64, 16)};
private static readonly Frame[] Frames353_rc={new Frame(168, 160, 184, 184),new Frame(184, 160, 200, 184),new Frame(168, 184, 184, 208),new Frame(184, 184, 200, 208)};
private static readonly Frame[] Frames353_rcLeft={new Frame(200, 160, 216, 176),new Frame(216, 160, 232, 176)};
private static readonly Frame[] Frames353_rcRight={new Frame(200, 176, 216, 192),new Frame(216, 176, 232, 192)};
private static readonly Frame[] Frames355_rc={new Frame(80, 16, 96, 32),new Frame(80, 96, 96, 112),new Frame(128, 16, 144, 32),new Frame(208, 96, 224, 112)};
private static readonly Frame[] Frames356_rcRight={new Frame(240, 128, 280, 152),new Frame(240, 152, 280, 176)};
private static readonly Frame[] Frames358_rc={new Frame(208, 8, 224, 32),new Frame(224, 8, 240, 32),new Frame(240, 8, 256, 32),new Frame(256, 8, 272, 32),new Frame(272, 8, 288, 32)};public static bool HasPort(int type){switch(type){case 0:case 1:case 2:case 3:case 4:case 5:case 6:case 7:case 8:case 9:case 10:case 11:case 12:case 13:case 14:case 15:case 16:case 17:case 18:case 19:case 20:case 21:case 22:case 23:case 24:case 25:case 26:case 27:case 28:case 29:case 30:case 31:case 32:case 33:case 34:case 35:case 36:case 37:case 38:case 39:case 40:case 41:case 42:case 43:case 44:case 45:case 46:case 47:case 48:case 49:case 50:case 51:case 52:case 53:case 54:case 55:case 56:case 57:case 58:case 59:case 60:case 61:case 62:case 63:case 64:case 65:case 66:case 67:case 68:case 69:case 70:case 71:case 72:case 73:case 74:case 75:case 76:case 77:case 78:case 79:case 80:case 81:case 82:case 83:case 84:case 85:case 86:case 87:case 88:case 89:case 90:case 91:case 92:case 93:case 94:case 95:case 96:case 97:case 98:case 99:case 100:case 101:case 102:case 103:case 104:case 105:case 106:case 107:case 108:case 109:case 110:case 111:case 112:case 113:case 114:case 115:case 116:case 117:case 118:case 119:case 120:case 121:case 122:case 123:case 124:case 125:case 126:case 127:case 128:case 129:case 130:case 131:case 132:case 133:case 134:case 135:case 136:case 137:case 138:case 139:case 140:case 141:case 142:case 143:case 144:case 145:case 146:case 147:case 148:case 149:case 150:case 151:case 152:case 153:case 154:case 155:case 156:case 157:case 158:case 159:case 160:case 161:case 162:case 163:case 164:case 165:case 166:case 167:case 168:case 169:case 170:case 171:case 172:case 173:case 174:case 175:case 176:case 177:case 178:case 179:case 180:case 181:case 182:case 183:case 184:case 185:case 186:case 187:case 188:case 189:case 190:case 191:case 192:case 193:case 194:case 195:case 196:case 197:case 198:case 199:case 200:case 201:case 202:case 203:case 204:case 205:case 206:case 207:case 208:case 209:case 210:case 211:case 212:case 213:case 214:case 215:case 216:case 217:case 218:case 219:case 220:case 221:case 222:case 223:case 224:case 225:case 226:case 227:case 228:case 229:case 230:case 231:case 232:case 233:case 234:case 235:case 236:case 237:case 238:case 239:case 240:case 241:case 242:case 243:case 244:case 245:case 246:case 247:case 248:case 249:case 250:case 251:case 252:case 253:case 254:case 255:case 256:case 257:case 258:case 259:case 260:case 261:case 262:case 263:case 264:case 265:case 266:case 267:case 268:case 269:case 270:case 271:case 272:case 273:case 274:case 275:case 276:case 277:case 278:case 279:case 280:case 281:case 282:case 283:case 284:case 285:case 286:case 287:case 288:case 289:case 290:case 291:case 292:case 293:case 294:case 295:case 296:case 297:case 298:case 299:case 300:case 301:case 302:case 303:case 304:case 305:case 306:case 307:case 308:case 309:case 310:case 311:case 312:case 313:case 314:case 315:case 316:case 317:case 318:case 319:case 320:case 321:case 322:case 323:case 324:case 325:case 326:case 327:case 328:case 329:case 330:case 331:case 332:case 333:case 334:case 335:case 336:case 337:case 338:case 339:case 340:case 341:case 342:case 343:case 344:case 345:case 346:case 347:case 348:case 349:case 350:case 351:case 352:case 353:case 354:case 355:case 356:case 357:case 358:case 359:case 360:return true;default:return false;}}
private void RunPort(){switch(Type){case 0:Act0();break;case 1:Act1();break;case 2:Act2();break;case 3:Act3();break;case 4:Act4();break;case 5:Act5();break;case 6:Act6();break;case 7:Act7();break;case 8:Act8();break;case 9:Act9();break;case 10:Act10();break;case 11:Act11();break;case 12:Act12();break;case 13:Act13();break;case 14:Act14();break;case 15:Act15();break;case 16:Act16();break;case 17:Act17();break;case 18:Act18();break;case 19:Act19();break;case 20:Act20();break;case 21:Act21();break;case 22:Act22();break;case 23:Act23();break;case 24:Act24();break;case 25:Act25();break;case 26:Act26();break;case 27:Act27();break;case 28:Act28();break;case 29:Act29();break;case 30:Act30();break;case 31:Act31();break;case 32:Act32();break;case 33:Act33();break;case 34:Act34();break;case 35:Act35();break;case 36:Act36();break;case 37:Act37();break;case 38:Act38();break;case 39:Act39();break;case 40:Act40();break;case 41:Act41();break;case 42:Act42();break;case 43:Act43();break;case 44:Act44();break;case 45:Act45();break;case 46:Act46();break;case 47:Act47();break;case 48:Act48();break;case 49:Act49();break;case 50:Act50();break;case 51:Act51();break;case 52:Act52();break;case 53:Act53();break;case 54:Act54();break;case 55:Act55();break;case 56:Act56();break;case 57:Act57();break;case 58:Act58();break;case 59:Act59();break;case 60:Act60();break;case 61:Act61();break;case 62:Act62();break;case 63:Act63();break;case 64:Act64();break;case 65:Act65();break;case 66:Act66();break;case 67:Act67();break;case 68:Act68();break;case 69:Act69();break;case 70:Act70();break;case 71:Act71();break;case 72:Act72();break;case 73:Act73();break;case 74:Act74();break;case 75:Act75();break;case 76:Act76();break;case 77:Act77();break;case 78:Act78();break;case 79:Act79();break;case 80:Act80();break;case 81:Act81();break;case 82:Act82();break;case 83:Act83();break;case 84:Act84();break;case 85:Act85();break;case 86:Act86();break;case 87:Act87();break;case 88:Act88();break;case 89:Act89();break;case 90:Act90();break;case 91:Act91();break;case 92:Act92();break;case 93:Act93();break;case 94:Act94();break;case 95:Act95();break;case 96:Act96();break;case 97:Act97();break;case 98:Act98();break;case 99:Act99();break;case 100:Act100();break;case 101:Act101();break;case 102:Act102();break;case 103:Act103();break;case 104:Act104();break;case 105:Act105();break;case 106:Act106();break;case 107:Act107();break;case 108:Act108();break;case 109:Act109();break;case 110:Act110();break;case 111:Act111();break;case 112:Act112();break;case 113:Act113();break;case 114:Act114();break;case 115:Act115();break;case 116:Act116();break;case 117:Act117();break;case 118:Act118();break;case 119:Act119();break;case 120:Act120();break;case 121:Act121();break;case 122:Act122();break;case 123:Act123();break;case 124:Act124();break;case 125:Act125();break;case 126:Act126();break;case 127:Act127();break;case 128:Act128();break;case 129:Act129();break;case 130:Act130();break;case 131:Act131();break;case 132:Act132();break;case 133:Act133();break;case 134:Act134();break;case 135:Act135();break;case 136:Act136();break;case 137:Act137();break;case 138:Act138();break;case 139:Act139();break;case 140:Act140();break;case 141:Act141();break;case 142:Act142();break;case 143:Act143();break;case 144:Act144();break;case 145:Act145();break;case 146:Act146();break;case 147:Act147();break;case 148:Act148();break;case 149:Act149();break;case 150:Act150();break;case 151:Act151();break;case 152:Act152();break;case 153:Act153();break;case 154:Act154();break;case 155:Act155();break;case 156:Act156();break;case 157:Act157();break;case 158:Act158();break;case 159:Act159();break;case 160:Act160();break;case 161:Act161();break;case 162:Act162();break;case 163:Act163();break;case 164:Act164();break;case 165:Act165();break;case 166:Act166();break;case 167:Act167();break;case 168:Act168();break;case 169:Act169();break;case 170:Act170();break;case 171:Act171();break;case 172:Act172();break;case 173:Act173();break;case 174:Act174();break;case 175:Act175();break;case 176:Act176();break;case 177:Act177();break;case 178:Act178();break;case 179:Act179();break;case 180:Act180();break;case 181:Act181();break;case 182:Act182();break;case 183:Act183();break;case 184:Act184();break;case 185:Act185();break;case 186:Act186();break;case 187:Act187();break;case 188:Act188();break;case 189:Act189();break;case 190:Act190();break;case 191:Act191();break;case 192:Act192();break;case 193:Act193();break;case 194:Act194();break;case 195:Act195();break;case 196:Act196();break;case 197:Act197();break;case 198:Act198();break;case 199:Act199();break;case 200:Act200();break;case 201:Act201();break;case 202:Act202();break;case 203:Act203();break;case 204:Act204();break;case 205:Act205();break;case 206:Act206();break;case 207:Act207();break;case 208:Act208();break;case 209:Act209();break;case 210:Act210();break;case 211:Act211();break;case 212:Act212();break;case 213:Act213();break;case 214:Act214();break;case 215:Act215();break;case 216:Act216();break;case 217:Act217();break;case 218:Act218();break;case 219:Act219();break;case 220:Act220();break;case 221:Act221();break;case 222:Act222();break;case 223:Act223();break;case 224:Act224();break;case 225:Act225();break;case 226:Act226();break;case 227:Act227();break;case 228:Act228();break;case 229:Act229();break;case 230:Act230();break;case 231:Act231();break;case 232:Act232();break;case 233:Act233();break;case 234:Act234();break;case 235:Act235();break;case 236:Act236();break;case 237:Act237();break;case 238:Act238();break;case 239:Act239();break;case 240:Act240();break;case 241:Act241();break;case 242:Act242();break;case 243:Act243();break;case 244:Act244();break;case 245:Act245();break;case 246:Act246();break;case 247:Act247();break;case 248:Act248();break;case 249:Act249();break;case 250:Act250();break;case 251:Act251();break;case 252:Act252();break;case 253:Act253();break;case 254:Act254();break;case 255:Act255();break;case 256:Act256();break;case 257:Act257();break;case 258:Act258();break;case 259:Act259();break;case 260:Act260();break;case 261:Act261();break;case 262:Act262();break;case 263:Act263();break;case 264:Act264();break;case 265:Act265();break;case 266:Act266();break;case 267:Act267();break;case 268:Act268();break;case 269:Act269();break;case 270:Act270();break;case 271:Act271();break;case 272:Act272();break;case 273:Act273();break;case 274:Act274();break;case 275:Act275();break;case 276:Act276();break;case 277:Act277();break;case 278:Act278();break;case 279:Act279();break;case 280:Act280();break;case 281:Act281();break;case 282:Act282();break;case 283:Act283();break;case 284:Act284();break;case 285:Act285();break;case 286:Act286();break;case 287:Act287();break;case 288:Act288();break;case 289:Act289();break;case 290:Act290();break;case 291:Act291();break;case 292:Act292();break;case 293:Act293();break;case 294:Act294();break;case 295:Act295();break;case 296:Act296();break;case 297:Act297();break;case 298:Act298();break;case 299:Act299();break;case 300:Act300();break;case 301:Act301();break;case 302:Act302();break;case 303:Act303();break;case 304:Act304();break;case 305:Act305();break;case 306:Act306();break;case 307:Act307();break;case 308:Act308();break;case 309:Act309();break;case 310:Act310();break;case 311:Act311();break;case 312:Act312();break;case 313:Act313();break;case 314:Act314();break;case 315:Act315();break;case 316:Act316();break;case 317:Act317();break;case 318:Act318();break;case 319:Act319();break;case 320:Act320();break;case 321:Act321();break;case 322:Act322();break;case 323:Act323();break;case 324:Act324();break;case 325:Act325();break;case 326:Act326();break;case 327:Act327();break;case 328:Act328();break;case 329:Act329();break;case 330:Act330();break;case 331:Act331();break;case 332:Act332();break;case 333:Act333();break;case 334:Act334();break;case 335:Act335();break;case 336:Act336();break;case 337:Act337();break;case 338:Act338();break;case 339:Act339();break;case 340:Act340();break;case 341:Act341();break;case 342:Act342();break;case 343:Act343();break;case 344:Act344();break;case 345:Act345();break;case 346:Act346();break;case 347:Act347();break;case 348:Act348();break;case 349:Act349();break;case 350:Act350();break;case 351:Act351();break;case 352:Act352();break;case 353:Act353();break;case 354:Act354();break;case 355:Act355();break;case 356:Act356();break;case 357:Act357();break;case 358:Act358();break;case 359:Act359();break;case 360:Act360();break;}}
private void Act0()
{
	Frame rect = new Frame(0, 0, 16, 16);

	if (this.act_no == 0)
	{
		this.act_no = 1;

		if (this.direct == 2)
			this.y += 16 * 0x200;
	}

	this.rect = rect;
}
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
private void Act3()
{
	if (++this.count1 > 100)
		Remove();

	Frame rect = new Frame(0, 0, 0, 0);
	this.rect = rect;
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
private void Act10()
{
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
				SetNpChar(11, this.x, this.y + (4 * 0x200), xm, ym, 0, null, 0x100);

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
			if ((this.flag & 5) != 0)
				this.xm = 0;

			if (this.y + (16 * 0x200) < Game.Player.Y)
				this.damage = 5;
			else
				this.damage = 0;

			if ((this.flag & 8) != 0)
			{
				this.act_no = 5;
				this.act_wait = 0;
				this.ani_no = 2;
				PlaySoundObject(26, SOUND_MODE_PLAY);
				SetQuake(30);
				this.damage = 0;
			}

			break;

		case 5:
			this.xm = 0;

			if (++this.act_wait > 3)
			{
				this.act_no = 1;
				this.act_wait = 0;
			}

			break;
	}

	this.ym += 0x20;
	if (this.ym > 0x5FF)
		this.ym = 0x5FF;

	this.x += this.xm;
	this.y += this.ym;





	if (this.x < Game.Player.X)
		this.direct = 2;
	else
		this.direct = 0;

	if (this.direct == 0)
		this.rect = Frames10_rect_left[this.ani_no];
	else
		this.rect = Frames10_rect_right[this.ani_no];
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
private void Act19()
{
	int i;

	switch (this.act_no)
	{
		case 0:
			for (i = 0; i < 0x10; ++i)
				SetNpChar(4, this.x + (Random(-12, 12) * 0x200), this.y + (Random(-12, 12) * 0x200), Random(-341, 341), Random(-0x600, 0), 0, null, 0x100);

			this.y += 10 * 0x200;
			this.act_no = 1;
			this.ani_no = 3;
			this.ym = -0x100;
			PlaySoundObject(12, SOUND_MODE_PLAY);
			PlaySoundObject(26, SOUND_MODE_PLAY);
			SetQuake(30);
			goto case 1;
case 1:
			this.ym += 0x10;

			if (this.ym > 0 && (this.flag & 8) != 0)
			{
				this.act_no = 2;
				this.ani_no = 2;
				this.act_wait = 0;
				PlaySoundObject(26, SOUND_MODE_PLAY);
				SetQuake(30);
			}

			break;

		case 2:
			if (++this.act_wait > 0x10)
			{
				this.act_no = 3;
				this.ani_no = 0;
				this.ani_wait = 0;
			}

			break;

		case 3:
			if (Random(0, 100) == 0)
			{
				this.act_no = 4;
				this.act_wait = 0;
				this.ani_no = 1;
			}

			break;

		case 4:
			if (++this.act_wait > 0x10)
			{
				this.act_no = 3;
				this.ani_no = 0;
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
		this.rect = Frames19_rect_left[this.ani_no];
	else
		this.rect = Frames19_rect_right[this.ani_no];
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
private void Act30()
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
	}
	else
	{
		if (this.act_no == 0)
		{
			this.act_no = 1;
			this.y += 16 * 0x200;
			this.ani_no = 2;
		}

		if (++this.act_wait > 100)
		{
			this.act_wait = 0;
			SetCaret(this.x, this.y - (2 * 0x200), CARET_ZZZ, DIR_LEFT);
		}
	}

	this.rect = Frames30_rc[this.ani_no];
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
private void Act37()
{


	if (++this.ani_wait > 1)
	{
		this.ani_wait = 0;
		++this.ani_no;
	}

	if (this.ani_no > 1)
		this.ani_no = 0;

	this.rect = Frames37_rect[this.ani_no];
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
private void Act59()
{


	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			goto case 1;
case 1:
			if (this.x - (64 * 0x200) < Game.Player.X && this.x + (64 * 0x200) > Game.Player.X && this.y - (64 * 0x200) < Game.Player.Y && this.y + (64 * 0x200) > Game.Player.Y)
			{
				this.act_no = 2;
				this.ani_wait = 0;
			}

			break;

		case 2:
			if (++this.ani_wait > 2)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no == 2)
				this.act_no = 3;

			break;

		case 3:
			if (this.x - (64 * 0x200) < Game.Player.X && this.x + (64 * 0x200) > Game.Player.X && this.y - (64 * 0x200) < Game.Player.Y && this.y + (64 * 0x200) > Game.Player.Y)
			{

			}
			else
			{
				this.act_no = 4;
				this.ani_wait = 0;
			}

			break;

		case 4:
			if (++this.ani_wait > 2)
			{
				this.ani_wait = 0;
				--this.ani_no;
			}

			if (this.ani_no == 0)
				this.act_no = 1;

			break;
	}

	if (this.shock != 0)
		this.rect = Frames59_rcLeft[3];
	else
		this.rect = Frames59_rcLeft[this.ani_no];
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
private void Act62()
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

	this.rect = Frames62_rcLeft[this.ani_no];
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
private void Act64()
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

			if (this.tgt_x < 100)
				++this.tgt_x;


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


			if (this.act_wait >= 8 && this.tgt_x >= 100 && this.x - (64 * 0x200) < Game.Player.X && this.x + (64 * 0x200) > Game.Player.X && this.y - (80 * 0x200) < Game.Player.Y && this.y + (48 * 0x200) > Game.Player.Y)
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


	this.ym += 0x40;
	if (this.ym > 0x5FF)
		this.ym = 0x5FF;


	this.x += this.xm;
	this.y += this.ym;


	if (this.direct == 0)
		this.rect = Frames64_rcLeft[this.ani_no];
	else
		this.rect = Frames64_rcRight[this.ani_no];
}
private void Act65()
{
	switch (this.act_no)
	{
		case 0:
			this.tgt_x = this.x;
			this.tgt_y = this.y;
			this.count1 = 120;
			this.act_no = 1;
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
			if (Game.Player.X < this.x)
				this.direct = 0;
			else
				this.direct = 2;

			if (this.tgt_y < this.y)
				this.ym -= 0x10;
			if (this.tgt_y > this.y)
				this.ym += 0x10;

			if (this.ym > 0x300)
				this.ym = 0x300;
			if (this.ym < -0x300)
				this.ym = -0x300;

			break;
	}

	this.x += this.xm;
	this.y += this.ym;





	if (++this.ani_wait > 1)
	{
		this.ani_wait = 0;
		++this.ani_no;
	}

	if (this.ani_no > 2)
		this.ani_no = 0;

	if (this.direct == 0)
		this.rect = Frames65_rect_left[this.ani_no];
	else
		this.rect = Frames65_rect_right[this.ani_no];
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
private void Act71()
{
	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.tgt_x = this.x;
			this.tgt_y = this.y;
			this.ym = 0x80;
			goto case 1;
case 1:
			if (this.tgt_y < this.y)
				this.ym -= 8;
			if (this.tgt_y > this.y)
				this.ym += 8;

			if (this.ym > 0x100)
				this.ym = 0x100;
			if (this.ym < -0x100)
				this.ym = -0x100;

			break;
	}

	this.x += this.xm;
	this.y += this.ym;





	if (++this.ani_wait > 4)
	{
		this.ani_wait = 0;
		++this.ani_no;
	}

	if (this.ani_no > 1)
		this.ani_no = 0;

	if (this.shock != 0)
		this.ani_no = 2;

	if (this.direct == 0)
		this.rect = Frames71_rcLeft[this.ani_no];
	else
		this.rect = Frames71_rcRight[this.ani_no];
}
private void Act72()
{
	if (this.direct == 0)
	{
		if (++this.ani_wait > 1)
		{
			this.ani_wait = 0;
			++this.ani_no;
		}

		if (this.ani_no > 1)
		{
			this.ani_no = 0;
			return;
		}

		if (Game.Player.X < this.x + (((WINDOW_WIDTH / 2) + 160) * 0x200) && Game.Player.X > this.x - (((WINDOW_WIDTH / 2) + 160) * 0x200) && Game.Player.Y < this.y + (((WINDOW_HEIGHT / 2) + 120) * 0x200) && Game.Player.Y > this.y - (((WINDOW_HEIGHT / 2) + 120) * 0x200))
		{
			if (++this.act_no % 2 != 0)
				SetNpChar(73, this.x, this.y, Random(-0x200, 0x200) * 2, Random(-0x200, 0x80) * 3, 0, null, 0x100);

			SetNpChar(73, this.x, this.y, Random(-0x200, 0x200) * 2, Random(-0x200, 0x80) * 3, 0, null, 0x100);
		}
	}



	this.rect = Frames72_rect[this.ani_no];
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
private void Act76()
{
	this.rect.left = this.code_event * 16;
	this.rect.top = 0;
	this.rect.right = this.rect.left + 16;
	this.rect.bottom = 16;
}
private void Act77()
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
		this.rect = Frames77_rc[this.ani_no];
	else
		this.rect = Frames77_rc[2];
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
private void Act119()
{
	Frame rc = new Frame(248, 184, 272, 200);

	this.rect = rc;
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
private void Act220()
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
		this.rect = Frames220_rcLeft[this.ani_no];
	else
		this.rect = Frames220_rcRight[this.ani_no];
}
private void Act221()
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
			if (Random(0, 60) == 1)
			{
				this.act_no = 2;
				this.act_wait = 0;
				this.ani_no = 1;
			}

			if (Random(0, 60) == 1)
			{
				this.act_no = 10;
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
			this.act_no = 11;
			this.act_wait = Random(0, 16);
			this.ani_no = 2;
			this.ani_wait = 0;

			if (Random(0, 9) % 2 != 0)
				this.direct = 0;
			else
				this.direct = 2;
			goto case 11;
case 11:
			if (this.direct == 0 && (this.flag & 1) != 0)
				this.direct = 2;
			else if (this.direct == 2 && (this.flag & 4) != 0)
				this.direct = 0;

			if (this.direct == 0)
				this.xm = -0x200;
			else
				this.xm = 0x200;

			if (++this.ani_wait > 4)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 5)
				this.ani_no = 2;

			if (++this.act_wait > 32)
				this.act_no = 0;

			break;
	}

	this.ym += 0x20;
	if (this.ym > 0x5FF)
		this.ym = 0x5FF;

	this.x += this.xm;
	this.y += this.ym;

	if (this.direct == 0)
		this.rect = Frames221_rcLeft[this.ani_no];
	else
		this.rect = Frames221_rcRight[this.ani_no];
}
private void Act222()
{
	Frame rc = new Frame(96, 168, 112, 200);

	if (this.act_no == 0)
	{
		++this.act_no;
		this.y -= 8 * 0x200;
	}

	this.rect = rc;
}
private void Act223()
{




	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.ani_no = 0;
			this.ani_wait = 0;
			goto case 1;
case 1:
			if (Random(0, 160) == 1)
			{
				this.act_no = 2;
				this.act_wait = 0;
				this.ani_no = 1;
			}

			break;

		case 2:
			if (++this.act_wait > 12)
			{
				this.act_no = 1;
				this.ani_no = 0;
			}

			break;

		case 3:
			this.ani_no = 2;
			break;
	}

	if (this.act_no < 2 && Game.Player.Y < this.y + (16 * 0x200) && Game.Player.Y > this.y - (16 * 0x200))
	{
		if (Game.Player.X < this.x)
			this.direct = 0;
		else
			this.direct = 2;
	}

	if (this.direct == 0)
		this.rect = Frames223_rcLeft[this.ani_no];
	else
		this.rect = Frames223_rcRight[this.ani_no];
}
private void Act224()
{




	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.ani_no = 0;
			this.ani_wait = 0;
			goto case 1;
case 1:
			if (Random(0, 160) == 1)
			{
				this.act_no = 2;
				this.act_wait = 0;
				this.ani_no = 1;
			}

			break;

		case 2:
			if (++this.act_wait > 12)
			{
				this.act_no = 1;
				this.ani_no = 0;
			}

			break;
	}

	if (this.act_no < 2 && Game.Player.Y < this.y + (16 * 0x200) && Game.Player.Y > this.y - (16 * 0x200))
	{
		if (Game.Player.X < this.x)
			this.direct = 0;
		else
			this.direct = 2;
	}

	if (this.direct == 0)
		this.rect = Frames224_rcLeft[this.ani_no];
	else
		this.rect = Frames224_rcRight[this.ani_no];
}
private void Act225()
{




	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.ani_no = 0;
			this.ani_wait = 0;
			goto case 1;
case 1:
			if (Random(0, 160) == 1)
			{
				this.act_no = 2;
				this.act_wait = 0;
				this.ani_no = 1;
			}

			break;

		case 2:
			if (++this.act_wait > 12)
			{
				this.act_no = 1;
				this.ani_no = 0;
			}

			break;
	}

	if (this.direct == 0)
		this.rect = Frames225_rcLeft[this.ani_no];
	else
		this.rect = Frames225_rcRight[this.ani_no];
}
private void Act226()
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
			if (Random(0, 60) == 1)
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
			this.act_no = 11;
			this.ani_no = 2;
			this.ani_wait = 0;
			goto case 11;
case 11:
			this.xm = 0x200;

			if (++this.ani_wait > 4)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 5)
				this.ani_no = 2;

			++this.act_wait;

			break;

		case 20:
			this.xm = 0;
			this.ani_no = 6;
			break;
	}

	this.ym += 0x20;
	if (this.ym > 0x5FF)
		this.ym = 0x5FF;

	this.x += this.xm;
	this.y += this.ym;

	this.rect = Frames226_rcRight[this.ani_no];
}
private void Act227()
{
	Frame rc = new Frame(208, 32, 224, 48);
	this.rect = rc;
}
private void Act228()
{




	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.y -= 8 * 0x200;
			goto case 1;
case 1:
			this.xm = 0;
			this.act_no = 2;
			this.ani_no = 0;
			goto case 2;
case 2:
			if (this.x > Game.Player.X)
				this.direct = 0;
			else
				this.direct = 2;

			if (++this.ani_wait > 50)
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
			this.act_wait = 0;
			goto case 11;
case 11:
			if (++this.act_wait > 10)
			{
				this.act_no = 12;
				this.ani_no = 3;
				this.ym = -0x600;

				if (this.direct == 0)
					this.xm = -0x200;
				else
					this.xm = 0x200;
			}

			break;

		case 12:
			if ((this.flag & 8) != 0)
			{
				this.ani_no = 2;
				this.act_no = 13;
				this.act_wait = 0;
			}

			break;

		case 13:
			this.xm /= 2;

			if (++this.act_wait > 10)
				this.act_no = 1;

			break;
	}

	this.ym += 0x40;
	if (this.ym > 0x5FF)
		this.ym = 0x5FF;

	this.x += this.xm;
	this.y += this.ym;

	if (this.direct == 0)
		this.rect = Frames228_rcLeft[this.ani_no];
	else
		this.rect = Frames228_rcRight[this.ani_no];
}
private void Act229()
{


	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.y -= 16 * 0x200;
			break;
	}

	if (this.direct == 0)
		this.rect = Frames229_rc[0];
	else
		this.rect = Frames229_rc[1];
}
private void Act230()
{


	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.x -= 16 * 0x200;
			this.y -= 16 * 0x200;
			break;
	}

	if (this.direct == 0)
		this.rect = Frames230_rc[0];
	else
		this.rect = Frames230_rc[1];
}
private void Act231()
{
	int i;



	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			goto case 1;
case 1:
			this.ani_no = 0;
			break;

		case 10:
			this.act_no = 11;
			this.act_wait = 0;
			goto case 11;
case 11:
			++this.act_wait;
			this.ym += 8;

			if ((this.flag & 8) != 0)
			{
				if (this.act_wait < 10)
					this.act_no = 12;
				else
					this.act_no = 1;
			}

			break;

		case 12:
			this.bits &= ~NPC_INTERACTABLE;
			this.act_no = 13;
			this.act_wait = 0;
			this.ani_no = 1;

			for (i = 0; i < 10; ++i)
			{
				SetNpChar(4, this.x + (Random(-16, 16) * 0x200), this.y + (Random(-8, 8) * 0x200), 0, 0, 0, null, 0x100);
				PlaySoundObject(12, SOUND_MODE_PLAY);
			}
			goto case 13;
case 13:
			this.ym -= 8;

			++this.act_wait;

			if (this.act_wait % 2 == 0)
				SetCaret(this.x - (10 * 0x200), this.y + (8 * 0x200), CARET_EXHAUST, DIR_DOWN);
			if (this.act_wait % 2 == 1)
				SetCaret(this.x + (10 * 0x200), this.y + (8 * 0x200), CARET_EXHAUST, DIR_DOWN);

			if (this.act_wait % 4 == 1)
				PlaySoundObject(34, SOUND_MODE_PLAY);

			if ((this.flag & 2) != 0 || (Game.Player.Flags & 2)!=0 || this.act_wait > 450)
			{
				if ((this.flag & 2) != 0 || (Game.Player.Flags & 2)!=0)
					this.ym = 0;

				this.act_no = 15;

				for (i = 0; i < 6; ++i)
				{
					SetNpChar(4, this.x + (Random(-16, 16) * 0x200), this.y + (Random(-8, 8) * 0x200), 0, 0, 0, null, 0x100);
					PlaySoundObject(12, SOUND_MODE_PLAY);
				}
			}

			break;

		case 15:
			this.ym += 8;
			++this.act_wait;

			if (this.ym < 0)
			{
				if (this.act_wait % 8 == 0)
					SetCaret(this.x - (10 * 0x200), this.y + (8 * 0x200), CARET_EXHAUST, DIR_DOWN);

				if (this.act_wait % 8 == 4)
					SetCaret(this.x + (10 * 0x200), this.y + (8 * 0x200), CARET_EXHAUST, DIR_DOWN);

				if (this.act_wait % 16 == 1)
					PlaySoundObject(34, SOUND_MODE_PLAY);
			}

			if ((this.flag & 8) != 0)
			{
				this.bits |= NPC_INTERACTABLE;
				this.act_no = 1;
				this.ani_no = 0;
			}

			break;
	}

	if (this.ym < -0x5FF)
		this.ym = -0x5FF;
	if (this.ym > 0x5FF)
		this.ym = 0x5FF;

	this.y += this.ym;

	this.rect = Frames231_rc[this.ani_no];
}
private void Act232()
{
	int i;

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.tgt_x = this.x;
			this.tgt_y = this.y;
			this.ym = 0x200;

			for (i = 0; i < 8; ++i)
				SetNpChar(233, this.x, this.y, 0, 0, this.direct, this, 0x100);
			goto case 1;
case 1:
			if (this.xm < 0 && (this.flag & 1) != 0)
				this.direct = 2;
			if (this.xm > 0 && (this.flag & 4) != 0)
				this.direct = 0;

			if (this.direct == 0)
				this.xm = -0x100;
			else
				this.xm = 0x100;

			if (this.y < this.tgt_y)
				this.ym += 8;
			else
				this.ym -= 8;

			if (this.ym > 0x200)
				this.ym = 0x200;
			if (this.ym < -0x200)
				this.ym = -0x200;

			if (++this.ani_wait > 5)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 2)
				this.ani_no = 0;

			break;
	}

	this.y += this.ym;
	this.x += this.xm;





	if (this.direct == 0)
		this.rect = Frames232_rcLeft[this.ani_no];
	else
		this.rect = Frames232_rcRight[this.ani_no];
}
private void Act233()
{
	int deg=0;

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;

			deg = Random(0, 0xFF);
			this.xm = GetCos(deg);
			deg = Random(0, 0xFF);
			this.ym = GetSin(deg);

			this.count1 = 120;
			this.count2 = Random(-0x20, 0x20) * 0x200;
			goto case 1;
case 1:
			if (this.pNpc.code_char == 232)
			{
				this.tgt_x = this.pNpc.x;
				this.tgt_y = this.pNpc.y;
				this.direct = this.pNpc.direct;
			}

			if (this.tgt_x < this.x)
				this.xm -= 8;
			if (this.tgt_x > this.x)
				this.xm += 8;

			if (this.tgt_y + this.count2 < this.y)
				this.ym -= 0x20;
			if (this.tgt_y + this.count2 > this.y)
				this.ym += 0x20;

			if (this.xm > 0x400)
				this.xm = 0x400;
			if (this.xm < -0x400)
				this.xm = -0x400;

			if (this.ym > 0x400)
				this.ym = 0x400;
			if (this.ym < -0x400)
				this.ym = -0x400;

			if (this.count1 < 120)
			{
				++this.count1;
				break;
			}

			if (this.x - (8 * 0x200) < Game.Player.X && this.x + (8 * 0x200) > Game.Player.X && this.y < Game.Player.Y && this.y + (176 * 0x200) > Game.Player.Y)
			{
				this.xm /= 4;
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
		this.rect = Frames233_rcLeft[this.ani_no];
	else
		this.rect = Frames233_rcRight[this.ani_no];
}
private void Act234()
{


	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.y += 16 * 0x200;
			break;
	}

	if (this.direct == 0)
		this.rect = Frames234_rc[0];
	else
		this.rect = Frames234_rc[1];
}
private void Act235()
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
			if (Random(0, 30) == 1)
			{
				this.act_no = 2;
				this.act_wait = 0;
				this.ani_no = 1;
			}

			if (Random(0, 30) == 1)
			{
				this.act_no = 10;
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
			this.act_no = 11;
			this.act_wait = Random(0, 16);
			this.ani_no = 2;
			this.ani_wait = 0;

			if (Random(0, 9) % 2 != 0)
				this.direct = 0;
			else
				this.direct = 2;
			goto case 11;
case 11:
			if (this.direct == 0 && (this.flag & 1) != 0)
				this.direct = 2;
			else if (this.direct == 2 && (this.flag & 4) != 0)
				this.direct = 0;

			if (this.direct == 0)
				this.xm = -0x400;
			else
				this.xm = 0x400;

			if (++this.ani_wait > 1)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 3)
				this.ani_no = 2;

			if (++this.act_wait > 64)
				this.act_no = 0;

			break;
	}

	this.ym += 0x20;
	if (this.ym > 0x5FF)
		this.ym = 0x5FF;

	this.x += this.xm;
	this.y += this.ym;

	if (this.ani_no == 2)
		this.hit.top = 5 * 0x200;
	else
		this.hit.top = 4 * 0x200;

	if (this.direct == 0)
		this.rect = Frames235_rcLeft[this.ani_no];
	else
		this.rect = Frames235_rcRight[this.ani_no];
}
private void Act236()
{




	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.act_wait = Random(0, 50);
			this.tgt_x = this.x;
			this.tgt_y = this.y;
			this.ym = 0;
			goto case 1;
case 1:
			if (this.act_wait != 0)
			{
				--this.act_wait;
			}
			else
			{
				this.ym = 0x200;
				this.act_no = 2;
			}

			break;

		case 2:
			if (this.x < Game.Player.X)
				this.direct = 2;
			else
				this.direct = 0;

			if (Game.Player.X < this.x + (128 * 0x200) && Game.Player.X > this.x - (128 * 0x200) && Game.Player.Y < this.y + (32 * 0x200) && Game.Player.Y > this.y - (160 * 0x200))
				++this.act_wait;

			if (this.act_wait > 80)
			{
				this.act_no = 10;
				this.act_wait = 0;
			}

			if (++this.ani_wait > 1)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 1)
				this.ani_no = 0;

			break;

		case 10:
			if (++this.act_wait > 20)
			{
				this.act_wait = 0;
				this.act_no = 20;
			}

			if (++this.ani_wait > 1)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 3)
				this.ani_no = 2;

			break;

		case 20:
			if (++this.act_wait > 60)
			{
				this.act_wait = 0;
				this.act_no = 2;
			}

			if (this.act_wait % 10 == 3)
			{
				PlaySoundObject(39, SOUND_MODE_PLAY);

				if (this.direct == 0)
					SetNpChar(237, this.x - (8 * 0x200), this.y - (8 * 0x200), -0x400, -0x400, 0, null, 0x100);
				else
					SetNpChar(237, this.x + (8 * 0x200), this.y - (8 * 0x200), 0x400, -0x400, 0, null, 0x100);
			}

			if (++this.ani_wait > 1)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 5)
				this.ani_no = 4;

			break;
	}

	if (this.y < this.tgt_y)
		this.ym += 0x10;
	else
		this.ym -= 0x10;

	if (this.ym > 0x100)
		this.ym = 0x100;
	if (this.ym < -0x100)
		this.ym = -0x100;

	this.y += this.ym;

	if (this.direct == 0)
		this.rect = Frames236_rcLeft[this.ani_no];
	else
		this.rect = Frames236_rcRight[this.ani_no];
}
private void Act237()
{
	Frame rc = new Frame(312, 32, 320, 40);

	int i;
	bool bHit;

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			goto case 1;
case 1:
			bHit = false;

			++this.act_wait;

			if ((this.flag & 0xFF) != 0)
				bHit = true;

			if (this.act_wait > 10 && (this.flag & 0x100) != 0)
				bHit = true;

			if (bHit)
			{
				for (i = 0; i < 5; ++i)
					SetCaret(this.x, this.y, CARET_BUBBLE, DIR_LEFT);

				PlaySoundObject(21, SOUND_MODE_PLAY);
				Remove();
				return;
			}

			break;
	}

	this.ym += 0x20;
	if (this.ym > 0x5FF)
		this.ym = 0x5FF;

	this.x += this.xm;
	this.y += this.ym;

	this.rect = rc;
}
private void Act238()
{
	int i;



	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.tgt_x = this.x;
			this.tgt_y = this.y;
			this.view.front = 16 * 0x200;
			this.view.back = 8 * 0x200;
			goto case 1;
case 1:
			if (this.direct == 0 && Game.Player.X < this.x && Game.Player.X > this.x - (192 * 0x200) && Game.Player.Y > this.y - (4 * 0x200) && Game.Player.Y < this.y + (8 * 0x200))
			{
				this.act_no = 10;
				this.act_wait = 0;
				this.ani_no = 2;
			}

			if (this.direct == 2 && Game.Player.X > this.x && Game.Player.X < this.x + (192 * 0x200) && Game.Player.Y > this.y - (4 * 0x200) && Game.Player.Y < this.y + (8 * 0x200))
			{
				this.act_no = 10;
				this.act_wait = 0;
				this.ani_no = 2;
			}

			break;

		case 10:
			this.damage = 0x7F;

			if (this.direct == 0)
				this.x -= 6 * 0x200;
			else
				this.x += 6 * 0x200;

			if (++this.act_wait == 8)
			{
				this.act_no = 20;
				this.act_wait = 0;

				for (i = 0; i < 4; ++i)
				{
					SetNpChar(4, this.x + (Random(-16, 16) * 0x200), this.y + (Random(-8, 8) * 0x200), 0, 0, 0, null, 0x100);
					PlaySoundObject(12, SOUND_MODE_PLAY);
				}
			}

			break;

		case 20:
			this.damage = 0;

			if (++this.act_wait > 50)
			{
				this.act_wait = 0;
				this.act_no = 30;
			}

			break;

		case 30:
			this.damage = 0;
			this.ani_no = 1;

			if (++this.act_wait == 12)
			{
				this.act_no = 1;
				this.act_wait = 0;
				this.ani_no = 0;
			}

			if (this.direct == 0)
				this.x += 4 * 0x200;
			else
				this.x -= 4 * 0x200;

			break;
	}

	if (this.direct == 0 && Game.Player.X < this.x)
		this.hit.back = 16 * 0x200;
	else if (this.direct == 2 && Game.Player.X > this.x)
		this.hit.back = 16 * 0x200;
	else
		this.hit.back = 8 * 0x200;

	this.rect = Frames238_rc[this.ani_no];
}
private void Act239()
{
	Frame rcLeft = new Frame(192, 48, 256, 80);
	Frame rcRight = new Frame(96, 112, 144, 144);

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;

			if (this.direct == 0)
			{
				this.x += 8 * 0x200;
				this.y += 16 * 0x200;
			}
			else
			{
				this.view.front = 24 * 0x200;
				this.view.back = 24 * 0x200;
				this.view.top = 8 * 0x200;
				this.view.back = 24 * 0x200;
			}

			break;
	}

	if (this.direct == 0)
		this.rect = rcLeft;
	else
		this.rect = rcRight;
}
private void Act240()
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
			if (Random(0, 60) == 1)
			{
				this.act_no = 2;
				this.act_wait = 0;
				this.ani_no = 1;
			}

			if (Random(0, 60) == 1)
			{
				this.act_no = 10;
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
			this.act_no = 11;
			this.act_wait = Random(0, 16);
			this.ani_no = 2;
			this.ani_wait = 0;

			if (Random(0, 9) % 2 != 0)
				this.direct = 0;
			else
				this.direct = 2;
			goto case 11;
case 11:
			if (this.direct == 0 && (this.flag & 1) != 0)
				this.direct = 2;
			else if (this.direct == 2 && (this.flag & 4) != 0)
				this.direct = 0;

			if (this.direct == 0)
				this.xm = -0x200;
			else
				this.xm = 0x200;

			if (++this.ani_wait > 4)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 5)
				this.ani_no = 2;

			if (++this.act_wait > 32)
				this.act_no = 0;

			break;
	}

	this.ym += 0x20;
	if (this.ym > 0x5FF)
		this.ym = 0x5FF;

	this.x += this.xm;
	this.y += this.ym;

	if (this.direct == 0)
		this.rect = Frames240_rcLeft[this.ani_no];
	else
		this.rect = Frames240_rcRight[this.ani_no];
}
private void Act241()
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

			if (this.act_wait >= 8 && this.x - (144 * 0x200) < Game.Player.X && this.x + (144 * 0x200) > Game.Player.X && this.y - (80 * 0x200) < Game.Player.Y && this.y + (80 * 0x200) > Game.Player.Y)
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

			if (this.act_wait >= 8 && this.x - (96 * 0x200) < Game.Player.X && this.x + (96 * 0x200) > Game.Player.X && this.y - (80 * 0x200) < Game.Player.Y && this.y + (96 * 0x200) > Game.Player.Y)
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
					this.xm = -0x200;
				else
					this.xm = 0x200;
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

	this.ym += 0x55;
	if (this.ym > 0x5FF)
		this.ym = 0x5FF;

	this.x += this.xm;
	this.y += this.ym;

	if (this.direct == 0)
		this.rect = Frames241_rcLeft[this.ani_no];
	else
		this.rect = Frames241_rcRight[this.ani_no];
}
private void Act242()
{
	if (this.x < 0 || this.x > Game.Map.Data.Width * 0x10 * 0x200)
	{
		VanishNpChar(this);
		return;
	}

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.tgt_x = this.x;
			this.tgt_y = this.y;
			this.act_wait = Random(0, 50);
			goto case 1;
case 1:
			if (this.act_wait != 0)
			{
				--this.act_wait;
				break;
			}

			this.act_no = 2;
			this.ym = 0x400;
			goto case 2;
case 2:
			if (this.direct == 0)
				this.xm = -0x100;
			else
				this.xm = 0x100;

			if (this.tgt_y < this.y)
				this.ym -= 0x10;
			if (this.tgt_y > this.y)
				this.ym += 0x10;

			if (this.ym > 0x300)
				this.ym = 0x300;
			if (this.ym < -0x300)
				this.ym = -0x300;

			break;
	}

	this.x += this.xm;
	this.y += this.ym;





	if (++this.ani_wait > 1)
	{
		this.ani_wait = 0;
		++this.ani_no;
	}

	if (this.ani_no > 2)
		this.ani_no = 0;

	if (this.direct == 0)
		this.rect = Frames242_rect_left[this.ani_no];
	else
		this.rect = Frames242_rect_right[this.ani_no];
}
private void Act243()
{
	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.act_wait = Random(0, 500);
			goto case 1;
case 1:
			if (this.act_wait != 0)
			{
				--this.act_wait;
			}
			else
			{
				this.act_no = 0;
				SetNpChar(242, this.x, this.y + (Random(-0x20, 0x20) * 0x200), 0, 0, this.direct, null, 0x100);
			}

			break;
	}
}
private void Act244()
{
	Frame rc = new Frame(96, 0, 104, 16);
	bool bHit;

	int i;

	this.ym += 0x40;

	bHit = false;

	if ((this.flag & 0xFF) != 0)
		bHit = true;

	if (this.act_wait > 10 && (this.flag & 0x100) != 0)
		bHit = true;

	if (bHit)
	{
		for (i = 0; i < 3; ++i)
			SetCaret(this.x, this.y + (4 * 0x200), CARET_BUBBLE, DIR_RIGHT);

		if (this.x > Game.Player.X - (256 * 0x200) && this.x < Game.Player.X + (256 * 0x200) && this.y > Game.Player.Y - (160 * 0x200) && this.y < Game.Player.Y + (160 * 0x200))
			PlaySoundObject(21, SOUND_MODE_PLAY);

		Remove();
	}
	else
	{
		if (this.ym > 0x5FF)
			this.ym = 0x5FF;

		this.y += this.ym;

		this.rect = rc;
	}
}
private void Act245()
{


	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.tgt_x = this.x;
			this.act_wait = this.code_event;
			goto case 1;
case 1:
			this.ani_no = 0;

			if (this.act_wait != 0)
			{
				--this.act_wait;
				return;
			}

			this.act_no = 10;
			this.ani_wait = 0;
			break;

		case 10:
			if (++this.ani_wait > 10)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 3)
			{
				this.ani_no = 0;
				this.act_no = 1;
				this.act_wait = this.code_flag;
				SetNpChar(244, this.x, this.y, 0, 0, 0, null, 0x100);
			}

			break;
	}

	if (this.ani_wait / 2 % 2 != 0)
		this.x = this.tgt_x;
	else
		this.x = this.tgt_x + 0x200;

	this.rect = Frames245_rc[this.ani_no];
}
private void Act246()
{


	int i;

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.y -= 4 * 0x200;
			goto case 1;
case 1:
			if (Game.Player.X < this.x + (8 * 0x200) && Game.Player.X > this.x - (8 * 0x200) && Game.Player.Y > this.y + (8 * 0x200) && Game.Player.Y < this.y + (128 * 0x200))
				this.act_no = 5;

			break;

		case 5:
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

				this.act_no = 20;
				this.ani_no = 0;
				this.ani_wait = 0;
				this.bits |= NPC_SOLID_HARD;
				this.damage = 0;
			}

			break;
	}

	if (this.act_no >= 5)
	{
		this.ym += 0x80;
		if (this.ym > 0x5FF)
			this.ym = 0x5FF;

		this.y += this.ym;
	}

	this.rect = Frames246_rcLeft[this.ani_no];
}
private void Act247()
{
	int deg=0;
	int xm, ym;





	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.y += 6 * 0x200;
			this.tgt_y = 64 * 0x200;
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

		case 20:
			this.xm = 0;
			this.ym += 0x40;

			if ((this.flag & 8) != 0)
			{
				this.act_no = 21;
				this.ani_no = 2;
			}

			break;

		case 21:
			if (Random(0, 120) == 10)
			{
				this.act_no = 22;
				this.act_wait = 0;
				this.ani_no = 3;
			}

			break;

		case 22:
			if (++this.act_wait > 8)
			{
				this.act_no = 21;
				this.ani_no = 2;
			}

			break;

		case 100:
			this.act_no = 101;
			this.act_wait = 0;
			this.ani_no = 0;
			this.xm = 0;
			this.bits |= NPC_SHOOTABLE;
			this.count2 = this.life;
			goto case 101;
case 101:
			if (Game.Player.X < this.x)
				this.direct = 0;
			else
				this.direct = 2;

			if (this.y < this.tgt_y)
				this.ym += 0x20;
			else
				this.ym -= 0x20;

			if (this.ym < -0x200)
				this.ym = -0x200;
			if (this.ym > 0x200)
				this.ym = 0x200;

			if (++this.act_wait > 200 || this.life <= this.count2 - 80)
			{
				this.act_wait = 0;
				this.act_no = 110;
			}

			break;

		case 110:
			this.act_no = 111;
			this.act_wait = 0;
			this.xm = 0;
			this.ym = 0;
			this.bits &= ~NPC_SHOOTABLE;
			goto case 111;
case 111:
			if (++this.act_wait % 2 != 0)
				this.ani_no = 5;
			else
				this.ani_no = 6;

			if (this.act_wait > 30)
			{
				this.act_wait = 0;

				if (++this.count1 % 3 == 0)
					this.act_no = 113;
				else
					this.act_no = 112;

				this.ani_no = 4;
			}

			break;

		case 112:
			if (++this.act_wait % 6 == 0)
			{
				deg = GetArktan(this.x - Game.Player.X, this.y - Game.Player.Y);
				deg += Random(-4, 4);
				ym = GetSin(deg) * 4;
				xm = GetCos(deg) * 4;

				SetNpChar(248, this.x, this.y + (4 * 0x200), xm, ym, 0, null, 0x100);
				PlaySoundObject(34, SOUND_MODE_PLAY);
			}

			if (this.act_wait > 30)
			{
				this.act_wait = 0;
				this.act_no = 150;
			}

			break;

		case 113:
			if (++this.act_wait == 10)
			{
				ym = Game.Player.Y - (64 * 0x200);
				SetNpChar(279, Game.Player.X, ym, 0, 0, 1, null, 0x100);
			}

			if (this.act_wait > 30)
			{
				this.act_wait = 0;
				this.act_no = 150;
			}

			break;

		case 150:
			this.act_no = 151;
			this.act_wait = 0;
			this.ani_no = 7;

			SetNpChar(249, this.x, this.y, 0, 0, 0, null, 0x100);
			SetNpChar(249, this.x, this.y, 0, 0, 2, null, 0x100);

			this.tgt_x = Random(9, 31) * 0x200 * 0x10;
			this.tgt_y = Random(5, 7) * 0x200 * 0x10;

			PlaySoundObject(29, SOUND_MODE_PLAY);
			goto case 151;
case 151:
			if (++this.act_wait == 42)
			{
				SetNpChar(249, this.tgt_x + (16 * 0x200), this.tgt_y, 0, 0, 0, null, 0x100);
				SetNpChar(249, this.tgt_x - (16 * 0x200), this.tgt_y, 0, 0, 2, null, 0x100);
			}

			if (this.act_wait > 50)
			{
				this.act_wait = 0;
				this.ym = -0x200;
				this.bits |= NPC_SHOOTABLE;
				this.x = this.tgt_x;
				this.y = this.tgt_y;

				if (this.life < 340)
				{
					SetNpChar(252, 0, 0, 0, 0, 0, this, 0x100);
					SetNpChar(252, 0, 0, 0, 0, 0x80, this, 0x100);
				}

				if (this.life < 180)
				{
					SetNpChar(252, 0, 0, 0, 0, 0x40, this, 0x100);
					SetNpChar(252, 0, 0, 0, 0, 0xC0, this, 0x100);
				}

				if (Game.Player.X < this.x - (112 * 0x200) || Game.Player.X > this.x + (112 * 0x200))
					this.act_no = 160;
				else
					this.act_no = 100;
			}

			break;

		case 160:
			this.act_no = 161;
			this.act_wait = 0;
			this.ani_no = 4;

			if (Game.Player.X < this.x)
				this.direct = 0;
			else
				this.direct = 2;
			goto case 161;
case 161:
			if (this.y < this.tgt_y)
				this.ym += 0x20;
			else
				this.ym -= 0x20;

			if (this.ym < -0x200)
				this.ym = -0x200;
			if (this.ym > 0x200)
				this.ym = 0x200;

			if (++this.act_wait % 24 == 0)
			{
				SetNpChar(250, this.x, this.y + (4 * 0x200), 0, 0, 0, null, 0x100);
				PlaySoundObject(34, SOUND_MODE_PLAY);
			}

			if (this.act_wait > 72)
			{
				this.act_wait = 0;
				this.act_no = 100;
			}

			break;

		case 1000:
			this.bits &= ~NPC_SHOOTABLE;
			this.act_no = 1001;
			this.act_wait = 0;
			this.ani_no = 4;

			this.tgt_x = this.x;
			this.tgt_y = this.y;

			this.xm = 0;
			this.ym = 0;

			DeleteNpCharCode(252, true);

			SetNpChar(4, this.x, this.y, 0, 0, 0, null, 0x100);
			SetNpChar(4, this.x, this.y, 0, 0, 0, null, 0x100);
			SetNpChar(4, this.x, this.y, 0, 0, 0, null, 0x100);
			goto case 1001;
case 1001:
			if (++this.act_wait / 2 % 2 != 0)
				this.x = this.tgt_x + (1 * 0x200);
			else
				this.x = this.tgt_x;

			break;

		case 1010:
			this.ym += 0x10;

			if ((this.flag & 8) != 0)
			{
				this.act_no = 1020;
				this.ani_no = 8;
			}

			break;
	}

	if (this.xm < -0x200)
		this.xm = -0x200;
	if (this.xm > 0x200)
		this.xm = 0x200;

	if (this.ym < -0x400)
		this.ym = -0x400;
	if (this.ym > 0x400)
		this.ym = 0x400;

	this.x += this.xm;
	this.y += this.ym;

	if (this.direct == 0)
		this.rect = Frames247_rcLeft[this.ani_no];
	else
		this.rect = Frames247_rcRight[this.ani_no];
}
private void Act248()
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

	this.rect = Frames248_rect_left[this.ani_no];

	if (++this.count1 > 300)
	{
		Remove();
		SetCaret(this.x, this.y, CARET_PROJECTILE_DISSIPATION, DIR_LEFT);
	}
}
private void Act249()
{


	if (++this.act_wait > 8)
		Remove();

	if (this.direct == 0)
	{
		this.rect = Frames249_rc[0];
		this.x -= 2 * 0x200;
	}
	else
	{
		this.rect = Frames249_rc[1];
		this.x += 2 * 0x200;
	}
}
private void Act250()
{


	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.tgt_y = this.y;
			this.xm = 0;
			this.ym = -0x200;
			goto case 1;
case 1:
			if (this.x < Game.Player.X)
				this.xm += 0x10;
			else
				this.xm -= 0x10;

			if (this.y < this.tgt_y)
				this.ym += 0x20;
			else
				this.ym -= 0x20;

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

			if (++this.ani_wait > 2)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 1)
				this.ani_no = 0;

			if (Game.Player.X > this.x - (8 * 0x200) && Game.Player.X < this.x + (8 * 0x200) && Game.Player.Y > this.y)
				this.act_no = 10;

			break;

		case 10:
			this.act_no = 11;
			this.act_wait = 0;
			goto case 11;
case 11:
			if (++this.act_wait > 10)
			{
				SetNpChar(251, this.x, this.y, 0, 0, 0, null, 0x100);
				PlaySoundObject(101, SOUND_MODE_PLAY);
				Remove();
				return;
			}

			if (this.act_wait / 2 % 2 != 0)
				this.ani_no = 2;
			else
				this.ani_no = 1;
	break;
}

	this.rect = Frames250_rc[this.ani_no];
}
private void Act251()
{


	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			goto case 1;
case 1:
			if (++this.ani_no > 1)
				this.ani_no = 0;

			this.y += 8 * 0x200;

			if ((this.flag & 0xFF) != 0)
			{
				SetDestroyNpChar(this.x, this.y, this.view.back, 3);
				Remove();
			}

			break;
	}

	this.rect = Frames251_rc[this.ani_no];
}
private void Act252()
{




	int deg=0;

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.act_wait = 0;
			this.count1 = this.direct;
			goto case 1;
case 1:
			this.count1 += 2;
			this.count1 %= 0x100;

			deg = this.count1;

			if (this.act_wait < 192)
				++this.act_wait;

			this.x = this.pNpc.x + (GetCos(deg) * this.act_wait) / 4;
			this.y = this.pNpc.y + (GetSin(deg) * this.act_wait) / 4;

			if (this.pNpc.act_no == 151)
			{
				this.act_no = 10;
				this.ani_no = 0;
			}

			break;

		case 10:
			this.act_no = 11;
			this.bits |= NPC_SHOOTABLE;
			this.bits &= ~NPC_INVULNERABLE;
			this.bits &= ~NPC_IGNORE_SOLIDITY;

			deg = GetArktan(this.x - Game.Player.X, this.y - Game.Player.Y);
			deg += Random(-3, 3);
			this.xm = GetCos(deg);
			this.ym = GetSin(deg);

			this.ani_no = 1;
			this.ani_wait = 0;

			if (this.x > Game.Player.X)
				this.direct = 0;
			else
				this.direct = 2;
			goto case 11;
case 11:
			this.x += this.xm;
			this.y += this.ym;

			if ((this.flag & 0xFF) != 0)
			{
				SetNpChar(4, this.x, this.y, 0, 0, 0, null, 0x100);
				SetNpChar(4, this.x, this.y, 0, 0, 0, null, 0x100);
				SetNpChar(4, this.x, this.y, 0, 0, 0, null, 0x100);
				Remove();
			}

			if (++this.ani_wait > 4)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 3)
				this.ani_no = 1;

			break;
	}

	if (this.direct == 0)
		this.rect = Frames252_rcLeft[this.ani_no];
	else
		this.rect = Frames252_rcRight[this.ani_no];
}
private void Act253()
{
	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			goto case 1;
case 1:
			if (++this.ani_wait > 4)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 1)
				this.ani_no = 0;

			break;
	}

	if (this.life <= 100)
	{
		SetExpObjects(this.x, this.y, this.code_flag);
		SetDestroyNpChar(this.x, this.y, this.view.back, 8);
		PlaySoundObject(25, SOUND_MODE_PLAY);
		Remove();
	}



	this.rect = Frames253_rc[this.ani_no];
}
private void Act254()
{


	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			SetNpChar(255, this.x + (18 * 0x200), this.y - (57 * 0x200), 0, 0, 0, this, 0x100);
			SetNpChar(255, this.x - (32 * 0x200), this.y - (52 * 0x200), 0, 0, 2, this, 0x100);
			break;

		case 20:
			this.act_wait = 0;
			this.count1 = 60;
			this.act_no = 21;
			break;

		case 30:
			this.act_no = 21;
			SetNpChar(223, this.x - (11 * 0x200), this.y - (14 * 0x200), 0, 0, 0, null, 0x100);
			break;

		case 40:
			this.act_no = 21;
			SetNpChar(223, this.x - (9 * 0x200), this.y - (14 * 0x200), 0, 0, 0, null, 0x100);
			SetNpChar(40, this.x - (22 * 0x200), this.y - (14 * 0x200), 0, 0, 0, null, 0x100);
			SetNpChar(93, this.x - (35 * 0x200), this.y - (14 * 0x200), 0, 0, 0, null, 0x100);
			break;
	}

	if (this.direct == 0)
		this.rect = Frames254_rc[0];
	else
		this.rect = Frames254_rc[1];
}
private void Act255()
{




	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;

			if (this.direct == 0)
			{
				this.view.front = (56 * 0x200);
				this.view.back = (56 * 0x200);
			}
			else
			{
				this.view.front = (40 * 0x200);
				this.view.back = (40 * 0x200);
			}
			goto case 1;
case 1:
			if (this.pNpc.act_no >= 20)
				this.act_no = 10;

			break;

		case 10:
			this.act_no = 11;
			goto case 11;
case 11:
			if (++this.ani_no > 3)
				this.ani_no = 0;

			break;
	}

	if (this.direct == 0)
	{
		this.x = this.pNpc.x + (18 * 0x200);
		this.y = this.pNpc.y - (57 * 0x200);
	}
	else
	{
		this.x = this.pNpc.x - (32 * 0x200);
		this.y = this.pNpc.y - (52 * 0x200);
	}

	if (this.direct == 0)
		this.rect = Frames255_rcLeft[this.ani_no];
	else
		this.rect = Frames255_rcRight[this.ani_no];
}
private void Act256()
{


	switch (this.act_no)
	{
		case 0:
			gSuperXpos = 0;
			this.act_no = 1;
			this.y -= 8 * 0x200;
			goto case 1;
case 1:
			this.ani_no = 0;
			break;

		case 10:
			this.act_no = 11;
			this.ani_wait = 0;
			this.ani_no = 0;
			this.count1 = 0;
			goto case 11;
case 11:
			if (++this.ani_wait > 5)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 1)
			{
				this.ani_no = 0;
				++this.count1;
			}

			if (this.count1 > 5)
				this.act_no = 1;

			break;

		case 20:
			this.act_no = 21;
			goto case 21;
case 21:
			this.ani_no = 2;
			break;

		case 40:
			this.act_no = 41;
			SetNpChar(257, this.x - (14 * 0x200), this.y - (16 * 0x200), 0, 0, 0, null, 0x100);
			SetNpChar(257, this.x - (14 * 0x200), this.y - (16 * 0x200), 0, 0, 2, null, 0xAA);
			goto case 41;
case 41:
			this.ani_no = 4;
			break;

		case 50:
			this.act_no = 51;
			this.ani_wait = 0;
			this.ani_no = 4;
			this.count1 = 0;
			goto case 51;
case 51:
			if (++this.ani_wait > 5)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 5)
			{
				this.ani_no = 4;
				++this.count1;
			}

			if (this.count1 > 5)
				this.act_no = 41;

			break;
	}

	this.rect = Frames256_rcLeft[this.ani_no];
}
private void Act257()
{


	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			goto case 1;
case 1:
			if (gSuperXpos != 0)
				this.act_no = 10;

			break;

		case 10:
			if (this.x < gSuperXpos)
				this.xm += 0x55;
			if (this.x > gSuperXpos)
				this.xm -= 0x55;

			if (this.y < gSuperYpos)
				this.ym += 0x55;
			if (this.y > gSuperYpos)
				this.ym -= 0x55;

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

	if (++this.ani_wait > 3)
	{
		this.ani_wait = 0;
		++this.ani_no;
	}

	if (this.ani_no > 1)
		this.ani_no = 0;

	if (this.direct == 0 && this.xm > 0)
		this.ani_no = 2;
	if (this.direct == 2 && this.xm < 0)
		this.ani_no = 2;

	this.rect = Frames257_rc[this.ani_no];
}
private void Act258()
{
	Frame rc = new Frame(48, 32, 64, 48);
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
private void Act260()
{




	switch (this.act_no)
	{
		case 0:
			this.x += 0x200;
			this.y -= 0x400;
			this.act_no = 1;
			this.ani_no = 0;
			this.ani_wait = 0;
			goto case 1;
case 1:
			if (Random(0, 160) == 1)
			{
				this.act_no = 2;
				this.act_wait = 0;
				this.ani_no = 1;
			}

			break;

		case 2:
			if (++this.act_wait > 12)
			{
				this.act_no = 1;
				this.ani_no = 0;
			}

			break;

		case 10:
			this.act_no = 11;
			this.ani_no = 2;
			SetNpChar(87, this.x, this.y - (16 * 0x200), 0, 0, 0, null, 0x100);

			break;
	}

	if (Game.Player.X < this.x)
		this.direct = 0;
	else
		this.direct = 2;

	if (this.direct == 0)
		this.rect = Frames260_rcLeft[this.ani_no];
	else
		this.rect = Frames260_rcRight[this.ani_no];
}
private void Act261()
{




	switch (this.act_no)
	{
		case 0:
			this.x -= 1 * 0x200;
			this.y -= 2 * 0x200;
			this.act_no = 1;
			this.ani_no = 0;
			this.ani_wait = 0;
			goto case 1;
case 1:
			if (Random(0, 160) == 1)
			{
				this.act_no = 2;
				this.act_wait = 0;
				this.ani_no = 1;
			}

			break;

		case 2:
			if (++this.act_wait > 12)
			{
				this.act_no = 1;
				this.ani_no = 0;
			}

			break;
	}

	if (Game.Player.X < this.x)
		this.direct = 0;
	else
		this.direct = 2;

	if (this.direct == 0)
		this.rect = Frames261_rcLeft[this.ani_no];
	else
		this.rect = Frames261_rcRight[this.ani_no];
}
private void Act262()
{




	switch (this.act_no)
	{
		case 0:
			this.x -= 1 * 0x200;
			this.y -= 2 * 0x200;
			this.act_no = 1;
			this.ani_no = 0;
			this.ani_wait = 0;
			goto case 1;
case 1:
			if (Random(0, 160) == 1)
			{
				this.act_no = 2;
				this.act_wait = 0;
				this.ani_no = 1;
			}

			break;

		case 2:
			if (++this.act_wait > 12)
			{
				this.act_no = 1;
				this.ani_no = 0;
			}

			break;
	}

	if (Game.Player.X < this.x)
		this.direct = 0;
	else
		this.direct = 2;

	if (this.direct == 0)
		this.rect = Frames262_rcLeft[this.ani_no];
	else
		this.rect = Frames262_rcRight[this.ani_no];
}
private void Act263()
{
	int deg=0;
	int xm, ym;





	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.y += 8 * 0x200;
			this.ani_no = 3;
			break;

		case 2:
			if (++this.act_wait / 2 % 2 != 0)
				this.ani_no = 0;
			else
				this.ani_no = 3;

			if (this.act_wait > 50)
				this.act_no = 10;

			break;

		case 10:
			this.ym += 0x80;
			this.bits |= NPC_SHOOTABLE;
			this.damage = 3;

			if ((this.flag & 8) != 0)
			{
				this.act_no = 20;
				this.act_wait = 0;
				this.ani_no = 0;
				this.count2 = this.life;

				if (this.x > Game.Player.X)
					this.direct = 0;
				else
					this.direct = 2;
			}

			break;

		case 20:
			if (++this.act_wait < 50 && this.life < this.count2 - 20)
				this.act_wait = 50;

			if (this.act_wait == 50)
			{
				if (this.x > Game.Player.X)
					this.direct = 0;
				else
					this.direct = 2;

				this.ani_no = 4;
			}

			if (this.act_wait == 80)
			{
				this.ani_no = 5;
				PlaySoundObject(25, SOUND_MODE_PLAY);

				if (this.direct == 0)
				{
					SetNpChar(264, this.x - (16 * 0x200), this.y, 0, 0, 0, null, 0x100);
					SetNpChar(264, this.x - (16 * 0x200), this.y, 0, 0, 0x400, null, 0x100);
				}
				else
				{
					SetNpChar(264, this.x + (16 * 0x200), this.y, 0, 0, 2, null, 0x100);
					SetNpChar(264, this.x + (16 * 0x200), this.y, 0, 0, 2 + 0x400, null, 0x100);
				}
			}

			if (this.act_wait == 120)
				this.ani_no = 0;

			if (this.act_wait > 130 && this.life < this.count2 - 50)
				this.act_wait = 161;

			if (this.act_wait > 160)
			{
				this.act_no = 100;
				this.ani_no = 0;
			}

			break;

		case 30:
			this.act_no = 31;
			this.act_wait = 0;
			this.ani_no = 6;
			this.tgt_x = this.x;
			this.bits |= NPC_SHOOTABLE;
			goto case 31;
case 31:
			if (++this.act_wait / 2 % 2 != 0)
				this.x = this.tgt_x;
			else
				this.x = this.tgt_x + 0x200;

			if (this.act_wait > 50)
			{
				this.act_no = 32;
				this.act_wait = 0;
				this.ani_no = 7;
				PlaySoundObject(101, SOUND_MODE_PLAY);

				for (deg = 8; deg < 0x100; deg += 0x10)
				{
					xm = GetCos(deg) * 2;
					ym = GetSin(deg) * 2;
					SetNpChar(266, this.x, this.y, xm, ym, 0, null, 0x100);
				}
			}

			break;

		case 32:
			if (++this.act_wait > 50)
				this.act_no = 100;

			break;

		case 100:
			this.act_no = 101;
			this.bits &= ~NPC_SHOOTABLE;
			this.damage = 0;
			this.act_wait = 0;
			PlaySoundObject(29, SOUND_MODE_PLAY);
			goto case 101;
case 101:
			this.act_wait += 2;

			if (this.act_wait > 16)
			{
				this.act_no = 102;
				this.act_wait = 0;
				this.ani_no = 3;
				this.tgt_x = Random(5, 35) * 0x200 * 0x10;
				this.tgt_y = Random(5, 7) * 0x200 * 0x10;
			}

			break;

		case 102:
			if (++this.act_wait > 40)
			{
				this.act_no = 103;
				this.act_wait = 16;
				this.ani_no = 2;
				this.ym = 0;
				this.x = this.tgt_x;
				this.y = this.tgt_y;

				if (this.x > Game.Player.X)
					this.direct = 0;
				else
					this.direct = 2;
			}

			break;

		case 103:
			this.act_wait -= 2;

			if (this.act_wait <= 0)
			{
				this.bits |= NPC_SHOOTABLE;
				this.damage = 3;

				if (this.count1 < 3)
				{
					++this.count1;
					this.act_no = 10;
				}
				else
				{
					this.count1 = 0;
					this.act_no = 30;
				}
			}

			break;

		case 500:
			this.bits &= ~NPC_SHOOTABLE;
			this.ani_no = 6;
			this.ym += 0x10;

			if ((this.flag & 8) != 0)
			{
				this.act_no = 501;
				this.act_wait = 0;
				this.tgt_x = this.x;

				if (this.x > Game.Player.X)
					this.direct = 0;
				else
					this.direct = 2;
			}

			break;

		case 501:
			if (this.x > Game.Player.X)
				this.direct = 0;
			else
				this.direct = 2;

			this.ani_no = 8;

			if (++this.act_wait / 2 % 2 != 0)
				this.x = this.tgt_x;
			else
				this.x = this.tgt_x + (1 * 0x200);

			break;
	}

	if (this.act_no >= 10)
	{
		if (this.act_no == 102)
		{
			gSuperXpos = this.tgt_x;
			gSuperYpos = this.tgt_y;
		}
		else
		{
			gSuperXpos = this.x;
			gSuperYpos = this.y;
		}
	}

	if (this.ym > 0x5FF)
		this.ym = 0x5FF;

	this.x += this.xm;
	this.y += this.ym;

	if (this.direct == 0)
		this.rect = Frames263_rcLeft[this.ani_no];
	else
		this.rect = Frames263_rcRight[this.ani_no];

	if (this.act_no == 101 || this.act_no == 103)
	{
		this.rect.top += this.act_wait;
		this.rect.bottom -= this.act_wait;
		this.view.top = (16 - this.act_wait) * 0x200;
	}
	else
	{
		this.view.top = 16 * 0x200;
	}
}
private void Act264()
{
	Frame rc = new Frame(288, 0, 304, 16);
	int deg=0;

	if (this.x < 0 || this.x > Game.Map.Data.Width * 0x10 * 0x200)
	{
		VanishNpChar(this);
		return;
	}

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.tgt_x = this.x;
			this.tgt_y = this.y;
			this.count1 = this.direct / 8;
			this.direct %= 8;
			goto case 1;
case 1:
			this.count1 += 6;
			this.count1 %= 0x100;
			deg = this.count1;

			if (this.act_wait < 128)
				++this.act_wait;

			if (this.direct == 0)
				this.xm -= 21;
			else
				this.xm += 21;

			this.tgt_x += this.xm;

			this.x = this.tgt_x + (GetCos(deg) * this.act_wait) / 2 / 4;
			this.y = this.tgt_y + (GetSin(deg) * this.act_wait) / 2;

			SetNpChar(265, this.x, this.y, 0, 0, 0, null, 0x100);

			break;
	}

	this.rect = rc;
}
private void Act265()
{


	if (++this.ani_wait > 3)
	{
		this.ani_wait = 0;
		++this.ani_no;
	}

	if (this.ani_no > 2)
		Remove();
	else
		this.rect = Frames265_rc[this.ani_no];
}
private void Act266()
{


	if ((this.flag & 1) != 0)
		this.xm *= -1;
	if ((this.flag & 4) != 0)
		this.xm *= -1;

	if ((this.flag & 2) != 0)
		this.ym = 0x200;
	if ((this.flag & 8) != 0)
		this.ym = -0x200;

	this.x += this.xm;
	this.y += this.ym;

	if (++this.ani_no > 1)
		this.ani_no = 0;

	this.rect = Frames266_rc[this.ani_no];

	if (++this.act_wait % 4 == 1)
		SetNpChar(265, this.x, this.y, 0, 0, 0, null, 0x100);

	if (this.act_wait > 250)
		VanishNpChar(this);
}
private void Act267()
{




	int xm, ym;
	int i;

	switch (this.act_no)
	{
		case 0:
			if (gSuperXpos > Game.Player.X)
				this.direct = 0;
			else
				this.direct = 2;

			if (this.direct == 0)
				this.x = gSuperXpos - (6 * 0x200);
			else
				this.x = gSuperXpos + (6 * 0x200);

			this.y = gSuperYpos;
			goto case 1;
case 1:
			this.act_no = 2;
			goto case 2;
case 2:
			this.ym += 0x80;

			if (++this.act_wait / 2 % 2 != 0)
				this.ani_no = 0;
			else
				this.ani_no = 3;

			break;

		case 5:
			this.act_no = 6;
			this.ani_no = 1;
			this.ani_wait = 0;
			goto case 6;
case 6:
			this.ym += 0x80;

			if (++this.ani_wait > 40)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 2)
				this.ani_no = 1;

			break;

		case 7:
			this.act_no = 8;
			this.act_wait = 0;
			this.ani_no = 3;
			goto case 8;
case 8:
			this.ym += 0x40;

			if (++this.act_wait > 40)
				this.act_no = 10;

			break;

		case 10:
			this.bits |= NPC_INVULNERABLE;
			this.xm = 0;
			this.act_no = 11;
			this.act_wait = 0;
			this.ani_no = 1;
			this.ani_wait = 0;
			this.count2 = this.life;
			goto case 11;
case 11:
			this.ym += 0x80;

			if (this.x > Game.Player.X)
				this.direct = 0;
			else
				this.direct = 2;

			if ((this.flag & 8) != 0)
			{
				if (this.life < this.count2 - 20)
				{
					if ((Game.Player.Flags & 8)!=0 && Game.Player.X > this.x - (48 * 0x200) && Game.Player.X < this.x + (48 * 0x200) && this.ani_no != 6)
					{
						this.ani_no = 6;
						DamageMyChar(5);
						SetQuake(10);
						PlaySoundObject(26, SOUND_MODE_PLAY);
						Game.Player.VY = -0x400;

						if (this.x > Game.Player.X)
							Game.Player.VX = -0x5FF;
						else
							Game.Player.VX = 0x5FF;

						for (i = 0; i < 100; ++i)
							SetNpChar(270, this.x + (Random(-0x10, 0x10) * 0x200), this.y + (Random(-0x10, 0x10) * 0x200), Random(-0x200, 0x200) * 3, Random(-0x200, 0x200) * 3, 3, null, 0xAA);
					}
				}
				else
				{
					if (++this.ani_wait > 10)
					{
						this.ani_wait = 0;

						if (++this.ani_no > 2)
							this.ani_no = 1;
					}
				}
			}
			else
			{
				this.ani_no = 4;
			}

			if (++this.act_wait > 30 || this.life < this.count2 - 20)
			{
				if (++this.count1 > 10)
					this.count1 = 0;

				switch (this.count1)
				{
					case 8:
						this.act_no = 20;
						break;

					case 2:
					case 7:
						this.act_no = 100;
						break;

					case 3:
					case 6:
						this.act_no = 30;
						break;

					case 1:
					case 9:
						this.act_no = 40;
						break;

					default:
						this.act_no = 15;
						this.act_wait = 0;
						break;
				}
			}

			break;

		case 15:
			this.ani_no = 3;
			++this.act_wait;

			if (this.x > Game.Player.X)
				this.direct = 0;
			else
				this.direct = 2;

			if (this.act_wait > 20)
			{
				this.act_no = 16;
				this.ani_no = 4;
				this.ani_wait = 0;
				this.ym = -0x600;

				if (this.direct == 0)
					this.xm = -0x400;
				else
					this.xm = 0x400;
			}

			break;

		case 16:
			this.ym += 0x40;

			if (++this.ani_wait > 1)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 5)
				this.ani_no = 4;

			if (this.x > Game.Player.X)
				this.direct = 0;
			else
				this.direct = 2;

			if (this.ym > 0 && (this.flag & 8) != 0)
				this.act_no = 17;

			break;

		case 17:
			this.act_no = 18;
			this.act_wait = 0;
			SetQuake(10);
			PlaySoundObject(26, SOUND_MODE_PLAY);
			goto case 18;
case 18:
			this.ani_no = 3;
			++this.act_wait;

			this.xm = (this.xm * 7) / 8;
			this.ym += 0x80;

			if (this.act_wait > 10)
				this.act_no = 10;

			break;

		case 20:
			this.act_no = 21;
			this.act_wait = 0;
			goto case 21;
case 21:
			++this.act_wait;
			this.ani_no = 6;

			if (this.act_wait > 20 && this.act_wait % 3 == 1)
			{
				ym = Random(-0x200, 0x200);
				xm = Random(0x100, 0x200) * 4;

				if (this.direct == 0)
					SetNpChar(269, this.x - 0x1000, this.y - 0x800, -xm, ym, 0, null, 0x100);
				else
					SetNpChar(269, this.x + 0x1000, this.y - 0x800, xm, ym, 2, null, 0x100);

				PlaySoundObject(39, SOUND_MODE_PLAY);
			}

			if (this.act_wait > 90)
				this.act_no = 10;

			break;

		case 30:
			this.act_no = 31;
			this.act_wait = 0;
			this.bits |= NPC_SOLID_SOFT;
			this.bits &= ~NPC_SHOOTABLE;
			goto case 31;
case 31:
			this.ani_no = 3;

			if (++this.act_wait > 20)
			{
				this.act_no = 32;
				this.act_wait = 0;
				this.ani_no = 7;
				this.bits |= NPC_REAR_AND_TOP_DONT_HURT;
				this.damage = 10;
				PlaySoundObject(25, SOUND_MODE_PLAY);

				if (this.direct == 0)
					this.xm = -0x5FF;
				else
					this.xm = 0x5FF;
			}

			break;

		case 32:
			++this.act_wait;
			this.ym = 0;

			if (this.act_wait / 2 % 2 != 0)
				this.ani_no = 7;
			else
				this.ani_no = 8;

			if (this.act_wait > 30)
			{
				this.act_wait = 0;
				this.act_no = 18;
				this.damage = 5;
				this.bits &= ~(NPC_SOLID_SOFT | NPC_REAR_AND_TOP_DONT_HURT);
				this.bits |= NPC_SHOOTABLE;
			}

			if ((this.flag & 1) != 0 || (this.flag & 4) != 0)
			{
				this.act_no = 15;
				this.act_wait = 0;
				this.damage = 5;
				this.bits &= ~(NPC_SOLID_SOFT | NPC_REAR_AND_TOP_DONT_HURT);
				this.bits |= NPC_SHOOTABLE;
			}

			break;

		case 40:
			this.ani_no = 3;
			++this.act_wait;

			if (this.x > Game.Player.X)
				this.direct = 0;
			else
				this.direct = 2;

			if (this.act_wait > 20)
			{
				this.act_no = 41;
				this.ani_no = 4;
				this.ani_wait = 0;
				this.ym = -0x800;

				if (this.direct == 0)
					this.xm = -0x400;
				else
					this.xm = 0x400;
			}

			break;

		case 41:
			this.ym += 0x40;

			if (++this.ani_wait > 1)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 5)
				this.ani_no = 4;

			if (Game.Player.Y > this.y && Game.Player.X > this.x - (8 * 0x200) && Game.Player.X < this.x + (8 * 0x200))
			{
				this.act_no = 16;
				this.ym = 0x5FF;
				this.xm = 0;
			}

			if (this.ym > 0 && (this.flag & 8) != 0)
				this.act_no = 17;

			break;

		case 100:
			this.act_no = 101;
			this.act_wait = 0;
			this.bits &= ~(NPC_INVULNERABLE | NPC_SHOOTABLE);
			this.damage = 0;
			PlaySoundObject(29, SOUND_MODE_PLAY);
			goto case 101;
case 101:
			this.act_wait += 2;

			if (this.act_wait > 28)
			{
				this.act_no = 102;
				this.act_wait = 0;
				this.ani_no = 0;

				this.tgt_x = Game.Player.X;
				this.tgt_y = Game.Player.Y - (32 * 0x200);

				if (this.tgt_y < (64 * 0x200))
					this.tgt_y = (64 * 0x200);

				if (this.tgt_x < (64 * 0x200))
					this.tgt_x = (64 * 0x200);
				if (this.tgt_x > (576 * 0x200))
					this.tgt_x = (576 * 0x200);
			}

			break;

		case 102:
			if (++this.act_wait > 40)
			{
				this.act_no = 103;
				this.act_wait = 28;
				this.ani_no = 4;
				this.ym = 0;
				this.x = this.tgt_x;
				this.y = this.tgt_y;

				if (this.x > Game.Player.X)
					this.direct = 0;
				else
					this.direct = 2;
			}

			break;

		case 103:
			this.act_wait -= 2;

			if (this.act_wait <= 0)
			{
				this.bits |= (NPC_INVULNERABLE | NPC_SHOOTABLE);
				this.damage = 5;
				this.act_no = 16;
				this.ym = -0x200;
				this.xm = 0;
			}

			break;

		case 500:
			DeleteNpCharCode(269, true);
			this.bits &= ~NPC_SHOOTABLE;
			this.ani_no = 4;
			this.ym += 0x20;
			this.xm = 0;

			if ((this.flag & 8) != 0)
			{
				this.act_no = 501;
				this.act_wait = 0;
				this.tgt_x = this.x;

				if (this.x > Game.Player.X)
					this.direct = 0;
				else
					this.direct = 2;
			}

			break;

		case 501:
			this.ani_no = 9;

			if (++this.act_wait / 2 % 2 != 0)
				this.x = this.tgt_x;
			else
				this.x = this.tgt_x + (1 * 0x200);

			break;

		case 510:
			this.act_no = 511;
			this.act_wait = 0;
			this.ani_no = 9;
			this.tgt_x = this.x;
			this.y += 16 * 0x200;
			this.bits |= NPC_IGNORE_SOLIDITY;
			goto case 511;
case 511:
			SetQuake(2);

			if (++this.act_wait % 6 == 3)
				PlaySoundObject(25, SOUND_MODE_PLAY);

			if (this.act_wait / 2 % 2 != 0)
				this.x = this.tgt_x;
			else
				this.x = this.tgt_x + (1 * 0x200);

			if (this.act_wait > 352)
			{
				this.ani_no = 0;
				this.act_no = 0x200;
			}

			break;

		case 520:
			this.damage = 0;
			gSuperYpos = -32 * 0x200;
			break;
	}

	if (this.act_no >= 11 && this.act_no < 501)
	{
		if (this.act_no == 102)
		{
			gSuperXpos = this.tgt_x;
			gSuperYpos = this.tgt_y;
		}
		else
		{
			gSuperXpos = this.x;
			gSuperYpos = this.y;
		}
	}

	if (this.ym > 0x5FF)
		this.ym = 0x5FF;

	this.x += this.xm;
	this.y += this.ym;

	if (this.act_no >= 512)
	{

	}
	else if (this.act_no < 510)
	{
		if (this.act_no != 102 && this.act_no != 103 && Random(0, 3) == 2)
			SetNpChar(270, this.x + (Random(-0x10, 0x10) * 0x200), this.y + (Random(-8, 4) * 0x200), this.xm, 0, 3, null, 0x100);
	}
	else
	{
		SetNpChar(270, this.x + (Random(-0x10, 0x10) * 0x200), this.y - (((336 - this.act_wait) / 8) * 0x200), Random(-0x200, 0x200), Random(-0x200, 0) * 2, 3, null, 0xAA);
		SetNpChar(270, this.x + (Random(-0x10, 0x10) * 0x200), this.y - (((336 - this.act_wait) / 8) * 0x200), Random(-0x200, 0x200), Random(-0x200, 0) * 2, 3, null, 0xAA);
		SetNpChar(270, this.x + (Random(-0x10, 0x10) * 0x200), this.y - (((336 - this.act_wait) / 8) * 0x200), 0, 2 * Random(-0x200, 0), 3, null, 0xAA);
		SetNpChar(270, this.x + (Random(-0x10, 0x10) * 0x200), this.y - (((336 - this.act_wait) / 8) * 0x200), 0, 2 * Random(-0x200, 0), 3, null, 0xAA);
	}

	if (this.direct == 0)
		this.rect = Frames267_rcLeft[this.ani_no];
	else
		this.rect = Frames267_rcRight[this.ani_no];

	if (this.act_no == 511)
	{
		this.rect.top += this.act_wait / 8;
		this.view.top = (44 - (this.act_wait / 8)) * 0x200;
		this.view.bottom = 4 * 0x200;
	}
	else if (this.act_no == 101 || this.act_no == 103)
	{
		this.rect.top += this.act_wait;
		this.rect.bottom -= this.act_wait;
		this.view.top = (28 - this.act_wait) * 0x200;
	}
	else
	{
		this.view.top = 28 * 0x200;
	}
}
private void Act268()
{
	int deg=0;
	int xm, ym;





	if (this.x < Game.Player.X - (320 * 0x200) || this.x > Game.Player.X + (320 * 0x200) || this.y < Game.Player.Y - (240 * 0x200) || this.y > Game.Player.Y + (240 * 0x200))
		this.act_no = 1;

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.y += 8 * 0x200;
			goto case 1;
case 1:
			if (++this.ani_wait > 20)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 1)
				this.ani_no = 0;

#if FIX_BUGS
			if (this.x < Game.Player.X + (112 * 0x200) && this.x > Game.Player.X - (112 * 0x200) && this.y < Game.Player.Y + (48 * 0x200) && this.y > Game.Player.Y - (112 * 0x200))
#else

			if (this.x < Game.Player.X + (112 * 0x200) && this.x > Game.Player.X - (112 * 0x200) && this.x < Game.Player.X + (48 * 0x200) && this.x > Game.Player.X - (112 * 0x200))
#endif
				this.act_no = 10;

			if (this.shock != 0)
				this.act_no = 10;

			break;

		case 10:
			this.act_no = 11;
			this.act_wait = 0;
			this.ani_no = 0;
			this.ani_wait = 0;

			if (Game.Player.X < this.x)
				this.direct = 0;
			else
				this.direct = 2;
			goto case 11;
case 11:
			if (this.direct == 0)
				this.xm = -0x200;
			else
				this.xm = 0x200;

			if (this.x < Game.Player.X + (64 * 0x200) && this.x > Game.Player.X - (64 * 0x200))
			{
				this.act_no = 20;
				this.act_wait = 0;
			}

			if (this.xm < 0 && (this.flag & 1) != 0)
			{
				this.act_no = 20;
				this.act_wait = 0;
			}

			if (this.xm > 0 && (this.flag & 4) != 0)
			{
				this.act_no = 20;
				this.act_wait = 0;
			}

			if (++this.ani_wait > 4)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 5)
				this.ani_no = 2;

			break;

		case 20:
			this.xm = 0;
			this.ani_no = 6;

			if (++this.act_wait > 10)
			{
				this.act_no = 30;
				this.ym = -0x5FF;

				if (this.direct == 0)
					this.xm = -0x200;
				else
					this.xm = 0x200;

				PlaySoundObject(108, SOUND_MODE_PLAY);
			}

			break;

		case 30:
			this.ani_no = 7;

			if ((this.flag & 8) != 0)
			{
				this.act_no = 40;
				this.act_wait = 0;
				SetQuake(20);
				PlaySoundObject(26, SOUND_MODE_PLAY);
			}

			break;

		case 40:
			this.xm = 0;
			this.ani_no = 6;

			if (++this.act_wait > 30)
				this.act_no = 50;

			break;

		case 50:
			this.act_no = 51;
			this.act_wait = 0;

			if (Game.Player.X < this.x)
				this.direct = 0;
			else
				this.direct = 2;
			goto case 51;
case 51:
			if (++this.act_wait > 30 && this.act_wait % 4 == 1)
			{
				if (this.direct == 0)
					deg = 0x88;
				else
					deg = 0xF8;

				deg += Random(-0x10, 0x10);
				ym = GetSin(deg) * 5;
				xm = GetCos(deg) * 5;
				SetNpChar(11, this.x, this.y + (4 * 0x200), xm, ym, 0, null, 0x100);
				PlaySoundObject(12, SOUND_MODE_PLAY);
			}

			if (this.act_wait < 50 && this.act_wait / 2 % 2 != 0)
				this.ani_no = 9;
			else
				this.ani_no = 8;

			if (this.act_wait > 82)
			{
				this.act_no = 10;

				if (Game.Player.X < this.x)
					this.direct = 0;
				else
					this.direct = 2;
			}

			break;
	}

	this.ym += 0x200 / 10;
	if (this.ym > 0x5FF)
		this.ym = 0x5FF;

	this.x += this.xm;
	this.y += this.ym;

	if (this.direct == 0)
		this.rect = Frames268_rcLeft[this.ani_no];
	else
		this.rect = Frames268_rcRight[this.ani_no];
}
private void Act269()
{




	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.xm2 = this.xm;
			this.ym2 = this.ym;
			goto case 1;
case 1:
			if (this.xm2 < 0 && (this.flag & 1) != 0)
			{
				this.direct = 2;
				this.xm2 *= -1;
			}
			else if (this.xm2 > 0 && (this.flag & 4) != 0)
			{
				this.direct = 0;
				this.xm2 *= -1;
			}
			else if (this.ym2 < 0 && (this.flag & 2) != 0)
			{
				this.ym2 *= -1;
			}
			else if (this.ym2 > 0 && (this.flag & 8) != 0)
			{
				this.ym2 *= -1;
			}

			this.x += this.xm2;
			this.y += this.ym2;

			if (++this.ani_wait > 2)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 2)
				this.ani_no = 0;

			break;
	}

	if (this.direct == 0)
		this.rect = Frames269_rcLeft[this.ani_no];
	else
		this.rect = Frames269_rcRight[this.ani_no];
}
private void Act270()
{


	if (this.direct == 3 || this.direct == 1)
	{
		if (this.direct == 3)
			this.ym += 0x40;
		if (this.direct == 1)
			this.ym -= 0x40;

		++this.act_wait;

		if (this.ym > 0x5FF)
			this.ym = 0x5FF;

		this.x += this.xm;
		this.y += this.ym;

		if (this.act_wait > 50)
			Remove();

		if ((this.flag & 0xFF) != 0)
			Remove();
	}
	else if (this.direct == 2)
	{
		switch (this.act_no)
		{
			case 0:
				this.act_no = 1;
				this.bits |= NPC_IGNORE_SOLIDITY;

				this.xm = Random(-0x200, 0x200) * 3;
				this.ym = Random(-0x200, 0x200) * 3;

				this.count1 = Random(0x10, 0x33);
				this.count2 = Random(0x80, 0x100);

				break;
		}

		if (this.x < this.pNpc.x)
			this.xm += 0x200 / this.count1;
		if (this.x > this.pNpc.x)
			this.xm -= 0x200 / this.count1;

		if (this.y < this.pNpc.y)
			this.ym += 0x200 / this.count1;
		if (this.y > this.pNpc.y)
			this.ym -= 0x200 / this.count1;

		if (this.xm > this.count2 * 2)
			this.xm = this.count2 * 2;
		if (this.xm < -this.count2 * 2)
			this.xm = -this.count2 * 2;

		if (this.ym > this.count2 * 3)
			this.ym = this.count2 * 3;
		if (this.ym < -this.count2 * 3)
			this.ym = -this.count2 * 3;

		this.x += this.xm;
		this.y += this.ym;
	}

	this.rect = Frames270_rc[Random(0, 1)];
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
private void Act273()
{


	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			goto case 1;
case 1:
			this.x += this.xm;
			this.y += this.ym;

			if ((this.flag & 0xFF) != 0)
			{
				SetNpChar(4, this.x, this.y, 0, 0, 0, null, 0x100);
				SetNpChar(4, this.x, this.y, 0, 0, 0, null, 0x100);
				SetNpChar(4, this.x, this.y, 0, 0, 0, null, 0x100);
				VanishNpChar(this);
				return;
			}

			if (++this.act_wait % 5 == 0)
				PlaySoundObject(110, SOUND_MODE_PLAY);

			if (++this.ani_no > 2)
				this.ani_no = 0;

			break;
	}

	this.rect = Frames273_rc[this.ani_no];
}
private void Act274()
{




	int deg=0;
	int xm, ym;

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.y -= 8 * 0x200;
			this.tgt_x = this.x;
			goto case 1;
case 1:
			this.xm = 0;
			this.act_no = 2;
			this.ani_no = 0;
			goto case 2;
case 2:
			if (this.x > Game.Player.X)
				this.direct = 0;
			else
				this.direct = 2;

			if (++this.ani_wait > 40)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 1)
				this.ani_no = 0;

			if (this.shock != 0)
				this.act_no = 10;

			break;

		case 10:
			this.act_no = 11;
			this.ani_no = 2;
			this.act_wait = 0;
			goto case 11;
case 11:
			if (++this.act_wait > 10)
			{
				this.act_no = 12;
				this.ani_no = 3;
				this.ym = -0x600;
				this.count1 = 0;

				if (this.tgt_x > this.x)
					this.xm = 0x200;
				else
					this.xm = -0x200;
			}

			break;

		case 12:
			if (this.ym > 0)
			{
				this.ani_no = 4;

				if (this.count1 == 0)
				{
					++this.count1;
					deg = GetArktan(this.x - Game.Player.X, this.y - (10 * 0x200) - Game.Player.Y);
					ym = GetSin(deg) * 4;
					xm = GetCos(deg) * 4;
					SetNpChar(273, this.x, this.y - (10 * 0x200), xm, ym, 0, null, 0x100);
					PlaySoundObject(39, SOUND_MODE_PLAY);
				}
			}

			if (this.ym > 0x200)
				this.ani_no = 5;

			if ((this.flag & 8) != 0)
			{
				this.ani_no = 2;
				this.act_no = 13;
				this.act_wait = 0;
				this.xm = 0;
			}

			break;

		case 13:
			this.xm /= 2;

			if (++this.act_wait > 10)
				this.act_no = 1;

			break;
	}

	this.ym += 0x55;
	if (this.ym > 0x5FF)
		this.ym = 0x5FF;

	this.x += this.xm;
	this.y += this.ym;

	if (this.direct == 0)
		this.rect = Frames274_rcLeft[this.ani_no];
	else
		this.rect = Frames274_rcRight[this.ani_no];
}
private void Act275()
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

	this.rect = Frames275_rcRight[this.ani_no];
}
private void Act276()
{




	int deg=0;
	int xm, ym;

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.y -= 8 * 0x200;
			goto case 1;
case 1:
			this.xm = 0;
			this.act_no = 2;
			this.ani_no = 0;
			goto case 2;
case 2:
			if (this.x > Game.Player.X)
				this.direct = 0;
			else
				this.direct = 2;

			if (++this.ani_wait > 20)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 1)
				this.ani_no = 0;

			if (this.shock != 0)
				this.act_no = 10;

			break;

		case 10:
			this.act_no = 11;
			this.act_wait = 0;
			this.ani_no = 3;
			this.bits |= NPC_SHOOTABLE;
			goto case 11;
case 11:
			switch (++this.act_wait)
			{
				case 30:
				case 40:
				case 50:
					this.ani_no = 4;

					deg = GetArktan(this.x - Game.Player.X, this.y - Game.Player.Y);
					ym = GetSin(deg) * 4;
					xm = GetCos(deg) * 4;

					SetNpChar(277, this.x, this.y, xm, ym, 0, null, 0x100);
					PlaySoundObject(39, SOUND_MODE_PLAY);

					break;

				case 34:
				case 44:
				case 54:
					this.ani_no = 3;
					break;
			}

			if (this.act_wait > 60)
			{
				this.act_no = 20;
				this.act_wait = 0;
				this.ani_no = 2;
			}

			break;

		case 20:
			if (++this.act_wait > 20)
			{
				this.act_no = 21;
				this.act_wait = 0;
				this.ani_no = 5;
				this.ym = -0x5FF;

				if (this.x < Game.Player.X)
					this.xm = 0x100;
				else
					this.xm = -0x100;
			}

			break;

		case 21:
			switch (++this.act_wait)
			{
				case 30:
				case 40:
				case 50:
					this.ani_no = 6;

					deg = GetArktan(this.x - Game.Player.X, this.y - (10 * 0x200) - Game.Player.Y);
					ym = GetSin(deg) * 4;
					xm = GetCos(deg) * 4;

					SetNpChar(277, this.x, this.y - (10 * 0x200), xm, ym, 0, null, 0x100);
					PlaySoundObject(39, SOUND_MODE_PLAY);

					break;

				case 34:
				case 44:
					this.ani_no = 5;
					break;
			}

			if (this.act_wait > 53)
				this.ani_no = 7;

			if ((this.flag & 8) != 0)
			{
				this.act_no = 22;
				this.act_wait = 0;
				this.ani_no = 2;
				SetQuake(10);
				PlaySoundObject(26, SOUND_MODE_PLAY);
			}

			break;

		case 22:
			this.xm /= 2;

			if (++this.act_wait > 22)
				this.act_no = 10;

			break;

		case 50:
			this.bits &= ~NPC_SHOOTABLE;
			this.damage = 0;

			if ((this.flag & 8) != 0)
			{
				this.act_no = 51;
				this.ani_no = 2;
				SetQuake(10);
				SetExpObjects(this.x, this.y, 19);
				SetDestroyNpChar(this.x, this.y, this.view.back, 8);
				PlaySoundObject(72, SOUND_MODE_PLAY);
			}

			break;

		case 51:
			this.xm = (this.xm * 7) / 8;
			this.ani_no = 8;
			break;
	}

	this.ym += 0x20;
	if (this.ym > 0x5FF)
		this.ym = 0x5FF;

	this.x += this.xm;
	this.y += this.ym;

	if (this.act_no < 50)
	{
		if (this.x < Game.Player.X)
			this.direct = 2;
		else
			this.direct = 0;
	}

	if (this.direct == 0)
		this.rect = Frames276_rcLeft[this.ani_no];
	else
		this.rect = Frames276_rcRight[this.ani_no];
}
private void Act277()
{


	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			goto case 1;
case 1:
			this.x += this.xm;
			this.y += this.ym;

			if ((this.flag & 0xFF) != 0)
			{
				SetNpChar(4, this.x, this.y, 0, 0, 0, null, 0x100);
				SetNpChar(4, this.x, this.y, 0, 0, 0, null, 0x100);
				SetNpChar(4, this.x, this.y, 0, 0, 0, null, 0x100);
				VanishNpChar(this);
				return;
			}

			if (++this.act_wait % 5 == 0)
				PlaySoundObject(110, SOUND_MODE_PLAY);

			if (++this.ani_no > 2)
				this.ani_no = 0;

			break;
	}

	this.rect = Frames277_rc[this.ani_no];
}
private void Act278()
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
			if (Random(0, 60) == 1)
			{
				this.act_no = 2;
				this.act_wait = 0;
				this.ani_no = 1;
			}

			if (Random(0, 60) == 1)
			{
				this.act_no = 10;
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
			this.act_no = 11;
			this.act_wait = Random(0, 16);
			this.ani_no = 0;
			this.ani_wait = 0;

			if (Random(0, 9) % 2 != 0)
				this.direct = 0;
			else
				this.direct = 2;

			goto case 11;
case 11:
			if (this.direct == 0 && (this.flag & 1) != 0)
				this.direct = 2;
			else if (this.direct == 2 && (this.flag & 4) != 0)
				this.direct = 0;

			if (this.direct == 0)
				this.xm = -0x100;
			else
				this.xm = 0x100;

			if (++this.ani_wait > 4)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 1)
				this.ani_no = 0;

			if (++this.act_wait > 0x20)
				this.act_no = 0;

			break;
	}

	this.ym += 0x20;
	if (this.ym > 0x5FF)
		this.ym = 0x5FF;

	this.x += this.xm;
	this.y += this.ym;


	switch (this.code_event)
	{
		case 200:
			this.rect = Frames278_rcPapa[this.ani_no];
			break;

		case 210:
			this.rect = Frames278_rcMama[this.ani_no];
			break;

		default:
			this.rect = Frames278_rcKodomo[this.ani_no];
			break;
	}
}
private void Act279()
{


	int i;

	switch (this.act_no)
	{
		case 0:
			switch (this.direct)
			{
				case 0:
					this.act_no = 100;
					this.bits |= NPC_INVULNERABLE;
					this.ani_no = 0;
					break;

				case 2:
					this.act_no = 100;
					this.bits |= NPC_INVULNERABLE;
					this.ani_no = 1;

					this.view.back = 8 * 0x200;
					this.view.front = 8 * 0x200;
					this.view.top = 8 * 0x200;
					this.view.bottom = 8 * 0x200;

					this.hit.back = 8 * 0x200;
					this.hit.front = 8 * 0x200;
					this.hit.top = 8 * 0x200;
					this.hit.bottom = 8 * 0x200;

					break;

				case 1:
					this.ani_no = 0;
					this.act_no = 10;
					break;
			}

			if (this.direct != 1)
				break;
			goto case 10;
case 10:
			this.act_no = 11;
			this.act_wait = 16;
			goto case 11;
case 11:
			this.act_wait -= 2;

			if (this.act_wait <= 0)
			{
				this.act_no = 100;
				this.bits |= NPC_INVULNERABLE;
			}

			break;

		case 100:
			this.ym += 0x40;
			if (this.ym > 0x700)
				this.ym = 0x700;

			if (this.y > 128 * 0x200)
				this.bits &= ~NPC_IGNORE_SOLIDITY;

			if ((this.flag & 8) != 0)
			{
				this.ym = -0x200;
				this.act_no = 110;
				this.bits |= NPC_IGNORE_SOLIDITY;
				PlaySoundObject(26, SOUND_MODE_PLAY);
				SetQuake(10);

				for (i = 0; i < 4; ++i)
					SetNpChar(4, this.x + (Random(-12, 12) * 0x200), this.y + (16 * 0x200), Random(-341, 341), Random(-0x600, 0), 0, null, 0x100);
			}

			break;

		case 110:
			this.ym += 0x40;

			if (this.y > (Game.Map.Data.Height * 0x200 * 0x10) + (2 * 0x200 * 0x10))
			{
				Remove();
				return;
			}

			break;
	}

	if (Game.Player.Y > this.y)
		this.damage = 10;
	else
		this.damage = 0;

	this.y += this.ym;
	this.rect = Frames279_rc[this.ani_no];

	if (this.act_no == 11)
	{
		this.rect.top += this.act_wait;
		this.rect.bottom -= this.act_wait;
		this.view.top = (16 - this.act_wait) * 0x200;
	}
}
private void Act280()
{




	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.ani_no = 0;
			this.ani_wait = 0;
			this.x += 6 * 0x200;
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
			this.ani_no = 0;

			if ((this.flag & 8) != 0)
			{
				this.act_no = 4;
				this.act_wait = 0;
				this.ani_no = 1;
				PlaySoundObject(23, SOUND_MODE_PLAY);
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
		this.rect = Frames280_rcLeft[this.ani_no];
	else
		this.rect = Frames280_rcRight[this.ani_no];

	if (this.act_no == 1)
	{
		this.rect.bottom = this.rect.top + this.act_wait / 4;

		if (this.act_wait / 2 % 2 != 0)
			this.x = this.tgt_x;
		else
			this.x = this.tgt_x + (1 * 0x200);
	}
}
private void Act281()
{
	Frame rc = new Frame(0, 0, 0, 0);

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			break;

		case 10:
			this.act_no = 11;
			this.act_wait = 0;
			goto case 11;
case 11:
			++this.act_wait;

			SetNpChar(270, this.x, this.y + (128 * 0x200), 0, 0, 2, this, 0x100);

			if (this.act_wait > 150)
				this.act_no = 12;

			break;

		case 20:
			this.act_no = 21;
			this.act_wait = 0;
			goto case 21;
case 21:
			if (++this.act_wait > 250)
			{
				DeleteNpCharCode(270, false);
				this.act_no = 22;
			}

			break;
	}

	this.rect = rc;
}
private void Act282()
{



	switch (this.act_no)
	{
		case 0:
			this.act_no = 20;
			this.tgt_y = this.y;

			if (Random(0, 100) % 2 != 0)
				this.ym = -0x100;
			else
				this.ym = 0x100;
			goto case 20;
case 20:
			this.xm = -0x200;

			if (this.x < -64 * 0x200)
				Remove();

			if (this.tgt_y < this.y)
				this.ym -= 0x10;
			if (this.tgt_y > this.y)
				this.ym += 0x10;

			if (this.ym > 0x100)
				this.ym = 0x100;
			if (this.ym < -0x100)
				this.ym = -0x100;

			if ((Game.Player.Flags & 8)!=0 && Game.Player.Y < this.y - (4 * 0x200) && Game.Player.X > this.x - (24 * 0x200) && Game.Player.X < this.x + (24 * 0x200))
			{
				this.tgt_y = 144 * 0x200;
				this.ani_no = 2;
			}
			else if (this.ani_no != 1)
			{
				this.ani_no = 0;
			}

			if ((Game.Player.Flags & 1)!=0 && Game.Player.X < this.x - this.hit.back && Game.Player.X > this.x - this.hit.back - (8 * 0x200) && Game.Player.Y + 4096 > this.y - this.hit.top && Game.Player.Y - 4096 < this.y + this.hit.bottom)
			{
				this.bits &= ~NPC_SOLID_HARD;
				this.ani_no = 1;
			}
			else if ((Game.Player.Flags & 4)!=0 && Game.Player.X > this.x + this.hit.back && Game.Player.X < this.x + this.hit.back + (8 * 0x200) && Game.Player.Y + 4096 > this.y - this.hit.top && Game.Player.Y - 4096 < this.y + this.hit.bottom)
			{
				this.bits &= ~NPC_SOLID_HARD;
				this.ani_no = 1;
			}
			else if ((Game.Player.Flags & 2)!=0 && Game.Player.Y < this.y - this.hit.top && Game.Player.Y > this.y - this.hit.top - (8 * 0x200) && Game.Player.X + 2560 > this.x - this.hit.back && Game.Player.X - 2560 < this.x + this.hit.front)
			{
				this.bits &= ~NPC_SOLID_HARD;
				this.ani_no = 1;
			}
			else if ((Game.Player.Flags & 8)!=0 && Game.Player.Y > this.y + this.hit.bottom - (4 * 0x200) && Game.Player.Y < this.y + this.hit.bottom + (12 * 0x200) && Game.Player.X + 2560 > this.x - this.hit.back - (4 * 0x200) && Game.Player.X - 2560 < this.x + this.hit.front + (4 * 0x200))
			{
				this.bits &= ~NPC_SOLID_HARD;
				this.ani_no = 1;
			}
	break;
}

	this.x += this.xm;
	this.y += this.ym;

	this.rect = Frames282_tc[this.ani_no];
}
private void Act283()
{
	int x=0,y=0,direct=0;





	if (this.act_no < 100 && (Game.BossParts[0].cond == 0 || this.life < 400))
		this.act_no = 100;

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.y -= 8 * 0x200;
			PlaySoundObject(29, SOUND_MODE_PLAY);
			goto case 1;
case 1:
			if (++this.act_wait / 2 % 2 != 0)
				this.ani_no = 9;
			else
				this.ani_no = 0;

			break;

		case 10:
			this.act_no = 11;
			this.ani_no = 9;
			break;

		case 20:
			gSuperXpos = 0;
			this.act_no = 21;
			this.act_wait = 0;
			this.ani_no = 0;
			this.ani_wait = 0;
			goto case 21;
case 21:
			this.xm = 7 * this.xm / 8;
			this.ym = 7 * this.ym / 8;

			if (++this.ani_wait > 20)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 1)
				this.ani_no = 0;

			if (++this.act_wait > 100)
				this.act_no = 30;

			if (this.x < Game.Player.X)
				this.direct = 2;
			else
				this.direct = 0;

			break;

		case 30:
			this.act_no = 31;
			this.act_wait = 0;
			this.ani_no = 2;
			this.count2 = this.life;
			goto case 31;
case 31:
			if (++this.ani_wait > 1)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 3)
				this.ani_no = 2;

			if ((this.flag & 8) != 0)
				this.ym = -0x200;

			if (this.x > Game.BossParts[0].x)
				this.xm -= 0x20;
			else
				this.xm += 0x20;

			if (this.y > Game.Player.Y)
				this.ym -= 0x10;
			else
				this.ym += 0x10;

			if (this.xm > 0x200)
				this.xm = 0x200;
			if (this.xm < -0x200)
				this.xm = -0x200;

			if (this.ym > 0x200)
				this.ym = 0x200;
			if (this.ym < -0x200)
				this.ym = -0x200;

			if (this.x > Game.Player.X)
				this.direct = 0;
			else
				this.direct = 2;

			if (++this.act_wait > 150 && (this.life < this.count2 - 20 || gSuperXpos!=0))
			{
				gSuperXpos = 0;
				this.act_no = 40;
			}

			if (Game.BossParts[0].ani_no!=0 && this.act_wait > 250)
				this.act_no = 50;

			break;

		case 40:
			this.act_no = 41;
			this.act_wait = 0;
			this.xm = 0;
			this.ym = 0;

			if (this.x > Game.Player.X)
				this.direct = 0;
			else
				this.direct = 2;

			PlaySoundObject(103, SOUND_MODE_PLAY);

			if (Game.Player.Y < 160 * 0x200)
				this.count2 = 290;
			else
				this.count2 = 289;
			goto case 41;
case 41:
			if (++this.act_wait / 2 % 2 != 0)
				this.ani_no = 4;
			else
				this.ani_no = 5;

			if (this.act_wait % 6 == 1)
			{
				if (this.count2 == 289)
				{
					x = this.x + (Random(-0x40, 0x40) * 0x200);
					y = this.y + (Random(-0x20, 0x20) * 0x200);
				}
				else
				{
					x = this.x + (Random(-0x20, 0x20) * 0x200);
					y = this.y + (Random(-0x40, 0x40) * 0x200);
				}

				if (x < 32 * 0x200)
					x = 32 * 0x200;
				if (x > (Game.Map.Data.Width - 2) * 0x200 * 0x10)
					x = (Game.Map.Data.Width - 2) * 0x200 * 0x10;

				if (y < 32 * 0x200)
					y = 32 * 0x200;
				if (y > (Game.Map.Data.Height - 2) * 0x200 * 0x10)
					y = (Game.Map.Data.Height - 2) * 0x200 * 0x10;

				PlaySoundObject(39, SOUND_MODE_PLAY);
				SetNpChar(this.count2, x, y, 0, 0, 0, null, 0x100);
			}

			if (this.act_wait > 50)
			{
				this.act_no = 42;
				this.act_wait = 0;

				if (this.x > Game.Player.X)
					this.direct = 0;
				else
					this.direct = 2;
			}

			break;

		case 42:
			++this.act_wait;
			this.ani_no = 6;

			if (this.act_wait > 50)
			{
				this.ym = -0x200;

				if (this.direct == 0)
					this.xm = 0x200;
				else
					this.xm = -0x200;

				this.act_no = 30;
			}

			break;

		case 50:
			this.act_no = 51;
			this.act_wait = 0;
			this.xm = 0;
			this.ym = 0;

			if (this.x > Game.Player.X)
				this.direct = 0;
			else
				this.direct = 2;

			PlaySoundObject(103, SOUND_MODE_PLAY);
			goto case 51;
case 51:
			if (++this.act_wait / 2 % 2 != 0)
				this.ani_no = 4;
			else
				this.ani_no = 5;

			if ((Game.Equipment & 32)!=0)
			{
				if (this.act_wait % 10 == 1)
				{
					if (this.direct == 0)
					{
						x = this.x + (10 * 0x200);
						y = this.y;

						switch (this.act_wait / 6 % 4)
						{
							case 0:
								direct = 0xD8;
								break;

							case 1:
								direct = 0xEC;
								break;

							case 2:
								direct = 0x14;
								break;

							case 3:
								direct = 0x28;
								break;
						}
					}
					else
					{
						x = this.x - (10 * 0x200);
						y = this.y;

						switch (this.act_wait / 6 % 4)
						{
							case 0:
								direct = 0x58;
								break;

							case 1:
								direct = 0x6C;
								break;

							case 2:
								direct = 0x94;
								break;

							case 3:
								direct = 0xA8;
								break;
						}
					}

					PlaySoundObject(39, SOUND_MODE_PLAY);
					SetNpChar(301, x, y, 0, 0, direct, null, 0x100);
				}
			}
			else if (this.act_wait % 24 == 1)
			{
				if (this.direct == 0)
				{
					x = this.x + (10 * 0x200);
					y = this.y;

					switch (this.act_wait / 6 % 4)
					{
						case 0:
							direct = 0xD8;
							break;

						case 1:
							direct = 0xEC;
							break;

						case 2:
							direct = 0x14;
							break;

						case 3:
							direct = 0x28;
							break;
					}
				}
				else
				{
					x = this.x - (10 * 0x200);
					y = this.y;

					switch (this.act_wait / 6 % 4)
					{
						case 0:
							direct = 0x58;
							break;

						case 1:
							direct = 0x6C;
							break;

						case 2:
							direct = 0x94;
							break;

						case 3:
							direct = 0xA8;
							break;
					}
				}

				PlaySoundObject(39, SOUND_MODE_PLAY);
				SetNpChar(301, x, y, 0, 0, direct, null, 0x100);
			}

			if (this.act_wait > 50)
			{
				this.act_no = 42;
				this.act_wait = 0;

				if (this.x > Game.Player.X)
					this.direct = 0;
				else
					this.direct = 2;
			}

			break;

		case 99:
			this.xm = 0;
			this.ym = 0;
			this.ani_no = 9;
			this.bits &= ~NPC_SHOOTABLE;
			break;

		case 100:
			this.act_no = 101;
			this.ani_no = 9;
			this.damage = 0;
			this.bits &= ~NPC_SHOOTABLE;
			this.bits |= NPC_IGNORE_SOLIDITY;
			this.ym = -0x200;
			this.shock += 50;
			this.hit.bottom = 12 * 0x200;
			++Game.BossParts[0].ani_no;
			goto case 101;
case 101:
			this.ym += 0x20;

			if (this.y > (216 * 0x200) - this.hit.bottom)
			{
				this.y = (216 * 0x200) - this.hit.bottom;
				this.act_no = 102;
				this.ani_no = 10;
				this.xm = 0;
				this.ym = 0;
			}

			break;
	}

	this.y += this.ym;

	if (this.shock != 0)
		this.x += this.xm / 2;
	else
		this.x += this.xm;

	if (this.direct == 0)
		this.rect = Frames283_rcLeft[this.ani_no];
	else
		this.rect = Frames283_rcRight[this.ani_no];
}
private void Act284()
{
	int deg=0;





	if (this.act_no < 100 && (Game.BossParts[0].cond == 0|| this.life < 500))
		this.act_no = 100;

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.y -= 4 * 0x200;
			PlaySoundObject(29, SOUND_MODE_PLAY);
			this.count2 = this.life;
			goto case 1;
case 1:
			if (++this.act_wait / 2 % 2 != 0)
			{
				this.view.top = 16 * 0x200;
				this.view.back = 16 * 0x200;
				this.view.front = 16 * 0x200;
				this.ani_no = 11;
			}
			else
			{
				this.view.top = 3 * 0x200;
				this.view.back = 8 * 0x200;
				this.view.front = 8 * 0x200;
				this.ani_no = 12;
			}

			if (this.act_wait > 50)
				this.act_no = 10;

			break;

		case 10:
			this.act_no = 11;
			this.ani_no = 11;
			this.view.top = 16 * 0x200;
			this.view.back = 16 * 0x200;
			this.view.front = 16 * 0x200;
			DeleteNpCharCode(257, true);
			break;

		case 20:
			this.act_no = 21;
			this.act_wait = 0;
			this.ani_no = 0;
			this.ani_wait = 0;
			this.damage = 0;
			this.bits |= NPC_SHOOTABLE;
			this.bits &= ~NPC_IGNORE_SOLIDITY;
			goto case 21;
case 21:
			this.xm = (this.xm * 7) / 8;
			this.ym = (this.ym * 7) / 8;

			if (++this.ani_wait > 20)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 1)
				this.ani_no = 0;

			if (++this.act_wait > 80)
				this.act_no = 30;

			if (this.x < Game.Player.X)
				this.direct = 2;
			else
				this.direct = 0;

			if (this.life < this.count2 - 50)
			{
				this.count2 = this.life;
				gSuperXpos = 10;
			}

			break;

		case 30:
			this.act_no = 31;
			this.act_wait = 0;
			this.ani_no = 2;
			this.xm = 0;
			this.ym = 0;
			goto case 31;
case 31:
			if (++this.act_wait > 16)
			{
				++this.count1;
				this.count1 %= 4;

				switch (this.count1)
				{
					case 1:
					case 3:
						this.act_no = 34;
						break;

					case 0:
						this.act_no = 32;
						break;

					case 2:
						this.act_no = 32;
						break;
				}
			}

			break;

		case 32:
			this.act_no = 33;
			this.act_wait = 0;
			this.bits &= ~NPC_SHOOTABLE;

			if (Game.Player.X < this.x)
				this.tgt_x = Game.Player.X - (160 * 0x200);
			else
				this.tgt_x = Game.Player.X + (160 * 0x200);

			this.tgt_y = Game.Player.Y;

			deg = GetArktan(this.x - this.tgt_x, this.y - this.tgt_y);
			this.xm = 3 * GetCos(deg);
			this.ym = 3 * GetSin(deg);
			this.bits &= ~NPC_IGNORE_SOLIDITY;

			if (this.x < (Game.Map.Data.Width * 0x200 * 0x10) / 2 && this.xm > 0)
			{
				if (this.y < (Game.Map.Data.Height * 0x200 * 0x10) / 2 && this.ym > 0)
					this.bits |= NPC_IGNORE_SOLIDITY;
				if (this.y > (Game.Map.Data.Height * 0x200 * 0x10) / 2 && this.ym < 0)
					this.bits |= NPC_IGNORE_SOLIDITY;
			}
			if (this.x > (Game.Map.Data.Width * 0x200 * 0x10) / 2 && this.xm < 0)
			{
				if (this.y < (Game.Map.Data.Height * 0x200 * 0x10) / 2 && this.ym > 0)
					this.bits |= NPC_IGNORE_SOLIDITY;
				if (this.y > (Game.Map.Data.Height * 0x200 * 0x10) / 2 && this.ym < 0)
					this.bits |= NPC_IGNORE_SOLIDITY;
			}

			if (this.xm > 0)
				this.direct = 2;
			else
				this.direct = 0;
			goto case 33;
case 33:
			if (++this.act_wait / 2 % 2 != 0)
				this.ani_no = 3;
			else
				this.ani_no = 8;

			if (this.act_wait > 50 || (this.flag & 5) != 0)
				this.act_no = 20;

			break;

		case 34:
			this.act_no = 35;
			this.act_wait = 0;
			this.damage = 4;

			this.tgt_x = Game.Player.X;
			this.tgt_y = Game.Player.Y;

			deg = GetArktan(this.x - this.tgt_x, this.y - this.tgt_y);
			this.ym = 3 * GetSin(deg);
			this.xm = 3 * GetCos(deg);
			this.bits &= ~NPC_IGNORE_SOLIDITY;

			if (this.x < (Game.Map.Data.Width * 0x200 * 0x10) / 2 && this.xm > 0)
			{
				if (this.y < (Game.Map.Data.Height * 0x200 * 0x10) / 2 && this.ym > 0)
					this.bits |= NPC_IGNORE_SOLIDITY;
				if (this.y > (Game.Map.Data.Height * 0x200 * 0x10) / 2 && this.ym < 0)
					this.bits |= NPC_IGNORE_SOLIDITY;
			}

			if (this.x > (Game.Map.Data.Width * 0x200 * 0x10) / 2 && this.xm < 0)
			{
				if (this.y < (Game.Map.Data.Height * 0x200 * 0x10) / 2 && this.ym > 0)
					this.bits |= NPC_IGNORE_SOLIDITY;
				if (this.y > (Game.Map.Data.Height * 0x200 * 0x10) / 2 && this.ym < 0)
					this.bits |= NPC_IGNORE_SOLIDITY;
			}

			if (this.xm > 0)
				this.direct = 2;
			else
				this.direct = 0;
			goto case 35;
case 35:
			if (++this.act_wait > 20 && this.shock!=0)
				this.act_no = 40;
			else if (this.act_wait > 50 || (this.flag & 5) != 0)
				this.act_no = 20;

			if (++this.ani_wait > 1)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 7)
				this.ani_no = 4;

			if (this.act_wait % 5 == 1)
				PlaySoundObject(109, SOUND_MODE_PLAY);

			break;

		case 40:
			this.act_no = 41;
			this.act_wait = 0;
			this.ani_no = 2;
			this.damage = 0;
			this.bits &= ~NPC_IGNORE_SOLIDITY;
			goto case 41;
case 41:
			this.xm = (this.xm * 7) / 8;
			this.ym = (this.ym * 7) / 8;

			if (++this.act_wait > 6)
			{
				this.act_no = 42;
				this.act_wait = 0;
				this.ym = -0x200;

				if (this.direct == 0)
					this.xm = 0x200;
				else
					this.xm = -0x200;
			}

			break;

		case 42:
			this.ani_no = 9;

			if ((this.flag & 8) != 0)
			{
				this.act_no = 43;
				this.act_wait = 0;
				this.ani_no = 2;

				if (this.x < Game.Player.X)
					this.direct = 2;
				else
					this.direct = 0;
			}

			this.ym += 0x20;
			if (this.ym > 0x5FF)
				this.ym = 0x5FF;

			break;

		case 43:
			if (++this.act_wait > 16)
				this.act_no = 20;

			break;

		case 99:
			this.xm = 0;
			this.ym = 0;
			this.ani_no = 9;
			this.bits &= ~NPC_SHOOTABLE;
			break;

		case 100:
			this.act_no = 101;
			this.ani_no = 9;
			this.damage = 0;
			this.bits &= ~NPC_SHOOTABLE;
			this.bits |= NPC_IGNORE_SOLIDITY;
			this.ym = -0x200;
			this.shock += 50;
			++Game.BossParts[0].ani_no;
			goto case 101;
case 101:
			this.ym += 0x20;

			if (this.y > (216 * 0x200) - this.hit.bottom)
			{
				this.y = (216 * 0x200) - this.hit.bottom;
				this.act_no = 102;
				this.ani_no = 10;
				this.xm = 0;
				this.ym = 0;
			}

			break;
	}

	this.y += this.ym;

	if (this.shock != 0)
		this.x += this.xm / 2;
	else
		this.x += this.xm;

	if (this.direct == 0)
		this.rect = Frames284_rcLeft[this.ani_no];
	else
		this.rect = Frames284_rcRight[this.ani_no];
}
private void Act285()
{
	Frame rc = new Frame(232, 104, 248, 120);
	int deg=0;

	if (this.x < 0 || this.x > Game.Map.Data.Width * 0x10 * 0x200)
	{
		VanishNpChar(this);
		return;
	}

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.tgt_x = this.x;
			this.tgt_y = this.y;
			this.count1 = this.direct / 8;
			this.direct %= 8;
			goto case 1;
case 1:
			this.count1 += 24;
			this.count1 %= 0x100;

			deg = this.count1;

			if (this.act_wait < 128)
				++this.act_wait;

			if (this.direct == 0)
				this.xm -= 21;
			else
				this.xm += 21;

			this.tgt_x += this.xm;

			this.x = this.tgt_x + (GetCos(deg) * 4);
			this.y = this.tgt_y + (GetSin(deg) * 6);

			SetNpChar(286, this.x, this.y, 0, 0, 0, null, 0x100);

			break;
	}

	this.rect = rc;
}
private void Act286()
{


	if (++this.ani_wait > 0)
	{
		this.ani_wait = 0;
		++this.ani_no;
	}

	if (this.ani_no > 2)
		Remove();
	else
		this.rect = Frames286_rc[this.ani_no];
}
private void Act287()
{


	if (this.act_no == 0)
	{
		this.xm = Random(-4, 4) * 0x200;
		this.act_no = 1;
	}
	else
	{
		this.xm = (this.xm * 20) / 21;
		this.ym = (this.ym * 20) / 21;

		this.x += this.xm;
		this.y += this.ym;
	}

	if (++this.ani_wait > 1)
	{
		this.ani_wait = 0;
		++this.ani_no;
	}

	if (this.ani_no > 6)
		Remove();
	else
		this.rect = Frames287_rcLeft[this.ani_no];
}
private void Act288()
{


	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.xm = -0x200;
			goto case 1;
case 1:
			if (this.direct == 1)
			{
				this.ym -= 0x20;
				if (this.ym < -0x5FF)
					this.ym = -0x5FF;

				if ((this.flag & 2) != 0)
					this.act_no = 2;
			}
			else if (this.direct == 3)
			{
				this.ym += 0x20;
				if (this.ym > 0x5FF)
					this.ym = 0x5FF;

				if ((this.flag & 8) != 0)
					this.act_no = 2;
			}

			if (++this.ani_wait > 3)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 1)
				this.ani_no = 0;

			break;

		case 2:
			PlaySoundObject(44, SOUND_MODE_PLAY);
			this.act_no = 3;
			this.act_wait = 0;
			this.bits |= NPC_IGNORE_SOLIDITY;
			this.ym = 0;

			if (this.x > Game.Player.X)
				this.xm = -0x400;
			else
				this.xm = 0x400;

			this.view.back = 12 * 0x200;
			this.view.front = 12 * 0x200;
			this.view.top = 12 * 0x200;
			this.view.bottom = 12 * 0x200;
			goto case 3;
case 3:
			if (++this.ani_no > 4)
				this.ani_no = 2;

			if (++this.act_wait % 4 == 1)
			{
				if (this.direct == 1)
					SetNpChar(287, this.x, this.y, 0, 0x400, 0, null, 0x100);
				else
					SetNpChar(287, this.x, this.y, 0, -0x400, 0, null, 0x100);
			}

			if (this.x < 1 * 0x200 * 0x10 || this.x > (Game.Map.Data.Width * 0x200 * 0x10) - (1 * 0x200 * 0x10))
				Remove();

			break;
	}

	this.x += this.xm;
	this.y += this.ym;

	this.rect = Frames288_rc[this.ani_no];
}
private void Act289()
{




	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.ani_no = 2;

			if (this.x > Game.Player.X)
				this.direct = 0;
			else
				this.direct = 2;
			goto case 1;
case 1:
			if (++this.act_wait > 16)
			{
				this.act_no = 10;
				this.view.top = 8 * 0x200;
				this.view.bottom = 8 * 0x200;
				this.damage = 2;
				this.bits |= NPC_SHOOTABLE;
			}

			break;

		case 10:
			if ((this.flag & 8) != 0)
			{
				this.act_no = 11;
				this.ani_no = 0;
				this.act_wait = 0;
				this.xm = 0;

				if (this.x > Game.Player.X)
					this.direct = 0;
				else
					this.direct = 2;
			}

			break;

		case 11:
			if (++this.act_wait > 10)
			{
				if (++this.count1 > 4)
					this.act_no = 12;
				else
					this.act_no = 10;

				PlaySoundObject(30, SOUND_MODE_PLAY);
				this.ym = -0x600;

				if (this.direct == 0)
					this.xm = -0x200;
				else
					this.xm = 0x200;

				this.ani_no = 2;
			}

			break;

		case 12:
			this.bits |= NPC_IGNORE_SOLIDITY;

			if (this.y > Game.Map.Data.Height * 0x200 * 0x10)
			{
				VanishNpChar(this);
				return;
			}

			break;
	}

	if (this.act_no >= 10)
		this.ym += 0x40;

	if (this.ym > 0x5FF)
		this.ym = 0x5FF;

	this.x += this.xm;
	this.y += this.ym;

	if (this.direct == 0)
		this.rect = Frames289_rcLeft[this.ani_no];
	else
		this.rect = Frames289_rcRight[this.ani_no];

	if (this.act_no == 1)
	{
		this.rect.top += 8 - (this.act_wait / 2);
		this.rect.bottom -= 8 + (this.act_wait / 2);
		this.view.top = (this.act_wait * 0x200) / 2;
		this.view.bottom = (this.act_wait * 0x200) / 2;
	}
}
private void Act290()
{




	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.ani_no = 2;

			if (this.x > Game.Player.X)
				this.direct = 0;
			else
				this.direct = 2;
			goto case 1;
case 1:
			if (++this.act_wait > 16)
			{
				this.act_no = 10;
				this.view.top = 8 * 0x200;
				this.view.bottom = 8 * 0x200;
				this.damage = 2;
				this.bits |= NPC_SHOOTABLE;
				this.tgt_y = this.y;
				this.ym = 0x400;
			}

			break;

		case 10:
			if (++this.ani_wait > 2)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 2)
				this.ani_no = 0;

			if (this.y < this.tgt_y)
				this.ym += 0x40;
			else
				this.ym -= 0x40;

			if (this.direct == 0)
				this.xm -= 0x10;
			else
				this.xm += 0x10;

			if (this.x < 0 || this.y < 0 || this.x > Game.Map.Data.Width * 0x200 * 0x10 || this.y > Game.Map.Data.Height * 0x200 * 0x10)
			{
				VanishNpChar(this);
				return;
			}

			break;
	}

	this.x += this.xm;
	this.y += this.ym;

	if (this.direct == 0)
		this.rect = Frames290_rcLeft[this.ani_no];
	else
		this.rect = Frames290_rcRight[this.ani_no];

	if (this.act_no == 1)
	{
		this.rect.top += 8 - (this.act_wait / 2);
		this.rect.bottom -= 8 + (this.act_wait / 2);
		this.view.top = (this.act_wait * 0x200) / 2;
		this.view.bottom = (this.act_wait * 0x200) / 2;
	}
}
private void Act291()
{


	switch (this.act_no)
	{
		case 0:
			this.act_no = 20;

			if (this.direct == 2)
			{
				this.bits &= ~NPC_SOLID_HARD;
				this.ani_no = 1;
			}

			break;
	}

	this.rect = Frames291_tc[this.ani_no];
}
private void Act292()
{


	SetQuake(10);
}
private void Act293()
{


	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			goto case 1;
case 1:
			if (++this.ani_no > 1)
				this.ani_no = 0;

			SetNpChar(4, this.x + (Random(0, 0x10) * 0x200), this.y + (Random(-0x10, 0x10) * 0x200), 0, 0, 0, null, 0x100);

			this.x -= 8 * 0x200;

			if (this.x < -32 * 0x200)
				Remove();

			break;
	}

	this.rect = Frames293_rect[this.ani_no];
}
private void Act294()
{
	int x, y, dir;

	switch (this.act_no)
	{
		case 0:
			if (Game.Player.X < (Game.Map.Data.Width - 6) * 0x200 * 0x10)
			{
				this.act_no = 1;
				this.act_wait = 0;
			}

			break;

		case 1:
			++this.act_wait;

			if ((Game.Equipment & 32)!=0)
			{
				this.x = Game.Player.X + (64 * 0x200);

				if (this.x < 416 * 0x200)
					this.x = 416 * 0x200;
			}
			else
			{
				this.x = Game.Player.X + (96 * 0x200);

				if (this.x < 368 * 0x200)
					this.x = 368 * 0x200;
			}

			if (this.x > (Game.Map.Data.Width - 10) * 0x200 * 0x10)
				this.x = (Game.Map.Data.Width - 10) * 0x200 * 0x10;

			if (this.act_wait > 24)
			{
				if ((Game.Equipment & 32)!=0)
					x = this.x + (Random(-14, 14) * 0x200 * 0x10);
				else
					x = this.x + (Random(-11, 11) * 0x200 * 0x10);

				y = Game.Player.Y - (224 * 0x200);

				if (Random(0, 10) % 2 != 0)
					dir = 0;
				else
					dir = 2;

				SetNpChar(279, x, y, 0, 0, dir, null, 0x100);

				this.act_wait = Random(0, 15);
			}

			break;
	}
}
private void Act295()
{


	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.ani_no = this.direct % 4;
			switch (this.direct)
			{
				case 0:
					this.ym = -1000;
					this.view.back = 104 * 0x200;
					this.view.front = 104 * 0x200;
					break;

				case 1:
					this.ym = -0x800;
					this.view.back = 56 * 0x200;
					this.view.front = 56 * 0x200;
					break;

				case 2:
					this.ym = -0x400;
					this.view.back = 32 * 0x200;
					this.view.front = 32 * 0x200;
					break;

				case 3:
					this.ym = -0x200;
					this.view.back = 20 * 0x200;
					this.view.front = 20 * 0x200;
					break;

				case 4:
					this.xm = -0x400;
					this.view.back = 104 * 0x200;
					this.view.front = 104 * 0x200;
					break;

				case 5:
					this.xm = -0x200;
					this.view.back = 56 * 0x200;
					this.view.front = 56 * 0x200;
					break;

				case 6:
					this.xm = -0x100;
					this.view.back = 32 * 0x200;
					this.view.front = 32 * 0x200;
					break;

				case 7:
					this.xm = -0x80;
					this.view.back = 20 * 0x200;
					this.view.front = 20 * 0x200;
					break;
			}

			break;

		case 1:
			this.x += this.xm;
			this.y += this.ym;

			if (this.x < -64 * 0x200)
				Remove();
			if (this.y < -32 * 0x200)
				Remove();

			break;
	}

	this.rect = Frames295_rc[this.ani_no];
}
private void Act296()
{
	int x=0,y=0,dir=0,pri=0;

	if (++this.act_wait > 16)
	{
		this.act_wait = Random(0, 16);
		dir = Random(0, 100) % 4;

		if (this.direct == 0)
		{
			switch (dir)
			{
				case 0:
					pri = 0x180;
					break;

				case 1:
					pri = 0x80;
					break;

				case 2:
					pri = 0x40;
					break;

				case 3:
					pri = 0x00;
					break;
			}

			x = Random(-10, 10) * 0x200 * 0x10 + this.x;
			y = this.y;
			SetNpChar(295, x, y, 0, 0, dir, null, pri);
		}
		else
		{
			switch (dir)
			{
				case 0:
					pri = 0x80;
					break;

				case 1:
					pri = 0x55;
					break;

				case 2:
					pri = 0x40;
					break;

				case 3:
					pri = 0x00;
					break;
			}

			x = this.x;
			y = Random(-7, 7) * 0x200 * 0x10 + this.y;
			SetNpChar(295, x, y, 0, 0, dir + 4, null, pri);
		}
	}
}
private void Act297()
{
	Frame rc = new Frame(112, 48, 0x80, 64);

	this.x = this.pNpc.x + (16 * 0x200);
	this.y = this.pNpc.y + (8 * 0x200);

	this.rect = rc;
}
private void Act298()
{


	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.y -= 8 * 0x200;
			goto case 1;
case 1:
			this.ani_no = 0;
			break;

		case 10:
			this.act_no = 11;
			this.ani_no = 0;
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

				if (++this.count1 > 7)
				{
					this.ani_no = 0;
					this.act_no = 1;
				}
			}

			break;

		case 20:
			this.act_no = 21;
			this.ani_no = 2;
			this.ani_wait = 0;
			goto case 21;
case 21:
			if (++this.ani_wait > 10)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 5)
				this.ani_no = 2;

			this.x += 0x100;

			break;

		case 30:
			this.ani_no = 6;
			break;

		case 40:
			this.act_no = 41;
			this.ani_no = 6;
			this.ani_wait = 0;
			this.count1 = 0;
			goto case 41;
case 41:
			if (++this.ani_wait > 6)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 7)
			{
				this.ani_no = 6;

				if (++this.count1 > 7)
				{
					this.ani_no = 6;
					this.act_no = 30;
				}
			}

			break;
	}

	this.rect = Frames298_rc[this.ani_no];
}
private void Act299()
{


	if (this.act_no == 0)
	{
		this.act_no = 1;

		if (this.direct == 0)
		{
			this.ani_no = 1;
			this.act_wait = 25;
			this.y -= 0x40 * (50 / 2);
		}
		else
		{
			this.ani_no = 0;
			this.act_wait = 0;
		}
	}

	if (++this.act_wait / 50 % 2 != 0)
		this.y += 0x40;
	else
		this.y -= 0x40;

	this.rect = Frames299_rc[this.ani_no];
}
private void Act300()
{
	Frame rc = new Frame(192, 80, 208, 96);

	if (this.act_no == 0)
	{
		this.act_no = 1;
		this.y += 6 * 0x200;
	}

	if (++this.ani_wait % 8 == 1)
		SetCaret(this.x + (Random(-8, 8) * 0x200), this.y + (8 * 0x200), CARET_TINY_PARTICLES, DIR_UP);

	this.rect = rc;
}
private void Act301()
{
	int dir;



	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.count1 = this.direct;
			goto case 1;
case 1:
			this.xm = GetCos(this.count1) * 2;
			this.ym = GetSin(this.count1) * 2;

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

	this.rect = Frames301_rect[this.ani_no];
}
private void Act302()
{
	int n;

	switch (this.act_no)
	{
		case 10:
			this.x = Game.Player.X;
			this.y = Game.Player.Y - 32 * 0x200;
			break;

		case 20:
			switch (this.direct)
			{
				case 0:
					this.x -= 2 * 0x200;
					break;

				case 1:
					this.y -= 2 * 0x200;
					break;

				case 2:
					this.x += 2 * 0x200;
					break;

				case 3:
					this.y += 2 * 0x200;
					break;
			}

			Game.Player.X = this.x;
			Game.Player.Y = this.y;
			break;

		case 30:
			this.x = Game.Player.X;
			this.y = Game.Player.Y + (80 * 0x200);
			break;

		case 100:
			this.act_no = 101;

			if (this.direct != 0)
			{
				this.pNpc=Game.Actors.Find(a=>a.Alive&&a.Event==this.direct);
                if(this.pNpc==null){Remove();break;}
			}
			else
			{
				this.pNpc = Game.BossParts?[0];if(this.pNpc==null){Remove();break;}
			}
			goto case 101;
case 101:
			this.x = (Game.Player.X + this.pNpc.x) / 2;
			this.y = (Game.Player.Y + this.pNpc.y) / 2;
			break;
	}
}
private void Act303()
{




	if (this.pNpc == null)
		return;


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
	if (this.pNpc.ani_no == 3 || this.pNpc.ani_no == 5)
		this.y -= 1 * 0x200;


	if (this.direct == 0)
		this.rect = Frames303_rcLeft[this.ani_no];
	else
		this.rect = Frames303_rcRight[this.ani_no];
}
private void Act304()
{


	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.y += 10 * 0x200;
			goto case 1;
case 1:
			this.ani_no = 0;
			break;

		case 10:
			this.ani_no = 1;
			break;

		case 20:
			this.act_no = 21;
			this.ani_no = 2;
			goto case 21;
case 21:
			if (++this.ani_wait > 10)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 3)
				this.ani_no = 2;

			break;
	}

	this.rect = Frames304_rc[this.ani_no];
}
private void Act305()
{




	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.y -= 16 * 0x200;
			this.ani_wait = Random(0, 6);
			goto case 1;
case 1:
			if (++this.ani_wait > 6)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 1)
				this.ani_no = 0;

			break;
	}

	if (this.direct == 0)
		this.rect = Frames305_rcLeft[this.ani_no];
	else
		this.rect = Frames305_rcRight[this.ani_no];
}
private void Act306()
{




	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.ani_no = 0;
			this.ani_wait = 0;
			this.y += 4 * 0x200;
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
		this.rect = Frames306_rcLeft[this.ani_no];
	else
		this.rect = Frames306_rcRight[this.ani_no];
}
private void Act307()
{




	switch (this.act_no)
	{
		case 0:
			this.x += 1 * 0x200;
			this.y -= 2 * 0x200;
			this.act_no = 1;
			this.ani_no = 0;
			this.ani_wait = 0;
			goto case 1;
case 1:
			if (Random(0, 160) == 1)
			{
				this.act_no = 2;
				this.act_wait = 0;
				this.ani_no = 1;
			}

			break;

		case 2:
			if (++this.act_wait > 12)
			{
				this.act_no = 1;
				this.ani_no = 0;
			}

			break;
	}

	if (Game.Player.X < this.x)
		this.direct = 0;
	else
		this.direct = 2;

	if (this.direct == 0)
		this.rect = Frames307_rcLeft[this.ani_no];
	else
		this.rect = Frames307_rcRight[this.ani_no];
}
private void Act308()
{
	int deg=0;





	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			goto case 1;
case 1:
			if (Game.Player.X < this.x + (240 * 0x200) && Game.Player.X > this.x - (240 * 0x200) && Game.Player.Y < this.y + (192 * 0x200) && Game.Player.Y > this.y - (192 * 0x200))
				this.act_no = 10;

			break;

		case 10:
			this.act_no = 11;
			this.act_wait = 0;
			this.xm2 = 0;
			this.ym2 = 0;

			if (this.x > Game.Player.X)
				this.direct = 0;
			else
				this.direct = 2;
			goto case 11;
case 11:
			if (++this.act_wait > 50)
				this.act_no = 20;

			++this.ani_wait;

			if (this.act_wait > 1)
			{
				this.ani_wait = 0;

				if (++this.ani_no > 1)
					this.ani_no = 0;
			}

			if (Game.Player.X > this.x + (320 * 0x200) || Game.Player.X < this.x - (320 * 0x200) || Game.Player.Y > this.y + (240 * 0x200) || Game.Player.Y < this.y - (240 * 0x200))
				this.act_no = 0;

			break;

		case 20:
			this.act_no = 21;
			this.act_wait = 0;

			deg = GetArktan(this.x - Game.Player.X, this.y - Game.Player.Y);
			deg += Random(-3, 3);
			this.ym2 = GetSin(deg) * 2;
			this.xm2 = GetCos(deg) * 2;

			if (this.xm2 < 0)
				this.direct = 0;
			else
				this.direct = 2;
			goto case 21;
case 21:
			if (this.xm2 < 0 && (this.flag & 1) != 0)
			{
				this.direct = 2;
				this.xm2 *= -1;
			}

			if (this.xm2 > 0 && (this.flag & 4) != 0)
			{
				this.direct = 0;
				this.xm2 *= -1;
			}

			if (this.ym2 < 0 && (this.flag & 2) != 0)
				this.ym2 *= -1;
			if (this.ym2 > 0 && (this.flag & 8) != 0)
				this.ym2 *= -1;

			if ((this.flag & 0x100) != 0)
				this.ym2 = -0x200;

			this.x += this.xm2;
			this.y += this.ym2;

			if (++this.act_wait > 50)
				this.act_no = 10;

			if (++this.ani_no > 1)
				this.ani_no = 0;

			break;
	}

	if (this.direct == 0)
		this.rect = Frames308_rcLeft[this.ani_no];
	else
		this.rect = Frames308_rcRight[this.ani_no];
}
private void Act309()
{




	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			goto case 1;
case 1:
			if (this.direct == 0)
			{
				if (Game.Player.X > this.x - (288 * 0x200) && Game.Player.X < this.x - (272 * 0x200))
				{
					this.act_no = 10;
					break;
				}
			}
			else
			{
				if (Game.Player.X < this.x + (288 * 0x200) && Game.Player.X > this.x + (272 * 0x200))
				{
					this.act_no = 10;
					break;
				}
			}

			return;

		case 10:
			this.act_no = 11;
			this.bits |= NPC_SHOOTABLE;
			this.damage = 5;
			goto case 11;
case 11:
			if (this.x > Game.Player.X)
				this.direct = 0;
			else
				this.direct = 2;

			if (this.direct == 0)
				this.xm2 -= 0x10;
			else
				this.xm2 += 0x10;

			if (this.y > Game.Player.Y)
				this.ym2 -= 0x10;
			else
				this.ym2 += 0x10;

			if (this.xm2 < 0 && (this.flag & 1) != 0)
				this.xm2 *= -1;
			if (this.xm2 > 0 && (this.flag & 4) != 0)
				this.xm2 *= -1;

			if (this.ym2 < 0 && (this.flag & 2) != 0)
				this.ym2 *= -1;
			if (this.ym2 > 0 && (this.flag & 8) != 0)
				this.ym2 *= -1;

			if (this.xm2 < -0x5FF)
				this.xm2 = -0x5FF;
			if (this.xm2 > 0x5FF)
				this.xm2 = 0x5FF;

			if (this.ym2 < -0x5FF)
				this.ym2 = -0x5FF;
			if (this.ym2 > 0x5FF)
				this.ym2 = 0x5FF;

			this.x += this.xm2;
			this.y += this.ym2;

			if (++this.ani_wait > 1)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 1)
				this.ani_no = 0;

			break;
	}

	if (this.direct == 0)
		this.rect = Frames309_rcLeft[this.ani_no];
	else
		this.rect = Frames309_rcRight[this.ani_no];

	if (this.life <= 996)
	{
		this.code_char = 316;
		this.act_no = 0;
	}
}
private void Act310()
{




	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.bits &= ~NPC_SHOOTABLE;
			this.bits |= NPC_INVULNERABLE;
			this.damage = 0;
			goto case 1;
case 1:
			if (this.x > Game.Player.X)
				this.direct = 0;
			else
				this.direct = 2;

			this.ani_no = 0;

			if (Game.Player.X > this.x - (128 * 0x200) && Game.Player.X < this.x + (128 * 0x200) && Game.Player.Y > this.y - (128 * 0x200) && Game.Player.Y < this.y + (16 * 0x200))
				this.act_no = 10;

			break;

		case 10:
			this.xm = 0;
			this.act_no = 11;
			this.act_wait = 0;
			this.bits &= ~NPC_SHOOTABLE;
			this.bits |= NPC_INVULNERABLE;
			this.damage = 0;
			this.ani_no = 0;
			goto case 11;
case 11:
			if (++this.act_wait > 30)
				this.act_no = 20;

			break;

		case 20:
			this.act_no = 21;
			this.act_wait = 0;
			this.bits &= ~NPC_INVULNERABLE;
			this.bits |= NPC_SHOOTABLE;
			this.damage = 0;

			if (this.x > Game.Player.X)
				this.direct = 0;
			else
				this.direct = 2;
			goto case 21;
case 21:
			if (this.direct == 0)
				this.xm = -0x400;
			else
				this.xm = 0x400;

			if (++this.ani_wait > 3)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 1)
				this.ani_no = 0;

			if (++this.act_wait > 50)
				this.act_no = 10;

			if (this.x < Game.Player.X + (40 * 0x200) && this.x > Game.Player.X - (40 * 0x200))
			{
				this.ym = -0x300;
				this.xm /= 2;
				this.ani_no = 2;
				this.act_no = 30;
				PlaySoundObject(30, SOUND_MODE_PLAY);
			}

			break;

		case 30:
			if (this.ym > -0x80)
			{
				this.act_no = 31;
				this.ani_wait = 0;
				this.ani_no = 3;
				this.damage = 9;
			}

			break;

		case 31:
			if (++this.ani_wait > 2)
			{
				this.ani_wait = 0;
				this.ani_no = 4;
			}

			if ((this.flag & 8) != 0)
			{
				this.act_no = 32;
				this.act_wait = 0;
				this.xm = 0;
				this.damage = 3;
			}

			break;

		case 32:
			if (++this.act_wait > 30)
			{
				this.act_no = 10;
				this.damage = 0;
			}

			break;
	}

	this.ym += 0x20;

	this.x += this.xm;
	this.y += this.ym;

	if (this.direct == 0)
		this.rect = Frames310_rcLeft[this.ani_no];
	else
		this.rect = Frames310_rcRight[this.ani_no];

	if (this.life <= 996)
	{
		this.code_char = 316;
		this.act_no = 0;
	}
}
private void Act311()
{




	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			goto case 1;
case 1:
			if (this.direct == 0)
			{
				if (Game.Player.X > this.x - (320 * 0x200) && Game.Player.X < this.x && Game.Player.Y > this.y - (160 * 0x200) && Game.Player.Y < this.y + (160 * 0x200))
					this.act_no = 10;
			}
			else
			{
				if (Game.Player.X > this.x && Game.Player.X < this.x + (320 * 0x200) && Game.Player.Y > this.y - (160 * 0x200) && Game.Player.Y < this.y + (160 * 0x200))
					this.act_no = 10;
			}

			break;

		case 10:
			this.act_no = 11;
			goto case 11;
case 11:
			if (this.x > Game.Player.X)
				this.direct = 0;
			else
				this.direct = 2;

			if (Game.Player.X > this.x - (224 * 0x200) && Game.Player.X < this.x + (224 * 0x200) && Game.Player.Y > this.y - (8 * 0x200))
			{
				this.ani_no = 1;
				this.count1 = 0;
			}
			else
			{
				this.ani_no = 4;
				this.count1 = 1;
			}

			if (++this.act_wait > 10)
				this.act_no = 20;

			break;

		case 20:
			this.act_no = 21;
			this.act_wait = 0;
			goto case 21;
case 21:
			if (this.count1 == 0)
			{
				if (++this.ani_no > 2)
					this.ani_no = 1;
			}
			else
			{
				if (++this.ani_no > 5)
					this.ani_no = 4;
			}

			if (++this.act_wait > 30)
				this.act_no = 30;

			break;

		case 30:
			this.act_no = 31;
			this.act_wait = 0;

			if (this.count1 == 0)
			{
				if (this.direct == 0)
					SetNpChar(312, this.x, this.y, -0x600, 0, 0, null, 0x100);
				else
					SetNpChar(312, this.x, this.y, 0x600, 0, 2, null, 0x100);

				this.ani_no = 3;
			}
			else
			{
				if (this.direct == 0)
					SetNpChar(312, this.x, this.y, -0x600, -0x600, 0, null, 0x100);
				else
					SetNpChar(312, this.x, this.y, 0x600, -0x600, 2, null, 0x100);

				this.ani_no = 6;
			}
			goto case 31;
case 31:
			if (++this.act_wait > 30)
			{
				this.act_no = 40;
				this.act_wait = Random(0, 100);
			}

			break;

		case 40:
			this.ani_no = 0;

			if (++this.act_wait > 150)
				this.act_no = 10;

			if (Game.Player.X < this.x - (352 * 0x200) || Game.Player.X > this.x + (352 * 0x200) || Game.Player.Y < this.y - (240 * 0x200) || Game.Player.Y > this.y + (240 * 0x200))
			{
				this.act_no = 40;
				this.act_wait = 0;
			}

			break;
	}

	if (this.direct == 0)
		this.rect = Frames311_rcLeft[this.ani_no];
	else
		this.rect = Frames311_rcRight[this.ani_no];

	if (this.life <= 992)
	{
		this.code_char = 316;
		this.act_no = 0;
	}
}
private void Act312()
{




	if (this.act_no > 0 && this.act_no < 20 && (this.flag & 0xFF) != 0)
		this.act_no = 20;

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.act_wait = 0;

			if (this.xm < 0)
				this.direct = 0;
			else
				this.direct = 2;

			if (this.ym < 0)
				this.ani_no = 0;
			else
				this.ani_no = 2;
			goto case 1;
case 1:
			++this.act_wait;

			if (this.act_wait == 4)
				this.bits &= ~NPC_IGNORE_SOLIDITY;

			if (this.act_wait > 10)
				this.act_no = 10;

			break;

		case 10:
			this.act_no = 11;
			this.ani_wait = 0;
			this.xm = 3 * this.xm / 4;
			this.ym = 3 * this.ym / 4;
			goto case 11;
case 11:
			this.ym += 0x20;

			if (++this.ani_wait > 10)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 4)
				this.ani_no = 4;

			break;

		case 20:
			this.act_no = 21;
			this.act_wait = 0;
			this.xm = 0;
			this.ym = 0;
			this.damage = 0;
			goto case 21;
case 21:
			if (++this.act_wait > 30)
				this.act_no = 30;

			break;

		case 30:
			this.act_no = 31;
			this.act_wait = 0;
			goto case 31;
case 31:
			if (++this.act_wait > 30)
			{
				Remove();
				return;
			}

			break;
	}

	if (this.ym > 0x5FF)
		this.ym = 0x5FF;

	this.x += this.xm;
	this.y += this.ym;

	if (this.direct == 0)
		this.rect = Frames312_rcLeft[this.ani_no];
	else
		this.rect = Frames312_rcRight[this.ani_no];

	if (this.act_no == 31)
	{
		if (this.act_wait / 2 % 2 != 0)
		{
			this.rect.left = 0;
			this.rect.right = 0;
		}
	}
}
private void Act313()
{




	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.ani_no = 0;
			this.ani_wait = 0;
			this.y += 4 * 0x200;
			goto case 1;
case 1:
			this.ym += 0x40;

			if (Random(0, 120) == 10)
			{
				this.act_no = 2;
				this.act_wait = 0;
				this.ani_no = 1;
			}

			if (this.x - (32 * 0x200) < Game.Player.X && this.x + (32 * 0x200) > Game.Player.X)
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

		case 100:
			this.act_no = 110;
			this.act_wait = 0;
			this.count1 = 0;
			this.bits |= NPC_SHOOTABLE;
			goto case 110;
case 110:
			this.damage = 1;

			if (this.x > Game.Player.X)
				this.direct = 0;
			else
				this.direct = 2;

			this.ani_no = 0;

			if (++this.act_wait > 4)
			{
				this.act_wait = 0;
				this.act_no = 120;

				if (++this.count2 > 12)
				{
					this.count2 = 0;
					this.act_no = 300;
				}
			}

			break;

		case 120:
			this.ani_no = 2;

			if (++this.act_wait > 4)
			{
				this.act_no = 130;
				this.ani_no = 3;
				this.xm = 2 * Random(-0x200, 0x200);
				this.ym = -0x800;
				PlaySoundObject(30, SOUND_MODE_PLAY);
				++this.count1;
			}

			break;

		case 130:
			this.ym += 0x80;

			if (this.y > 128 * 0x200)
				this.bits &= ~NPC_IGNORE_SOLIDITY;

			if (this.xm < 0 && (this.flag & 1) != 0)
				this.xm *= -1;
			if (this.xm > 0 && (this.flag & 4) != 0)
				this.xm *= -1;

			if (this.x > Game.Player.X)
				this.direct = 0;
			else
				this.direct = 2;

			if (this.ym < -0x200)
				this.ani_no = 3;
			else if (this.ym > 0x200)
				this.ani_no = 4;
			else
				this.ani_no = 0;

			if ((this.flag & 8) != 0)
			{
				this.act_no = 140;
				this.act_wait = 0;
				this.ani_no = 2;
				this.xm = 0;
			}

			if (this.count1 > 4 && Game.Player.Y < this.y + (4 * 0x200))
			{
				this.act_no = 200;
				this.act_wait = 0;
				this.xm = 0;
				this.ym = 0;
			}

			break;

		case 140:
			this.ani_no = 2;

			if (++this.act_wait > 4)
				this.act_no = 110;

			break;

		case 200:
			this.ani_no = 5;

			if (++this.act_wait > 10)
			{
				this.act_no = 210;
				this.ani_no = 6;

				if (this.direct == 0)
					this.xm = -0x5FF;
				else
					this.xm = 0x5FF;

				PlaySoundObject(25, SOUND_MODE_PLAY);
				this.bits &= ~NPC_SHOOTABLE;
				this.bits |= NPC_INVULNERABLE;
				this.damage = 10;
			}

			break;

		case 210:
			if (++this.ani_no > 7)
				this.ani_no = 6;

			if (this.xm < 0 && (this.flag & 1) != 0)
				this.act_no = 220;
			if (this.xm > 0 && (this.flag & 4) != 0)
				this.act_no = 220;

			break;

		case 220:
			this.act_no = 221;
			this.act_wait = 0;
			SetQuake(16);
			PlaySoundObject(26, SOUND_MODE_PLAY);
			this.damage = 4;
			goto case 221;
case 221:
			if (++this.ani_no > 7)
				this.ani_no = 6;

			if (++this.act_wait % 6 == 0)
				SetNpChar(314, Random(4, 16) * 0x200 * 0x10, 1 * 0x200 * 0x10, 0, 0, 0, null, 0x100);

			if (this.act_wait > 30)
			{
				this.count1 = 0;
				this.act_no = 130;
				this.bits |= NPC_SHOOTABLE;
				this.bits &= ~NPC_INVULNERABLE;
				this.damage = 3;
			}

			break;

		case 300:
			this.act_no = 301;
			this.ani_no = 9;

			if (this.x > Game.Player.X)
				this.direct = 0;
			else
				this.direct = 2;
			goto case 301;
case 301:
			if (++this.ani_no > 11)
				this.ani_no = 9;

			if (this.direct == 0)
				this.xm = -0x400;
			else
				this.xm = 0x400;

			if (Game.Player.X > this.x - (4 * 0x200) && Game.Player.X < this.x + (4 * 0x200))
			{
				this.act_no = 310;
				this.act_wait = 0;
				this.ani_no = 2;
				this.xm = 0;
			}

			break;

		case 310:
			this.ani_no = 2;

			if (++this.act_wait > 4)
			{
				this.act_no = 320;
				this.ani_no = 12;
				this.ym = -0x800;
				PlaySoundObject(25, SOUND_MODE_PLAY);
				this.bits |= NPC_IGNORE_SOLIDITY;
				this.bits &= ~NPC_SHOOTABLE;
				this.bits |= NPC_INVULNERABLE;
				this.damage = 10;
			}

			break;

		case 320:
			if (++this.ani_no > 13)
				this.ani_no = 12;

			if (this.y < (16 * 0x200))
				this.act_no = 330;

			break;

		case 330:
			this.ym = 0;
			this.act_no = 331;
			this.act_wait = 0;
			SetQuake(16);
			PlaySoundObject(26, SOUND_MODE_PLAY);
			goto case 331;
case 331:
			if (++this.ani_no > 13)
				this.ani_no = 12;

			if (++this.act_wait % 6 == 0)
				SetNpChar(315, Random(4, 16) * 0x200 * 0x10, 0, 0, 0, 0, null, 0x100);

			if (this.act_wait > 30)
			{
				this.count1 = 0;
				this.act_no = 130;
				this.bits |= NPC_SHOOTABLE;
				this.bits &= ~NPC_INVULNERABLE;
				this.damage = 3;
			}

			break;

		case 500:
			this.bits &= ~NPC_SHOOTABLE;
			this.act_no = 501;
			this.act_wait = 0;
			this.ani_no = 8;
			this.tgt_x = this.x;
			this.damage = 0;
			DeleteNpCharCode(315, true);
			goto case 501;
case 501:
			this.ym += 0x20;

			if (++this.act_wait % 2 != 0)
				this.x = this.tgt_x;
			else
				this.x = this.tgt_x + (1 * 0x200);

			break;
	}

	if (this.act_no > 100 && this.act_no < 500 && this.act_no != 210 && this.act_no != 320)
	{
		if (IsActiveSomeBullet())
		{
			this.bits &= ~NPC_SHOOTABLE;
			this.bits |= NPC_INVULNERABLE;
		}
		else
		{
			this.bits |= NPC_SHOOTABLE;
			this.bits &= ~NPC_INVULNERABLE;
		}
	}

	if (this.ym > 0x5FF)
		this.ym = 0x5FF;

	this.x += this.xm;
	this.y += this.ym;

	if (this.direct == 0)
		this.rect = Frames313_rcLeft[this.ani_no];
	else
		this.rect = Frames313_rcRight[this.ani_no];
}
private void Act314()
{


	switch (this.act_no)
	{
		case 0:
			this.count2 = 0;
			this.act_no = 100;
			this.bits |= NPC_INVULNERABLE;
			this.ani_no = Random(0, 2);
			goto case 100;
case 100:
			this.ym += 0x40;

			if (this.ym > 0x700)
				this.ym = 0x700;

			if (this.y > 128 * 0x200)
				this.bits &= ~NPC_IGNORE_SOLIDITY;

			if ((this.flag & 8) != 0)
			{
				int i;

				this.ym = -0x200;
				this.act_no = 110;
				this.bits |= NPC_IGNORE_SOLIDITY;
				PlaySoundObject(12, SOUND_MODE_PLAY);
				SetQuake(10);

				for (i = 0; i < 2; ++i)
					SetNpChar(4, this.x + (Random(-12, 12) * 0x200), this.y + (16 * 0x200), Random(-341, 341), Random(-0x600, 0), 0, null, 0x100);
			}

			break;

		case 110:
			this.ym += 0x40;

			if (this.y > (Game.Map.Data.Height * 0x200 * 0x10) + (2 * 0x200 * 0x10))
			{
				Remove();
				return;
			}

			break;
	}

	if (++this.ani_wait > 6)
	{
		++this.ani_wait;
		++this.ani_no;
	}

	if (this.ani_no > 2)
		this.ani_no = 0;

	if (Game.Player.Y > this.y)
		this.damage = 10;
	else
		this.damage = 0;

	this.y += this.ym;

	this.rect = Frames314_rc[this.ani_no];
}
private void Act315()
{




	switch (this.act_no)
	{
		case 0:
			this.ani_no = 3;
			this.ym += 0x80;

			if (this.y > 128 * 0x200)
			{
				this.act_no = 130;
				this.bits &= ~NPC_IGNORE_SOLIDITY;
			}

			break;

		case 100:
			this.act_no = 110;
			this.act_wait = 0;
			this.count1 = 0;
			this.bits |= NPC_SHOOTABLE;
			goto case 110;
case 110:
			if (this.x > Game.Player.X)
				this.direct = 0;
			else
				this.direct = 2;

			this.ani_no = 0;

			if (++this.act_wait > 4)
			{
				this.act_wait = 0;
				this.act_no = 120;
			}

			break;

		case 120:
			this.ani_no = 1;

			if (++this.act_wait > 4)
			{
				this.act_no = 130;
				this.ani_no = 3;
				this.xm = 2 * Random(-0x200, 0x200);
				this.ym = -0x800;
				PlaySoundObject(30, SOUND_MODE_PLAY);
			}

			break;

		case 130:
			this.ym += 0x80;

			if (this.xm < 0 && (this.flag & 1) != 0)
				this.xm *= -1;
			if (this.xm > 0 && (this.flag & 4) != 0)
				this.xm *= -1;

			if (this.x > Game.Player.X)
				this.direct = 0;
			else
				this.direct = 2;

			if (this.ym < -0x200)
				this.ani_no = 2;
			else if (this.ym > 0x200)
				this.ani_no = 0;
			else
				this.ani_no = 3;

			if ((this.flag & 8) != 0)
			{
				this.act_no = 140;
				this.act_wait = 0;
				this.ani_no = 1;
				this.xm = 0;
			}

			break;

		case 140:
			this.ani_no = 1;

			if (++this.act_wait > 4)
			{
				this.act_no = 110;
				this.bits |= NPC_SHOOTABLE;
			}

			break;
	}

	if (this.act_no > 100)
	{
		if (IsActiveSomeBullet())
		{
			this.bits &= ~NPC_SHOOTABLE;
			this.bits |= NPC_INVULNERABLE;
		}
		else
		{
			this.bits |= NPC_SHOOTABLE;
			this.bits &= ~NPC_INVULNERABLE;
		}
	}

	if (++this.count2 > 300)
	{
		VanishNpChar(this);
	}
	else
	{
		if (this.ym > 0x5FF)
			this.ym = 0x5FF;

		this.x += this.xm;
		this.y += this.ym;

		if (this.direct == 0)
			this.rect = Frames315_rcLeft[this.ani_no];
		else
			this.rect = Frames315_rcRight[this.ani_no];
	}
}
private void Act316()
{




	switch (this.act_no)
	{
		case 0:
			this.bits &= ~NPC_SHOOTABLE;
			this.bits &= ~NPC_IGNORE_SOLIDITY;
			this.damage = 0;
			this.act_no = 1;
			this.ani_no = 0;
			this.view.front = 12 * 0x200;
			this.view.back = 12 * 0x200;
			this.view.top = 12 * 0x200;
			this.ym = -0x200;

			if (this.direct == 0)
				this.xm = 0x100;
			else
				this.xm = -0x100;

			PlaySoundObject(50, SOUND_MODE_PLAY);

			break;

		case 1:
			if ((this.flag & 8) != 0)
			{
				this.ani_no = 1;
				this.ani_wait = 0;
				this.act_no = 2;
				this.act_wait = 0;
			}

			break;

		case 2:
			this.xm = 8 * this.xm / 9;

			if (++this.ani_wait > 3)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 2)
				this.ani_no = 1;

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
		this.rect = Frames316_rcLeft[this.ani_no];
	else
		this.rect = Frames316_rcRight[this.ani_no];
}
private void Act317()
{




	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.y -= 8 * 0x200;
			this.tgt_x = this.x;
			goto case 1;
case 1:
			this.xm = 0;
			this.act_no = 2;
			this.ani_no = 0;
			this.count1 = 0;
			goto case 2;
case 2:
			if (this.x > Game.Player.X)
				this.direct = 0;
			else
				this.direct = 2;

			if (++this.ani_wait > 40)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 1)
				this.ani_no = 0;

			if (Game.Player.X > this.x - (320 * 0x200) && Game.Player.X < this.x + (320 * 0x200) && Game.Player.Y > this.y - (160 * 0x200) && Game.Player.Y < this.y + (160 * 0x200) && ++this.count1 > 50)
				this.act_no = 10;

			break;

		case 10:
			this.act_no = 11;
			this.act_wait = 0;
			this.ani_no = 2;
			SetNpChar(319, this.x, this.y, 0, 0, 0, this, 0x100);
			goto case 11;
case 11:
			if (++this.act_wait > 50)
			{
				this.act_wait = 0;
				this.act_no = 12;
				this.ani_no = 3;
				PlaySoundObject(39, SOUND_MODE_PLAY);
			}

			break;

		case 12:
			if (++this.act_wait > 20)
				this.act_no = 1;

			break;
	}

	this.ym += 0x55;
	if (this.ym > 0x5FF)
		this.ym = 0x5FF;

	this.x += this.xm;
	this.y += this.ym;

	if (this.direct == 0)
		this.rect = Frames317_rcLeft[this.ani_no];
	else
		this.rect = Frames317_rcRight[this.ani_no];

	if (this.life <= 936)
	{
		this.code_char = 318;
		this.act_no = 0;
	}
}
private void Act318()
{




	switch (this.act_no)
	{
		case 0:
			this.bits &= ~NPC_SHOOTABLE;
			this.bits &= ~NPC_IGNORE_SOLIDITY;
			this.bits &= ~NPC_SOLID_SOFT;
			this.damage = 0;
			this.act_no = 1;
			this.ani_no = 0;
			this.ym = -0x200;

			if (this.direct == 0)
				this.xm = 0x40;
			else
				this.xm = -0x40;

			PlaySoundObject(54, SOUND_MODE_PLAY);
			break;

		case 1:
			if ((this.flag & 8) != 0)
			{
				this.ani_no = 1;
				this.ani_wait = 0;
				this.act_no = 2;
				this.act_wait = 0;
			}

			break;

		case 2:
			this.xm = 8 * this.xm / 9;

			if (++this.ani_wait > 3)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 2)
				this.ani_no = 1;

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
		this.rect = Frames318_rcLeft[this.ani_no];
	else
		this.rect = Frames318_rcRight[this.ani_no];
}
private void Act319()
{


	switch (this.act_no)
	{
		case 0:
			this.y = this.pNpc.y + (10 * 0x200);

			if (this.pNpc.direct == 0)
				this.x = this.pNpc.x + (7 * 0x200);
			else
				this.x = this.pNpc.x - (7 * 0x200);

			if (this.pNpc.code_char == 318)
			{
				SetDestroyNpChar(this.x, this.y, 0, 3);
				Remove();
				return;
			}

			if (this.pNpc.ani_no != 2)
			{
				this.act_no = 2;
				this.act_wait = 0;
				this.ym = -0x400;
				this.y = this.pNpc.y - (4 * 0x200);

				if (this.pNpc.direct == 0)
					this.xm = -0x400;
				else
					this.xm = 0x400;
			}

			break;

		case 2:
			if (++this.act_wait == 4)
				this.bits &= ~NPC_IGNORE_SOLIDITY;

			this.ym += 0x2A;
			if (this.ym > 0x5FF)
				this.ym = 0x5FF;

			this.x += this.xm;
			this.y += this.ym;

			if ((this.flag & 8) != 0)
			{
				PlaySoundObject(12, SOUND_MODE_PLAY);
				SetDestroyNpChar(this.x, this.y, 0, 3);
				Remove();
			}

			break;
	}

	if (++this.ani_no > 2)
		this.ani_no = 0;

	this.rect = Frames319_rc[this.ani_no];
}
private void Act320()
{




	if (this.act_no == 0)
	{
		this.act_no = 1;
		this.x = Game.Player.X;
		this.y = Game.Player.Y;
		SetNpChar(321, 0, 0, 0, 0, 0, this, 0x100);
	}

	if ((Game.Player.Flags & 8)!=0)
	{
		if (Game.AimingUp)
		{
			this.tgt_x = Game.Player.X;
			this.tgt_y = Game.Player.Y - (10 * 0x200);
			this.ani_no = 1;
		}
		else
		{
			this.ani_no = 0;

			if (Game.Player.Direction == 0)
			{
				this.tgt_x = Game.Player.X + (7 * 0x200);
				this.tgt_y = Game.Player.Y - (3 * 0x200);
			}
			else
			{
				this.tgt_x = Game.Player.X - (7 * 0x200);
				this.tgt_y = Game.Player.Y - (3 * 0x200);
			}
		}
	}
	else
	{
		if (Game.AimingUp)
		{
			this.tgt_x = Game.Player.X;
			this.tgt_y = Game.Player.Y + (8 * 0x200);
			this.ani_no = 2;
		}
		else if (Game.AimingDown)
		{
			this.tgt_x = Game.Player.X;
			this.tgt_y = Game.Player.Y - (8 * 0x200);
			this.ani_no = 1;
		}
		else
		{
			this.ani_no = 0;

			if (Game.Player.Direction == 0)
			{
				this.tgt_x = Game.Player.X + (7 * 0x200);
				this.tgt_y = Game.Player.Y - (3 * 0x200);
			}
			else
			{
				this.tgt_x = Game.Player.X - (7 * 0x200);
				this.tgt_y = Game.Player.Y - (3 * 0x200);
			}
		}
	}

	this.x += (this.tgt_x - this.x) / 2;
	this.y += (this.tgt_y - this.y) / 2;

	if (Game.PlayerAnimation % 2 != 0)
		this.y -= 1 * 0x200;

	if (Game.Player.Direction == 0)
		this.rect = Frames320_rcRight[this.ani_no];
	else
		this.rect = Frames320_rcLeft[this.ani_no];
}
private void Act321()
{




	int direct=0;

	if (this.pNpc == null)
		return;

	switch (this.pNpc.ani_no)
	{
		case 0:
			if (Game.Player.Direction == 0)
			{
				this.x = this.pNpc.x + (8 * 0x200);
				direct = 2;
			}
			else
			{
				this.x = this.pNpc.x - (8 * 0x200);
				direct = 0;
			}

			this.y = this.pNpc.y;
			break;

		case 1:
			if (Game.Player.Direction == 0)
				this.x = this.pNpc.x;
			else
				this.x = this.pNpc.x;

			direct = 1;
			this.y = this.pNpc.y - (10 * 0x200);
			break;

		case 2:
			if (Game.Player.Direction == 0)
				this.x = this.pNpc.x;
			else
				this.x = this.pNpc.x;

			direct = 3;
			this.y = this.pNpc.y + (10 * 0x200);
			break;
	}

	this.ani_no = this.pNpc.ani_no;

	if (!Game.Script.Active && CountBulletNum(43) < 2 && Game.ShotPressed)
	{
		SetBullet(43, this.pNpc.x, this.pNpc.y, direct);
		SetCaret(this.pNpc.x, this.pNpc.y, CARET_SHOOT, DIR_LEFT);
		PlaySoundObject(117, SOUND_MODE_PLAY);
	}

	if (Game.Player.Direction == 0)
		this.rect = Frames321_rcRight[this.ani_no];
	else
		this.rect = Frames321_rcLeft[this.ani_no];
}
private void Act322()
{


	if (this.act_no < 2 && this.life <= 968)
	{
		this.act_no = 2;
		this.act_wait = 0;
		this.bits &= ~NPC_SHOOTABLE;
		this.bits |= NPC_INVULNERABLE;
		PlaySoundObject(22, SOUND_MODE_PLAY);
	}

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;

			if (this.direct == 0)
				this.y += 8 * 0x200;
			else
				this.x += 8 * 0x200;
			goto case 1;
case 1:
			if (this.shock != 0)
				++this.count1;
			else
				this.count1 = 0;

			this.rect = Frames322_rc[this.count1 / 2 % 2];
			break;

		case 2:
			this.ani_no = 2;

			switch (this.act_wait)
			{


				case 50 * 0:
					SetNpChar(207, this.x + (4 * 0x200), this.y, 0, 0, 0, null, 0x180);
					break;

				case 50 * 1:
					SetNpChar(207, this.x + (4 * 0x200), this.y, 0, 0, 1, null, 0x180);
					break;

				case 50 * 2:
					SetNpChar(207, this.x + (4 * 0x200), this.y, 0, 0, 2, null, 0x180);
					break;

				case 50 * 3:
					SetNpChar(207, this.x + (4 * 0x200), this.y, 0, 0, 3, null, 0x180);
					break;

				case 50 * 4:
					SetNpChar(207, this.x + (4 * 0x200), this.y, 0, 0, 4, null, 0x180);
					break;

				case 50 * 5:
					this.hit.back = 48 * 0x200;
					this.hit.front = 48 * 0x200;
					this.hit.top = 48 * 0x200;
					this.hit.bottom = 48 * 0x200;
					this.damage = 12;
					PlaySoundObject(26, SOUND_MODE_PLAY);
					SetDestroyNpChar(this.x, this.y, 0x6000, 40);
					SetQuake(10);

					if (this.direct == 0)
					{
						DeleteMapParts(this.x / 0x200 / 0x10, (this.y - (8 * 0x200)) / 0x200 / 0x10);
						DeleteMapParts(this.x / 0x200 / 0x10, (this.y + (8 * 0x200)) / 0x200 / 0x10);
					}
					else
					{
						DeleteMapParts((this.x - (8 * 0x200)) / 0x200 / 0x10, this.y / 0x200 / 0x10);
						DeleteMapParts((this.x + (8 * 0x200)) / 0x200 / 0x10, this.y / 0x200 / 0x10);
					}

					this.cond |= 8;
					break;
			}

			++this.act_wait;
			this.rect = Frames322_rc[2];
			break;
	}
}
private void Act323()
{


	if (++this.ani_wait > 3)
	{
		this.ani_wait = 0;

		if (++this.ani_no > 3)
			this.ani_no = 0;
	}

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;

			switch (this.direct)
			{
				case 0:
					this.xm = -0x600;
					break;

				case 2:
					this.xm = 0x600;
					break;

				case 1:
					this.ym = -0x600;
					break;

				case 3:
					this.ym = 0x600;
					break;
			}
			goto case 1;
case 1:
			if (++this.act_wait == 16)
				this.bits &= ~NPC_IGNORE_SOLIDITY;

			this.x += this.xm;
			this.y += this.ym;

			if ((this.flag & 0xFF) != 0)
				this.act_no = 10;

			if (this.act_wait > 20)
			{
				switch (this.direct)
				{
					case 0:
						if (this.x <= Game.Player.X + (32 * 0x200))
							this.act_no = 10;
						break;

					case 2:
						if (this.x >= Game.Player.X - (32 * 0x200))
							this.act_no = 10;
						break;

					case 1:
						if (this.y <= Game.Player.Y + (32 * 0x200))
							this.act_no = 10;
						break;

					case 3:
						if (this.y >= Game.Player.Y - (32 * 0x200))
							this.act_no = 10;
						break;
				}
			}

			break;
	}

	if (this.act_no == 10)
	{
		this.code_char = 309;
		this.ani_no = 0;
		this.act_no = 11;
		this.bits |= NPC_SHOOTABLE;
		this.bits &= ~NPC_IGNORE_SOLIDITY;
		this.damage = 5;
		this.view.top = 8 * 0x200;
	}

	this.rect = Frames323_rc[this.ani_no];
}
private void Act324()
{
	switch (this.act_no)
	{
		case 10:
			this.act_no = 11;
			this.act_wait = 0;
			goto case 11;
case 11:
			if (++this.act_wait % 50 == 1)
				SetNpChar(323, this.x, this.y, 0, 0, this.direct, null, 0x100);

			if (this.act_wait > 351)
				this.act_no = 0;

			break;
	}
}
private void Act325()
{


	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			PlaySoundObject(29, SOUND_MODE_PLAY);
			goto case 1;
case 1:
			if (++this.ani_wait > 0)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 2)
				this.ani_no = 0;

			if (++this.act_wait > 50)
			{
				this.act_no = 10;
				this.ani_wait = 0;
				this.ani_no = 3;
				this.damage = 10;
				this.view.front = 8 * 0x200;
				this.view.top = 12 * 0x200;
				PlaySoundObject(101, SOUND_MODE_PLAY);
				SetDestroyNpChar(this.x, this.y + (84 * 0x200), 0, 3);
			}

			break;

		case 10:
			if (++this.ani_wait > 2)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 6)
			{
				Remove();
				return;
			}

			break;
	}

	this.rect = Frames325_rc[this.ani_no];
}
private void Act326()
{
	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.y -= 8 * 0x200;
			this.x += 16 * 0x200;
			this.ani_no = 0;
			goto case 1;
case 1:
			if (++this.act_wait > 80)
			{
				this.act_no = 10;
				this.act_wait = 0;
				break;
			}

			if (this.direct == 0)
			{
				if (this.act_wait == 30)
					this.ani_no = 1;
				if (this.act_wait == 40)
					this.ani_no = 0;
			}
			else
			{
				if (this.act_wait == 50)
					this.ani_no = 1;
				if (this.act_wait == 60)
					this.ani_no = 0;
			}

			break;

		case 10:
			if (++this.act_wait > 50)
			{
				this.act_no = 15;
				this.ani_no = 4;

				if (this.direct == 0)
					this.act_wait = 0;
				else
					this.act_wait = -20;

				break;
			}

			if (this.act_wait / 2 % 2 != 0)
				this.ani_no = 2;
			else
				this.ani_no = 3;

			break;

		case 15:
			if (++this.act_wait > 40)
			{
				this.act_wait = 0;
				this.act_no = 20;
			}

			break;

		case 20:
			this.ym += 0x40;
			if (this.ym > 0x5FF)
				this.ym = 0x5FF;

			this.y += this.ym;

			if (++this.act_wait > 50)
			{
				this.act_no = 30;
				this.act_wait = 0;
				this.ani_no = 6;

				if (this.direct == 0)
					SetNpChar(327, this.x, this.y - (16 * 0x200), 0, 0, 0, this, 0x100);
				else
					SetNpChar(327, this.x, this.y - (8 * 0x200), 0, 0, 0, this, 0x100);

				break;
			}

			break;

		case 30:
			if (++this.act_wait == 30)
				this.ani_no = 7;

			if (this.act_wait == 40)
				this.act_no = 40;

			break;

		case 40:
			this.act_no = 41;
			this.act_wait = 0;
			this.ani_no = 0;
			goto case 41;
case 41:
			if (++this.act_wait == 30)
				this.ani_no = 1;

			if (this.act_wait == 40)
				this.ani_no = 0;

			break;
	}





	if (this.direct == 0)
		this.rect = Frames326_rcItoh[this.ani_no];
	else
		this.rect = Frames326_rcSu[this.ani_no];
}
private void Act327()
{


	++this.act_wait;

	switch (this.act_no)
	{
		case 0:
			if (this.act_wait < 4)
				this.y -= 2 * 0x200;

			if (this.pNpc.ani_no == 7)
			{
				this.ani_no = 1;
				this.act_no = 1;
				this.tgt_x = this.x;
				this.tgt_y = this.y;
			}
			break;

		case 1:
			if (this.act_wait < 48)
			{
				this.x = this.tgt_x + (Random(-1, 1) * 0x200);
				this.y = this.tgt_y + (Random(-1, 1) * 0x200);
			}
			else
			{
				this.x = this.tgt_x;
				this.y = this.tgt_y;
			}
			break;
	}

	if (this.act_wait > 70)
		Remove();

	this.rect = Frames327_rc[this.ani_no];
}
private void Act328()
{
	Frame rc = new Frame(96, 0, 128, 48);
	this.rect = rc;
}
private void Act329()
{


	if (++this.ani_wait / 2 % 2 != 0)
		this.rect = Frames329_rc[0];
	else
		this.rect = Frames329_rc[1];
}
private void Act330()
{


	switch (this.act_no)
	{
		case 0:
			ChangeMapParts(this.x / 0x200 / 0x10, this.y / 0x200 / 0x10, 0);

			if (this.direct == 0)
				this.act_no = 10;
			else
				this.act_no = 30;

			break;

		case 10:
			this.xm -= 0x40;
			this.ym = 0;

			if ((this.flag & 1) != 0)
				this.act_no = 20;

			break;

		case 20:
			this.xm = 0;
			this.ym -= 0x40;

			if ((this.flag & 2) != 0)
				this.act_no = 30;

			break;

		case 30:
			this.xm += 0x40;
			this.ym = 0;

			if ((this.flag & 4) != 0)
				this.act_no = 40;

			break;

		case 40:
			this.xm = 0;
			this.ym += 0x40;

			if ((this.flag & 8) != 0)
				this.act_no = 10;

			break;
	}

	if (this.xm < -0x400)
		this.xm = -0x400;
	if (this.xm > 0x400)
		this.xm = 0x400;

	if (this.ym < -0x400)
		this.ym = -0x400;
	if (this.ym > 0x400)
		this.ym = 0x400;

	this.x += this.xm;
	this.y += this.ym;

	if (++this.ani_wait > 1)
	{
		this.ani_wait = 0;
		++this.ani_no;
	}

	if (this.ani_no > 2)
		this.ani_no = 0;

	this.rect = Frames330_rc[this.ani_no];
}
private void Act331()
{


	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			goto case 1;
case 1:
			if ((this.flag & 8) != 0)
			{
				this.ym = -0x200;
				this.act_no = 10;
			}

			break;

		case 10:
			if ((this.flag & 8) != 0)
			{
				Remove();
				SetCaret(this.x, this.y, CARET_PROJECTILE_DISSIPATION, DIR_LEFT);
			}

			break;
	}

	this.ym += 0x40;
	if (this.ym > 0x5FF)
		this.ym = 0x5FF;

	this.y += this.ym;
	this.x += this.xm;

	if (++this.ani_wait > 3)
	{
		this.ani_wait = 0;

		if (this.direct == 0)
			++this.ani_no;
		else
			--this.ani_no;

		if (this.ani_no < 0)
			this.ani_no += 4;
		if (this.ani_no > 3)
			this.ani_no -= 4;
	}

	this.rect = Frames331_rc[this.ani_no];
}
private void Act332()
{


	int xm;

	switch (this.act_no)
	{
		case 0:
			PlaySoundObject(44, SOUND_MODE_PLAY);
			this.act_no = 1;

			if (this.direct == 0)
				this.xm = -0x400;
			else
				this.xm = 0x400;
			goto case 1;
case 1:
			if (++this.ani_wait > 1)
			{
				this.ani_wait = 0;

				if (++this.ani_no > 2)
					this.ani_no = 0;
			}

			if (++this.act_wait % 6 == 1)
			{
				if (this.direct == 0)
					xm = (Random(-0x10, -4) * 0x200) / 8;
				else
					xm = (Random(4, 0x10) * 0x200) / 8;

				SetNpChar(331, this.x, this.y, xm, -0x400, 0, null, 0x100);

				PlaySoundObject(12, SOUND_MODE_PLAY);
			}

			break;
	}

	if ((this.flag & 1) != 0)
		Remove();
	if ((this.flag & 4) != 0)
		Remove();

	this.x += this.xm;

	this.rect = Frames332_rc[this.ani_no];
}
private void Act333()
{


	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.tgt_x = this.x;
			this.tgt_y = this.y;
			PlaySoundObject(103, SOUND_MODE_PLAY);
			this.y = Game.Player.Y;
			goto case 1;
case 1:
			if (++this.act_wait / 2 % 2 != 0)
				this.ani_no = 0;
			else
				this.ani_no = 1;

			if (this.direct == 0 && this.act_wait == 20)
				SetNpChar(146, this.tgt_x, this.tgt_y, 0, 0, 0, null, 0x100);

			if (this.act_wait > 40)
				Remove();

			break;

	}

	this.rect = Frames333_rc[this.ani_no];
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
private void Act337()
{


	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.y -= 8 * 0x200;
			goto case 1;
case 1:
			this.xm = 0;
			this.act_no = 2;
			this.ani_no = 0;
			goto case 2;
case 2:
			if (++this.ani_wait > 50)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 1)
				this.ani_no = 0;

			break;
	}

	this.ym += 0x40;
	if (this.ym > 0x5FF)
		this.ym = 0x5FF;

	this.x += this.xm;
	this.y += this.ym;

	this.rect = Frames337_rcLeft[this.ani_no];
}
private void Act338()
{




	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.view.top = 8 * 0x200;
			this.view.bottom = 8 * 0x200;
			this.damage = 3;
			this.bits |= NPC_SHOOTABLE;
			this.tgt_y = this.y;
			this.ym = (Random(-10, 10) * 0x200) / 2;
			goto case 1;
case 1:
			if (++this.ani_wait > 2)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 1)
				this.ani_no = 0;

			if (this.y < this.tgt_y)
				this.ym += 0x80;
			else
				this.ym -= 0x80;

			if (this.direct == 0)
				this.xm -= 0x20;
			else
				this.xm += 0x20;

			if (this.xm > 0x400)
				this.xm = 0x400;
			if (this.xm < -0x400)
				this.xm = -0x400;

			if (this.x < 0 || this.y < 0 || this.x > Game.Map.Data.Width * 0x200 * 0x10 || this.y > Game.Map.Data.Height * 0x200 * 0x10)
			{
				VanishNpChar(this);
				return;
			}

			break;
	}

	this.x += this.xm;
	this.y += this.ym;

	if (this.direct == 0)
		this.rect = Frames338_rcLeft[this.ani_no];
	else
		this.rect = Frames338_rcRight[this.ani_no];
}
private void Act339()
{
	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.act_wait = Random(0, 40);
			goto case 1;
case 1:
			if (this.act_wait!=0)
			{
				--this.act_wait;
			}
			else
			{
				this.act_no = 0;
				SetNpChar(338, this.x, this.y + (Random(-0x10, 0x10) * 0x200), 0, 0, this.direct, null, 0x100);
			}

			break;
	}
}
private void Act340()
{
	int i;
	int x;

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.cond = 0x80;
			this.exp = 1;
			this.direct = 0;
			this.y -= 6 * 0x200;
			this.damage = 0;
			SetNpChar(341, this.x, this.y - (16 * 0x200), 0, 0, 0, this, 0x100);
			break;

		case 10:
			this.act_no = 11;
			this.act_wait = 0;
			goto case 11;
case 11:
			if (++this.act_wait > 100)
				this.act_no = 100;

			break;

		case 100:
			this.act_no = 110;
			this.act_wait = 0;
			this.ani_no = 1;
			this.ani_wait = 0;
			this.damage = 4;
			this.bits |= NPC_SHOOTABLE;
			goto case 110;
case 110:
			this.act_no = 111;
			this.damage = 3;
			this.tgt_x = this.life;
			goto case 111;
case 111:
			if (++this.ani_wait > 10)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 2)
				this.ani_no = 1;

			++this.act_wait;

			if (this.life < this.tgt_x - 50 || this.act_wait > 150)
			{
				switch (this.count2 % 5)
				{
					case 0:
					case 1:
					case 2:
					case 3:
						this.act_no = 200;
						break;

					case 4:
						this.act_no = 300;
						break;
				}

				++this.count2;
			}

			if (Game.Player.X < this.x)
				this.direct = 0;
			else
				this.direct = 2;

			break;

		case 200:
			this.act_no = 201;
			this.count1 = 0;
			goto case 201;
case 201:
			if (this.xm == 0)
				this.act_no = 202;
			else
				this.act_no = 203;

			this.act_wait = 0;
			this.ani_no = 3;
			this.damage = 3;
			++this.count1;
			goto case 202;
case 202:
			if (Game.Player.X < this.x)
				this.direct = 0;
			else
				this.direct = 2;

			this.xm = 8 * this.xm / 9;
			this.ym = 8 * this.ym / 9;

			if (++this.act_wait > 20)
				this.act_no = 210;

			break;

		case 203:
			this.xm = 8 * this.xm / 9;
			this.ym = 8 * this.ym / 9;

			if (++this.act_wait > 20)
			{
				if (Game.Player.Y < this.y + (12 * 0x200))
					this.act_no = 220;
				else
					this.act_no = 230;
			}

			break;

		case 210:
			this.act_no = 211;
			this.act_wait = 0;
			this.ani_no = 6;
			this.ani_wait = 0;
			this.ym = 0;
			this.damage = 10;

			if (Game.Player.X < this.x)
				this.direct = 0;
			else
				this.direct = 2;

			PlaySoundObject(25, SOUND_MODE_PLAY);
			goto case 211;
case 211:
			if (this.direct == 0)
				this.xm = -0x800;
			else
				this.xm = 0x800;

			if (++this.act_wait / 2 % 2 != 0)
				this.ani_no = 6;
			else
				this.ani_no = 7;

			if (this.direct == 0 && (this.flag & 1) != 0)
			{
				this.act_no = 212;
				this.act_wait = 0;
				this.damage = 3;
				SetQuake2(10);
				PlaySoundObject(26, SOUND_MODE_PLAY);
			}

			if (this.direct == 2 && (this.flag & 4) != 0)
			{
				this.act_no = 212;
				this.act_wait = 0;
				this.damage = 3;
				SetQuake2(10);
				PlaySoundObject(26, SOUND_MODE_PLAY);
			}

			if (this.count1 < 4 && Game.Player.X > this.x - (16 * 0x200) && Game.Player.X < this.x + (16 * 0x200))
				this.act_no = 201;

			break;

		case 212:
			++this.act_wait;
			this.xm = 0;
			this.ani_no = 6;

			if (this.act_wait > 30)
			{
				if (this.count1 > 3)
					this.act_no = 240;
				else
					this.act_no = 201;
			}

			break;

		case 220:
			this.act_no = 221;
			this.act_wait = 0;
			this.ani_no = 8;
			this.ani_wait = 0;
			this.xm = 0;
			this.damage = 10;
			this.direct = 0;
			PlaySoundObject(25, SOUND_MODE_PLAY);
			goto case 221;
case 221:
			this.ym = -0x800;

			if (++this.act_wait / 2 % 2 != 0)
				this.ani_no = 8;
			else
				this.ani_no = 9;

			if (this.y < (48 * 0x200))
			{
				this.y = (48 * 0x200);
				this.ym = 0;
				this.act_no = 222;
				this.act_wait = 0;
				this.damage = 3;

				for (i = 0; i < 8; ++i)
				{
					x = this.x + (Random(-0x10, 0x10) * 0x200);
					SetNpChar(4, x, this.y - (10 * 0x200), 0, 0, 0, null, 0x100);
				}

				SetNpChar(332, this.x - (12 * 0x200), this.y - (12 * 0x200), 0, 0, 0, null, 0x100);
				SetNpChar(332, this.x + (12 * 0x200), this.y - (12 * 0x200), 0, 0, 2, null, 0x100);
				SetQuake2(10);
				PlaySoundObject(26, SOUND_MODE_PLAY);
			}

			if (this.count1 < 4 && Game.Player.Y > this.y - (16 * 0x200) && Game.Player.Y < this.y + (16 * 0x200))
				this.act_no = 201;

			break;

		case 222:
			++this.act_wait;
			this.xm = 0;
			this.ani_no = 8;

			if (this.act_wait > 30)
			{
				if (this.count1 > 3)
					this.act_no = 240;
				else
					this.act_no = 201;
			}

			break;

		case 230:
			this.act_no = 231;
			this.act_wait = 0;
			this.ani_no = 8;
			this.ani_wait = 0;
			this.xm = 0;
			this.damage = 10;
			this.direct = 2;
			PlaySoundObject(25, SOUND_MODE_PLAY);
			goto case 231;
case 231:
			this.ym = 0x800;

			if (++this.act_wait / 2 % 2 != 0)
				this.ani_no = 8;
			else
				this.ani_no = 9;

			if ((this.flag & 8) != 0)
			{
				this.act_no = 232;
				this.act_wait = 0;
				this.damage = 3;

				if (Game.Player.X < this.x)
					this.direct = 0;
				else
					this.direct = 2;

				for (i = 0; i < 8; ++i)
				{
					x = this.x + (Random(-0x10, 0x10) * 0x200);
					SetNpChar(4, x, this.y + (10 * 0x200), 0, 0, 0, null, 0x100);
				}

				SetNpChar(332, this.x - (12 * 0x200), this.y + (12 * 0x200), 0, 0, 0, null, 0x100);
				SetNpChar(332, this.x + (12 * 0x200), this.y + (12 * 0x200), 0, 0, 2, null, 0x100);
				SetQuake2(10);
				PlaySoundObject(26, SOUND_MODE_PLAY);
			}

			if (this.count1 < 4 && Game.Player.Y > this.y - (16 * 0x200) && Game.Player.Y < this.y + (16 * 0x200))
				this.act_no = 201;

			break;

		case 232:
			++this.act_wait;
			this.xm = 0;
			this.ani_no = 3;

			if (this.act_wait > 30)
			{
				if (this.count1 > 3)
					this.act_no = 242;
				else
					this.act_no = 201;
			}

			break;

		case 240:
			this.act_no = 241;
			this.direct = 0;
			goto case 241;
case 241:
			this.ym += 0x80;
			if (this.ym > 0x5FF)
				this.ym = 0x5FF;

			if (++this.ani_wait / 2 % 2 != 0)
				this.ani_no = 4;
			else
				this.ani_no = 5;

			if ((this.flag & 8) != 0)
			{
				this.act_no = 242;
				this.act_wait = 0;
				this.ani_no = 3;

				if (Game.Player.X < this.x)
					this.direct = 0;
				else
					this.direct = 2;
			}

			break;

		case 242:
			this.xm = 3 * this.xm / 4;
			this.ani_no = 3;

			if (++this.act_wait > 10)
				this.act_no = 110;

			break;

		case 300:
			this.act_no = 310;
			this.act_wait = 0;
			this.ym = -0x600;

			if (this.x > 320 * 0x200)
			{
				this.direct = 2;
				this.tgt_x = Game.Player.X;
				this.tgt_y = 176 * 0x200;
			}
			else
			{
				this.direct = 0;
				this.tgt_x = Game.Player.X;
				this.tgt_y = 176 * 0x200;
			}

			this.ani_wait = 0;
			goto case 310;
case 310:
			++this.ani_wait;

			if (++this.act_wait > 200 && this.ani_wait < 20)
				this.direct = 2;
			else
				this.direct = 0;

			if (this.ani_wait / 2 % 2 != 0)
				this.ani_no = 4;
			else
				this.ani_no = 5;

			if (this.x < this.tgt_x)
				this.xm += 0x40;
			else
				this.xm -= 0x40;

			if (this.y < this.tgt_y)
				this.ym += 0x40;
			else
				this.ym -= 0x40;

			if (this.xm > 0x400)
				this.xm = 0x400;
			if (this.xm < -0x400)
				this.xm = -0x400;

			if (this.ym > 0x400)
				this.ym = 0x400;
			if (this.ym < -0x400)
				this.ym = -0x400;

			if (this.act_wait > 200 && this.act_wait % 40 == 1)
			{
				this.ani_wait = 0;
				SetNpChar(333, Game.Player.X, 304 * 0x200, 0, 0, 0, null, 0x100);
			}

			if (this.act_wait > 480)
			{
				this.act_no = 320;
				this.act_wait = 0;
			}

			break;

		case 320:
			this.xm = 0;
			this.ym = 0;
			this.direct = 2;

			if (++this.act_wait == 40)
				SetFlash(0, 0, FLASH_MODE_FLASH);

			if (this.act_wait > 50 && this.act_wait % 10 == 1)
			{
				x = ((4 * this.act_wait - 200) / 10 + 2) * 0x200 * 0x10;
				SetNpChar(333, x, 304 * 0x200, 0, 0, 0, null, 0x100);
			}

			if (this.act_wait > 140)
				this.act_no = 240;

			if (++this.ani_wait / 2 % 2 != 0)
				this.ani_no = 4;
			else
				this.ani_no = 5;

			break;

		case 1000:
			this.act_no = 1001;
			this.act_wait = 0;
			this.ani_no = 10;
			this.tgt_x = this.x;
			this.xm = 0;
			this.bits &= ~NPC_SHOOTABLE;
			SetDestroyNpChar(this.x, this.y, 0x10, 0x10);
			PlaySoundObject(72, SOUND_MODE_PLAY);
			goto case 1001;
case 1001:
			this.ym += 0x20;
			if (this.ym > 0x5FF)
				this.ym = 0x5FF;

			if (++this.act_wait / 2 % 2 != 0)
				this.x = this.tgt_x + 0x200;
			else
				this.x = this.tgt_x - 0x200;

			if ((this.flag & 8) != 0)
			{
				this.act_no = 1002;
				this.act_wait = 0;
			}

			break;

		case 1002:
			if (++this.act_wait > 150)
			{
				this.act_wait = 0;
				this.act_no = 1003;
				this.ani_no = 3;
			}

			if (this.act_wait / 2 % 2 != 0)
				this.x = this.tgt_x + 0x200;
			else
				this.x = this.tgt_x - 0x200;

			break;

		case 1003:
			if (++this.act_wait > 30)
			{
				this.act_wait = 0;
				this.act_no = 1004;
				this.ani_no = 3;
				this.ym -= 0xA00;
				this.direct = 0;
				this.bits |= NPC_IGNORE_SOLIDITY;
			}

			break;

		case 1004:
			if (this.y < 0)
			{
				this.xm = 0;
				this.ym = 0;
				this.act_no = 1005;
				this.act_wait = 0;
				SetFlash(0, 0, FLASH_MODE_FLASH);
				PlaySoundObject(29, SOUND_MODE_PLAY);
			}

			if (++this.act_wait / 2 % 2 != 0)
				this.ani_no = 8;
			else
				this.ani_no = 9;

			break;
	}

	this.x += this.xm;
	this.y += this.ym;





	if (this.direct == 0)
		this.rect = Frames340_rcLeft[this.ani_no];
	else
		this.rect = Frames340_rcRight[this.ani_no];
}
private void Act341()
{


	if (this.pNpc.act_no == 11 && this.pNpc.act_wait > 50)
		++this.ani_wait;

	if (this.ani_wait > 4)
	{
		this.ani_wait = 0;

		if (this.ani_no < 2)
			++this.ani_no;
	}

	if (this.pNpc.ani_no!=0)
		Remove();

	this.rect = Frames341_rc[this.ani_no];
}
private void Act342()
{




	int deg=0;

	if (this.act_no < 1000 && this.pNpc.act_no >= 1000)
		this.act_no = 1000;

	switch (this.act_no)
	{
		case 0:
			this.act_no = 10;
			this.count1 = (this.direct & 0xFF) * 2;
			this.direct >>= 8;
			this.count2 = 0xC0;
			this.damage = 14;
			goto case 10;
case 10:
			if (this.count2 < 320)
				this.count2 += 8;
			else
				this.act_no = 11;

			break;

		case 11:
			if (this.count2 > 304)
				this.count2 -= 4;
			else
				this.act_no = 12;

			break;

		case 12:
			if (this.pNpc.act_no == 311)
				this.act_no = 20;

			break;

		case 20:
			this.act_no = 21;
			this.bits |= NPC_SHOOTABLE;
			this.life = 1000;
			goto case 21;
case 21:
			this.count1 -= 2;

			if (this.count1 < 0)
				this.count1 += 0x200;

			if (this.shock != 0)
			{
				if (++flash / 2 % 2 != 0)
					this.ani_no = 1;
				else
					this.ani_no = 0;
			}
			else
			{
				this.ani_no = 0;
			}

			if (this.life < 900)
			{
				this.act_no = 22;
				this.bits &= ~NPC_SHOOTABLE;
				SetDestroyNpChar(this.x, this.y, 0x2000, 0x20);
				PlaySoundObject(71, SOUND_MODE_PLAY);
			}

			this.pNpc.count1 = 4;

			if (this.pNpc.act_no == 401)
				this.act_no = 23;

			break;

		case 22:
			this.ani_no = 2;
			this.count1 -= 2;

			if (this.count1 < 0)
				this.count1 += 0x200;

			if (this.pNpc.act_no == 401)
				this.act_no = 23;

			break;

		case 23:
			this.ani_no = 2;
			this.count1 -= 4;

			if (this.count1 < 0)
				this.count1 += 0x200;

			if (this.pNpc.act_no == 420)
				this.act_no = 30;

			break;

		case 30:
			this.act_no = 31;
			this.life = 1000;
			this.damage = 10;

			if (this.direct == 0)
				this.bits |= NPC_SHOOTABLE;

			this.ym = 0;
			goto case 31;
case 31:
			++this.count1;
			this.count1 %= 0x200;

			if (this.count2 > 0x100)
				--this.count2;

			if ((this.bits & NPC_SHOOTABLE)!=0)
			{
				if (this.shock != 0)
				{
					if (++flash / 2 % 2 != 0)
						this.ani_no = 1;
					else
						this.ani_no = 0;
				}
				else
				{
					this.ani_no = 0;
				}
			}
			else
			{
				this.ani_no = 2;
			}

			if (this.life < 900)
				this.act_no = 40;

			break;

		case 40:
			this.act_no = 41;
			this.xm = 0;
			this.ym = 0;
			this.ani_no = 2;
			this.damage = 5;
			this.bits &= ~(NPC_IGNORE_SOLIDITY | NPC_SHOOTABLE);
			SetDestroyNpChar(this.x, this.y, 0x2000, 0x20);
			PlaySoundObject(71, SOUND_MODE_PLAY);
			goto case 41;
case 41:
			if ((this.flag & 1) != 0)
				this.xm = 0x100;

			if ((this.flag & 4) != 0)
				this.xm = -0x100;

			if ((this.flag & 8) != 0)
			{
				if (this.xm == 0)
				{
					if (Game.Player.X < this.x)
						this.xm = 0x100;
					else
						this.xm = -0x100;
				}

				this.ym = -0x800;
				PlaySoundObject(26, SOUND_MODE_PLAY);
			}

			this.ym += 0x20;
			if (this.ym > 0x5FF)
				this.ym = 0x5FF;

			break;

		case 1000:
			this.act_no = 1001;
			this.xm = 0;
			this.ym = 0;
			this.ani_no = 2;
			this.bits &= ~(NPC_IGNORE_SOLIDITY | NPC_SHOOTABLE);
			this.damage = 0;
			this.count1 /= 4;
			this.exp = 0;
			goto case 1001;
case 1001:
			if (this.count1 > 0)
			{
				if (--this.count1 / 2 % 2 != 0)
					this.ani_no = 1;
				else
					this.ani_no = 0;
			}
			else
			{
				SetDestroyNpChar(this.x, this.y, 0x2000, 0x20);
				PlaySoundObject(71, SOUND_MODE_PLAY);
				VanishNpChar(this);
				return;
			}

			break;
	}

	if (this.act_no == 21 || this.act_no == 22)
	{
		switch (this.pNpc.direct)
		{
			case 0:
				if (this.count1 == 140)
				{
					SetNpChar(4, this.x + (8 * 0x200), this.y + 0x1800, 0, 0, 0, null, 0x100);
					SetNpChar(4, this.x - (8 * 0x200), this.y + 0x1800, 0, 0, 0, null, 0x100);
					PlaySoundObject(26, SOUND_MODE_PLAY);
				}
				break;

			case 1:
				if (this.count1 == 268)
				{
					SetNpChar(4, this.x - (12 * 0x200), this.y + (8 * 0x200), 0, 0, 0, null, 0x100);
					SetNpChar(4, this.x - (12 * 0x200), this.y - (8 * 0x200), 0, 0, 0, null, 0x100);
					PlaySoundObject(26, SOUND_MODE_PLAY);
				}
				break;

			case 2:
				if (this.count1 == 396)
				{
					SetNpChar(4, this.x + (8 * 0x200), this.y - (12 * 0x200), 0, 0, 0, null, 0x100);
					SetNpChar(4, this.x - (8 * 0x200), this.y - (12 * 0x200), 0, 0, 0, null, 0x100);
					SetNpChar(345, this.x - (8 * 0x200), this.y - (12 * 0x200), 0, 0, 0, null, 0x100);
					PlaySoundObject(26, SOUND_MODE_PLAY);
				}
				break;

			case 3:
				if (this.count1 == 12)
				{
					SetNpChar(4, this.x + (12 * 0x200), this.y + (8 * 0x200), 0, 0, 0, null, 0x100);
					SetNpChar(4, this.x + (12 * 0x200), this.y - (8 * 0x200), 0, 0, 0, null, 0x100);
					PlaySoundObject(26, SOUND_MODE_PLAY);
				}
				break;
		}
	}

	if (this.act_no < 40)
	{
		deg = this.count1 / 2;

		this.tgt_x = this.pNpc.x + this.count2 * GetCos(deg) / 4;
		this.tgt_y = this.pNpc.y + this.count2 * GetSin(deg) / 4;

		this.xm = this.tgt_x - this.x;
		this.ym = this.tgt_y - this.y;
	}

	this.x += this.xm;
	this.y += this.ym;

	this.rect = Frames342_rc[this.ani_no];
}
private void Act343()
{
	Frame rc = new Frame(0, 0, 120, 120);

	this.rect = rc;

	if (++this.act_wait > 100)
		Remove();

	this.x = this.pNpc.x;
	this.y = this.pNpc.y;
}
private void Act344()
{


	if (this.direct == 0)
	{
		this.rect = Frames344_rc[0];
		this.x = this.pNpc.x - (24 * 0x200);
	}
	else
	{
		this.rect = Frames344_rc[1];
		this.x = this.pNpc.x + (24 * 0x200);
	}

	if (++this.act_wait > 100)
		Remove();

	this.y = this.pNpc.y - (36 * 0x200);
}
private void Act345()
{


	int i;

	switch (this.act_no)
	{
		case 0:
			this.act_no = 100;
			this.ani_no = Random(0, 16) % 4;
			goto case 100;
case 100:
			this.ym += 0x40;
			if (this.ym > 0x700)
				this.ym = 0x700;

			if (this.y > 128 * 0x200)
				this.bits &= ~NPC_IGNORE_SOLIDITY;

			if (this.act_wait++ / 2 % 2 != 0)
				SetNpChar(4, this.x, this.y, 0, 0, 0, null, 0x100);

			if ((this.flag & 8) != 0)
			{
				this.ym = -0x200;
				this.act_no = 110;
				this.bits |= NPC_IGNORE_SOLIDITY;
				PlaySoundObject(12, SOUND_MODE_PLAY);
				SetQuake(10);

				for (i = 0; i < 4; ++i)
					SetNpChar(4, this.x + (Random(-12, 12) * 0x200), this.y + (16 * 0x200), Random(-341, 341), Random(-0x600, 0), 0, null, 0x100);
			}

			break;

		case 110:
			this.ym += 0x40;

			if (this.y > (Game.Map.Data.Height * 0x200 * 0x10) + (2 * 0x200 * 0x10))
			{
				Remove();
				return;
			}

			break;
	}

	if (++this.ani_wait > 8)
	{
		this.ani_wait = 0;
		++this.ani_no;
	}

	if (this.ani_no > 3)
		this.ani_no = 0;

	this.y += this.ym;

	this.rect = Frames345_rc[this.ani_no];
}
private void Act346()
{
	Frame rc = new Frame(240, 0, 272, 16);
	int deg=0;

	if (this.act_no < 1000 && this.pNpc.act_no >= 1000)
		this.act_no = 1000;

	switch (this.act_no)
	{
		case 0:
			this.act_no = 10;
			this.count1 = this.direct * 4;
			this.count2 = 192;
			this.ani_no = 0;
			goto case 10;
case 10:
			if (this.count2 < 448)
				this.count2 += 8;
			else
				this.act_no = 11;

			break;

		case 11:
			if (this.pNpc.act_no == 411)
				this.act_no = 20;

			break;

		case 20:
			if (--this.count1 < 0)
				this.count1 += 0x400;

			if (this.pNpc.act_no == 421)
				this.act_no = 40;
			if (this.pNpc.act_no == 423)
				this.act_no = 100;

			break;

		case 30:
			++this.count1;
			this.count1 %= 0x400;

			if (this.pNpc.act_no == 425)
				this.act_no = 50;
			if (this.pNpc.act_no == 427)
				this.act_no = 100;

			break;

		case 40:
			this.count1 -= 2;

			if (this.count1 < 0)
				this.count1 += 0x400;

			if (this.pNpc.act_no == 422)
				this.act_no = 20;

			break;

		case 50:
			this.count1 += 2;
			this.count1 %= 0x400;

			if (this.pNpc.act_no == 426)
				this.act_no = 30;

			break;

		case 100:
			this.ani_no = 0;

			if (this.pNpc.act_no == 424)
				this.act_no = 30;
			if (this.pNpc.act_no == 428)
				this.act_no = 20;

			break;

		case 1000:
			this.act_no = 1001;
			this.xm = 0;
			this.ym = 0;
			this.bits &= ~NPC_SOLID_HARD;
			goto case 1001;
case 1001:
			this.ym += 0x40;

			if (this.y > Game.Map.Data.Height * 0x10 * 0x200)
				Remove();

			break;
	}

	if (this.act_no < 1000)
	{
		if (Game.Player.Y > this.y - 0x1000 && Game.Player.VY < 0)
			this.bits &= ~NPC_SOLID_HARD;
		else
			this.bits |= NPC_SOLID_HARD;

		deg = this.count1 / 4;
		this.tgt_x = this.pNpc.x + this.count2 * GetCos(deg) / 4;
		this.tgt_y = this.pNpc.y + (16 * 0x200) + this.count2 * GetSin(deg) / 4;

		this.xm = this.tgt_x - this.x;

		if (this.act_no == 20 || this.act_no == 30)
		{
			if (this.count1 % 4 == 0)
				this.ani_no = (this.tgt_y - this.y) / 4;
		}
		else if (this.act_no == 40 || this.act_no == 50)
		{
			 if ((this.count1 / 2 % 2) == 0)
				this.ani_no = (this.tgt_y - this.y) / 2;
		}
		else
		{
			this.ani_no = this.tgt_y - this.y;
		}

		this.ym = this.ani_no;
	}

	this.x += this.xm;
	this.y += this.ym;

	this.rect = rc;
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
private void Act348()
{


	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			goto case 1;
case 1:
			if (++this.act_wait < 0x80)
			{
				this.y -= 0x80;

				if (this.act_wait / 2 % 2 != 0)
					this.ani_no = 1;
				else
					this.ani_no = 0;
			}
			else
			{
				this.act_no = 10;
				this.ani_no = 0;
				this.damage = 2;
			}

			break;
	}

	this.rect = Frames348_rc[this.ani_no];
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
private void Act350()
{




	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;

			if (this.direct == 0)
				this.tgt_x = this.x - (128 * 0x200);
			else
				this.tgt_x = this.x + (128 * 0x200);

			this.tgt_y = this.y;
			this.ym = Random(-0x200, 0x200) * 2;
			this.xm = Random(-0x200, 0x200) * 2;
			goto case 1;
case 1:
			if (++this.ani_wait > 1)
			{
				this.ani_wait = 0;

				if (++this.ani_no > 1)
					this.ani_no = 0;
			}

			if (this.direct == 0)
			{
				if (this.x < this.tgt_x)
					this.act_no = 20;
			}
			else
			{
				if (this.x > this.tgt_x)
					this.act_no = 20;
			}

			break;

		case 20:
			this.act_no = 21;
			this.act_wait = Random(0, 150);
			this.ani_no = 2;
			this.ani_wait = 0;
			goto case 21;
case 21:
			if (++this.ani_wait > 2)
			{
				this.ani_wait = 0;

				if (++this.ani_no > 3)
					this.ani_no = 2;
			}

			if (++this.act_wait > 300)
				this.act_no = 30;

			if (Game.Player.X < this.x + (112 * 0x200) && Game.Player.X > this.x - (112 * 0x200) && Game.Player.Y < this.y + (16 * 0x200) && Game.Player.Y > this.y - (16 * 0x200))
				this.act_no = 30;

			break;

		case 30:
			this.act_no = 31;
			this.act_wait = 0;
			this.ani_wait = 0;
			goto case 31;
case 31:
			if (++this.ani_wait / 2 % 2 != 0)
				this.ani_no = 3;
			else
				this.ani_no = 4;

			if (++this.act_wait > 30)
			{
				this.act_no = 40;
				this.ani_no = 5;

				if (this.direct == 0)
					SetNpChar(312, this.x, this.y, -0x800, 0, 0, null, 0x199);
				else
					SetNpChar(312, this.x, this.y, 0x800, 0, 2, null, 0x199);
			}

			break;

		case 40:
			this.act_no = 41;
			this.act_wait = 0;
			this.ani_wait = 0;
			goto case 41;
case 41:
			if (++this.ani_wait > 2)
			{
				this.ani_wait = 0;

				if (++this.ani_no > 6)
					this.ani_no = 5;
			}

			if (++this.act_wait > 40)
			{
				this.act_no = 50;
				this.ani_no = 0;
				this.xm = 0;
				this.ym = 0;
			}

			break;

		case 50:
			if (++this.ani_wait > 1)
			{
				this.ani_wait = 0;

				if (++this.ani_no > 1)
					this.ani_no = 0;
			}

			if (this.direct == 0)
				this.xm -= 0x20;
			else
				this.xm += 0x20;

			if (this.x < 0 || this.x > Game.Map.Data.Width * 0x200 * 0x10)
			{
				VanishNpChar(this);
				return;
			}

			break;
	}

	if (this.act_no < 50)
	{
		if (this.x < this.tgt_x)
			this.xm += 0x2A;
		if (this.x > this.tgt_x)
			this.xm -= 0x2A;

		if (this.y < this.tgt_y)
			this.ym += 0x2A;
		if (this.y > this.tgt_y)
			this.ym -= 0x2A;

		if (this.xm > 0x400)
			this.xm = 0x400;
		if (this.xm < -0x400)
			this.xm = -0x400;

		if (this.ym > 0x400)
			this.ym = 0x400;
		if (this.ym < -0x400)
			this.ym = -0x400;
	}

	this.x += this.xm;
	this.y += this.ym;

	if (this.direct == 0)
		this.rect = Frames350_rcLeft[this.ani_no];
	else
		this.rect = Frames350_rcRight[this.ani_no];
}
private void Act351()
{


	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.ani_no = this.direct / 10;
			this.x += 8 * 0x200;
			this.y += 12 * 0x200;
			break;

		case 10:
			if (GetNPCFlag(this.code_flag))
			{
				this.act_no = 20;
			}
			else
			{
				this.act_no = 11;
				this.bits |= NPC_SHOOTABLE;
			}
			goto case 11;
case 11:
			if (this.life <= 900)
			{
				SetNpChar(351, this.x - (8 * 0x200), this.y - (12 * 0x200), 0, 0, (this.ani_no + 4) * 10, null, 0);
				this.cond |= 8;
			}

			break;

		case 20:
			this.ani_no += 4;
			this.act_no = 1;
			break;
	}

	this.rect = Frames351_rc[this.ani_no];
}
private void Act352()
{
	switch (this.act_no)
	{
		case 0:

			this.act_no = 1;
			this.ani_no = 0;
			this.count1 = this.direct / 100;
			this.direct %= 100;


			switch (this.count1)
			{
				case 7:
				case 8:
				case 9:
				case 12:
				case 13:
					sheet=Art.alternate[1];
					break;
			}

			switch (this.count1)
			{
				case 2:
				case 4:
				case 9:
				case 12:
					this.view.top = 16 * 0x200;
					break;
			}


			if (this.count1 == 9)
			{
				this.view.back = 20 * 0x200;
				this.view.front = 20 * 0x200;
				this.x -= 1 * 0x200;
			}


			if (this.count1 == 0)
				SetNpChar(145, 0, 0, 0, 0, 2, this, 0x100);
			goto case 1;
case 1:
			this.ym += 0x40;
			if (this.ym > 0x5FF)
				this.ym = 0x5FF;

			if ((this.flag & 8) != 0)
			{
				this.ym = 0;
				this.act_no = 2;
				this.ani_no = 1;
			}

			this.y += this.ym;

			break;
	}



	this.rect = Frames352_rc[this.ani_no + (this.count1 * 2)];
}
private void Act353()
{






	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;

			switch (this.direct)
			{
				case 0:
					this.xm = -0x600;
					break;

				case 2:
					this.xm = 0x600;
					break;

				case 1:
					this.ym = -0x600;
					break;

				case 3:
					this.ym = 0x600;
					break;
			}
			goto case 1;
case 1:
			++this.act_wait;

			if (this.act_wait == 8)
				this.bits &= ~NPC_IGNORE_SOLIDITY;

			this.x += this.xm;
			this.y += this.ym;

			if (this.act_wait == 0x10)
				this.act_no = 10;

			if (++this.ani_wait > 2)
			{
				this.ani_wait = 0;

				if (++this.ani_no > 3)
					this.ani_no = 0;
			}

			this.rect = Frames353_rc[this.ani_no];
			break;

		case 10:
			this.act_no = 11;
			this.ani_no = 0;
			this.bits |= NPC_SHOOTABLE;
			this.bits &= ~NPC_IGNORE_SOLIDITY;
			this.damage = 5;
			this.view.top = 8 * 0x200;
			goto case 11;
case 11:
			if (this.x > Game.Player.X)
				this.direct = 0;
			else
				this.direct = 2;

			if (Game.Player.Y - (24 * 0x200) > this.y)
			{
				if (this.direct == 0)
					this.xm2 += 0x10;
				else
					this.xm2 -= 0x10;
			}
			else
			{
				if (this.direct == 0)
					this.xm2 -= 0x10;
				else
					this.xm2 += 0x10;
			}

			if (this.y > Game.Player.Y)
				this.ym2 -= 0x10;
			else
				this.ym2 += 0x10;

			if (this.xm2 < 0 && (this.flag & 1) != 0)
				this.xm2 *= -1;
			if (this.xm2 > 0 && (this.flag & 4) != 0)
				this.xm2 *= -1;

			if (this.ym2 < 0 && (this.flag & 2) != 0)
				this.ym2 *= -1;
			if (this.ym2 > 0 && (this.flag & 8) != 0)
				this.ym2 *= -1;

			if (this.xm2 < -0x5FF)
				this.xm2 = -0x5FF;
			if (this.xm2 > 0x5FF)
				this.xm2 = 0x5FF;

			if (this.ym2 < -0x5FF)
				this.ym2 = -0x5FF;
			if (this.ym2 > 0x5FF)
				this.ym2 = 0x5FF;

			this.x += this.xm2;
			this.y += this.ym2;

			if (++this.ani_wait > 1)
			{
				this.ani_wait = 0;

				if (++this.ani_no > 1)
					this.ani_no = 0;
			}

			if (this.direct == 0)
				this.rect = Frames353_rcLeft[this.ani_no];
			else
				this.rect = Frames353_rcRight[this.ani_no];

			break;
	}
}
private void Act354()
{
	int i, x, y;

	switch (this.act_no)
	{
		case 0:
			this.hit.bottom = 280 * 0x200;
			break;

		case 10:
			this.act_no = 11;
			this.act_wait = 0;

			if (this.direct == 0)
				this.x += 16 * 0x200;
			else
				this.x -= 16 * 0x200;
			goto case 11;
case 11:
			if (++this.act_wait > 100)
			{
				this.act_wait = 0;
				SetQuake(20);
				PlaySoundObject(26, SOUND_MODE_PLAY);
				PlaySoundObject(12, SOUND_MODE_PLAY);

				if (this.direct == 0)
					this.x -= 16 * 0x200;
				else
					this.x += 16 * 0x200;

				for (i = 0; i < 20; ++i)
				{
					x = (this.x / 0x200 / 0x10);
					y = (this.y / 0x200 / 0x10) + i;
					ChangeMapParts(x, y, 109);
				}
			}

			break;
	}
}
private void Act355()
{


	switch (this.act_no)
	{
		case 0:
			switch (this.direct)
			{
				case 0:
					sheet="Player";
					this.ani_no = 0;
					this.x = this.pNpc.x - (14 * 0x200);
					this.y = this.pNpc.y + (10 * 0x200);
					break;

				case 1:
					sheet="Npcs/Regu";
					this.ani_no = 1;
					this.x = this.pNpc.x + (14 * 0x200);
					this.y = this.pNpc.y + (10 * 0x200);
					break;

				case 2:
					sheet="Player";
					this.ani_no = 2;
					this.x = this.pNpc.x - (7 * 0x200);
					this.y = this.pNpc.y - (19 * 0x200);
					break;

				case 3:
					sheet="Npcs/Regu";
					this.ani_no = 3;
					this.x = this.pNpc.x + (4 * 0x200);
					this.y = this.pNpc.y - (19 * 0x200);
					break;
			}

			break;
	}

	this.rect = Frames355_rc[this.ani_no];
}
private void Act356()
{


	switch (this.act_no)
	{
		case 0:
			this.act_no = 11;
			this.ani_wait = 0;
			this.tgt_y = this.y - (16 * 0x200);
			this.tgt_x = this.x - (6 * 0x200);
			this.ym = 0;
			SetNpChar(355, 0, 0, 0, 0, 3, this, 0xAA);
			SetNpChar(355, 0, 0, 0, 0, 2, this, 0xAA);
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

			break;

		case 20:
			this.act_no = 21;
			this.xm = -0x400;
			this.ym = 0x200;
			goto case 21;
case 21:
			++this.ani_wait;
			this.xm += 0x10;
			this.ym -= 8;
			this.x += this.xm;
			this.y += this.ym;

			if (this.x > 60 * 0x10 * 0x200)
				this.act_no = 22;

			break;

		case 22:
			this.xm = 0;
			this.ym = 0;
			break;
	}

	if (++this.ani_wait > 4)
	{
		this.ani_wait = 0;
		++this.ani_no;
	}

	if (this.ani_no > 1)
		this.ani_no = 0;

	this.rect = Frames356_rcRight[this.ani_no];
}
private void Act357()
{
	Frame rc = new Frame(224, 136, 240, 152);

	switch (this.act_no)
	{
		case 0:
			this.rect = rc;
			++this.act_wait;
			break;

		case 10:
			this.act_wait = 0;
			this.act_no = 11;
			PlaySoundObject(29, SOUND_MODE_PLAY);
			goto case 11;
case 11:
			++this.act_wait;
			this.rect = rc;

			if (this.act_wait / 2 % 2 != 0)
				this.rect.right = this.rect.left;

			if (this.act_wait > 50)
				Remove();

			break;
	}

	if (this.act_wait % 8 == 1)
		SetCaret(this.x + (Random(-8, 8) * 0x200), this.y + 0x1000, CARET_TINY_PARTICLES, DIR_UP);
}
private void Act358()
{


	switch (this.act_no)
	{
		case 0:
			if (++this.ani_wait > 6)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 1)
				this.ani_no = 0;

			break;

		case 10:
			if (++this.ani_wait > 6)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.ani_no > 4)
				this.ani_no = 3;

			break;
	}

	this.rect = Frames358_rc[this.ani_no];
}
private void Act359()
{
	int x;

	if (Game.Player.X < this.x + (((WINDOW_WIDTH / 2) + 160) * 0x200) && Game.Player.X > this.x - (((WINDOW_WIDTH / 2) + 160) * 0x200) && Game.Player.Y < this.y + (((WINDOW_HEIGHT / 2) + 200) * 0x200) && Game.Player.Y > this.y - (((WINDOW_HEIGHT / 2) + 40) * 0x200) && Random(0, 100) == 2)
	{
		x = this.x + (Random(-6, 6) * 0x200);
		SetNpChar(73, x, this.y - (7 * 0x200), 0, 0, 0, null, 0);
	}
}
private void Act360()
{
	Frame rc = new Frame(0, 176, 48, 184);

	if (this.act_no == 0)
	{
		++this.act_no;
		this.x -= 8 * 0x200;
		this.y -= 8 * 0x200;
	}

	this.rect = rc;
}}}
