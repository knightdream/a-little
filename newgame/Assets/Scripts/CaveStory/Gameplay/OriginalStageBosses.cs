// Generated from CSE2 BossOhm/BossFrog/BossX/BossAlmo1/BossIronH/BossTwinD.cpp. See CSE2/LICENCE.txt.
namespace NewGame.CaveStory { public sealed partial class StageActor {
private static readonly Frame[] ActBoss01_12_rcLeft={new Frame(80, 56, 104, 72)};
private static readonly Frame[] ActBoss01_12_rcRight={new Frame(104, 56, 128, 72)};
private static readonly Frame[] ActBoss01_34_rcLeft={new Frame(0, 56, 40, 88),new Frame(40, 56, 80, 88)};
private static readonly Frame[] ActBoss01_34_rcRight={new Frame(0, 88, 40, 120),new Frame(40, 88, 80, 120)};
private static readonly Frame[] ActBossChar_Omega_rect={new Frame(0, 0, 80, 56),new Frame(80, 0, 160, 56),new Frame(160, 0, 240, 56),new Frame(80, 0, 160, 56)};
private static readonly Frame[] ActBossChar_Frog_rcLeft={new Frame(0, 0, 0, 0),new Frame(0, 48, 80, 112),new Frame(0, 112, 80, 176),new Frame(0, 176, 80, 240),new Frame(160, 48, 240, 112),new Frame(160, 112, 240, 200),new Frame(200, 0, 240, 24),new Frame(80, 0, 120, 24),new Frame(120, 0, 160, 24)};
private static readonly Frame[] ActBossChar_Frog_rcRight={new Frame(0, 0, 0, 0),new Frame(80, 48, 160, 112),new Frame(80, 112, 160, 176),new Frame(80, 176, 160, 240),new Frame(240, 48, 320, 112),new Frame(240, 112, 320, 200),new Frame(200, 24, 240, 48),new Frame(80, 24, 120, 48),new Frame(120, 24, 160, 48)};
private static readonly Frame[] ActBossChar03_01_rcUp={new Frame(0, 0, 72, 32),new Frame(0, 32, 72, 64),new Frame(72, 0, 144, 32),new Frame(144, 0, 216, 32),new Frame(72, 32, 144, 64),new Frame(144, 32, 216, 64)};
private static readonly Frame[] ActBossChar03_01_rcDown={new Frame(0, 64, 72, 96),new Frame(0, 96, 72, 128),new Frame(72, 64, 144, 96),new Frame(144, 64, 216, 96),new Frame(72, 96, 144, 128),new Frame(144, 96, 216, 128)};
private static readonly Frame[] ActBossChar03_02_rect={new Frame(0, 128, 72, 160),new Frame(72, 128, 144, 160),new Frame(0, 160, 72, 192),new Frame(72, 160, 144, 192)};
private static readonly Frame[] ActBossChar03_04_rect={new Frame(0, 192, 16, 208),new Frame(16, 192, 32, 208),new Frame(32, 192, 48, 208),new Frame(48, 192, 64, 208),new Frame(0, 208, 16, 224),new Frame(16, 208, 32, 224),new Frame(32, 208, 48, 224),new Frame(48, 208, 64, 224)};
private static readonly Frame[] ActBossChar03_face_rect={new Frame(216, 0, 320, 48),new Frame(216, 48, 320, 96),new Frame(216, 144, 320, 192)};
private static readonly Frame[] ActBossChar_Core_Face_rect={new Frame(0, 0, 72, 112),new Frame(0, 112, 72, 224),new Frame(160, 0, 232, 112),new Frame(0, 0, 0, 0)};
private static readonly Frame[] ActBossChar_Core_Tail_rect={new Frame(72, 0, 160, 112),new Frame(72, 112, 160, 224),new Frame(0, 0, 0, 0)};
private static readonly Frame[] ActBossChar_Core_Mini_rect={new Frame(256, 0, 320, 40),new Frame(256, 40, 320, 80),new Frame(256, 80, 320, 120)};
private static readonly Frame[] ActBossChar_Ironhead_rc={new Frame(0, 0, 64, 24),new Frame(64, 0, 128, 24),new Frame(128, 0, 192, 24),new Frame(64, 0, 128, 24),new Frame(0, 0, 64, 24),new Frame(192, 0, 256, 24),new Frame(256, 0, 320, 24),new Frame(192, 0, 256, 24),new Frame(256, 48, 320, 72)};
private static readonly Frame[] ActBossChar_Ironhead_rcDamage={new Frame(0, 24, 64, 48),new Frame(64, 24, 128, 48),new Frame(128, 24, 192, 48),new Frame(64, 24, 128, 48),new Frame(0, 24, 64, 48),new Frame(192, 24, 256, 48),new Frame(256, 24, 320, 48),new Frame(192, 24, 256, 48),new Frame(256, 48, 320, 72)};
private static readonly Frame[] ActBossCharT_DragonBody_rcLeft={new Frame(0, 0, 40, 40),new Frame(40, 0, 80, 40),new Frame(80, 0, 120, 40)};
private static readonly Frame[] ActBossCharT_DragonBody_rcRight={new Frame(0, 40, 40, 80),new Frame(40, 40, 80, 80),new Frame(80, 40, 120, 80)};
private static readonly Frame[] ActBossCharT_DragonHead_rcLeft={new Frame(0, 80, 40, 112),new Frame(40, 80, 80, 112),new Frame(80, 80, 120, 112),new Frame(120, 80, 160, 112)};
private static readonly Frame[] ActBossCharT_DragonHead_rcRight={new Frame(0, 112, 40, 144),new Frame(40, 112, 80, 144),new Frame(80, 112, 120, 144),new Frame(120, 112, 160, 144)};
private void ActBoss01_12(){
	int i;

	

	

	for (i = 1; i < 3; ++i)
	{
		Game.BossParts[i].y = (Game.BossParts[0].y + Game.BossParts[i + 2].y - (8 * 0x200)) / 2;

		if (Game.BossParts[i].direct == 0)
		{
			Game.BossParts[i].x = Game.BossParts[0].x - (16 * 0x200);
			Game.BossParts[i].rect = ActBoss01_12_rcLeft[Game.BossParts[i].ani_no];
		}
		else
		{
			Game.BossParts[i].rect = ActBoss01_12_rcRight[Game.BossParts[i].ani_no];
			Game.BossParts[i].x = Game.BossParts[0].x + (16 * 0x200);
		}
	}
}
private void ActBoss01_34(){
	int i;

	

	

	for (i = 3; i < 5; ++i)
	{
		switch (Game.BossParts[i].act_no)
		{
			case 0:
				Game.BossParts[i].act_no = 1;
				goto case 1;
case 1:
				Game.BossParts[i].y = Game.BossParts[0].y;

				if (i == 3)
					Game.BossParts[i].x = Game.BossParts[0].x - (16 * 0x200);
				if (i == 4)
					Game.BossParts[i].x = Game.BossParts[0].x + (16 * 0x200);

				break;

			case 3:
				Game.BossParts[i].tgt_y = Game.BossParts[0].y + (24 * 0x200);

				if (i == 3)
					Game.BossParts[i].x = Game.BossParts[0].x - (16 * 0x200);
				if (i == 4)
					Game.BossParts[i].x = Game.BossParts[0].x + (16 * 0x200);

				Game.BossParts[i].y += (Game.BossParts[i].tgt_y - Game.BossParts[i].y) / 2;
				break;
		}

		if ((Game.BossParts[i].flag & 8)!=0 || Game.BossParts[i].y <= Game.BossParts[i].tgt_y)
			Game.BossParts[i].ani_no = 0;
		else
			Game.BossParts[i].ani_no = 1;

		if (Game.BossParts[i].direct == 0)
			Game.BossParts[i].rect = ActBoss01_34_rcLeft[Game.BossParts[i].ani_no];
		else
			Game.BossParts[i].rect = ActBoss01_34_rcRight[Game.BossParts[i].ani_no];
	}
}
private void ActBoss01_5(){
	switch (Game.BossParts[5].act_no)
	{
		case 0:
			Game.BossParts[5].bits |= (1 | 8);

			Game.BossParts[5].hit.front = 20 * 0x200;
			Game.BossParts[5].hit.top = 36 * 0x200;
			Game.BossParts[5].hit.back = 20 * 0x200;
			Game.BossParts[5].hit.bottom = 16 * 0x200;

			Game.BossParts[5].act_no = 1;
			goto case 1;
case 1:
			Game.BossParts[5].x = Game.BossParts[0].x;
			Game.BossParts[5].y = Game.BossParts[0].y;
			break;
	}
}
private void ActBossChar_Omega(){
	switch (Game.BossParts[0].act_no)
	{
		case 0:
			Game.BossParts[0].x = 219 * 0x10 * 0x200;
			Game.BossParts[0].y = 16 * 0x10 * 0x200;

			Game.BossParts[0].view.front = 40 * 0x200;
			Game.BossParts[0].view.top = 40 * 0x200;
			Game.BossParts[0].view.back = 40 * 0x200;
			Game.BossParts[0].view.bottom = 16 * 0x200;

			Game.BossParts[0].tgt_x = Game.BossParts[0].x;
			Game.BossParts[0].tgt_y = Game.BossParts[0].y;

			Game.BossParts[0].hit_voice = 52;

			Game.BossParts[0].hit.front = 8 * 0x200;
			Game.BossParts[0].hit.top = 24 * 0x200;
			Game.BossParts[0].hit.back = 8 * 0x200;
			Game.BossParts[0].hit.bottom = 16 * 0x200;

			Game.BossParts[0].bits = (8 | 512 | 32768);
			Game.BossParts[0].size = 3;
			Game.BossParts[0].exp = 1;
			Game.BossParts[0].code_event = 210;
			Game.BossParts[0].life = 400;

			Game.BossParts[1].cond = 0x80;

			Game.BossParts[1].view.front = 12 * 0x200;
			Game.BossParts[1].view.top = 8 * 0x200;
			Game.BossParts[1].view.back = 12 * 0x200;
			Game.BossParts[1].view.bottom = 8 * 0x200;

			Game.BossParts[1].bits = 8;

			Game.BossParts[2].CopyBoss(Game.BossParts[1]);

			Game.BossParts[1].direct = 0;
			Game.BossParts[2].direct = 2;

			Game.BossParts[3].cond = 0x80;

			Game.BossParts[3].view.front = 24 * 0x200;
			Game.BossParts[3].view.top = 16 * 0x200;
			Game.BossParts[3].view.back = 16 * 0x200;
			Game.BossParts[3].view.bottom = 16 * 0x200;

			Game.BossParts[3].hit_voice = 52;

			Game.BossParts[3].hit.front = 8 * 0x200;
			Game.BossParts[3].hit.top = 8 * 0x200;
			Game.BossParts[3].hit.back = 8 * 0x200;
			Game.BossParts[3].hit.bottom = 8 * 0x200;

			Game.BossParts[3].bits = 8;

			Game.BossParts[3].x = Game.BossParts[0].x - (16 * 0x200);
			Game.BossParts[3].y = Game.BossParts[0].y;
			Game.BossParts[3].direct = 0;

			Game.BossParts[4].CopyBoss(Game.BossParts[3]);

			Game.BossParts[4].direct = 2;
			Game.BossParts[3].x = Game.BossParts[0].x + (16 * 0x200);
			Game.BossParts[5].cond = 0x80;
			break;

		case 20: 
			Game.BossParts[0].act_no = 30;
			Game.BossParts[0].act_wait = 0;
			Game.BossParts[0].ani_no = 0;
			goto case 30;
case 30:
			SetQuake(2);
			Game.BossParts[0].y -= 1 * 0x200;

			if (++Game.BossParts[0].act_wait % 4 == 0)
				PlaySoundObject(26, SOUND_MODE_PLAY);

			if (Game.BossParts[0].act_wait == 48)
			{
				Game.BossParts[0].act_wait = 0;
				Game.BossParts[0].act_no = 40;

				if (Game.BossParts[0].life > 280)
					break;

				Game.BossParts[0].act_no = 110;

				Game.BossParts[0].bits |= 32;
				Game.BossParts[0].bits &= ~8;
				Game.BossParts[3].bits &= ~8;
				Game.BossParts[4].bits &= ~8;

				Game.BossParts[3].act_no = 3;
				Game.BossParts[4].act_no = 3;
				Game.BossParts[5].hit.top = 16 * 0x200;
			}

			break;

		case 40:
			++Game.BossParts[0].act_wait;

			if (Game.BossParts[0].act_wait == 48)
			{
				Game.BossParts[0].act_wait = 0;
				Game.BossParts[0].act_no = 50;
				Game.BossParts[0].count1 = 0;
				Game.BossParts[5].hit.top = 16 * 0x200;
				PlaySoundObject(102, SOUND_MODE_PLAY);
			}

			break;

		case 50: 
			++Game.BossParts[0].count1;

			if (Game.BossParts[0].count1 > 2)
			{
				Game.BossParts[0].count1 = 0;
				++Game.BossParts[0].count2;
			}

			if (Game.BossParts[0].count2 == 3)
			{
				Game.BossParts[0].act_no = 60;
				Game.BossParts[0].act_wait = 0;
				Game.BossParts[0].bits |= 32;
				Game.BossParts[0].hit.front = 16 * 0x200;
				Game.BossParts[0].hit.back = 16 * 0x200;
			}

			break;

		case 60: 
			++Game.BossParts[0].act_wait;

			if (Game.BossParts[0].act_wait > 20 && Game.BossParts[0].act_wait < 80 && (Game.BossParts[0].act_wait % 3)==0)
			{
				if (Random(0, 9) < 8)
					SetNpChar(48, Game.BossParts[0].x, Game.BossParts[0].y - (16 * 0x200), Random(-0x100, 0x100), -0x10 * 0x200 / 10, 0, null, 0x100);
				else
					SetNpChar(48, Game.BossParts[0].x, Game.BossParts[0].y - (16 * 0x200), Random(-0x100, 0x100), -0x10 * 0x200 / 10, 2, null, 0x100);

				PlaySoundObject(39, SOUND_MODE_PLAY);
			}

			if (Game.BossParts[0].act_wait == 200 || (CountArmsBullet(6)>0))
			{
				Game.BossParts[0].count1 = 0;
				Game.BossParts[0].act_no = 70;
				PlaySoundObject(102, SOUND_MODE_PLAY);
			}

			break;

		case 70: 
			++Game.BossParts[0].count1;

			if (Game.BossParts[0].count1 > 2)
			{
				Game.BossParts[0].count1 = 0;
				--Game.BossParts[0].count2;
			}

			if (Game.BossParts[0].count2 == 1)
				Game.BossParts[0].damage = 20;

			if (Game.BossParts[0].count2 == 0)
			{
				PlaySoundObject(102, 0);
				PlaySoundObject(12, SOUND_MODE_PLAY);

				Game.BossParts[0].act_no = 80;
				Game.BossParts[0].act_wait = 0;

				Game.BossParts[0].bits &= ~32;

				Game.BossParts[0].hit.front = 24 * 0x200;
				Game.BossParts[0].hit.back = 24 * 0x200;
				Game.BossParts[5].hit.top = 36 * 0x200;

				Game.BossParts[0].damage = 0;
			}

			break;

		case 80:
			++Game.BossParts[0].act_wait;

			if (Game.BossParts[0].act_wait == 48)
			{
				Game.BossParts[0].act_wait = 0;
				Game.BossParts[0].act_no = 90;
			}

			break;

		case 90: 
			SetQuake(2);
			Game.BossParts[0].y += 1 * 0x200;

			++Game.BossParts[0].act_wait;

			if (Game.BossParts[0].act_wait % 4 == 0)
				PlaySoundObject(26, SOUND_MODE_PLAY);

			if (Game.BossParts[0].act_wait == 48)
			{
				Game.BossParts[0].act_wait = 0;
				Game.BossParts[0].act_no = 100;
			}

			break;

		case 100: 
			++Game.BossParts[0].act_wait;

			if (Game.BossParts[0].act_wait == 120)
			{
				Game.BossParts[0].act_wait = 0;
				Game.BossParts[0].act_no = 30;

				Game.BossParts[0].x = Game.BossParts[0].tgt_x + (Random(-64, 64) * 0x200);
				Game.BossParts[0].y = Game.BossParts[0].tgt_y;
			}

			break;

		case 110:
			++Game.BossParts[0].count1;

			if (Game.BossParts[0].count1 > 2)
			{
				Game.BossParts[0].count1 = 0;
				++Game.BossParts[0].count2;
			}

			if (Game.BossParts[0].count2 == 3)
			{
				Game.BossParts[0].act_no = 120;
				Game.BossParts[0].act_wait = 0;
				Game.BossParts[0].hit.front = 16 * 0x200;
				Game.BossParts[0].hit.back = 16 * 0x200;
			}

			break;

		case 120:
			++Game.BossParts[0].act_wait;

			if (Game.BossParts[0].act_wait == 50 || (CountArmsBullet(6)>0))
			{
				Game.BossParts[0].act_no = 130;
				PlaySoundObject(102, SOUND_MODE_PLAY);
				Game.BossParts[0].act_wait = 0;
				Game.BossParts[0].count1 = 0;
			}

			if (Game.BossParts[0].act_wait < 30 && Game.BossParts[0].act_wait % 5 == 0)
			{
				SetNpChar(48, Game.BossParts[0].x, Game.BossParts[0].y - (16 * 0x200), Random(-341, 341), -0x10 * 0x200 / 10, 0, null, 0x100);
				PlaySoundObject(39, SOUND_MODE_PLAY);
			}

			break;

		case 130:
			++Game.BossParts[0].count1;

			if (Game.BossParts[0].count1 > 2)
			{
				Game.BossParts[0].count1 = 0;
				--Game.BossParts[0].count2;
			}

			if (Game.BossParts[0].count2 == 1)
				Game.BossParts[0].damage = 20;

			if (Game.BossParts[0].count2 == 0)
			{
				Game.BossParts[0].act_no = 140;
				Game.BossParts[0].bits |= 32;

				Game.BossParts[0].hit.front = 16 * 0x200;
				Game.BossParts[0].hit.back = 16 * 0x200;

				Game.BossParts[0].ym = -0x5FF;

				PlaySoundObject(102, 0);
				PlaySoundObject(12, SOUND_MODE_PLAY);
				PlaySoundObject(25, SOUND_MODE_PLAY);

				if (Game.BossParts[0].x < Game.Player.X)
					Game.BossParts[0].xm = 0x100;
				if (Game.BossParts[0].x > Game.Player.X)
					Game.BossParts[0].xm = -0x100;

				Game.BossParts[0].damage = 0;
				Game.BossParts[5].hit.top = 36 * 0x200;
			}

			break;

		case 140:
			if ((Game.Player.Flags & 8)!=0 && Game.BossParts[0].ym > 0)
				Game.BossParts[5].damage = 20;
			else
				Game.BossParts[5].damage = 0;

			Game.BossParts[0].ym += 0x24;
			if (Game.BossParts[0].ym > 0x5FF)
				Game.BossParts[0].ym = 0x5FF;

			Game.BossParts[0].x += Game.BossParts[0].xm;
			Game.BossParts[0].y += Game.BossParts[0].ym;

			if ((Game.BossParts[0].flag & 8)!=0)
			{
				Game.BossParts[0].act_no = 110;
				Game.BossParts[0].act_wait = 0;
				Game.BossParts[0].count1 = 0;

				Game.BossParts[5].hit.top = 16 * 0x200;
				Game.BossParts[5].damage = 0;

				PlaySoundObject(26, SOUND_MODE_PLAY);
				PlaySoundObject(12, SOUND_MODE_PLAY);

				SetQuake(30);
			}

			break;

		case 150:
			SetQuake(2);

			++Game.BossParts[0].act_wait;

			if (Game.BossParts[0].act_wait % 12 == 0)
				PlaySoundObject(52, SOUND_MODE_PLAY);

			SetDestroyNpChar(Game.BossParts[0].x + (Random(-0x30, 0x30) * 0x200), Game.BossParts[0].y + (Random(-0x30, 0x18) * 0x200), 1, 1);

			if (Game.BossParts[0].act_wait > 100)
			{
				Game.BossParts[0].act_wait = 0;
				Game.BossParts[0].act_no = 160;
				SetFlash(Game.BossParts[0].x, Game.BossParts[0].y, 0);
				PlaySoundObject(35, SOUND_MODE_PLAY);
			}

			break;

		case 160:
			SetQuake(40);

			++Game.BossParts[0].act_wait;

			if (Game.BossParts[0].act_wait > 50)
			{
				Game.BossParts[0].cond = 0;
				Game.BossParts[1].cond = 0;
				Game.BossParts[2].cond = 0;
				Game.BossParts[3].cond = 0;
				Game.BossParts[4].cond = 0;
				Game.BossParts[5].cond = 0;
			}

			break;
	}

	

	Game.BossParts[0].rect = ActBossChar_Omega_rect[Game.BossParts[0].count2];

	Game.BossParts[1].shock = Game.BossParts[0].shock;
	Game.BossParts[2].shock = Game.BossParts[0].shock;
	Game.BossParts[3].shock = Game.BossParts[0].shock;
	Game.BossParts[4].shock = Game.BossParts[0].shock;

	ActBoss01_34();
	ActBoss01_12();
	ActBoss01_5();

	if (Game.BossParts[0].life == 0 && Game.BossParts[0].act_no < 150)
	{
		Game.BossParts[0].act_no = 150;
		Game.BossParts[0].act_wait = 0;
		Game.BossParts[0].damage = 0;
		Game.BossParts[5].damage = 0;
		DeleteNpCharCode(48, true);
	}
}
private void ActBossChar02_01(){
	StageActor boss;
	int minus;

	if (Game.BossParts[0].direct == 0)
		minus = 1;
	else
		minus = -1;

	boss = Game.BossParts[1];

	switch (Game.BossParts[0].ani_no)
	{
		case 0:
			boss.hit_voice = 0;
			boss.hit.front = 16 * 0x200;
			boss.hit.top = 16 * 0x200;
			boss.hit.back = 16 * 0x200;
			boss.hit.bottom = 16 * 0x200;
			boss.size = 3;
			boss.bits = 4;
			break;

		case 1:
			boss.x = Game.BossParts[0].x + -24 * 0x200 * minus;
			boss.y = Game.BossParts[0].y - 24 * 0x200;
			break;

		case 2:
			boss.x = Game.BossParts[0].x + -24 * 0x200 * minus;
			boss.y = Game.BossParts[0].y - 20 * 0x200;
			break;

		case 3:
		case 4:
			boss.x = Game.BossParts[0].x + -24 * 0x200 * minus;
			boss.y = Game.BossParts[0].y - 16 * 0x200;
			break;

		case 5:
			boss.x = Game.BossParts[0].x + -24 * 0x200 * minus;
			boss.y = Game.BossParts[0].y - 43 * 0x200;
			break;
	}
}
private void ActBossChar02_02(){
	StageActor boss=Game.BossParts[2];

	switch (Game.BossParts[0].ani_no)
	{
		case 0:
			boss.hit_voice = 0;
			boss.hit.front = 24 * 0x200;
			boss.hit.top = 16 * 0x200;
			boss.hit.back = 24 * 0x200;
			boss.hit.bottom = 16 * 0x200;
			boss.size = 3;
			boss.bits = 4;
			break;

		case 1:
		case 2:
		case 3:
		case 4:
		case 5:
			boss.x = Game.BossParts[0].x;
			boss.y = Game.BossParts[0].y;
			break;
	}
}
private void ActBossChar_Frog(){
	int deg;
	int xm, ym;
	int i;

	
	

	
	

	StageActor boss=Game.BossParts[0];

	switch (boss.act_no)
	{
		case 0:
			boss.x = 6 * (0x200 * 0x10);
			boss.y = 12 * (0x200 * 0x10) + 8 * 0x200;
			boss.direct = 2;
			boss.view.front = 48 * 0x200;
			boss.view.top = 48 * 0x200;
			boss.view.back = 32 * 0x200;
			boss.view.bottom = 16 * 0x200;
			boss.hit_voice = 0;
			boss.hit.front = 24 * 0x200;
			boss.hit.top = 16 * 0x200;
			boss.hit.back = 24 * 0x200;
			boss.hit.bottom = 16 * 0x200;
			boss.size = 3;
			boss.exp = 1;
			boss.code_event = 1000;
			boss.bits |= (512 | 32768);
			boss.life = 300;
			break;

		case 10:
			boss.act_no = (10 + 1);
			boss.ani_no = 3;
			boss.cond = 128;
			boss.rect = ActBossChar_Frog_rcRight[0];

			Game.BossParts[1].cond = (128 | 16);
			Game.BossParts[1].code_event = 1000;
			Game.BossParts[2].cond = 128;

			Game.BossParts[1].damage = 5;
			Game.BossParts[2].damage = 5;

			for (i = 0; i < 8; ++i)
				SetNpChar(4, boss.x + Random(-12, 12) * 0x200, boss.y + Random(-12, 12) * 0x200, Random(-341, 341), Random(-3 * 0x200, 0), 0, null, 0x100);

			break;

		case 20:
			boss.act_no = 21;
			boss.act_wait = 0;
			goto case 21;
case 21:
			++boss.act_wait;

			if (boss.act_wait / 2 % 2 != 0)
				boss.ani_no = 3;
			else
				boss.ani_no = 0;

			break;

		case 100:
			boss.act_no = 101;
			boss.act_wait = 0;
			boss.ani_no = 1;
			boss.xm = 0;
			goto case 101;
case 101:
			++boss.act_wait;

			if (boss.act_wait > 50)
			{
				boss.act_no = 102;
				boss.ani_wait = 0;
				boss.ani_no = 2;
			}

			break;

		case 102:
			++boss.ani_wait;

			if (boss.ani_wait > 10)
			{
				boss.act_no = 103;
				boss.ani_wait = 0;
				boss.ani_no = 1;
			}

			break;

		case 103:
			++boss.ani_wait;

			if (boss.ani_wait > 4)
			{
				boss.act_no = 104;
				boss.ani_no = 5;
				boss.ym = -2 * 0x200;
				PlaySoundObject(25, SOUND_MODE_PLAY);

				if (boss.direct == 0)
					boss.xm = -1 * 0x200;
				else
					boss.xm = 1 * 0x200;

				boss.view.top = 64 * 0x200;
				boss.view.bottom = 24 * 0x200;
			}

			break;

		case 104:
			if (boss.direct == 0 && (boss.flag & 1)!=0)
			{
				boss.direct = 2;
				boss.xm = 1 * 0x200;
			}

			if (boss.direct == 2 && (boss.flag & 4)!=0)
			{
				boss.direct = 0;
				boss.xm = -1 * 0x200;
			}

			if ((boss.flag & 8)!=0)
			{
				PlaySoundObject(0, SOUND_MODE_PLAY);
				SetQuake(30);
				boss.act_no = 100;
				boss.ani_no = 1;
				boss.view.top = 48 * 0x200;
				boss.view.bottom = 16 * 0x200;

				if (boss.direct == 0 && boss.x < Game.Player.X)
				{
					boss.direct = 2;
					boss.act_no = 110;
				}

				if (boss.direct == 2 && boss.x > Game.Player.X)
				{
					boss.direct = 0;
					boss.act_no = 110;
				}

				SetNpChar(110, Random(4, 16) * (0x200 * 0x10), Random(0, 4) * (0x200 * 0x10), 0, 0, 4, null, 0x80);

				for (i = 0; i < 4; ++i)
					SetNpChar(4, boss.x + Random(-12, 12) * 0x200, boss.y + boss.hit.bottom, Random(-341, 341), Random(-3 * 0x200, 0), 0, null, 0x100);
			}

			break;

		case 110:
			boss.ani_no = 1;
			boss.act_wait = 0;
			boss.act_no = 111;
			goto case 111;
case 111:
			++boss.act_wait;

			boss.xm = (boss.xm * 8) / 9;

			if (boss.act_wait > 50)
			{
				boss.ani_no = 2;
				boss.ani_wait = 0;
				boss.act_no = 112;
			}

			break;

		case 112:
			++boss.ani_wait;

			if (boss.ani_wait > 4)
			{
				boss.act_no = 113;
				boss.act_wait = 0;
				boss.ani_no = 3;
				boss.count1 = 16;
				Game.BossParts[1].bits |= 32;
				boss.tgt_x = boss.life;
			}

			break;

		case 113:
			if (boss.shock != 0)
			{
				if (boss.count2++ / 2 % 2 != 0)
					boss.ani_no = 4;
				else
					boss.ani_no = 3;
			}
			else
			{
				boss.count2 = 0;
				boss.ani_no = 3;
			}

			boss.xm = (boss.xm * 10) / 11;

			++boss.act_wait;

			if (boss.act_wait > 16)
			{
				boss.act_wait = 0;
				--boss.count1;

				if (boss.direct == 0)
					deg = GetArktan(boss.x - 2 * (0x200 * 0x10) - Game.Player.X, boss.y - 8 * 0x200 - Game.Player.Y);
				else
					deg = GetArktan(boss.x + 2 * (0x200 * 0x10) - Game.Player.X, boss.y - 8 * 0x200 - Game.Player.Y);

				deg += Random(-0x10, 0x10);

				ym = GetSin(deg);
				xm = GetCos(deg);

				if (boss.direct == 0)
					SetNpChar(108, boss.x - 2 * (0x200 * 0x10), boss.y - 8 * 0x200, xm, ym, 0, null, 0x100);
				else
					SetNpChar(108, boss.x + 2 * (0x200 * 0x10), boss.y - 8 * 0x200, xm, ym, 0, null, 0x100);

				PlaySoundObject(0, SOUND_MODE_PLAY);

				if (boss.count1 == 0 || boss.life < boss.tgt_x - 90)
				{
					boss.act_no = 114;
					boss.act_wait = 0;
					boss.ani_no = 2;
					boss.ani_wait = 0;
					Game.BossParts[1].bits &= ~32;
				}
			}

			break;

		case 114:
			++boss.ani_wait;

			if (boss.ani_wait > 10)
			{
				if (++Game.BossParts[1].count1 > 2)
				{
					Game.BossParts[1].count1 = 0;
					boss.act_no = 120;
				}
				else
				{
					boss.act_no = 100;
				}

				boss.ani_wait = 0;
				boss.ani_no = 1;
			}

			break;

		case 120:
			boss.act_no = 121;
			boss.act_wait = 0;
			boss.ani_no = 1;
			boss.xm = 0;
			goto case 121;
case 121:
			++boss.act_wait;

			if (boss.act_wait > 50)
			{
				boss.act_no = 122;
				boss.ani_wait = 0;
				boss.ani_no = 2;
			}

			break;

		case 122:
			++boss.ani_wait;

			if (boss.ani_wait > 20)
			{
				boss.act_no = 123;
				boss.ani_wait = 0;
				boss.ani_no = 1;
			}

			break;

		case 123:
			++boss.ani_wait;

			if (boss.ani_wait > 4)
			{
				boss.act_no = 124;
				boss.ani_no = 5;
				boss.ym = -5 * 0x200;
				boss.view.top = 64 * 0x200;
				boss.view.bottom = 24 * 0x200;
				PlaySoundObject(0, SOUND_MODE_PLAY);
			}

			break;

		case 124:
			if ((boss.flag & 8)!=0)
			{
				PlaySoundObject(0, SOUND_MODE_PLAY);
				SetQuake(60);
				boss.act_no = 100;
				boss.ani_no = 1;
				boss.view.top = 48 * 0x200;
				boss.view.bottom = 16 * 0x200;

				for (i = 0; i < 2; ++i)
					SetNpChar(104, Random(4, 16) * (0x200 * 0x10), Random(0, 4) * (0x200 * 0x10), 0, 0, 4, null, 0x80);

				for (i = 0; i < 6; ++i)
					SetNpChar(110, Random(4, 16) * (0x200 * 0x10), Random(0, 4) * (0x200 * 0x10), 0, 0, 4, null, 0x80);

				for (i = 0; i < 8; ++i)
					SetNpChar(4, boss.x + Random(-12, 12) * 0x200, boss.y + boss.hit.bottom, Random(-341, 341), Random(-3 * 0x200, 0), 0, null, 0x100);

				if (boss.direct == 0 && boss.x < Game.Player.X)
				{
					boss.direct = 2;
					boss.act_no = 110;
				}

				if (boss.direct == 2 && boss.x > Game.Player.X)
				{
					boss.direct = 0;
					boss.act_no = 110;
				}
			}

			break;

		case 130:
			boss.act_no = 131;
			boss.ani_no = 3;
			boss.act_wait = 0;
			boss.xm = 0;
			PlaySoundObject(0, SOUND_MODE_PLAY);

			for (i = 0; i < 8; ++i)
				SetNpChar(4, boss.x + Random(-12, 12) * 0x200, boss.y + Random(-12, 12) * 0x200, Random(-341, 341), Random(-3 * 0x200, 0), 0, null, 0x100);

			Game.BossParts[1].cond = 0;
			Game.BossParts[2].cond = 0;
			goto case 131;
case 131:
			++boss.act_wait;

			if (boss.act_wait % 5 == 0)
				SetNpChar(4, boss.x + Random(-12, 12) * 0x200, boss.y + Random(-12, 12) * 0x200, Random(-341, 341), Random(-3 * 0x200, 0), 0, null, 0x100);

			if (boss.act_wait / 2 % 2 != 0)
				boss.x -= 1 * 0x200;
			else
				boss.x += 1 * 0x200;

			if (boss.act_wait > 100)
			{
				boss.act_wait = 0;
				boss.act_no = 132;
			}

			break;

		case 132:
			++boss.act_wait;

			if (boss.act_wait / 2 % 2 != 0)
			{
				boss.view.front = 20 * 0x200;
				boss.view.top = 12 * 0x200;
				boss.view.back = 20 * 0x200;
				boss.view.bottom = 12 * 0x200;
				boss.ani_no = 6;
			}
			else
			{
				boss.view.front = 48 * 0x200;
				boss.view.top = 48 * 0x200;
				boss.view.back = 32 * 0x200;
				boss.view.bottom = 16 * 0x200;
				boss.ani_no = 3;
			}

			if (boss.act_wait % 9 == 0)
				SetNpChar(4, boss.x + Random(-12, 12) * 0x200, boss.y + Random(-12, 12) * 0x200, Random(-341, 341), Random(-3 * 0x200, 0), 0, null, 0x100);

			if (boss.act_wait > 150)
			{
				boss.act_no = 140;
				boss.hit.bottom = 12 * 0x200;
			}

			break;

		case 140:
			boss.act_no = 141;
			goto case 141;
case 141:
			if ((boss.flag & 8)!=0)
			{
				boss.act_no = 142;
				boss.act_wait = 0;
				boss.ani_no = 7;
			}

			break;

		case 142:
			++boss.act_wait;

			if (boss.act_wait > 30)
			{
				boss.ani_no = 8;
				boss.ym = -5 * 0x200;
				boss.bits |= 8;
				boss.act_no = 143;
			}

			break;

		case 143:
			boss.ym = -5 * 0x200;

			if (boss.y < 0)
			{
				boss.cond = 0;
				PlaySoundObject(0, SOUND_MODE_PLAY);
				SetQuake(30);
			}

			break;
	}

	boss.ym += 0x40;
	if (boss.ym > 0x5FF)
		boss.ym = 0x5FF;

	boss.x += boss.xm;
	boss.y += boss.ym;

	if (boss.direct == 0)
		boss.rect = ActBossChar_Frog_rcLeft[boss.ani_no];
	else
		boss.rect = ActBossChar_Frog_rcRight[boss.ani_no];

	ActBossChar02_01();
	ActBossChar02_02();
}
private void ActBossChar03_01(StageActor npc){
	

	

	switch (npc.act_no)
	{
		case 10:
			npc.ani_no = 0;
			npc.bits &= ~16;
			break;

		case 100:
			npc.bits |= 16;
			npc.act_no = 101;
			npc.act_wait = 0;
			npc.ani_no = 2;
			npc.ani_wait = 0;
			goto case 101;
case 101:
			if (++npc.act_wait > 30)
				npc.act_no = 102;

			if (++npc.ani_wait > 0)
			{
				npc.ani_wait = 0;
				++npc.ani_no;
			}

			if (npc.ani_no > 3)
				npc.ani_no = 2;

			npc.xm -= 0x20;
			break;

		case 102:
			npc.bits &= ~16;
			npc.act_no = 103;
			npc.ani_no = 0;
			npc.ani_wait = 0;
			goto case 103;
case 103:
			++npc.act_wait;

			if (++npc.ani_wait > 1)
			{
				npc.ani_wait = 0;
				++npc.ani_no;
			}

			if (npc.ani_no > 1)
				npc.ani_no = 0;

			npc.xm -= 0x20;
			break;

		case 200:
			npc.bits |= 16;
			npc.bits |= 128;
			npc.act_no = 201;
			npc.act_wait = 0;
			npc.ani_no = 4;
			npc.ani_wait = 0;
			goto case 201;
case 201:
			if (++npc.act_wait > 30)
				npc.act_no = 202;

			if (++npc.ani_wait > 0)
			{
				npc.ani_wait = 0;
				++npc.ani_no;
			}

			if (npc.ani_no > 5)
				npc.ani_no = 4;

			npc.xm += 0x20;
			break;

		case 202:
			npc.bits &= ~16;
			npc.act_no = 203;
			npc.ani_no = 0;
			npc.ani_wait = 0;
			goto case 203;
case 203:
			++npc.act_wait;

			if (++npc.ani_wait > 1)
			{
				npc.ani_wait = 0;
				++npc.ani_no;
			}

			if (npc.ani_no > 1)
				npc.ani_no = 0;

			npc.xm += 0x20;
			break;

		case 300:
			npc.act_no = 301;
			npc.ani_no = 4;
			npc.ani_wait = 0;
			npc.bits |= 16;
			goto case 301;
case 301:
			if (++npc.ani_wait > 0)
			{
				npc.ani_wait = 0;
				++npc.ani_no;
			}

			if (npc.ani_no > 5)
				npc.ani_no = 4;

			npc.xm += 0x20;

			if (npc.xm > 0)
			{
				npc.xm = 0;
				npc.act_no = 10;
			}

			break;

		case 400:
			npc.act_no = 401;
			npc.ani_no = 2;
			npc.ani_wait = 0;
			npc.bits |= 16;
			goto case 401;
case 401:
			if (++npc.ani_wait > 0)
			{
				npc.ani_wait = 0;
				++npc.ani_no;
			}

			if (npc.ani_no > 3)
				npc.ani_no = 2;

			npc.xm -= 0x20;

			if (npc.xm < 0)
			{
				npc.xm = 0;
				npc.act_no = 10;
			}

			break;
	}

	if ((npc.act_no == 101 || npc.act_no == 201 || npc.act_no == 301 || npc.act_no == 401) && npc.act_wait % 2 == 1)
		PlaySoundObject(112, SOUND_MODE_PLAY);

	if ((npc.act_no == 103 || npc.act_no == 203) && npc.act_wait % 4 == 1)
		PlaySoundObject(111, SOUND_MODE_PLAY);

	if (npc.act_no >= 100 && Game.Player.Y < npc.y + (4 * 0x200) && Game.Player.Y > npc.y - (4 * 0x200))
	{
		npc.damage = 10;
		npc.bits |= 128;
	}
	else
	{
		npc.damage = 0;
		npc.bits &= ~128;
	}

	if (npc.xm > 0x400)
		npc.xm = 0x400;
	if (npc.xm < -0x400)
		npc.xm = -0x400;

	npc.x += npc.xm;

	if (npc.direct == 1)
		npc.rect = ActBossChar03_01_rcUp[npc.ani_no];
	else
		npc.rect = ActBossChar03_01_rcDown[npc.ani_no];
}
private void ActBossChar03_02(StageActor npc){
	

	int direct=0;
	int x=0,y=0;

	switch (npc.act_no)
	{
		case 10:
			npc.act_no = 11;
			npc.act_wait = (npc.ani_no * 30) + 30;
			goto case 11;
case 11:
			if (npc.act_wait != 0)
			{
				--npc.act_wait;
				break;
			}

			switch (npc.ani_no)
			{
				case 0:
					direct = 3;
					x = -30 * 0x200;
					y = 6 * 0x200;
					break;
				case 1:
					direct = 2;
					x = 30 * 0x200;
					y = 6 * 0x200;
					break;
				case 2:
					direct = 0;
					x = -30 * 0x200;
					y = -6 * 0x200;
					break;
				case 3:
					direct = 1;
					x = 30 * 0x200;
					y = -6 * 0x200;
					break;
			}

			SetNpChar(158, npc.x + x, npc.y + y, 0, 0, direct, null, 0x100);
			PlaySoundObject(39, SOUND_MODE_PLAY);
			npc.act_wait = 120;

			break;
	}

	npc.x = (Game.BossParts[0].x + Game.BossParts[npc.count1].x) / 2;
	npc.y = (Game.BossParts[0].y + Game.BossParts[npc.count1].y) / 2;

	npc.rect = ActBossChar03_02_rect[npc.ani_no];
}
private void ActBossChar03_03(StageActor npc){
	switch (npc.act_no)
	{
		case 10:
			npc.tgt_x += 1 * 0x200;

			if (npc.tgt_x > 32 * 0x200)
			{
				npc.tgt_x = 32 * 0x200;
				npc.act_no = 0;
				Game.BossParts[3].act_no = 10;
				Game.BossParts[4].act_no = 10;
				Game.BossParts[5].act_no = 10;
				Game.BossParts[6].act_no = 10;
			}

			break;

		case 20:
			npc.tgt_x -= 1 * 0x200;

			if (npc.tgt_x < 0)
			{
				npc.tgt_x = 0;
				npc.act_no = 0;
				Game.BossParts[3].act_no = 0;
				Game.BossParts[4].act_no = 0;
				Game.BossParts[5].act_no = 0;
				Game.BossParts[6].act_no = 0;
			}

			break;

		case 30:
			npc.tgt_x += 1 * 0x200;

			if (npc.tgt_x > 20 * 0x200)
			{
				npc.tgt_x = 20 * 0x200;
				npc.act_no = 0;
				Game.BossParts[7].act_no = 10;
				Game.BossParts[13].act_no = 10;
				Game.BossParts[14].act_no = 10;
				Game.BossParts[15].act_no = 10;
				Game.BossParts[16].act_no = 10;
			}

			break;

		case 40:
			npc.tgt_x -= 1 * 0x200;

			if (npc.tgt_x < 0)
			{
				npc.tgt_x = 0;
				npc.act_no = 0;
				Game.BossParts[7].act_no = 0;
				Game.BossParts[13].act_no = 0;
				Game.BossParts[14].act_no = 0;
				Game.BossParts[15].act_no = 0;
				Game.BossParts[16].act_no = 0;
			}

			break;
	}

	Frame rcLeft = new Frame(216, 96, 264, 144);
	Frame rcRight = new Frame(264, 96, 312, 144);

	if (npc.direct == 0)
	{
		npc.rect = rcLeft;
		npc.x = Game.BossParts[0].x - (24 * 0x200) - npc.tgt_x;
		npc.y = Game.BossParts[0].y;
	}
	else
	{
		npc.rect = rcRight;
		npc.x = Game.BossParts[0].x + (24 * 0x200) + npc.tgt_x;
		npc.y = Game.BossParts[0].y;
	}
}
private void ActBossChar03_04(StageActor npc){
	int xm, ym;
	int deg;

	

	switch (npc.act_no)
	{
		case 0:
			npc.bits &= ~32;
			npc.ani_no = 0;
			break;

		case 10:
			npc.act_no = 11;
			npc.act_wait = (npc.tgt_x * 10) + 40;
			npc.bits |= 32;
			goto case 11;
case 11:
			if (npc.act_wait < 16 && npc.act_wait / 2 % 2 != 0)
				npc.ani_no = 1;
			else
				npc.ani_no = 0;

			if (npc.act_wait != 0)
			{
				--npc.act_wait;
				break;
			}

			deg = GetArktan(npc.x - Game.Player.X, npc.y - Game.Player.Y);
			deg += Random(-2, 2);
			ym = GetSin(deg) * 3;
			xm = GetCos(deg) * 3;
			SetNpChar(156, npc.x, npc.y, xm, ym, 0, null, 0x100);

			PlaySoundObject(39, SOUND_MODE_PLAY);
			npc.act_wait = 40;

			break;
	}

	switch (npc.tgt_x)
	{
		case 0:
			npc.x = Game.BossParts[0].x - (22 * 0x200);
			npc.y = Game.BossParts[0].y - (16 * 0x200);
			break;
		case 1:
			npc.x = Game.BossParts[0].x + (28 * 0x200);
			npc.y = Game.BossParts[0].y - (16 * 0x200);
			break;
		case 2:
			npc.x = Game.BossParts[0].x - (15 * 0x200);
			npc.y = Game.BossParts[0].y + (14 * 0x200);
			break;
		case 3:
			npc.x = Game.BossParts[0].x + (17 * 0x200);
			npc.y = Game.BossParts[0].y + (14 * 0x200);
			break;
	}

	npc.rect = ActBossChar03_04_rect[npc.tgt_x + 4 * npc.ani_no];
}
private void ActBossChar03_face(StageActor npc){
	

	

	switch (npc.act_no)
	{
		case 0:
			Game.BossParts[0].bits &= ~32;
			npc.ani_no = 0;
			break;

		case 10:
			npc.act_no = 11;
			npc.act_wait = (npc.tgt_x * 10) + 40;
			Game.BossParts[0].bits |= 32;
			goto case 11;
case 11:
			if (Game.BossParts[0].shock!=0)
			{
				if (flash++ / 2 % 2 != 0)
					npc.ani_no = 1;
				else
					npc.ani_no = 0;
			}
			else
			{
				npc.ani_no = 0;
			}

			break;
	}

	Game.BossParts[7].x = Game.BossParts[0].x;
	Game.BossParts[7].y = Game.BossParts[0].y;

	if (Game.BossParts[0].act_no <= 10)
		npc.ani_no = 2;

	npc.rect = ActBossChar03_face_rect[npc.ani_no];
}
private void ActBossChar_MonstX(){
	int i;
	StageActor npc=Game.BossParts[0];

	switch (npc.act_no)
	{
		case 0:
			npc.life = 1;
			npc.x = -320 * 0x200;
			break;

		case 1:
			npc.life = 700;
			npc.exp = 1;
			npc.act_no = 1;
			npc.x = 2048 * 0x200;
			npc.y = 200 * 0x200;
			npc.hit_voice = 54;
			npc.hit.front = 24 * 0x200;
			npc.hit.top = 24 * 0x200;
			npc.hit.back = 24 * 0x200;
			npc.hit.bottom = 24 * 0x200;
			npc.bits = (8 | 512 | 32768);
			npc.size = 3;
			npc.code_event = 1000;
			npc.ani_no = 0;

			Game.BossParts[1].cond = 0x80;
			Game.BossParts[1].size = 3;
			Game.BossParts[1].direct = 0;
			Game.BossParts[1].view.front = 24 * 0x200;
			Game.BossParts[1].view.top = 24 * 0x200;
			Game.BossParts[1].view.back = 24 * 0x200;
			Game.BossParts[1].view.bottom = 24 * 0x200;
			Game.BossParts[1].bits = 8;

			Game.BossParts[2].CopyBoss(Game.BossParts[1]);
			Game.BossParts[2].direct = 2;

			Game.BossParts[3].cond = 0x80;
			Game.BossParts[3].life = 60;
			Game.BossParts[3].size = 3;	
			Game.BossParts[3].hit_voice = 54;
			Game.BossParts[3].destroy_voice = 71;
			Game.BossParts[3].size = 2;
			Game.BossParts[3].view.front = 8 * 0x200;
			Game.BossParts[3].view.top = 8 * 0x200;
			Game.BossParts[3].view.back = 8 * 0x200;
			Game.BossParts[3].view.bottom = 8 * 0x200;
			Game.BossParts[3].hit.front = 5 * 0x200;
			Game.BossParts[3].hit.back = 5 * 0x200;
			Game.BossParts[3].hit.top = 5 * 0x200;
			Game.BossParts[3].hit.bottom = 5 * 0x200;
			Game.BossParts[3].bits = 8;
			Game.BossParts[3].tgt_x = 0;

			Game.BossParts[4].CopyBoss(Game.BossParts[3]);
			Game.BossParts[4].tgt_x = 1;

			Game.BossParts[5].CopyBoss(Game.BossParts[3]);
			Game.BossParts[5].tgt_x = 2;
			Game.BossParts[5].life = 100;

			Game.BossParts[6].CopyBoss(Game.BossParts[3]);
			Game.BossParts[6].tgt_x = 3;
			Game.BossParts[6].life = 100;

			Game.BossParts[7].cond = 0x80;
			Game.BossParts[7].x = 2048 * 0x200;
			Game.BossParts[7].y = 200 * 0x200;
			Game.BossParts[7].view.front = 52 * 0x200;
			Game.BossParts[7].view.top = 24 * 0x200;
			Game.BossParts[7].view.back = 52 * 0x200;
			Game.BossParts[7].view.bottom = 24 * 0x200;
			Game.BossParts[7].hit_voice = 52;
			Game.BossParts[7].hit.front = 8 * 0x200;
			Game.BossParts[7].hit.top = 24 * 0x200;
			Game.BossParts[7].hit.back = 8 * 0x200;
			Game.BossParts[7].hit.bottom = 16 * 0x200;
			Game.BossParts[7].bits = 8;
			Game.BossParts[7].size = 3;
			Game.BossParts[7].ani_no = 0;

			Game.BossParts[9].cond = 0x80;
			Game.BossParts[9].act_no = 0;
			Game.BossParts[9].direct = 1;
			Game.BossParts[9].x = 1984 * 0x200;
			Game.BossParts[9].y = 144 * 0x200;
			Game.BossParts[9].view.front = 36 * 0x200;
			Game.BossParts[9].view.top = 8 * 0x200;
			Game.BossParts[9].view.back = 36 * 0x200;
			Game.BossParts[9].view.bottom = 24 * 0x200;
			Game.BossParts[9].hit_voice = 52;
			Game.BossParts[9].hit.front = 28 * 0x200;
			Game.BossParts[9].hit.top = 8 * 0x200;
			Game.BossParts[9].hit.back = 28 * 0x200;
			Game.BossParts[9].hit.bottom = 16 * 0x200;
			Game.BossParts[9].bits = (1 | 4 | 8 | 128);
			Game.BossParts[9].size = 3;

			Game.BossParts[10].CopyBoss(Game.BossParts[9]);
			Game.BossParts[10].x = 2112 * 0x200;

			Game.BossParts[11].CopyBoss(Game.BossParts[9]);
			Game.BossParts[11].direct = 3;
			Game.BossParts[11].x = 1984 * 0x200;
			Game.BossParts[11].y = 256 * 0x200;
			Game.BossParts[11].view.top = 24 * 0x200;
			Game.BossParts[11].view.bottom = 8 * 0x200;
			Game.BossParts[11].hit.top = 16 * 0x200;
			Game.BossParts[11].hit.bottom = 8 * 0x200;

			Game.BossParts[12].CopyBoss(Game.BossParts[11]);
			Game.BossParts[12].x = 2112 * 0x200;

			Game.BossParts[13].CopyBoss(Game.BossParts[9]);
			Game.BossParts[13].cond = 0x80;
			Game.BossParts[13].view.top = 16 * 0x200;
			Game.BossParts[13].view.bottom = 16 * 0x200;
			Game.BossParts[13].view.front = 30 * 0x200;
			Game.BossParts[13].view.back = 42 * 0x200;
			Game.BossParts[13].count1 = 9;
			Game.BossParts[13].ani_no = 0;
			Game.BossParts[13].bits = 8;

			Game.BossParts[14].CopyBoss(Game.BossParts[13]);
			Game.BossParts[14].view.front = 42 * 0x200;
			Game.BossParts[14].view.back = 30 * 0x200;
			Game.BossParts[14].count1 = 10;
			Game.BossParts[14].ani_no = 1;
			Game.BossParts[14].bits = 8;

			Game.BossParts[15].CopyBoss(Game.BossParts[13]);
			Game.BossParts[15].view.top = 16 * 0x200;
			Game.BossParts[15].view.bottom = 16 * 0x200;
			Game.BossParts[15].count1 = 11;
			Game.BossParts[15].ani_no = 2;
			Game.BossParts[15].bits = 8;

			Game.BossParts[16].CopyBoss(Game.BossParts[15]);
			Game.BossParts[16].view.front = 42 * 0x200;
			Game.BossParts[16].view.back = 30 * 0x200;
			Game.BossParts[16].count1 = 12;
			Game.BossParts[16].ani_no = 3;
			Game.BossParts[16].bits = 8;

			npc.act_no = 2;
			break;

		case 10:
			npc.act_no = 11;
			npc.act_wait = 0;
			npc.count1 = 0;
			goto case 11;
case 11:
			++npc.act_wait;

			if (npc.act_wait > 100)
			{
				npc.act_wait = 0;

				if (npc.x > Game.Player.X)
					npc.act_no = 100;
				else
					npc.act_no = 200;
			}

			break;

		case 100:
			npc.act_wait = 0;
			npc.act_no = 101;
			++npc.count1;
			goto case 101;
case 101:
			++npc.act_wait;

			if (npc.act_wait == 4)
				Game.BossParts[9].act_no = 100;
			if (npc.act_wait == 8)
				Game.BossParts[10].act_no = 100;
			if (npc.act_wait == 10)
				Game.BossParts[11].act_no = 100;
			if (npc.act_wait == 12)
				Game.BossParts[12].act_no = 100;

			if (npc.act_wait > 120 && npc.count1 > 2)
				npc.act_no = 300;
			if (npc.act_wait > 121 && Game.Player.X > npc.x)
				npc.act_no = 200;

			break;

		case 200:
			npc.act_wait = 0;
			npc.act_no = 201;
			++npc.count1;
			goto case 201;
case 201:
			++npc.act_wait;

			if (npc.act_wait == 4)
				Game.BossParts[9].act_no = 200;
			if (npc.act_wait == 8)
				Game.BossParts[10].act_no = 200;
			if (npc.act_wait == 10)
				Game.BossParts[11].act_no = 200;
			if (npc.act_wait == 12)
				Game.BossParts[12].act_no = 200;

			if (npc.act_wait > 120 && npc.count1 > 2)
				npc.act_no = 400;
			if (npc.act_wait > 121 && Game.Player.X < npc.x)
				npc.act_no = 100;

			break;

		case 300:
			npc.act_wait = 0;
			npc.act_no = 301;
			goto case 301;
case 301:
			++npc.act_wait;

			if (npc.act_wait == 4)
				Game.BossParts[9].act_no = 300;
			if (npc.act_wait == 8)
				Game.BossParts[10].act_no = 300;
			if (npc.act_wait == 10)
				Game.BossParts[11].act_no = 300;
			if (npc.act_wait == 12)
				Game.BossParts[12].act_no = 300;

			if (npc.act_wait > 50)
			{
				if (Game.BossParts[3].cond == 0 && Game.BossParts[4].cond == 0 && Game.BossParts[5].cond == 0 && Game.BossParts[6].cond == 0)
					npc.act_no = 600;
				else
					npc.act_no = 500;
			}

			break;

		case 400:
			npc.act_wait = 0;
			npc.act_no = 401;
			goto case 401;
case 401:
			++npc.act_wait;

			if (npc.act_wait == 4)
				Game.BossParts[9].act_no = 400;
			if (npc.act_wait == 8)
				Game.BossParts[10].act_no = 400;
			if (npc.act_wait == 10)
				Game.BossParts[11].act_no = 400;
			if (npc.act_wait == 12)
				Game.BossParts[12].act_no = 400;

			if (npc.act_wait > 50)
			{
				if (Game.BossParts[3].cond == 0 && Game.BossParts[4].cond == 0 && Game.BossParts[5].cond == 0 && Game.BossParts[6].cond == 0)
					npc.act_no = 600;
				else
					npc.act_no = 500;
			}

			break;

		case 500:
			npc.act_no = 501;
			npc.act_wait = 0;
			Game.BossParts[1].act_no = 10;
			Game.BossParts[2].act_no = 10;
			goto case 501;
case 501:
			++npc.act_wait;

			if (npc.act_wait > 300)
			{
				npc.act_no = 502;
				npc.act_wait = 0;
			}

			if (Game.BossParts[3].cond == 0 && Game.BossParts[4].cond == 0 && Game.BossParts[5].cond == 0 && Game.BossParts[6].cond == 0)
			{
				npc.act_no = 502;
				npc.act_wait = 0;
			}

			break;

		case 502:
			npc.act_no = 503;
			npc.act_wait = 0;
			npc.count1 = 0;
			Game.BossParts[1].act_no = 20;
			Game.BossParts[2].act_no = 20;
			goto case 503;
case 503:	
			++npc.act_wait;

			if (npc.act_wait > 50)
			{
				if (npc.x > Game.Player.X)
					npc.act_no = 100;
				else
					npc.act_no = 200;
			}

			break;

		case 600:
			npc.act_no = 601;
			npc.act_wait = 0;
			npc.count2 = npc.life;
			Game.BossParts[1].act_no = 30;
			Game.BossParts[2].act_no = 30;
			goto case 601;
case 601:
			++npc.act_wait;

			if (npc.life < npc.count2 - 200 || npc.act_wait > 300)
			{
				npc.act_no = 602;
				npc.act_wait = 0;
			}

			break;

		case 602:
			npc.act_no = 603;
			npc.act_wait = 0;
			npc.count1 = 0;
			Game.BossParts[1].act_no = 40;
			Game.BossParts[2].act_no = 40;
			goto case 603;
case 603:	
			++npc.act_wait;

			if (npc.act_wait > 50)
			{
				if (npc.x > Game.Player.X)
					npc.act_no = 100;
				else
					npc.act_no = 200;
			}

			break;

		case 1000:
			SetQuake(2);

			if (++npc.act_wait % 8 == 0)
				PlaySoundObject(52, SOUND_MODE_PLAY);

			SetDestroyNpChar(npc.x + (Random(-72, 72) * 0x200), npc.y + (Random(-64, 64) * 0x200), 1, 1);

			if (npc.act_wait > 100)
			{
				npc.act_wait = 0;
				npc.act_no = 1001;
				SetFlash(npc.x, npc.y, 0);
				PlaySoundObject(35, SOUND_MODE_PLAY);
			}

			break;

		case 1001:
			SetQuake(40);

			++npc.act_wait;

			if (npc.act_wait > 50)
			{
				for (i = 0; i < 20; ++i)
					Game.BossParts[i].cond = 0;

				DeleteNpCharCode(158, true);
				SetNpChar(159, npc.x, npc.y - (24 * 0x200), 0, 0, 0, null, 0);
			}

			break;
	}

	ActBossChar03_01(Game.BossParts[9]);
	ActBossChar03_01(Game.BossParts[10]);
	ActBossChar03_01(Game.BossParts[11]);
	ActBossChar03_01(Game.BossParts[12]);

	npc.x += (((Game.BossParts[11].x + Game.BossParts[10].x + Game.BossParts[9].x + Game.BossParts[12].x) / 4) - npc.x) / 0x10;

	ActBossChar03_face(Game.BossParts[7]);

	ActBossChar03_02(Game.BossParts[13]);
	ActBossChar03_02(Game.BossParts[14]);
	ActBossChar03_02(Game.BossParts[15]);
	ActBossChar03_02(Game.BossParts[16]);

	ActBossChar03_03(Game.BossParts[1]);
	ActBossChar03_03(Game.BossParts[2]);

	if (Game.BossParts[3].cond != 0)
		ActBossChar03_04(Game.BossParts[3]);
	if (Game.BossParts[4].cond != 0)
		ActBossChar03_04(Game.BossParts[4]);
	if (Game.BossParts[5].cond != 0)
		ActBossChar03_04(Game.BossParts[5]);
	if (Game.BossParts[6].cond != 0)
		ActBossChar03_04(Game.BossParts[6]);

	if (npc.life == 0 && npc.act_no < 1000)
	{
		npc.act_no = 1000;
		npc.act_wait = 0;
		npc.shock = 150;
		Game.BossParts[9].act_no = 300;
		Game.BossParts[10].act_no = 300;
		Game.BossParts[11].act_no = 300;
		Game.BossParts[12].act_no = 300;
	}
}
private void ActBossChar_Core_Face(StageActor npc){
	

	switch (npc.act_no)
	{
		case 10:
			npc.act_no = 11;
			npc.ani_no = 2;
			npc.bits = 8;
			npc.view.front = 36 * 0x200;
			npc.view.top = 56 * 0x200;
			goto case 11;
case 11:
			npc.x = Game.BossParts[0].x - (36 * 0x200);
			npc.y = Game.BossParts[0].y;
			break;

		case 50:
			npc.act_no = 51;
			npc.act_wait = 112;
			goto case 51;
case 51:
			--npc.act_wait;

			if (npc.act_wait == 0)
			{
				npc.act_no = 100;
				npc.ani_no = 3;
			}

			npc.x = Game.BossParts[0].x - (36 * 0x200);
			npc.y = Game.BossParts[0].y;
			break;

		case 100:
			npc.ani_no = 3;
			break;
	}

	npc.rect = ActBossChar_Core_Face_rect[npc.ani_no];

	if (npc.act_no == 51)
		npc.rect.bottom = npc.rect.top + npc.act_wait;
}
private void ActBossChar_Core_Tail(StageActor npc){
	

	switch (npc.act_no)
	{
		case 10:
			npc.act_no = 11;
			npc.ani_no = 0;
			npc.bits = 8;
			npc.view.front = 44 * 0x200;
			npc.view.top = 56 * 0x200;
			goto case 11;
case 11:
			npc.x = Game.BossParts[0].x + (44 * 0x200);
			npc.y = Game.BossParts[0].y;
			break;

		case 50:
			npc.act_no = 51;
			npc.act_wait = 112;
			goto case 51;
case 51:
			--npc.act_wait;

			if (npc.act_wait == 0)
			{
				npc.act_no = 100;
				npc.ani_no = 2;
			}

			npc.x = Game.BossParts[0].x + (44 * 0x200);
			npc.y = Game.BossParts[0].y;
			break;

		case 100:
			npc.ani_no = 2;
			break;
	}

	npc.rect = ActBossChar_Core_Tail_rect[npc.ani_no];

	if (npc.act_no == 51)
		npc.rect.bottom = npc.rect.top + npc.act_wait;
}
private void ActBossChar_Core_Mini(StageActor npc){
	

	int xm, ym;
	int deg;

	npc.life = 1000;

	switch (npc.act_no)
	{
		case 10:
			npc.ani_no = 2;
			npc.bits &= ~32;
			break;

		case 100:
			npc.act_no = 101;
			npc.ani_no = 2;
			npc.act_wait = 0;
			npc.tgt_x = Game.BossParts[0].x + (Random(-0x80, 0x20) * 0x200);
			npc.tgt_y = Game.BossParts[0].y + (Random(-0x40, 0x40) * 0x200);
			npc.bits |= 32;
			goto case 101;
case 101:
			npc.x += (npc.tgt_x - npc.x) / 0x10;
			npc.y += (npc.tgt_y - npc.y) / 0x10;

			++npc.act_wait;

			if (npc.act_wait > 50)
				npc.ani_no = 0;

			break;

		case 120:
			npc.act_no = 121;
			npc.act_wait = 0;
			goto case 121;
case 121:
			++npc.act_wait;

			if (npc.act_wait / 2 % 2 != 0)
				npc.ani_no = 0;
			else
				npc.ani_no = 1;

			if (npc.act_wait > 20)
				npc.act_no = 130;

			break;

		case 130:
			npc.act_no = 131;
			npc.ani_no = 2;
			npc.act_wait = 0;
			npc.tgt_x = npc.x + (Random(24, 48) * 0x200);
			npc.tgt_y = npc.y + (Random(-4, 4) * 0x200);
			goto case 131;
case 131:
			npc.x += (npc.tgt_x - npc.x) / 0x10;
			npc.y += (npc.tgt_y - npc.y) / 0x10;

			++npc.act_wait;

			if (npc.act_wait > 50)
			{
				npc.act_no = 140;
				npc.ani_no = 0;
			}

			if (npc.act_wait == 1 || npc.act_wait == 3)
			{
				deg = GetArktan(npc.x - Game.Player.X, npc.y - Game.Player.Y);
				deg += Random(-2, 2);
				ym = GetSin(deg) * 2;
				xm = GetCos(deg) * 2;
				SetNpChar(178, npc.x, npc.y, xm, ym, 0, null, 0x100);
				PlaySoundObject(39, SOUND_MODE_PLAY);
			}

			break;

		case 140:
			npc.x += (npc.tgt_x - npc.x) / 0x10;
			npc.y += (npc.tgt_y - npc.y) / 0x10;
			break;

		case 200:
			npc.act_no = 201;
			npc.ani_no = 2;
			npc.xm = 0;
			npc.ym = 0;
			goto case 201;
case 201:
			npc.xm += 0x20;
			npc.x += npc.xm;

			if (npc.x > (Game.Map.Data.Width * 0x200 * 0x10) + (2 * 0x200 * 0x10))
				npc.cond = 0;

			break;
	}

	if (npc.shock != 0)
		npc.tgt_x += 2 * 0x200;

	npc.rect = ActBossChar_Core_Mini_rect[npc.ani_no];
}
private void ActBossChar_Core_Hit(StageActor npc){
	switch (npc.count1)
	{
		case 0:
			npc.x = Game.BossParts[0].x;
			npc.y = Game.BossParts[0].y - (32 * 0x200);
			break;

		case 1:
			npc.x = Game.BossParts[0].x + (28 * 0x200);
			npc.y = Game.BossParts[0].y;
			break;

		case 2:
			npc.x = Game.BossParts[0].x + (4 * 0x200);
			npc.y = Game.BossParts[0].y + (32 * 0x200);
			break;

		case 3:
			npc.x = Game.BossParts[0].x - (28 * 0x200);
			npc.y = Game.BossParts[0].y + (4 * 0x200);
			break;
	}
}
private void ActBossChar_Core(){
	StageActor npc=Game.BossParts[0];

	
	bool bShock = false;
	int i;
	int deg;
	int xm, ym;

	switch (npc.act_no)
	{
		case 0:
			npc.act_no = 10;
			npc.exp = 1;
			npc.cond = 0x80;
			npc.bits = (4 | 8 | 32768);
			npc.life = 650;
			npc.hit_voice = 114;
			npc.x = 77 * 0x10 * 0x200;
			npc.y = 14 * 0x10 * 0x200;
			npc.xm = 0;
			npc.ym = 0;
			npc.code_event = 1000;
			npc.bits |= 512;

			Game.BossParts[4].cond = 0x80;
			Game.BossParts[4].act_no = 10;

			Game.BossParts[5].cond = 0x80;
			Game.BossParts[5].act_no = 10;

			Game.BossParts[8].cond = 0x80;
			Game.BossParts[8].bits = (4 | 8);
			Game.BossParts[8].view.front = 0;
			Game.BossParts[8].view.top = 0;
			Game.BossParts[8].hit.back = 40 * 0x200;
			Game.BossParts[8].hit.top = 16 * 0x200;
			Game.BossParts[8].hit.bottom = 16 * 0x200;
			Game.BossParts[8].count1 = 0;

			Game.BossParts[9].CopyBoss(Game.BossParts[8]);
			Game.BossParts[9].hit.back = 36 * 0x200;
			Game.BossParts[9].hit.top = 24 * 0x200;
			Game.BossParts[9].hit.bottom = 24 * 0x200;
			Game.BossParts[9].count1 = 1;

			Game.BossParts[10].CopyBoss(Game.BossParts[8]);
			Game.BossParts[10].hit.back = 44 * 0x200;
			Game.BossParts[10].hit.top = 8 * 0x200;
			Game.BossParts[10].hit.bottom = 8 * 0x200;
			Game.BossParts[10].count1 = 2;

			Game.BossParts[11].CopyBoss(Game.BossParts[8]);
			Game.BossParts[11].cond |= 0x10;
			Game.BossParts[11].hit.back = 20 * 0x200;
			Game.BossParts[11].hit.top = 20 * 0x200;
			Game.BossParts[11].hit.bottom = 20 * 0x200;
			Game.BossParts[11].count1 = 3;

			Game.BossParts[1].cond = 0x80;
			Game.BossParts[1].act_no = 10;
			Game.BossParts[1].bits = (4 | 8 | 32);
			Game.BossParts[1].life = 1000;
			Game.BossParts[1].hit_voice = 54;
			Game.BossParts[1].hit.back = 24 * 0x200;
			Game.BossParts[1].hit.top = 16 * 0x200;
			Game.BossParts[1].hit.bottom = 16 * 0x200;
			Game.BossParts[1].view.front = 32 * 0x200;
			Game.BossParts[1].view.top = 20 * 0x200;
			Game.BossParts[1].x = npc.x - (8 * 0x200);
			Game.BossParts[1].y = npc.y - (64 * 0x200);

			Game.BossParts[2].CopyBoss(Game.BossParts[1]);
			Game.BossParts[2].x = npc.x + (16 * 0x200);
			Game.BossParts[2].y = npc.y;

			Game.BossParts[3].CopyBoss(Game.BossParts[1]);
			Game.BossParts[3].x = npc.x - (8 * 0x200);
			Game.BossParts[3].y = npc.y + (64 * 0x200);

			Game.BossParts[6].CopyBoss(Game.BossParts[1]);
			Game.BossParts[6].x = npc.x - (48 * 0x200);
			Game.BossParts[6].y = npc.y - (32 * 0x200);

			Game.BossParts[7].CopyBoss(Game.BossParts[1]);
			Game.BossParts[7].x = npc.x - (48 * 0x200);
			Game.BossParts[7].y = npc.y + (32 * 0x200);
			break;

		case 200:
			npc.act_no = 201;
			npc.act_wait = 0;
			Game.BossParts[11].bits &= ~32;
			gSuperYpos = 0;
			CutNoise();
			goto case 201;
case 201:
			npc.tgt_x = Game.Player.X;
			npc.tgt_y = Game.Player.Y;

			++npc.act_wait;

			if (npc.act_wait > 400)
			{
				++npc.count1;
				PlaySoundObject(115, SOUND_MODE_PLAY);

				if (npc.count1 > 3)
				{
					npc.count1 = 0;
					npc.act_no = 220;
					Game.BossParts[4].ani_no = 0;
					Game.BossParts[5].ani_no = 0;
					bShock = true;
				}
				else
				{
					npc.act_no = 210;
					Game.BossParts[4].ani_no = 0;
					Game.BossParts[5].ani_no = 0;
					bShock = true;
				}
			}

			break;

		case 210:
			npc.act_no = 211;
			npc.act_wait = 0;
			npc.count2 = npc.life;
			Game.BossParts[11].bits |= 32;
			goto case 211;
case 211:
			npc.tgt_x = Game.Player.X;
			npc.tgt_y = Game.Player.Y;

			if (npc.shock != 0)
			{
				if (++flash / 2 % 2 != 0)
				{
					Game.BossParts[4].ani_no = 0;
					Game.BossParts[5].ani_no = 0;
				}
				else
				{
					Game.BossParts[4].ani_no = 1;
					Game.BossParts[5].ani_no = 1;
				}
			}
			else
			{
				Game.BossParts[4].ani_no = 0;
				Game.BossParts[5].ani_no = 0;
			}

			++npc.act_wait;

			if (npc.act_wait % 100 == 1)
			{
				gCurlyShoot_wait = Random(80, 100);
				gCurlyShoot_x = Game.BossParts[11].x;
				gCurlyShoot_y = Game.BossParts[11].y;
			}

			if (npc.act_wait < 200 && npc.act_wait % 20 == 1)
				SetNpChar(179, npc.x + (Random(-48, -16) * 0x200), npc.y + (Random(-64, 64) * 0x200), 0, 0, 0, null, 0x100);

			if (npc.act_wait > 400 || npc.life < npc.count2 - 200)
			{
				npc.act_no = 200;
				Game.BossParts[4].ani_no = 2;
				Game.BossParts[5].ani_no = 0;
				bShock = true;
			}

			break;

		case 220:
			npc.act_no = 221;
			npc.act_wait = 0;
			gSuperYpos = 1;
			Game.BossParts[11].bits |= 32;
			SetQuake(100);
			SetNoise(1, 1000);
			goto case 221;
case 221:
			++npc.act_wait;
			SetNpChar(199, Game.Player.X + (Random(-50, 150) * 0x200 * 2), Game.Player.Y + (Random(-160, 160) * 0x200), 0, 0, 0, null, 0x100);
			Game.Player.VX -= 0x20;
			Game.WindPush=true;

			if (npc.shock != 0)
			{
				if (++flash / 2 % 2 != 0)
				{
					Game.BossParts[4].ani_no = 0;
					Game.BossParts[5].ani_no = 0;
				}
				else
				{
					Game.BossParts[4].ani_no = 1;
					Game.BossParts[5].ani_no = 1;
				}
			}
			else
			{
				Game.BossParts[4].ani_no = 0;
				Game.BossParts[5].ani_no = 0;
			}

			if (npc.act_wait == 300 || npc.act_wait == 350 || npc.act_wait == 400)
			{
				deg = GetArktan(npc.x - Game.Player.X, npc.y - Game.Player.Y);
				ym = GetSin(deg) * 3;
				xm = GetCos(deg) * 3;
				SetNpChar(218, npc.x - (40 * 0x200), npc.y, xm, ym, 0, null, 0x100);
				PlaySoundObject(101, SOUND_MODE_PLAY);
			}

			if (npc.act_wait > 400)
			{
				npc.act_no = 200;
				Game.BossParts[4].ani_no = 2;
				Game.BossParts[5].ani_no = 0;
				bShock = true;
			}

			break;

		case 500:
			CutNoise();

			npc.act_no = 501;
			npc.act_wait = 0;
			npc.xm = 0;
			npc.ym = 0;
			Game.BossParts[4].ani_no = 2;
			Game.BossParts[5].ani_no = 0;
			Game.BossParts[1].act_no = 200;
			Game.BossParts[2].act_no = 200;
			Game.BossParts[3].act_no = 200;
			Game.BossParts[6].act_no = 200;
			Game.BossParts[7].act_no = 200;

			SetQuake(20);

			for (i = 0; i < 0x20; ++i)
				SetNpChar(4, npc.x + (Random(-128, 128) * 0x200), npc.y + (Random(-64, 64) * 0x200), Random(-128, 128) * 0x200, Random(-128, 128) * 0x200, 0, null, 0x100);

			for (i = 0; i < 12; ++i)
				Game.BossParts[i].bits &= ~(4 | 32);

			goto case 501;
case 501:
			++npc.act_wait;

			if (npc.act_wait % 16 != 0)
				SetNpChar(4, npc.x + (Random(-64, 64) * 0x200), npc.y + (Random(-32, 32) * 0x200), Random(-128, 128) * 0x200, Random(-128, 128) * 0x200, 0, null, 0x100);

			if (npc.act_wait / 2 % 2 != 0)
				npc.x -= 0x200;
			else
				npc.x += 0x200;

			if (npc.x < 63 * 0x10 * 0x200)
				npc.x += 0x80;
			else
				npc.x -= 0x80;

			if (npc.y < 11 * 0x10 * 0x200)
				npc.y += 0x80;
			else
				npc.y -= 0x80;

			break;

		case 600:
			npc.act_no = 601;
			Game.BossParts[4].act_no = 50;
			Game.BossParts[5].act_no = 50;
			Game.BossParts[8].bits &= ~4;
			Game.BossParts[9].bits &= ~4;
			Game.BossParts[10].bits &= ~4;
			Game.BossParts[11].bits &= ~4;
			goto case 601;
case 601:
			++npc.act_wait;

			if (npc.act_wait / 2 % 2 != 0)
				npc.x -= 4 * 0x200;
			else
				npc.x += 4 * 0x200;

			break;
	}

	if (bShock)
	{
		SetQuake(20);

		Game.BossParts[1].act_no = 100;
		Game.BossParts[2].act_no = 100;
		Game.BossParts[3].act_no = 100;
		Game.BossParts[6].act_no = 100;
		Game.BossParts[7].act_no = 100;

		PlaySoundObject(26, SOUND_MODE_PLAY);

		for (i = 0; i < 8; ++i)
			SetNpChar(4, Game.BossParts[4].x + (Random(-32, 16) * 0x200), Game.BossParts[4].y, Random(-0x200, 0x200), Random(-0x100, 0x100), 0, null, 0x100);
	}

	if (npc.act_no >= 200 && npc.act_no < 300)
	{
		switch (npc.act_wait)
		{
			case 80:
				Game.BossParts[1].act_no = 120;
				break;
			case 110:
				Game.BossParts[2].act_no = 120;
				break;
			case 140:
				Game.BossParts[3].act_no = 120;
				break;
			case 170:
				Game.BossParts[6].act_no = 120;
				break;
			case 200:
				Game.BossParts[7].act_no = 120;
				break;
		}

		if (npc.x < npc.tgt_x + (10 * 0x10 * 0x200))
			npc.xm += 4;
		if (npc.x > npc.tgt_x + (10 * 0x10 * 0x200))
			npc.xm -= 4;

		if (npc.y < npc.tgt_y)
			npc.ym += 4;
		if (npc.y > npc.tgt_y)
			npc.ym -= 4;
	}

	if (npc.xm > 0x80)
		npc.xm = 0x80;
	if (npc.xm < -0x80)
		npc.xm = -0x80;

	if (npc.ym > 0x80)
		npc.ym = 0x80;
	if (npc.ym < -0x80)
		npc.ym = -0x80;

	npc.x += npc.xm;
	npc.y += npc.ym;

	ActBossChar_Core_Face(Game.BossParts[4]);

	ActBossChar_Core_Tail(Game.BossParts[5]);

	ActBossChar_Core_Mini(Game.BossParts[1]);
	ActBossChar_Core_Mini(Game.BossParts[2]);
	ActBossChar_Core_Mini(Game.BossParts[3]);
	ActBossChar_Core_Mini(Game.BossParts[6]);
	ActBossChar_Core_Mini(Game.BossParts[7]);

	ActBossChar_Core_Hit(Game.BossParts[8]);
	ActBossChar_Core_Hit(Game.BossParts[9]);
	ActBossChar_Core_Hit(Game.BossParts[10]);
	ActBossChar_Core_Hit(Game.BossParts[11]);
}
private void ActBossChar_Ironhead(){
	int i;
	StageActor npc=Game.BossParts[0];
	

	switch (npc.act_no)
	{
		case 0:
			npc.cond = 0x80;
			npc.exp = 1;
			npc.direct = 2;
			npc.act_no = 100;
			npc.x = 160 * 0x200;
			npc.y = 128 * 0x200;
			npc.view.front = 40 * 0x200;
			npc.view.top = 12 * 0x200;
			npc.view.back = 24 * 0x200;
			npc.view.bottom = 12 * 0x200;
			npc.hit_voice = 54;
			npc.hit.front = 16 * 0x200;
			npc.hit.top = 10 * 0x200;
			npc.hit.back = 16 * 0x200;
			npc.hit.bottom = 10 * 0x200;
			npc.bits = (8 | 32 | 512 | 32768);
			npc.size = 3;
			npc.damage = 10;
			npc.code_event = 1000;
			npc.life = 400;
			break;

		case 100:
			npc.act_no = 101;
			npc.bits &= ~32;
			npc.act_wait = 0;
			goto case 101;
case 101:
			++npc.act_wait;

			if (npc.act_wait > 50)
			{
				npc.act_no = 250;
				npc.act_wait = 0;
			}

			if (npc.act_wait % 4 == 0)
				SetNpChar(197, Random(15, 18) * (16 * 0x200), Random(2, 13) * (16 * 0x200), 0, 0, 0, null, 0x100);

			break;

		case 250:
			npc.act_no = 251;

			if (npc.direct == 2)
			{
				npc.x = 240 * 0x200;
				npc.y = Game.Player.Y;
			}
			else
			{
				npc.x = 720 * 0x200;
				npc.y = Random(2, 13) * (16 * 0x200);
			}

			npc.tgt_x = npc.x;
			npc.tgt_y = npc.y;

			npc.ym = Random(-0x200, 0x200);
			npc.xm = Random(-0x200, 0x200);

			npc.bits |= 32;
			goto case 251;
case 251:
			if (npc.direct == 2)
			{
				npc.tgt_x += 2 * 0x200;
			}
			else
			{
				npc.tgt_x -= 1 * 0x200;

				if (npc.tgt_y < Game.Player.Y)
					npc.tgt_y += 1 * 0x200;
				else
					npc.tgt_y -= 1 * 0x200;
			}

			if (npc.x < npc.tgt_x)
				npc.xm += 8;
			else
				npc.xm -= 8;

			if (npc.y < npc.tgt_y)
				npc.ym += 8;
			else
				npc.ym -= 8;

			if (npc.ym > 0x200)
				npc.ym = 0x200;
			if (npc.ym < -0x200)
				npc.ym = -0x200;

			npc.x += npc.xm;
			npc.y += npc.ym;

			if (npc.direct == 2)
			{
				if (npc.x > 720 * 0x200)
				{
					npc.direct = 0;
					npc.act_no = 100;
				}
			}
			else
			{
				if (npc.x < 272 * 0x200)
				{
					npc.direct = 2;
					npc.act_no = 100;
				}
			}

			if (npc.direct == 0)
			{
				++npc.act_wait;

				if (npc.act_wait == 300 || npc.act_wait == 310 || npc.act_wait == 320)
				{
					PlaySoundObject(39, SOUND_MODE_PLAY);
					SetNpChar(198, npc.x + (10 * 0x200), npc.y + (1 * 0x200), Random(-3, 0) * 0x200, Random(-3, 3) * 0x200, 2, null, 0x100);
				}
			}

			++npc.ani_wait;

			if (npc.ani_wait > 2)
			{
				npc.ani_wait = 0;
				++npc.ani_no;
			}

			if (npc.ani_no > 7)
				npc.ani_no = 0;

			break;

		case 1000:
			npc.bits &= ~32;
			npc.ani_no = 8;
			npc.damage = 0;
			npc.act_no = 1001;
			npc.tgt_x = npc.x;
			npc.tgt_y = npc.y;
			SetQuake(20);

			for (i = 0; i < 0x20; ++i)
				SetNpChar(4, npc.x + (Random(-128, 128) * 0x200), npc.y + (Random(-64, 64) * 0x200), Random(-128, 128) * 0x200, Random(-128, 128) * 0x200, 0, null, 0x100);

			DeleteNpCharCode(197, true);
			DeleteNpCharCode(271, true);
			DeleteNpCharCode(272, true);
			goto case 1001;
case 1001:
			npc.tgt_x -= 1 * 0x200;

			npc.x = npc.tgt_x + (Random(-1, 1) * 0x200);
			npc.y = npc.tgt_y + (Random(-1, 1) * 0x200);

			if (++npc.act_wait % 4 == 0)
				SetNpChar(4, npc.x + (Random(-128, 128) * 0x200), npc.y + (Random(-64, 64) * 0x200), Random(-128, 128) * 0x200, Random(-128, 128) * 0x200, 0, null, 0x100);

			break;
	}

	

	

	if (npc.shock != 0)
	{
		if (++flash / 2 % 2 != 0)
			npc.rect = ActBossChar_Ironhead_rc[npc.ani_no];
		else
			npc.rect = ActBossChar_Ironhead_rcDamage[npc.ani_no];
	}
	else
	{
		npc.rect = ActBossChar_Ironhead_rc[npc.ani_no];
	}
}
private void ActBossCharT_DragonBody(StageActor npc){
	int deg;

	

	

	switch (npc.act_no)
	{
		case 0:
			deg = ((npc.pNpc.count1 / 4) + npc.count1) % 0x100;
			npc.act_no = 10;
			npc.x += npc.pNpc.x + (GetCos(deg) * npc.pNpc.tgt_x);
			npc.y += npc.pNpc.y + (GetSin(deg) * npc.pNpc.tgt_y);
			goto case 10;
case 10:
			if (npc.x > Game.Player.X)
				npc.direct = 0;
			else
				npc.direct = 2;

			break;

		case 100:
			deg = ((npc.pNpc.count1 / 4) + npc.count1) % 0x100;
			npc.tgt_x = npc.pNpc.x + (GetCos(deg) * npc.pNpc.tgt_x);
			npc.tgt_y = npc.pNpc.y + (GetSin(deg) * npc.pNpc.tgt_y);

			npc.x += (npc.tgt_x - npc.x) / 8;
			npc.y += (npc.tgt_y - npc.y) / 8;

			if (npc.x > Game.Player.X)
				npc.direct = 0;
			else
				npc.direct = 2;

			break;

		case 1000:
			npc.act_no = 1001;
			npc.bits &= ~32;
			goto case 1001;
case 1001:
			deg = ((npc.pNpc.count1 / 4) + npc.count1) % 0x100;
			npc.tgt_x = npc.pNpc.x + (GetCos(deg) * npc.pNpc.tgt_x);
			npc.tgt_y = npc.pNpc.y + (GetSin(deg) * npc.pNpc.tgt_y);

			npc.x += (npc.tgt_x - npc.x) / 8;
			npc.y += (npc.tgt_y - npc.y) / 8;

			if (npc.x > npc.pNpc.x)
				npc.direct = 0;
			else
				npc.direct = 2;

			break;
	}

	if (++npc.ani_wait > 2)
	{
		npc.ani_wait = 0;
		++npc.ani_no;
	}

	if (npc.ani_no > 2)
		npc.ani_no = 0;

	if (npc.direct == 0)
		npc.rect = ActBossCharT_DragonBody_rcLeft[npc.ani_no];
	else
		npc.rect = ActBossCharT_DragonBody_rcRight[npc.ani_no];
}
private void ActBossCharT_DragonHead(StageActor npc){
	int deg;
	int xm, ym;

	

	

	switch (npc.act_no)
	{
		case 0:
			npc.act_no = 1;
			break;

		case 100:
			npc.act_no = 200;
			goto case 200;
case 200:
			npc.bits &= ~32;
			npc.ani_no = 0;
			npc.hit.front = 16 * 0x200;
			npc.act_no = 201;
			npc.count1 = Random(100, 200);
			goto case 201;
case 201:
			if (npc.count1 != 0)
			{
				--npc.count1;
			}
			else
			{
				npc.act_no = 210;
				npc.act_wait = 0;
				npc.count2 = 0;
			}

			break;

		case 210:
			++npc.act_wait;

			if (npc.act_wait == 3)
				npc.ani_no = 1;

			if (npc.act_wait == 6)
			{
				npc.ani_no = 2;
				npc.hit.front = 8 * 0x200;
				npc.bits |= 32;
				npc.count2 = 0;
			}

			if (npc.act_wait > 150)
			{
				npc.act_no = 220;
				npc.act_wait = 0;
			}

			if (npc.shock != 0)
				++npc.count2;

			if (npc.count2 > 10)
			{
				PlaySoundObject(51, SOUND_MODE_PLAY);
				SetDestroyNpChar(npc.x, npc.y, npc.view.back, 4);
				npc.act_no = 300;
				npc.act_wait = 0;
				npc.ani_no = 3;
				npc.hit.front = 16 * 0x200;
			}

			break;

		case 220:
			++npc.act_wait;

			if (npc.act_wait % 8 == 1)
			{
				deg = GetArktan(npc.x - Game.Player.X, npc.y - Game.Player.Y);
				deg += Random(-6, 6);
				ym = GetSin(deg);
				xm = GetCos(deg);

				if (npc.direct == 0)
					SetNpChar(202, npc.x - (8 * 0x200), npc.y, xm, ym, 0, null, 0x100);
				else
					SetNpChar(202, npc.x + (8 * 0x200), npc.y, xm, ym, 0, null, 0x100);

				PlaySoundObject(33, SOUND_MODE_PLAY);
			}

			if (npc.act_wait > 50)
				npc.act_no = 200;

			break;

		case 300:
			++npc.act_wait;

			if (npc.act_wait > 100)
				npc.act_no = 200;

			break;

		case 400:
			npc.act_no = 401;
			npc.act_wait = 0;
			npc.ani_no = 0;
			npc.hit.front = 16 * 0x200;
			npc.bits &= ~32;
			goto case 401;
case 401:
			++npc.act_wait;

			if (npc.act_wait == 3)
				npc.ani_no = 1;

			if (npc.act_wait == 6)
			{
				npc.ani_no = 2;
				npc.hit.front = 8 * 0x200;
				npc.bits |= 32;
				npc.count2 = 0;
			}

			if (npc.act_wait > 20 && npc.act_wait % 32 == 1)
			{
				deg = GetArktan(npc.x - Game.Player.X, npc.y - Game.Player.Y);
				deg += Random(-6, 6);
				ym = GetSin(deg);
				xm = GetCos(deg);

				if (npc.direct == 0)
					SetNpChar(202, npc.x - (8 * 0x200), npc.y, xm, ym, 0, null, 0x100);
				else
					SetNpChar(202, npc.x + (8 * 0x200), npc.y, xm, ym, 0, null, 0x100);

				PlaySoundObject(33, SOUND_MODE_PLAY);
			}

			break;

		case 1000:
			npc.bits &= ~32;
			npc.ani_no = 3;
			break;
	}

	npc.direct = npc.pNpc.direct;

	if (npc.direct == 0)
		npc.x = npc.pNpc.x - (4 * 0x200);
	else
		npc.x = npc.pNpc.x + (4 * 0x200);

	npc.y = npc.pNpc.y - (8 * 0x200);

	if (npc.direct == 0)
		npc.rect = ActBossCharT_DragonHead_rcLeft[npc.ani_no];
	else
		npc.rect = ActBossCharT_DragonHead_rcRight[npc.ani_no];
}
private void ActBossChar_Twin(){
	StageActor npc=Game.BossParts[0];

	switch (npc.act_no)
	{
		case 0:
			npc.cond = 0x80;
			npc.direct = 0;
			npc.act_no = 10;
			npc.exp = 0;
			npc.x = 160 * 0x200;
			npc.y = 128 * 0x200;
			npc.view.front = 8 * 0x200;
			npc.view.top = 8 * 0x200;
			npc.view.back = 128 * 0x200;
			npc.view.bottom = 8 * 0x200;
			npc.hit_voice = 54;
			npc.hit.front = 8 * 0x200;
			npc.hit.top = 8 * 0x200;
			npc.hit.back = 8 * 0x200;
			npc.hit.bottom = 8 * 0x200;
			npc.bits = 8;
			npc.bits |= 512;
			npc.size = 3;
			npc.damage = 0;
			npc.code_event = 1000;
			npc.life = 500;
			npc.count2 = Random(700, 1200);
			npc.tgt_x = 180;
			npc.tgt_y = 61;

			Game.BossParts[2].cond = 0x80;
			Game.BossParts[2].view.back = 20 * 0x200;
			Game.BossParts[2].view.front = 20 * 0x200;
			Game.BossParts[2].view.top = 16 * 0x200;
			Game.BossParts[2].view.bottom = 16 * 0x200;
			Game.BossParts[2].hit.back = 12 * 0x200;
			Game.BossParts[2].hit.front = 12 * 0x200;
			Game.BossParts[2].hit.top = 10 * 0x200;
			Game.BossParts[2].hit.bottom = 10 * 0x200;
			Game.BossParts[2].bits = (4 | 8);
			Game.BossParts[2].pNpc = Game.BossParts[3];
			Game.BossParts[2].cond |= 0x10;
			Game.BossParts[2].damage = 10;

			Game.BossParts[3].cond = 0x80;
			Game.BossParts[3].view.back = 20 * 0x200;
			Game.BossParts[3].view.front = 20 * 0x200;
			Game.BossParts[3].view.top = 20 * 0x200;
			Game.BossParts[3].view.bottom = 20 * 0x200;
			Game.BossParts[3].hit.back = 12 * 0x200;
			Game.BossParts[3].hit.front = 12 * 0x200;
			Game.BossParts[3].hit.top = 2 * 0x200;
			Game.BossParts[3].hit.bottom = 16 * 0x200;
			Game.BossParts[3].bits = 8;
			Game.BossParts[3].pNpc = npc;
			Game.BossParts[3].damage = 10;

			Game.BossParts[4].CopyBoss(Game.BossParts[2]);
			Game.BossParts[4].pNpc = Game.BossParts[5];

			Game.BossParts[5].CopyBoss(Game.BossParts[3]);
			Game.BossParts[5].count1 = 128;
			break;

		case 20:
			if (--npc.tgt_x <= 0x70)
			{
				npc.act_no = 100;
				npc.act_wait = 0;
				Game.BossParts[2].act_no = 100;
				Game.BossParts[4].act_no = 100;
				Game.BossParts[3].act_no = 100;
				Game.BossParts[5].act_no = 100;
			}

			break;

		case 100:
			++npc.act_wait;

			if (npc.act_wait < 100)
			{
				npc.count1 += 1;
			}
			else if (npc.act_wait < 120)
			{
				npc.count1 += 2;
			}
			else if (npc.act_wait < npc.count2)
			{
				npc.count1 += 4;
			}
			else if (npc.act_wait < npc.count2 + 40)
			{
				npc.count1 += 2;
			}
			else if (npc.act_wait < npc.count2 + 60)
			{
				npc.count1 += 1;
			}
			else
			{
				npc.act_wait = 0;
				npc.act_no = 110;
				npc.count2 = Random(400, 700);
				break;
			}

			if (npc.count1 > 0x3FF)
				npc.count1 -= 0x400;

			break;

		case 110:
			++npc.act_wait;

			if (npc.act_wait < 20)
			{
				npc.count1 -= 1;
			}
			else if (npc.act_wait < 60)
			{
				npc.count1 -= 2;
			}
			else if (npc.act_wait < npc.count2)
			{
				npc.count1 -= 4;
			}
			else if (npc.act_wait < npc.count2 + 40)
			{
				npc.count1 -= 2;
			}
			else if (npc.act_wait < npc.count2 + 60)
			{
				npc.count1 -= 1;
			}
			else
			{
				if (npc.life < 300)
				{
					npc.act_wait = 0;
					npc.act_no = 400;
					Game.BossParts[2].act_no = 400;
					Game.BossParts[4].act_no = 400;
				}
				else
				{
					npc.act_wait = 0;
					npc.act_no = 100;
					npc.count2 = Random(400, 700);
				}

				break;
			}

			if (npc.count1 <= 0)
				npc.count1 += 0x400;

			break;

		case 400:
			++npc.act_wait;

			if (npc.act_wait > 100)
			{
				npc.act_wait = 0;
				npc.act_no = 401;
			}

			break;

		case 401:
			++npc.act_wait;

			if (npc.act_wait < 100)
			{
				npc.count1 += 1;
			}
			else if (npc.act_wait < 120)
			{
				npc.count1 += 2;
			}
			else if (npc.act_wait < 500)
			{
				npc.count1 += 4;
			}
			else if (npc.act_wait < 540)
			{
				npc.count1 += 2;
			}
			else if (npc.act_wait < 560)
			{
				npc.count1 += 1;
			}
			else
			{
				npc.act_no = 100;
				npc.act_wait = 0;
				Game.BossParts[2].act_no = 100;
				Game.BossParts[4].act_no = 100;
				break;
			}

			if (npc.count1 > 0x3FF)
				npc.count1 -= 0x400;

			break;

		case 1000:
			npc.act_no = 1001;
			npc.act_wait = 0;
			Game.BossParts[2].act_no = 1000;
			Game.BossParts[3].act_no = 1000;
			Game.BossParts[4].act_no = 1000;
			Game.BossParts[5].act_no = 1000;
			SetDestroyNpChar(npc.x, npc.y, npc.view.back, 40);
			goto case 1001;
case 1001:
			++npc.act_wait;

			if (npc.act_wait > 100)
				npc.act_no = 1010;

			SetNpChar(4, npc.x + (Random(-0x80, 0x80) * 0x200), npc.y + (Random(-70, 70) * 0x200), 0, 0, 0, null, 0x100);
			break;

		case 1010:
			npc.count1 += 4;

			if (npc.count1 > 0x3FF)
				npc.count1 -= 0x400;

			if (npc.tgt_x > 8)
				--npc.tgt_x;
			if (npc.tgt_y > 0)
				--npc.tgt_y;

			if (npc.tgt_x < -8)
				++npc.tgt_x;
			if (npc.tgt_y < 0)
				++npc.tgt_y;

			if (npc.tgt_y == 0)
			{
				npc.act_no = 1020;
				npc.act_wait = 0;
				SetFlash(Game.BossParts[0].x, Game.BossParts[0].y, 0);
				PlaySoundObject(35, SOUND_MODE_PLAY);
			}

			break;

		case 1020:
			if (++Game.BossParts[0].act_wait > 50)
			{
				DeleteNpCharCode(211, true);
				Game.BossParts[0].cond = 0;
				Game.BossParts[1].cond = 0;
				Game.BossParts[2].cond = 0;
				Game.BossParts[3].cond = 0;
				Game.BossParts[4].cond = 0;
				Game.BossParts[5].cond = 0;
				Game.BossParts[0].act_no = 0;
			}

			break;
	}

	ActBossCharT_DragonHead(Game.BossParts[2]);
	ActBossCharT_DragonBody(Game.BossParts[3]);
	ActBossCharT_DragonHead(Game.BossParts[4]);
	ActBossCharT_DragonBody(Game.BossParts[5]);

	Frame rc = new Frame(0, 0, 0, 0);
	npc.rect = rc;
}
public void StepBossSource(int kind){if(kind==1)ActBossChar_Omega();else if(kind==2)ActBossChar_Frog();else if(kind==3)ActBossChar_MonstX();else if(kind==4)ActBossChar_Core();else if(kind==5)ActBossChar_Ironhead();else if(kind==6)ActBossChar_Twin();}
}}
