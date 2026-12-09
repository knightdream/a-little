// Collision formulas ported from CSE2/src/NpcHit.cpp; see CSE2/LICENCE.txt.
namespace NewGame.CaveStory { public sealed partial class StageActor {
public void Collide(MapData map) {
 flag=0; int bx=(x-(size>=3?4096:0))/8192,by=(y-(size>=3?4096:0))/8192;
 int[] ox={0,1,0,1,2,2,2,0,1},oy={0,0,1,1,0,1,2,2,2};
 for(int i=0;i<(size>=3?9:4);i++) {int tx=bx+ox[i],ty=by+oy[i];if(tx<0||ty<0||tx>=map.Width||ty>=map.Height)continue;
 int a=map.Attribute(tx,ty);if(a>=0x70&&a<=0x77)a-=0x20;
 switch(a){case 3:case 5:case 0x41:case 0x43:case 0x61:JadgeHitNpCharBlock(tx,ty);break;
 case 0x44:if((bits&2)==0)JadgeHitNpCharBlock(tx,ty);break;
case 80:JudgeHitNpCharTriangleA(tx,ty);break;
case 81:JudgeHitNpCharTriangleB(tx,ty);break;
case 82:JudgeHitNpCharTriangleC(tx,ty);break;
case 83:JudgeHitNpCharTriangleD(tx,ty);break;
case 84:JudgeHitNpCharTriangleE(tx,ty);break;
case 85:JudgeHitNpCharTriangleF(tx,ty);break;
case 86:JudgeHitNpCharTriangleG(tx,ty);break;
case 87:JudgeHitNpCharTriangleH(tx,ty);break;
}}}
private void JadgeHitNpCharBlock(int tx, int ty)
{
	int hit = 0;

	if (this.y - this.hit.top < (ty * 0x10 + 5) * 0x200
		&& this.y + this.hit.bottom > (ty * 0x10 - 5) * 0x200
		&& this.x - this.hit.back < (tx * 0x10 + 8) * 0x200
		&& this.x - this.hit.back > tx * 0x10 * 0x200)
	{
		this.x = ((tx * 0x10 + 8) * 0x200) + this.hit.back;
		hit |= 1;
	}

	if (this.y - this.hit.top < (ty * 0x10 + 5) * 0x200
		&& this.y + this.hit.bottom > (ty * 0x10 - 5) * 0x200
		&& this.x + this.hit.back > (tx * 0x10 - 8) * 0x200
		&& this.x + this.hit.back < tx * 0x10 * 0x200)
	{
		this.x = ((tx * 0x10 - 8) * 0x200) - this.hit.back;
		hit |= 4;
	}

	if (this.x - this.hit.back < (tx * 0x10 + 5) * 0x200
		&& this.x + this.hit.back > (tx * 0x10 - 5) * 0x200
		&& this.y - this.hit.top < (ty * 0x10 + 8) * 0x200
		&& this.y - this.hit.top > ty * 0x10 * 0x200)
	{
		this.y = ((ty * 0x10 + 8) * 0x200) + this.hit.top;
		this.ym = 0;
		hit |= 2;
	}

	if (this.x - this.hit.back < (tx * 0x10 + 5) * 0x200
		&& this.x + this.hit.back > (tx * 0x10 - 5) * 0x200
		&& this.y + this.hit.bottom > (ty * 0x10 - 8) * 0x200
		&& this.y + this.hit.bottom < ty * 0x10 * 0x200)
	{
		this.y = ((ty * 0x10 - 8) * 0x200) - this.hit.bottom;
		this.ym = 0;
		hit |= 8;
	}

	this.flag |= hit;
}

private void JudgeHitNpCharTriangleA(int tx, int ty)
{
	int hit = 0;

	if (this.x < (tx * 0x10 + 8) * 0x200
		&& this.x > (tx * 0x10 - 8) * 0x200
		&& this.y - this.hit.top < (ty * 0x10 * 0x200) - ((this.x - (tx * 0x10 * 0x200)) / 2) + 0x800
		&& this.y + this.hit.bottom > (ty * 0x10 - 8) * 0x200)
	{
		// Clip
		this.y = (ty * 0x10 * 0x200) - ((this.x - (tx * 0x10 * 0x200)) / 2) + 0x800 + this.hit.top;

		// Halt momentum
		if (this.ym < 0)
			this.ym = 0;

		// Set that hit a ceiling
		hit |= 2;
	}

	this.flag |= hit;
}

private void JudgeHitNpCharTriangleB(int tx, int ty)
{
	int hit = 0;

	if (this.x < (tx * 0x10 + 8) * 0x200
		&& this.x > (tx * 0x10 - 8) * 0x200
		&& this.y - this.hit.top < (ty * 0x10 * 0x200) - ((this.x - (tx * 0x10 * 0x200)) / 2) - 0x800
		&& this.y + this.hit.bottom > (ty * 0x10 - 8) * 0x200)
	{
		// Clip
		this.y = (ty * 0x10 * 0x200) - ((this.x - (tx * 0x10 * 0x200)) / 2) - 0x800 + this.hit.top;

		// Halt momentum
		if (this.ym < 0)
			this.ym = 0;

		// Set that hit a ceiling
		hit |= 2;
	}

	this.flag |= hit;
}

private void JudgeHitNpCharTriangleC(int tx, int ty)
{
	int hit = 0;

	if (this.x < (tx * 0x10 + 8) * 0x200
		&& this.x > (tx * 0x10 - 8) * 0x200
		&& this.y - this.hit.top < (ty * 0x10 * 0x200) + ((this.x - (tx * 0x10 * 0x200)) / 2) - 0x800
		&& this.y + this.hit.bottom > (ty * 0x10 - 8) * 0x200)
	{
		// Clip
		this.y = (ty * 0x10 * 0x200) + ((this.x - (tx * 0x10 * 0x200)) / 2) - 0x800 + this.hit.top;

		// Halt momentum
		if (this.ym < 0)
			this.ym = 0;

		// Set that hit a ceiling
		hit |= 2;
	}

	this.flag |= hit;
}

private void JudgeHitNpCharTriangleD(int tx, int ty)
{
	int hit = 0;

	if (this.x < (tx * 0x10 + 8) * 0x200
		&& this.x > (tx * 0x10 - 8) * 0x200
		&& this.y - this.hit.top < (ty * 0x10 * 0x200) + ((this.x - (tx * 0x10 * 0x200)) / 2) + 0x800
		&& this.y + this.hit.bottom > (ty * 0x10 - 8) * 0x200)
	{
		// Clip
		this.y = (ty * 0x10 * 0x200) + ((this.x - (tx * 0x10 * 0x200)) / 2) + 0x800 + this.hit.top;

		// Halt momentum
		if (this.ym < 0)
			this.ym = 0;

		// Set that hit a ceiling
		hit |= 2;
	}

	this.flag |= hit;
}

private void JudgeHitNpCharTriangleE(int tx, int ty)
{
	int hit = 0;

	hit |= 0x10000;

	if (this.x < (tx * 0x10 + 8) * 0x200
		&& this.x > (tx * 0x10 - 8) * 0x200
		&& this.y + this.hit.bottom > (ty * 0x10 * 0x200) + ((this.x - (tx * 0x10 * 0x200)) / 2) - 0x800
		&& this.y - this.hit.top < (ty * 0x10 + 8) * 0x200)
	{
		// Clip
		this.y = (ty * 0x10 * 0x200) + ((this.x - (tx * 0x10 * 0x200)) / 2) - 0x800 - this.hit.bottom;

		// Halt momentum
		if (this.ym > 0)
			this.ym = 0;

		// Set that hit this slope
		hit |= 0x28;
	}

	this.flag |= hit;
}

private void JudgeHitNpCharTriangleF(int tx, int ty)
{
	int hit = 0;

	hit |= 0x20000;

	if (this.x < (tx * 0x10 + 8) * 0x200
		&& this.x >= (tx * 0x10 - 8) * 0x200	// Note that this function uses '>='. I'm not sure if this is a bug.
		&& this.y + this.hit.bottom > (ty * 0x10 * 0x200) + ((this.x - (tx * 0x10 * 0x200)) / 2) + 0x800
		&& this.y - this.hit.top < (ty * 0x10 + 8) * 0x200)
	{
		// Clip
		this.y = (ty * 0x10 * 0x200) + ((this.x - (tx * 0x10 * 0x200)) / 2) + 0x800 - this.hit.bottom;

		// Halt momentum
		if (this.ym > 0)
			this.ym = 0;

		// Set that hit this slope
		hit |= 0x28;
	}

	this.flag |= hit;
}

private void JudgeHitNpCharTriangleG(int tx, int ty)
{
	int hit = 0;

	hit |= 0x40000;

	if (this.x < (tx * 0x10 + 8) * 0x200
		&& this.x > (tx * 0x10 - 8) * 0x200
		&& this.y + this.hit.bottom > (ty * 0x10 * 0x200) - ((this.x - (tx * 0x10 * 0x200)) / 2) + 0x800
		&& this.y - this.hit.top < (ty * 0x10 + 8) * 0x200)
	{
		// Clip
		this.y = (ty * 0x10 * 0x200) - ((this.x - (tx * 0x10 * 0x200)) / 2) + 0x800 - this.hit.bottom;

		// Halt momentum
		if (this.ym > 0)
			this.ym = 0;

		// Set that hit this slope
		hit |= 0x18;
	}

	this.flag |= hit;
}

private void JudgeHitNpCharTriangleH(int tx, int ty)
{
	int hit = 0;

	hit |= 0x80000;

	if (this.x < (tx * 0x10 + 8) * 0x200
		&& this.x > (tx * 0x10 - 8) * 0x200
		&& this.y + this.hit.bottom > (ty * 0x10 * 0x200) - ((this.x - (tx * 0x10 * 0x200)) / 2) - 0x800
		&& this.y - this.hit.top < (ty * 0x10 + 8) * 0x200)
	{
		// Clip
		this.y = (ty * 0x10 * 0x200) - ((this.x - (tx * 0x10 * 0x200)) / 2) - 0x800 - this.hit.bottom;

		// Halt momentum
		if (this.ym > 0)
			this.ym = 0;

		// Set that hit this slope
		hit |= 0x18;
	}

	this.flag |= hit;
}

}}
