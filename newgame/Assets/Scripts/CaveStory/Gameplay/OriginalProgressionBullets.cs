// Generated from CSE2/src/Bullet.cpp. See CSE2/LICENCE.txt.
namespace NewGame.CaveStory { public sealed partial class OpeningCombat { public sealed partial class Shot {
static readonly StageActor.Frame[] Bubblin1_rect={new StageActor.Frame(192, 0, 200, 8),new StageActor.Frame(200, 0, 208, 8),new StageActor.Frame(208, 0, 216, 8),new StageActor.Frame(216, 0, 224, 8)};
static readonly StageActor.Frame[] Bubblin2_rect={new StageActor.Frame(192, 8, 200, 16),new StageActor.Frame(200, 8, 208, 16),new StageActor.Frame(208, 8, 216, 16),new StageActor.Frame(216, 8, 224, 16)};
static readonly StageActor.Frame[] Bubblin3_rect={new StageActor.Frame(240, 16, 248, 24),new StageActor.Frame(248, 16, 256, 24),new StageActor.Frame(240, 24, 248, 32),new StageActor.Frame(248, 24, 256, 32)};
static readonly StageActor.Frame[] Spine_rcLeft={new StageActor.Frame(224, 0, 232, 8),new StageActor.Frame(232, 0, 240, 8)};
static readonly StageActor.Frame[] Spine_rcRight={new StageActor.Frame(224, 0, 232, 8),new StageActor.Frame(232, 0, 240, 8)};
static readonly StageActor.Frame[] Spine_rcDown={new StageActor.Frame(224, 8, 232, 16),new StageActor.Frame(232, 8, 240, 16)};
static readonly StageActor.Frame[] Spur_rect1={new StageActor.Frame(128, 32, 144, 48),new StageActor.Frame(144, 32, 160, 48)};
static readonly StageActor.Frame[] Spur_rect2={new StageActor.Frame(160, 32, 176, 48),new StageActor.Frame(176, 32, 192, 48)};
static readonly StageActor.Frame[] Spur_rect3={new StageActor.Frame(128, 48, 144, 64),new StageActor.Frame(144, 48, 160, 64)};
static readonly StageActor.Frame[] SpurTail_rc_h_lv1={new StageActor.Frame(192, 32, 200, 40),new StageActor.Frame(200, 32, 208, 40),new StageActor.Frame(208, 32, 216, 40)};
static readonly StageActor.Frame[] SpurTail_rc_v_lv1={new StageActor.Frame(192, 40, 200, 48),new StageActor.Frame(200, 40, 208, 48),new StageActor.Frame(208, 40, 216, 48)};
static readonly StageActor.Frame[] SpurTail_rc_h_lv2={new StageActor.Frame(216, 32, 224, 40),new StageActor.Frame(224, 32, 232, 40),new StageActor.Frame(232, 32, 240, 40)};
static readonly StageActor.Frame[] SpurTail_rc_v_lv2={new StageActor.Frame(216, 40, 224, 48),new StageActor.Frame(224, 40, 232, 48),new StageActor.Frame(232, 40, 240, 48)};
static readonly StageActor.Frame[] SpurTail_rc_h_lv3={new StageActor.Frame(240, 32, 248, 40),new StageActor.Frame(248, 32, 256, 40),new StageActor.Frame(256, 32, 264, 40)};
static readonly StageActor.Frame[] SpurTail_rc_v_lv3={new StageActor.Frame(240, 32, 248, 40),new StageActor.Frame(248, 32, 256, 40),new StageActor.Frame(256, 32, 264, 40)};
static readonly StageActor.Frame[] Nemesis_rcL={new StageActor.Frame(0, 112, 32, 128),new StageActor.Frame(0, 128, 32, 144)};
static readonly StageActor.Frame[] Nemesis_rcU={new StageActor.Frame(32, 112, 48, 144),new StageActor.Frame(48, 112, 64, 144)};
static readonly StageActor.Frame[] Nemesis_rcR={new StageActor.Frame(64, 112, 96, 128),new StageActor.Frame(64, 128, 96, 144)};
static readonly StageActor.Frame[] Nemesis_rcD={new StageActor.Frame(96, 112, 112, 144),new StageActor.Frame(112, 112, 128, 144)};
static readonly StageActor.Frame[] Frontia1_rcLeft={new StageActor.Frame(136, 80, 152, 80),new StageActor.Frame(120, 80, 136, 96),new StageActor.Frame(136, 64, 152, 80),new StageActor.Frame(120, 64, 136, 80)};
static readonly StageActor.Frame[] Frontia1_rcRight={new StageActor.Frame(120, 64, 136, 80),new StageActor.Frame(136, 64, 152, 80),new StageActor.Frame(120, 80, 136, 96),new StageActor.Frame(136, 80, 152, 80)};
static readonly StageActor.Frame[] Frontia2_rect={new StageActor.Frame(192, 16, 208, 32),new StageActor.Frame(208, 16, 224, 32),new StageActor.Frame(224, 16, 240, 32)};
static readonly StageActor.Frame[] SuperMissile_rect1={new StageActor.Frame(120, 96, 136, 112),new StageActor.Frame(136, 96, 152, 112),new StageActor.Frame(152, 96, 168, 112),new StageActor.Frame(168, 96, 184, 112)};
static readonly StageActor.Frame[] SuperMissile_rect2={new StageActor.Frame(184, 96, 200, 112),new StageActor.Frame(200, 96, 216, 112),new StageActor.Frame(216, 96, 232, 112),new StageActor.Frame(232, 96, 248, 112)};
static readonly StageActor.Frame[] PoleStar_rect1={new StageActor.Frame(128, 32, 144, 48),new StageActor.Frame(144, 32, 160, 48)};
static readonly StageActor.Frame[] PoleStar_rect2={new StageActor.Frame(160, 32, 176, 48),new StageActor.Frame(176, 32, 192, 48)};
static readonly StageActor.Frame[] PoleStar_rect3={new StageActor.Frame(128, 48, 144, 64),new StageActor.Frame(144, 48, 160, 64)};
static readonly StageActor.Frame[] FireBall_rect_left1={new StageActor.Frame(128, 0, 144, 16),new StageActor.Frame(144, 0, 160, 16),new StageActor.Frame(160, 0, 176, 16),new StageActor.Frame(176, 0, 192, 16)};
static readonly StageActor.Frame[] FireBall_rect_right1={new StageActor.Frame(128, 16, 144, 32),new StageActor.Frame(144, 16, 160, 32),new StageActor.Frame(160, 16, 176, 32),new StageActor.Frame(176, 16, 192, 32)};
static readonly StageActor.Frame[] FireBall_rect_left2={new StageActor.Frame(192, 16, 208, 32),new StageActor.Frame(208, 16, 224, 32),new StageActor.Frame(224, 16, 240, 32)};
static readonly StageActor.Frame[] FireBall_rect_right2={new StageActor.Frame(224, 16, 240, 32),new StageActor.Frame(208, 16, 224, 32),new StageActor.Frame(192, 16, 208, 32)};
static readonly StageActor.Frame[] MachineGun_rect1={new StageActor.Frame(64, 0, 80, 16),new StageActor.Frame(80, 0, 96, 16),new StageActor.Frame(96, 0, 112, 16),new StageActor.Frame(112, 0, 128, 16)};
static readonly StageActor.Frame[] MachineGun_rect2={new StageActor.Frame(64, 16, 80, 32),new StageActor.Frame(80, 16, 96, 32),new StageActor.Frame(96, 16, 112, 32),new StageActor.Frame(112, 16, 128, 32)};
static readonly StageActor.Frame[] MachineGun_rect3={new StageActor.Frame(64, 32, 80, 48),new StageActor.Frame(80, 32, 96, 48),new StageActor.Frame(96, 32, 112, 48),new StageActor.Frame(112, 32, 128, 48)};
static readonly StageActor.Frame[] Missile_rect1={new StageActor.Frame(0, 0, 16, 16),new StageActor.Frame(16, 0, 32, 16),new StageActor.Frame(32, 0, 48, 16),new StageActor.Frame(48, 0, 64, 16)};
static readonly StageActor.Frame[] Missile_rect2={new StageActor.Frame(0, 16, 16, 32),new StageActor.Frame(16, 16, 32, 32),new StageActor.Frame(32, 16, 48, 32),new StageActor.Frame(48, 16, 64, 32)};
static readonly StageActor.Frame[] Missile_rect3={new StageActor.Frame(0, 32, 16, 48),new StageActor.Frame(16, 32, 32, 48),new StageActor.Frame(32, 32, 48, 48),new StageActor.Frame(48, 32, 64, 48)};
static readonly StageActor.Frame[] Sword1_rcLeft={new StageActor.Frame(0, 48, 16, 64),new StageActor.Frame(16, 48, 32, 64),new StageActor.Frame(32, 48, 48, 64),new StageActor.Frame(48, 48, 64, 64)};
static readonly StageActor.Frame[] Sword1_rcRight={new StageActor.Frame(64, 48, 80, 64),new StageActor.Frame(80, 48, 96, 64),new StageActor.Frame(96, 48, 112, 64),new StageActor.Frame(112, 48, 128, 64)};
static readonly StageActor.Frame[] Sword2_rcLeft={new StageActor.Frame(160, 48, 184, 72),new StageActor.Frame(184, 48, 208, 72),new StageActor.Frame(208, 48, 232, 72),new StageActor.Frame(232, 48, 256, 72)};
static readonly StageActor.Frame[] Sword2_rcRight={new StageActor.Frame(160, 72, 184, 96),new StageActor.Frame(184, 72, 208, 96),new StageActor.Frame(208, 72, 232, 96),new StageActor.Frame(232, 72, 256, 96)};
static readonly StageActor.Frame[] Sword3_rcLeft={new StageActor.Frame(272, 0, 296, 24),new StageActor.Frame(296, 0, 320, 24)};
static readonly StageActor.Frame[] Sword3_rcUp={new StageActor.Frame(272, 48, 296, 72),new StageActor.Frame(296, 0, 320, 24)};
static readonly StageActor.Frame[] Sword3_rcRight={new StageActor.Frame(272, 24, 296, 48),new StageActor.Frame(296, 24, 320, 48)};
static readonly StageActor.Frame[] Sword3_rcDown={new StageActor.Frame(296, 48, 320, 72),new StageActor.Frame(296, 24, 320, 48)};
static readonly StageActor.Frame[] Edge_rcLeft={new StageActor.Frame(0, 64, 24, 88),new StageActor.Frame(24, 64, 48, 88),new StageActor.Frame(48, 64, 72, 88),new StageActor.Frame(72, 64, 96, 88),new StageActor.Frame(96, 64, 120, 88)};
static readonly StageActor.Frame[] Edge_rcRight={new StageActor.Frame(0, 88, 24, 112),new StageActor.Frame(24, 88, 48, 112),new StageActor.Frame(48, 88, 72, 112),new StageActor.Frame(72, 88, 96, 112),new StageActor.Frame(96, 88, 120, 112)};
public static readonly int[][] BulletTable={new int[]{0,0,0,0,0,0,0,0,0,0,0,0},new int[]{4,1,20,36,4,4,2,2,8,8,8,8},new int[]{6,1,23,36,4,4,2,2,8,8,8,8},new int[]{8,1,30,36,4,4,2,2,8,8,8,8},new int[]{1,1,8,32,6,6,2,2,8,8,8,8},new int[]{2,1,12,32,6,6,2,2,8,8,8,8},new int[]{4,1,16,32,6,6,2,2,8,8,8,8},new int[]{2,2,100,8,8,16,4,2,8,8,8,8},new int[]{3,2,100,8,4,4,4,2,8,8,8,8},new int[]{3,2,100,8,4,4,4,2,8,8,8,8},new int[]{2,1,20,32,2,2,2,2,8,8,8,8},new int[]{4,1,20,32,2,2,2,2,8,8,8,8},new int[]{6,1,20,32,2,2,2,2,8,8,8,8},new int[]{0,10,50,40,2,2,2,2,8,8,8,8},new int[]{0,10,70,40,4,4,4,4,8,8,8,8},new int[]{0,10,90,40,4,4,0,0,8,8,8,8},new int[]{1,100,100,20,16,16,0,0,0,0,0,0},new int[]{1,100,100,20,16,16,0,0,0,0,0,0},new int[]{1,100,100,20,16,16,0,0,0,0,0,0},new int[]{1,1,20,8,2,2,2,2,4,4,4,4},new int[]{2,1,20,8,2,2,2,2,4,4,4,4},new int[]{2,1,20,8,4,4,4,4,4,4,4,4},new int[]{3,1,32,32,2,2,2,2,4,4,4,4},new int[]{0,100,0,36,8,8,8,8,12,12,12,12},new int[]{127,1,2,4,8,4,8,4,0,0,0,0},new int[]{15,1,30,36,8,8,4,2,8,8,8,8},new int[]{6,3,18,36,10,10,4,2,12,12,12,12},new int[]{1,100,30,36,6,6,4,4,12,12,12,12},new int[]{0,10,30,40,2,2,2,2,8,8,8,8},new int[]{0,10,40,40,4,4,4,4,8,8,8,8},new int[]{0,10,40,40,4,4,0,0,8,8,8,8},new int[]{2,100,100,20,12,12,0,0,0,0,0,0},new int[]{2,100,100,20,12,12,0,0,0,0,0,0},new int[]{2,100,100,20,12,12,0,0,0,0,0,0},new int[]{4,4,20,32,4,4,3,3,8,8,24,8},new int[]{4,2,20,32,2,2,2,2,8,8,24,8},new int[]{1,1,20,32,2,2,2,2,8,8,24,8},new int[]{4,4,30,64,6,6,3,3,8,8,8,8},new int[]{8,8,30,64,6,6,3,3,8,8,8,8},new int[]{12,12,30,64,6,6,3,3,8,8,8,8},new int[]{3,100,30,32,6,6,3,3,4,4,4,4},new int[]{6,100,30,32,6,6,3,3,4,4,4,4},new int[]{11,100,30,32,6,6,3,3,4,4,4,4},new int[]{4,4,20,32,4,4,3,3,8,8,24,8},new int[]{0,4,4,4,0,0,0,0,0,0,0,0},new int[]{1,1,1,36,1,1,1,1,1,1,1,1}};
void ActBubblin1(){
	if ((this.flag & 0x2FF)!=0)
	{
		this.cond = 0;
		SetCaret(this.x, this.y, CARET_PROJECTILE_DISSIPATION, DIR_LEFT);
		return;
	}

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;

			switch (this.direct)
			{
				case DIR_LEFT:
					this.xm = -0x600;
					break;
				case DIR_RIGHT:
					this.xm = 0x600;
					break;
				case DIR_UP:
					this.ym = -0x600;
					break;
				case DIR_DOWN:
					this.ym = 0x600;
					break;
			}

			break;
	}

	switch (this.direct)
	{
		case DIR_LEFT:
			this.xm += 0x2A;
			break;
		case DIR_RIGHT:
			this.xm -= 0x2A;
			break;
		case DIR_UP:
			this.ym += 0x2A;
			break;
		case DIR_DOWN:
			this.ym -= 0x2A;
			break;
	}

	this.x += this.xm;
	this.y += this.ym;

	if (++this.act_wait > 40)
	{
		this.cond = 0;
		SetCaret(this.x, this.y, CARET_PROJECTILE_DISSIPATION_TINY, DIR_LEFT);
	}



	if (++this.ani_wait > 3)
	{
		this.ani_wait = 0;
		++this.ani_no;
	}

	if (this.ani_no > 3)
		this.ani_no = 3;

	this.rect = Bubblin1_rect[this.ani_no];
}
void ActBubblin2(){
	bool bDelete = false;

	if (this.direct == DIR_LEFT && (this.flag & 1)!=0)
		bDelete = true;
	if (this.direct == DIR_RIGHT && (this.flag & 4)!=0)
		bDelete = true;
	if (this.direct == DIR_UP && (this.flag & 2)!=0)
		bDelete = true;
	if (this.direct == DIR_DOWN && (this.flag & 8)!=0)
		bDelete = true;

	if (bDelete)
	{
		this.cond = 0;
		SetCaret(this.x, this.y, CARET_PROJECTILE_DISSIPATION, DIR_LEFT);
		return;
	}

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;

			switch (this.direct)
			{
				case DIR_LEFT:
					this.xm = -0x600;
					this.ym = Random(-0x100, 0x100);
					break;
				case DIR_RIGHT:
					this.xm = 0x600;
					this.ym = Random(-0x100, 0x100);
					break;
				case DIR_UP:
					this.ym = -0x600;
					this.xm = Random(-0x100, 0x100);
					break;
				case DIR_DOWN:
					this.ym = 0x600;
					this.xm = Random(-0x100, 0x100);
					break;
			}

			break;
	}

	switch (this.direct)
	{
		case DIR_LEFT:
			this.xm += 0x10;
			break;
		case DIR_RIGHT:
			this.xm -= 0x10;
			break;
		case DIR_UP:
			this.ym += 0x10;
			break;
		case DIR_DOWN:
			this.ym -= 0x10;
			break;
	}

	this.x += this.xm;
	this.y += this.ym;

	if (++this.act_wait > 60)
	{
		this.cond = 0;
		SetCaret(this.x, this.y, CARET_PROJECTILE_DISSIPATION_TINY, DIR_LEFT);
	}



	if (++this.ani_wait > 3)
	{
		this.ani_wait = 0;
		++this.ani_no;
	}

	if (this.ani_no > 3)
		this.ani_no = 3;

	this.rect = Bubblin2_rect[this.ani_no];
}
void ActBubblin3(){
	if (++this.act_wait > 100 || !owner.TriggerHeld)
	{
		this.cond = 0;
		SetCaret(this.x, this.y, CARET_PROJECTILE_DISSIPATION, DIR_LEFT);
		PlaySoundObject(100, SOUND_MODE_PLAY);

		if (owner.Aim==1)
			SetBullet(22, this.x, this.y, DIR_UP);
		else if (owner.Aim==3)
			SetBullet(22, this.x, this.y, DIR_DOWN);
		else
			SetBullet(22, this.x, this.y, owner.game.Player.Direction);

		return;
	}

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;

			switch (this.direct)
			{
				case DIR_LEFT:
					this.xm = Random(-0x400, -0x200);
					this.ym = (Random(-4, 4) * 0x200) / 2;
					break;
				case DIR_RIGHT:
					this.xm = Random(0x200, 0x400);
					this.ym = (Random(-4, 4) * 0x200) / 2;
					break;
				case DIR_UP:
					this.ym = Random(-0x400, -0x200);
					this.xm = (Random(-4, 4) * 0x200) / 2;
					break;
				case DIR_DOWN:
					this.ym = Random(0x80, 0x100);
					this.xm = (Random(-4, 4) * 0x200) / 2;
					break;
			}

			break;
	}

	if (this.x < owner.game.Player.X)
		this.xm += 0x20;
	if (this.x > owner.game.Player.X)
		this.xm -= 0x20;

	if (this.y < owner.game.Player.Y)
		this.ym += 0x20;
	if (this.y > owner.game.Player.Y)
		this.ym -= 0x20;

	if (this.xm < 0 && (this.flag & 1)!=0)
		this.xm = 0x400;
	if (this.xm > 0 && (this.flag & 4)!=0)
		this.xm = -0x400;

	if (this.ym < 0 && (this.flag & 2)!=0)
		this.ym = 0x400;
	if (this.ym > 0 && (this.flag & 8)!=0)
		this.ym = -0x400;

	this.x += this.xm;
	this.y += this.ym;



	if (++this.ani_wait > 3)
	{
		this.ani_wait = 0;
		++this.ani_no;
	}

	if (this.ani_no > 3)
		this.ani_no = 3;

	this.rect = Bubblin3_rect[this.ani_no];
}
void ActSpine(){
	if (++this.count1 > this.life_count || (this.flag & 8)!=0)
	{
		this.cond = 0;
		SetCaret(this.x, this.y, CARET_SHOOT, DIR_LEFT);
		return;
	}

	if (this.act_no == 0)
	{
		this.act_no = 1;

		switch (this.direct)
		{
			case DIR_LEFT:
				this.xm = (-Random(10, 16) * 0x200) / 2;
				break;
			case DIR_UP:
				this.ym = (-Random(10, 16) * 0x200) / 2;
				break;
			case DIR_RIGHT:
				this.xm = (Random(10, 16) * 0x200) / 2;
				break;
			case DIR_DOWN:
				this.ym = (Random(10, 16) * 0x200) / 2;
				break;
		}
	}
	else
	{
		this.x += this.xm;
		this.y += this.ym;
	}

	if (++this.ani_wait > 1)
	{
		this.ani_wait = 0;
		++this.ani_no;
	}

	if (this.ani_no > 1)
		this.ani_no = 0;







	switch (this.direct)
	{
		case DIR_LEFT:
			this.rect = Spine_rcLeft[this.ani_no];
			break;
		case DIR_UP:
			this.rect = Spine_rcDown[this.ani_no];
			break;
		case DIR_RIGHT:
			this.rect = Spine_rcRight[this.ani_no];
			break;
		case DIR_DOWN:
			this.rect = Spine_rcDown[this.ani_no];
			break;
	}
}
void ActSpur(int level){
	if (++this.count1 > this.life_count)
	{
		this.cond = 0;
		SetCaret(this.x, this.y, CARET_SHOOT, DIR_LEFT);
		return;
	}

	if (this.damage!=0 && this.life != 100)
		this.damage = 0;

	if (this.act_no == 0)
	{
		this.act_no = 1;

		switch (this.direct)
		{
			case DIR_LEFT:
				this.xm = -0x1000;
				break;
			case DIR_UP:
				this.ym = -0x1000;
				break;
			case DIR_RIGHT:
				this.xm = 0x1000;
				break;
			case DIR_DOWN:
				this.ym = 0x1000;
				break;
		}

		switch (level)
		{
			case 1:
				switch (this.direct)
				{
					case DIR_LEFT:
						this.enemyYL = 0x400;
						break;
					case DIR_UP:
						this.enemyXL = 0x400;
						break;
					case DIR_RIGHT:
						this.enemyYL = 0x400;
						break;
					case DIR_DOWN:
						this.enemyXL = 0x400;
						break;
				}

				break;

			case 2:
				switch (this.direct)
				{
					case DIR_LEFT:
						this.enemyYL = 0x800;
						break;
					case DIR_UP:
						this.enemyXL = 0x800;
						break;
					case DIR_RIGHT:
						this.enemyYL = 0x800;
						break;
					case DIR_DOWN:
						this.enemyXL = 0x800;
						break;
				}

				break;
		}
	}
	else
	{
		this.x += this.xm;
		this.y += this.ym;
	}







	this.damage = this.life;

	switch (level)
	{
		case 1:
			if (this.direct == DIR_UP || this.direct == DIR_DOWN)
				this.rect = Spur_rect1[1];
			else
				this.rect = Spur_rect1[0];

			break;

		case 2:
			if (this.direct == DIR_UP || this.direct == DIR_DOWN)
				this.rect = Spur_rect2[1];
			else
				this.rect = Spur_rect2[0];

			break;

		case 3:
			if (this.direct == DIR_UP || this.direct == DIR_DOWN)
				this.rect = Spur_rect3[1];
			else
				this.rect = Spur_rect3[0];

			break;
	}

	SetBullet(39 + level, this.x, this.y, this.direct);
}
void ActSpurTail(int level){
	if (++this.count1 > 20)
		this.ani_no = this.count1 - 20;

	if (this.ani_no > 2)
	{
		this.cond = 0;
	#if true
		return;
	#endif
	}

	if (this.damage!=0 && this.life != 100)
		this.damage = 0;













	switch (level)
	{
		case 1:
			if (this.direct == DIR_LEFT || this.direct == DIR_RIGHT)
				this.rect = SpurTail_rc_h_lv1[this.ani_no];
			else
				this.rect = SpurTail_rc_v_lv1[this.ani_no];

			break;

		case 2:
			if (this.direct == DIR_LEFT || this.direct == DIR_RIGHT)
				this.rect = SpurTail_rc_h_lv2[this.ani_no];
			else
				this.rect = SpurTail_rc_v_lv2[this.ani_no];

			break;

		case 3:
			if (this.direct == DIR_LEFT || this.direct == DIR_RIGHT)
				this.rect = SpurTail_rc_h_lv3[this.ani_no];
			else
				this.rect = SpurTail_rc_v_lv3[this.ani_no];

			break;
	}
}
void ActStar(){
	if (++this.count1 > this.life_count)
		this.cond = 0;
}
void ActNemesis(int level){
	if (++this.count1 > this.life_count)
	{
		this.cond = 0;
		SetCaret(this.x, this.y, CARET_SHOOT, DIR_LEFT);
		return;
	}

	if (this.act_no == 0)
	{
		this.act_no = 1;
		this.count1 = 0;

		switch (this.direct)
		{
			case DIR_LEFT:
				this.xm = -0x1000;
				break;
			case DIR_UP:
				this.ym = -0x1000;
				break;
			case DIR_RIGHT:
				this.xm = 0x1000;
				break;
			case DIR_DOWN:
				this.ym = 0x1000;
				break;
		}

		switch (level)
		{
			case 3:
				this.xm /= 3;
				this.ym /= 3;
				break;
		}
	}
	else
	{
		if (level == 1 && this.count1 % 4 == 1)
		{
			switch (this.direct)
			{
				case DIR_LEFT:
					SetNpChar(4, this.x, this.y, -0x200, Random(-0x200, 0x200), DIR_RIGHT, null, 0x100);
					break;
				case DIR_UP:
					SetNpChar(4, this.x, this.y, Random(-0x200, 0x200), -0x200, DIR_RIGHT, null, 0x100);
					break;
				case DIR_RIGHT:
					SetNpChar(4, this.x, this.y, 0x200, Random(-0x200, 0x200), DIR_RIGHT, null, 0x100);
					break;
				case DIR_DOWN:
					SetNpChar(4, this.x, this.y, Random(-0x200, 0x200), 0x200, DIR_RIGHT, null, 0x100);
					break;
			}
		}

		this.x += this.xm;
		this.y += this.ym;
	}

	if (++this.ani_no > 1)
		this.ani_no = 0;









	switch (this.direct)
	{
		case DIR_LEFT:
			this.rect = Nemesis_rcL[this.ani_no];
			break;
		case DIR_UP:
			this.rect = Nemesis_rcU[this.ani_no];
			break;
		case DIR_RIGHT:
			this.rect = Nemesis_rcR[this.ani_no];
			break;
		case DIR_DOWN:
			this.rect = Nemesis_rcD[this.ani_no];
			break;
	}

	this.rect.top += ((level - 1) / 2) * 32;
	this.rect.bottom += ((level - 1) / 2) * 32;
	this.rect.left += ((level - 1) % 2) * 128;
	this.rect.right += ((level - 1) % 2) * 128;
}
void ActFrontia1(){
	if (++this.count1 > this.life_count)
	{
		this.cond = 0;
		SetCaret(this.x, this.y, CARET_SHOOT, DIR_LEFT);
		return;
	}

	if (this.act_no == 0)
	{
		this.ani_no = Random(0, 2);
		this.act_no = 1;

		switch (this.direct)
		{
			case DIR_LEFT:
				this.xm = -0x600;
				break;
			case DIR_UP:
				this.ym = -0x600;
				break;
			case DIR_RIGHT:
				this.xm = 0x600;
				break;
			case DIR_DOWN:
				this.ym = 0x600;
				break;
		}
	}
	else
	{
		this.x += this.xm;
		this.y += this.ym;
	}

	if (++this.ani_wait > 0)
	{
		this.ani_wait = 0;
		++this.ani_no;
	}

	if (this.ani_no > 3)
		this.ani_no = 0;





	if (this.direct == DIR_LEFT)
		this.rect = Frontia1_rcLeft[this.ani_no];
	else
		this.rect = Frontia1_rcRight[this.ani_no];
}
void ActFrontia2(int level){


	if (++this.count1 > this.life_count)
	{
		this.cond = 0;
		SetCaret(this.x, this.y, CARET_SHOOT, DIR_LEFT);
		return;
	}

	if (this.act_no == 0)
	{
		this.ani_no = Random(0, 2);
		this.act_no = 1;

		switch (this.direct)
		{
			case DIR_LEFT:
				this.xm = -0x200;
				break;
			case DIR_UP:
				this.ym = -0x200;
				break;
			case DIR_RIGHT:
				this.xm = 0x200;
				break;
			case DIR_DOWN:
				this.ym = 0x200;
				break;
		}

		++inc;

		switch (this.direct)
		{
			case DIR_LEFT:
			case DIR_RIGHT:
				if (inc % 2!=0)
					this.ym = 0x400;
				else
					this.ym = -0x400;

				break;

			case DIR_UP:
			case DIR_DOWN:
				if (inc % 2!=0)
					this.xm = 0x400;
				else
					this.xm = -0x400;

				break;
		}
	}
	else
	{
		switch (this.direct)
		{
			case DIR_LEFT:
				this.xm -= 0x80;
				break;
			case DIR_UP:
				this.ym -= 0x80;
				break;
			case DIR_RIGHT:
				this.xm += 0x80;
				break;
			case DIR_DOWN:
				this.ym += 0x80;
				break;
		}

		switch (this.direct)
		{
			case DIR_LEFT:
			case DIR_RIGHT:
				if (this.count1 % 5 == 2)
				{
					if (this.ym < 0)
						this.ym = 0x400;
					else
						this.ym = -0x400;
				}

				break;

			case DIR_UP:
			case DIR_DOWN:
				if (this.count1 % 5 == 2)
				{
					if (this.xm < 0)
						this.xm = 0x400;
					else
						this.xm = -0x400;
				}

				break;
		}

		this.x += this.xm;
		this.y += this.ym;
	}

	if (++this.ani_wait > 0)
	{
		this.ani_wait = 0;
		++this.ani_no;
	}

	if (this.ani_no > 2)
		this.ani_no = 0;



	this.rect = Frontia2_rect[this.ani_no];

	if (level == 2)
		SetNpChar(129, this.x, this.y, 0, -0x200, this.ani_no, null, 0x100);
	else
		SetNpChar(129, this.x, this.y, 0, -0x200, this.ani_no + 3, null, 0x100);
}
void ActSuperMissile(int level){
	bool bHit;



	if (++this.count1 > this.life_count)
	{
		this.cond = 0;
		SetCaret(this.x, this.y, CARET_SHOOT, DIR_LEFT);
		return;
	}

	bHit = false;

	if (this.life != 10)
		bHit = true;
	if (this.direct == DIR_LEFT && (this.flag & 1)!=0)
		bHit = true;
	if (this.direct == DIR_RIGHT && (this.flag & 4)!=0)
		bHit = true;
	if (this.direct == DIR_UP && (this.flag & 2)!=0)
		bHit = true;
	if (this.direct == DIR_DOWN && (this.flag & 8)!=0)
		bHit = true;
	if (this.direct == DIR_LEFT && (this.flag & 0x80)!=0)
		bHit = true;
	if (this.direct == DIR_LEFT && (this.flag & 0x20)!=0)
		bHit = true;
	if (this.direct == DIR_RIGHT && (this.flag & 0x40)!=0)
		bHit = true;
	if (this.direct == DIR_RIGHT && (this.flag & 0x10)!=0)
		bHit = true;

	if (bHit)
	{
		SetBullet(level + 30, this.x, this.y, DIR_LEFT);
		this.cond = 0;
	}

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;

			switch (this.direct)
			{
				case DIR_LEFT:
				case DIR_RIGHT:
					this.tgt_y = this.y;
					this.enemyXL = 0x1000;
					this.blockXL = 0x1000;
					break;

				case DIR_UP:
				case DIR_DOWN:
					this.tgt_x = this.x;
					this.enemyYL = 0x1000;
					this.blockYL = 0x1000;
					break;
			}

			if (level == 3)
			{
				switch (this.direct)
				{
					case DIR_LEFT:
					case DIR_RIGHT:
						if (this.y > owner.game.Player.Y)
							this.ym = 0x100;
						else
							this.ym = -0x100;

						this.xm = Random(-0x200, 0x200);
						break;

					case DIR_UP:
					case DIR_DOWN:
						if (this.x > owner.game.Player.X)
							this.xm = 0x100;
						else
							this.xm = -0x100;

						this.ym = Random(-0x200, 0x200);
						break;
				}

				switch (++inc % 3)
				{
					case 0:
						this.ani_no = 0x200;
						break;
					case 1:
						this.ani_no = 0x100;
						break;
					case 2:
						this.ani_no = 0xAA;
						break;
				}
			}
			else
			{
				this.ani_no = 0x200;
			}
			goto case 1;
case 1:
			switch (this.direct)
			{
				case DIR_LEFT:
					this.xm += -this.ani_no;
					break;
				case DIR_UP:
					this.ym += -this.ani_no;
					break;
				case DIR_RIGHT:
					this.xm += this.ani_no;
					break;
				case DIR_DOWN:
					this.ym += this.ani_no;
					break;
			}

			if (level == 3)
			{
				switch (this.direct)
				{
					case DIR_LEFT:
					case DIR_RIGHT:
						if (this.y < this.tgt_y)
							this.ym += 0x40;
						else
							this.ym -= 0x40;

						break;
					case DIR_UP:
					case DIR_DOWN:
						if (this.x < this.tgt_x)
							this.xm += 0x40;
						else
							this.xm -= 0x40;

						break;
				}
			}

			if (this.xm < -0x1400)
				this.xm = -0x1400;
			if (this.xm > 0x1400)
				this.xm = 0x1400;

			if (this.ym < -0x1400)
				this.ym = -0x1400;
			if (this.ym > 0x1400)
				this.ym = 0x1400;

			this.x += this.xm;
			this.y += this.ym;

			break;
	}

	if (++this.count2 > 2)
	{
		this.count2 = 0;

		switch (this.direct)
		{
			case DIR_LEFT:
				SetCaret(this.x + (8 * 0x200), this.y, CARET_EXHAUST, DIR_RIGHT);
				break;
			case DIR_UP:
				SetCaret(this.x, this.y + (8 * 0x200), CARET_EXHAUST, DIR_DOWN);
				break;
			case DIR_RIGHT:
				SetCaret(this.x - (8 * 0x200), this.y, CARET_EXHAUST, DIR_LEFT);
				break;
			case DIR_DOWN:
				SetCaret(this.x, this.y - (8 * 0x200), CARET_EXHAUST, DIR_UP);
				break;
		}
	}





	switch (level)
	{
		case 1:
			this.rect = SuperMissile_rect1[this.direct];
			break;
		case 2:
			this.rect = SuperMissile_rect2[this.direct];
			break;
		case 3:
			this.rect = SuperMissile_rect1[this.direct];
			break;
	}
}
void ActSuperBom(int level){
	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;

			switch (level)
			{
				case 1:
					this.act_wait = 10;
					break;
				case 2:
					this.act_wait = 14;
					break;
				case 3:
					this.act_wait = 6;
					break;
			}

			PlaySoundObject(44, SOUND_MODE_PLAY);
			goto case 1;
case 1:
			switch (level)
			{
				case 1:
					if (this.act_wait % 3 == 0)
						SetDestroyNpCharUp(this.x + (Random(-16, 16) * 0x200), this.y + (Random(-16, 16) * 0x200), this.enemyXL, 2);
					break;
				case 2:
					if (this.act_wait % 3 == 0)
						SetDestroyNpCharUp(this.x + (Random(-32, 32) * 0x200), this.y + (Random(-32, 32) * 0x200), this.enemyXL, 2);
					break;
				case 3:
					if (this.act_wait % 3 == 0)
						SetDestroyNpCharUp(this.x + (Random(-40, 40) * 0x200), this.y + (Random(-40, 40) * 0x200), this.enemyXL, 2);
					break;
			}

			if (--this.act_wait < 0)
				this.cond = 0;

			break;
	}
}
void ActPoleStar(int level){
	if (++this.count1 > this.life_count)
	{
		this.cond = 0;
		SetCaret(this.x, this.y, CARET_SHOOT, DIR_LEFT);
		return;
	}

	if (this.act_no == 0)
	{
		this.act_no = 1;


		switch (this.direct)
		{
			case DIR_LEFT:
				this.xm = -0x1000;
				break;
			case DIR_UP:
				this.ym = -0x1000;
				break;
			case DIR_RIGHT:
				this.xm = 0x1000;
				break;
			case DIR_DOWN:
				this.ym = 0x1000;
				break;
		}


		switch (level)
		{
			case 1:
				switch (this.direct)
				{
					case DIR_LEFT:
						this.enemyYL = 0x400;
						break;
					case DIR_UP:
						this.enemyXL = 0x400;
						break;
					case DIR_RIGHT:
						this.enemyYL = 0x400;
						break;
					case DIR_DOWN:
						this.enemyXL = 0x400;
						break;
				}
				break;
			case 2:
				switch (this.direct)
				{
					case DIR_LEFT:
						this.enemyYL = 0x800;
						break;
					case DIR_UP:
						this.enemyXL = 0x800;
						break;
					case DIR_RIGHT:
						this.enemyYL = 0x800;
						break;
					case DIR_DOWN:
						this.enemyXL = 0x800;
						break;
				}
				break;
		}
	}
	else
	{

		this.x += this.xm;
		this.y += this.ym;
	}








	switch (level)
	{
		case 1:
			if (this.direct == DIR_UP || this.direct == DIR_DOWN)
				this.rect = PoleStar_rect1[1];
			else
				this.rect = PoleStar_rect1[0];

			break;

		case 2:
			if (this.direct == DIR_UP || this.direct == DIR_DOWN)
				this.rect = PoleStar_rect2[1];
			else
				this.rect = PoleStar_rect2[0];

			break;

		case 3:
			if (this.direct == DIR_UP || this.direct == DIR_DOWN)
				this.rect = PoleStar_rect3[1];
			else
				this.rect = PoleStar_rect3[0];

			break;
	}
}
void ActFireBall(int level){
	bool bBreak;

	if (++this.count1 > this.life_count)
	{
		this.cond = 0;
		SetCaret(this.x, this.y, CARET_SHOOT, DIR_LEFT);
		return;
	}

	bBreak = false;
	if ((this.flag & 2)!=0 && (this.flag & 8)!=0)
		bBreak = true;
	if ((this.flag & 1)!=0 && (this.flag & 4)!=0)
		bBreak = true;

	if (this.direct == DIR_LEFT && (this.flag & 1)!=0)
		this.direct = DIR_RIGHT;
	if (this.direct == DIR_RIGHT && (this.flag & 4)!=0)
		this.direct = DIR_LEFT;

	if (bBreak)
	{
		this.cond = 0;
		SetCaret(this.x, this.y, CARET_PROJECTILE_DISSIPATION, DIR_LEFT);
		PlaySoundObject(28, SOUND_MODE_PLAY);
		return;
	}

	if (this.act_no == 0)
	{
		this.act_no = 1;

		switch (this.direct)
		{
			case DIR_LEFT:
				this.xm = -0x400;
				break;

			case DIR_UP:
				this.xm = owner.game.Player.VX;

				if (owner.game.Player.VX < 0)
					this.direct = DIR_LEFT;
				else
					this.direct = DIR_RIGHT;

				if (owner.game.Player.Direction == DIR_LEFT)
					this.xm -= 0x80;
				else
					this.xm += 0x80;

				this.ym = -0x5FF;
				break;

			case DIR_RIGHT:
				this.xm = 0x400;
				break;

			case DIR_DOWN:
				this.xm = owner.game.Player.VX;

				if (owner.game.Player.VX < 0)
					this.direct = DIR_LEFT;
				else
					this.direct = DIR_RIGHT;

				this.ym = 0x5FF;

				break;
		}
	}
	else
	{
		if ((this.flag & 8)!=0)
			this.ym = -0x400;
		else if ((this.flag & 1)!=0)
			this.xm = 0x400;
		else if ((this.flag & 4)!=0)
			this.xm = -0x400;

		this.ym += 85;
		if (this.ym > 0x3FF)
			this.ym = 0x3FF;

		this.x += this.xm;
		this.y += this.ym;

		if ((this.flag & 0xD)!=0)
			PlaySoundObject(34, SOUND_MODE_PLAY);
	}









	++this.ani_no;

	if (level == 1)
	{
		if (this.ani_no > 3)
			this.ani_no = 0;

		if (this.direct == DIR_LEFT)
			this.rect = FireBall_rect_left1[this.ani_no];
		else
			this.rect = FireBall_rect_right1[this.ani_no];
	}
	else
	{
		if (this.ani_no > 2)
			this.ani_no = 0;

		if (this.direct == DIR_LEFT)
			this.rect = FireBall_rect_left2[this.ani_no];
		else
			this.rect = FireBall_rect_right2[this.ani_no];

		if (level == 2)
			SetNpChar(129, this.x, this.y, 0, -0x200, this.ani_no, null, 0x100);
		else
			SetNpChar(129, this.x, this.y, 0, -0x200, this.ani_no + 3, null, 0x100);
	}
}
void ActMachineGun(int level){
	int move=0;







	if (++this.count1 > this.life_count)
	{
		this.cond = 0;
		SetCaret(this.x, this.y, CARET_SHOOT, DIR_LEFT);
		return;
	}

	if (this.act_no == 0)
	{
		switch (level)
		{
			case 1:
				move = 0x1000;
				break;
			case 2:
				move = 0x1000;
				break;
			case 3:
				move = 0x1000;
				break;
		}

		this.act_no = 1;

		switch (this.direct)
		{
			case DIR_LEFT:
				this.xm = -move;
				this.ym = Random(-0xAA, 0xAA);
				break;
			case DIR_UP:
				this.ym = -move;
				this.xm = Random(-0xAA, 0xAA);
				break;
			case DIR_RIGHT:
				this.xm = move;
				this.ym = Random(-0xAA, 0xAA);
				break;
			case DIR_DOWN:
				this.ym = move;
				this.xm = Random(-0xAA, 0xAA);
				break;
		}
	}
	else
	{
		this.x += this.xm;
		this.y += this.ym;

		switch (level)
		{
			case 1:
				this.rect = MachineGun_rect1[this.direct];
				break;

			case 2:
				this.rect = MachineGun_rect2[this.direct];

				if (this.direct == DIR_UP || this.direct == DIR_DOWN)
					SetNpChar(127, this.x, this.y, 0, 0, DIR_UP, null, 0x100);
				else
					SetNpChar(127, this.x, this.y, 0, 0, DIR_LEFT, null, 0x100);

				break;

			case 3:
				this.rect = MachineGun_rect3[this.direct];
				SetNpChar(128, this.x, this.y, 0, 0, this.direct, null, 0x100);
				break;
		}
	}
}
void ActMissile(int level){
	bool bHit;



	if (++this.count1 > this.life_count)
	{
		this.cond = 0;
		SetCaret(this.x, this.y, CARET_SHOOT, DIR_LEFT);
		return;
	}

	bHit = false;

	if (this.life != 10)
		bHit = true;
	if (this.direct == DIR_LEFT && (this.flag & 1)!=0)
		bHit = true;
	if (this.direct == DIR_RIGHT && (this.flag & 4)!=0)
		bHit = true;
	if (this.direct == DIR_UP && (this.flag & 2)!=0)
		bHit = true;
	if (this.direct == DIR_DOWN && (this.flag & 8)!=0)
		bHit = true;
	if (this.direct == DIR_LEFT && (this.flag & 0x80)!=0)
		bHit = true;
	if (this.direct == DIR_LEFT && (this.flag & 0x20)!=0)
		bHit = true;
	if (this.direct == DIR_RIGHT && (this.flag & 0x40)!=0)
		bHit = true;
	if (this.direct == DIR_RIGHT && (this.flag & 0x10)!=0)
		bHit = true;

	if (bHit)
	{
		SetBullet(level + 15, this.x, this.y, DIR_LEFT);
		this.cond = 0;
	}

	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;

			switch (this.direct)
			{
				case DIR_LEFT:
				case DIR_RIGHT:
					this.tgt_y = this.y;
					break;
				case DIR_UP:
				case DIR_DOWN:
					this.tgt_x = this.x;
					break;
			}

			if (level == 3)
			{
				switch (this.direct)
				{
					case DIR_LEFT:
					case DIR_RIGHT:
						if (this.y > owner.game.Player.Y)
							this.ym = 0x100;
						else
							this.ym = -0x100;

						this.xm = Random(-0x200, 0x200);
						break;

					case DIR_UP:
					case DIR_DOWN:
						if (this.x > owner.game.Player.X)
							this.xm = 0x100;
						else
							this.xm = -0x100;

						this.ym = Random(-0x200, 0x200);
						break;
				}

				switch (++inc % 3)
				{
					case 0:
						this.ani_no = 0x80;
						break;
					case 1:
						this.ani_no = 0x40;
						break;
					case 2:
						this.ani_no = 0x33;
						break;
				}
			}
			else
			{
				this.ani_no = 0x80;
			}
			goto case 1;
case 1:
			switch (this.direct)
			{
				case DIR_LEFT:
					this.xm += -this.ani_no;
					break;
				case DIR_UP:
					this.ym += -this.ani_no;
					break;
				case DIR_RIGHT:
					this.xm += this.ani_no;
					break;
				case DIR_DOWN:
					this.ym += this.ani_no;
					break;
			}

			if (level == 3)
			{
				switch (this.direct)
				{
					case DIR_LEFT:
					case DIR_RIGHT:
						if (this.y < this.tgt_y)
							this.ym += 0x20;
						else
							this.ym -= 0x20;

						break;

					case DIR_UP:
					case DIR_DOWN:
						if (this.x < this.tgt_x)
							this.xm += 0x20;
						else
							this.xm -= 0x20;
						break;
				}
			}

			if (this.xm < -0xA00)
				this.xm = -0xA00;
			if (this.xm > 0xA00)
				this.xm = 0xA00;

			if (this.ym < -0xA00)
				this.ym = -0xA00;
			if (this.ym > 0xA00)
				this.ym = 0xA00;

			this.x += this.xm;
			this.y += this.ym;

			break;
	}

	if (++this.count2 > 2)
	{
		this.count2 = 0;

		switch (this.direct)
		{
			case DIR_LEFT:
				SetCaret(this.x + (8 * 0x200), this.y, CARET_EXHAUST, DIR_RIGHT);
				break;
			case DIR_UP:
				SetCaret(this.x, this.y + (8 * 0x200), CARET_EXHAUST, DIR_DOWN);
				break;
			case DIR_RIGHT:
				SetCaret(this.x - (8 * 0x200), this.y, CARET_EXHAUST, DIR_LEFT);
				break;
			case DIR_DOWN:
				SetCaret(this.x, this.y - (8 * 0x200), CARET_EXHAUST, DIR_UP);
				break;
		}
	}







	switch (level)
	{
		case 1:
			this.rect = Missile_rect1[this.direct];
			break;
		case 2:
			this.rect = Missile_rect2[this.direct];
			break;
		case 3:
			this.rect = Missile_rect3[this.direct];
			break;
	}
}
void ActBom(int level){
	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;

			switch (level)
			{
				case 1:
					this.act_wait = 10;
					break;
				case 2:
					this.act_wait = 15;
					break;
				case 3:
					this.act_wait = 5;
					break;
			}

			PlaySoundObject(44, SOUND_MODE_PLAY);
			goto case 1;
case 1:
			switch (level)
			{
				case 1:
					if (this.act_wait % 3 == 0)
						SetDestroyNpCharUp(this.x + (Random(-16, 16) * 0x200), this.y + (Random(-16, 16) * 0x200), this.enemyXL, 2);
					break;

				case 2:
					if (this.act_wait % 3 == 0)
						SetDestroyNpCharUp(this.x + (Random(-32, 32) * 0x200), this.y + (Random(-32, 32) * 0x200), this.enemyXL, 2);
					break;

				case 3:
					if (this.act_wait % 3 == 0)
						SetDestroyNpCharUp(this.x + (Random(-40, 40) * 0x200), this.y + (Random(-40, 40) * 0x200), this.enemyXL, 2);
					break;
			}

			if (--this.act_wait < 0)
				this.cond = 0;

			break;
	}
}
void ActSword1(){
	if (++this.count1 > this.life_count)
	{
		this.cond = 0;
		SetCaret(this.x, this.y, CARET_SHOOT, DIR_LEFT);
		return;
	}

	if (this.count1 == 3)
		this.bbits &= ~4;

	if (this.count1 % 5 == 1)
		PlaySoundObject(34, SOUND_MODE_PLAY);

	if (this.act_no == 0)
	{
		this.act_no = 1;

		switch (this.direct)
		{
			case DIR_LEFT:
				this.xm = -0x800;
				break;
			case DIR_UP:
				this.ym = -0x800;
				break;
			case DIR_RIGHT:
				this.xm = 0x800;
				break;
			case DIR_DOWN:
				this.ym = 0x800;
				break;
		}
	}
	else
	{
		this.x += this.xm;
		this.y += this.ym;
	}





	if (++this.ani_wait > 1)
	{
		this.ani_wait = 0;
		++this.ani_no;
	}

	if (this.ani_no > 3)
		this.ani_no = 0;

	if (this.direct == DIR_LEFT)
		this.rect = Sword1_rcLeft[this.ani_no];
	else
		this.rect = Sword1_rcRight[this.ani_no];
}
void ActSword2(){
	if (++this.count1 > this.life_count)
	{
		this.cond = 0;
		SetCaret(this.x, this.y, CARET_SHOOT, DIR_LEFT);
		return;
	}

	if (this.count1 == 3)
		this.bbits &= ~4;

	if (this.count1 % 7 == 1)
		PlaySoundObject(106, SOUND_MODE_PLAY);

	if (this.act_no == 0)
	{
		this.act_no = 1;

		switch (this.direct)
		{
			case DIR_LEFT:
				this.xm = -0x800;
				break;
			case DIR_UP:
				this.ym = -0x800;
				break;
			case DIR_RIGHT:
				this.xm = 0x800;
				break;
			case DIR_DOWN:
				this.ym = 0x800;
				break;
		}
	}
	else
	{
		this.x += this.xm;
		this.y += this.ym;
	}





	if (++this.ani_wait > 1)
	{
		this.ani_wait = 0;
		++this.ani_no;
	}

	if (this.ani_no > 3)
		this.ani_no = 0;

	if (this.direct == DIR_LEFT)
		this.rect = Sword2_rcLeft[this.ani_no];
	else
		this.rect = Sword2_rcRight[this.ani_no];
}
void ActSword3(){








	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.xm = 0;
			this.ym = 0;
			goto case 1;
case 1:
			switch (this.direct)
			{
				case DIR_LEFT:
					this.xm = -0x800;
					break;
				case DIR_UP:
					this.ym = -0x800;
					break;
				case DIR_RIGHT:
					this.xm = 0x800;
					break;
				case DIR_DOWN:
					this.ym = 0x800;
					break;
			}

			if (this.life != 100)
			{
				this.act_no = 2;
				this.ani_no = 1;
				this.damage = -1;
				this.act_wait = 0;
			}

			if (++this.act_wait % 4 == 1)
			{
				PlaySoundObject(106, SOUND_MODE_PLAY);

				if (++this.count1 % 2!=0)
					SetBullet(23, this.x, this.y, DIR_LEFT);
				else
					SetBullet(23, this.x, this.y, DIR_RIGHT);
			}

			if (++this.count1 == 5)
				this.bbits &= ~4;

			if (this.count1 > this.life_count)
			{
				this.cond = 0;
				SetCaret(this.x, this.y, CARET_SHOOT, DIR_LEFT);
				return;
			}

			break;

		case 2:
			this.xm = 0;
			this.ym = 0;
			++this.act_wait;

			if (Random(-1, 1) == 0)
			{
				PlaySoundObject(106, SOUND_MODE_PLAY);

				if (Random(0, 1) % 2!=0)
					SetBullet(23, this.x + (Random(-0x40, 0x40) * 0x200), this.y + (Random(-0x40, 0x40) * 0x200), DIR_LEFT);
				else
					SetBullet(23, this.x + (Random(-0x40, 0x40) * 0x200), this.y + (Random(-0x40, 0x40) * 0x200), DIR_RIGHT);
			}

			if (this.act_wait > 50)
				this.cond = 0;
 break;
	}

	this.x += this.xm;
	this.y += this.ym;

	switch (this.direct)
	{
		case DIR_LEFT:
			this.rect = Sword3_rcLeft[this.ani_no];
			break;
		case DIR_UP:
			this.rect = Sword3_rcUp[this.ani_no];
			break;
		case DIR_RIGHT:
			this.rect = Sword3_rcRight[this.ani_no];
			break;
		case DIR_DOWN:
			this.rect = Sword3_rcDown[this.ani_no];
			break;
	}

	if (this.act_wait % 2!=0)
		this.rect.right = 0;
}
void ActEdge(){
	switch (this.act_no)
	{
		case 0:
			this.act_no = 1;
			this.y -= 12 * 0x200;

			if (this.direct == DIR_LEFT)
				this.x += 16 * 0x200;
			else
				this.x -= 16 * 0x200;
			goto case 1;
case 1:
			if (++this.ani_wait > 2)
			{
				this.ani_wait = 0;
				++this.ani_no;
			}

			if (this.direct == DIR_LEFT)
				this.x -= 2 * 0x200;
			else
				this.x += 2 * 0x200;

			this.y += 2 * 0x200;

			if (this.ani_no == 1)
				this.damage = 2;
			else
				this.damage = 1;

			if (this.ani_no > 4)
			{
				this.cond = 0;
			#if true
				return;
			#endif
			}

			break;
	}





	if (this.direct == DIR_LEFT)
		this.rect = Edge_rcLeft[this.ani_no];
	else
		this.rect = Edge_rcRight[this.ani_no];
}
public void StepSource(){if(Code==45){ActStar();return;}if(Code==22){ActSpine();return;}switch(Weapon){case 7:if(Level==1)ActBubblin1();else if(Level==2)ActBubblin2();else ActBubblin3();break;case 13:ActSpur(Level);break;case 14:ActSpurTail(Level);break;case 12:ActNemesis(Level);break;case 15:ActNemesis(1);break;case 1:if(Level==1)ActFrontia1();else ActFrontia2(Level);break;case 2:ActPoleStar(Level);break;case 10:ActSuperMissile(Level);break;case 11:ActSuperBom(Level);break;case 3:ActFireBall(Level);break;case 4:ActMachineGun(Level);break;case 5:ActMissile(Level);break;case 6:ActBom(Level);break;case 8:ActEdge();break;case 9:if(Level==1)ActSword1();else if(Level==2)ActSword2();else ActSword3();break;}}
}}}
