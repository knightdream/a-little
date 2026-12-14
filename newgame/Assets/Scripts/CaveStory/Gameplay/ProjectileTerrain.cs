// Generated from CSE2/src/BulHit.cpp. See CSE2/LICENCE.txt.
namespace NewGame.CaveStory { public sealed partial class OpeningCombat { public sealed partial class Shot {
 public void HitTerrain(){
  int bx=X/8192,by=Y/8192,mask=0;
  var map=owner.game.Map.Data;
  flag=0;
  for(int i=0;i<4;i++){
   int tx=bx+i%2,ty=by+i/2;
   if(tx<0||ty<0||tx>=map.Width||ty>=map.Height)continue;
   int a=map.Attribute(tx,ty);
   if(a==65||a==97||a==67&&(bbits&64)==0)mask|=1<<i;
   if(a==65||a==67||a==68||a==97||a==100){
    if(System.Math.Abs(X-tx*8192)<4096+blockXL&&System.Math.Abs(Y-ty*8192)<4096+blockYL){
     flag|=512;
     if(a==67&&(bbits&96)!=0){
      owner.game.BreakTile(X,Y,tx,ty);
      owner.game.Map.ChangeTile(tx,ty,(byte)(map.Tile(tx,ty)-1));
      if((bbits&64)==0){cond=0;return;}
     }
    }
   }
   if(a>=112&&a<=119)a-=32;
   switch(a){
    case 80:flag|=JudgeHitBulletTriangleA(tx,ty);break;
    case 81:flag|=JudgeHitBulletTriangleB(tx,ty);break;
    case 82:flag|=JudgeHitBulletTriangleC(tx,ty);break;
    case 83:flag|=JudgeHitBulletTriangleD(tx,ty);break;
    case 84:flag|=JudgeHitBulletTriangleE(tx,ty);break;
    case 85:flag|=JudgeHitBulletTriangleF(tx,ty);break;
    case 86:flag|=JudgeHitBulletTriangleG(tx,ty);break;
    case 87:flag|=JudgeHitBulletTriangleH(tx,ty);break;

   }
  }
  flag|=JudgeHitBulletBlock2(bx,by,mask);
 }
int JudgeHitBulletBlock2(int x, int y, int mask)
{
	bool block(int i)=>(mask&(1<<i))!=0;
 int workX,workY,hit=0;
 workX = ((x * 16) + 8) * 0x200;
	workY = ((y * 16) + 8) * 0x200;

	// Left wall
	if (block(0) && block(2))
	{
		if (this.x - this.blockXL < workX)
			hit |= 1;
	}
	else if (block(0) && !block(2))
	{
		if (this.x - this.blockXL < workX && this.y - this.blockYL < workY - (3 * 0x200))
			hit |= 1;
	}
	else if (!block(0) && block(2))
	{
		if (this.x - this.blockXL < workX && this.y + this.blockYL > workY + (3 * 0x200))
			hit |= 1;
	}

	// Right wall
	if (block(1) && block(3))
	{
		if (this.x + this.blockXL > workX)
			hit |= 4;
	}
	else if (block(1) && !block(3))
	{
		if (this.x + this.blockXL > workX && this.y - this.blockYL < workY - (3 * 0x200))
			hit |= 4;
	}
	else if (!block(1) && block(3))
	{
		if (this.x + this.blockXL > workX && this.y + this.blockYL > workY + (3 * 0x200))
			hit |= 4;
	}

	// Ceiling
	if (block(0) && block(1))
	{
		if (this.y - this.blockYL < workY)
			hit |= 2;
	}
	else if (block(0) && !block(1))
	{
		if (this.y - this.blockYL < workY && this.x - this.blockXL < workX - (3 * 0x200))
			hit |= 2;
	}
	else if (!block(0) && block(1))
	{
		if (this.y - this.blockYL < workY && this.x + this.blockXL > workX + (3 * 0x200))
			hit |= 2;
	}

	// Ground
	if (block(2) && block(3))
	{
		if (this.y + this.blockYL > workY)
			hit |= 8;
	}
	else if (block(2) && !block(3))
	{
		if (this.y + this.blockYL > workY && this.x - this.blockXL < workX - (3 * 0x200))
			hit |= 8;
	}
	else if (!block(2) && block(3))
	{
		if (this.y + this.blockYL > workY && this.x + this.blockXL > workX + (3 * 0x200))
			hit |= 8;
	}

	// Clip
	if ((this.bbits & 8)!=0)
	{
		if ((hit & 1)!=0)
			this.x = workX + this.blockXL;
		else if ((hit & 4)!=0)
			this.x = workX - this.blockXL;
		else if ((hit & 2)!=0)
			this.y = workY + this.blockYL;
		else if ((hit & 8)!=0)
			this.y = workY - this.blockYL;
	}
	else
	{
		if ((hit & 0xF)!=0)
			Vanish();
	}

	return hit;
}

int JudgeHitBulletTriangleA(int x, int y)
{
	int hit = 0;
	if (this.x < ((x * 16) + 8) * 0x200
		&& this.x > ((x * 16) - 8) * 0x200
		&& this.y - (2 * 0x200) < ((y * 16) * 0x200) - ((this.x - ((x * 16) * 0x200)) / 2) + (4 * 0x200)
		&& this.y + (2 * 0x200) > ((y * 16) - 8) * 0x200)
	{
		if ((this.bbits & 8)!=0)
			this.y = ((y * 16) * 0x200) - ((this.x - ((x * 16) * 0x200)) / 2) + (6 * 0x200);
		else
			Vanish();

		hit |= 0x82;
	}

	return hit;
}

int JudgeHitBulletTriangleB(int x, int y)
{
	int hit = 0;
	if (this.x < ((x * 16) + 8) * 0x200
		&& this.x > ((x * 16) - 8) * 0x200
		&& this.y - (2 * 0x200) < ((y * 16) * 0x200) - ((this.x - ((x * 16) * 0x200)) / 2) - (4 * 0x200)
		&& this.y + (2 * 0x200) > ((y * 16) - 8) * 0x200)
	{
		if ((this.bbits & 8)!=0)
			this.y = ((y * 16) * 0x200) - ((this.x - ((x * 16) * 0x200)) / 2) - (2 * 0x200);
		else
			Vanish();

		hit |= 0x82;
	}

	return hit;
}

int JudgeHitBulletTriangleC(int x, int y)
{
	int hit = 0;
	if (this.x < ((x * 16) + 8) * 0x200
		&& this.x > ((x * 16) - 8) * 0x200
		&& this.y - (2 * 0x200) < ((y * 16) * 0x200) + ((this.x - ((x * 16) * 0x200)) / 2) - (4 * 0x200)
		&& this.y + (2 * 0x200) > ((y * 16) - 8) * 0x200)
	{
		if ((this.bbits & 8)!=0)
			this.y = ((y * 16) * 0x200) + ((this.x - ((x * 16) * 0x200)) / 2) - (2 * 0x200);
		else
			Vanish();

		hit |= 0x42;
	}

	return hit;
}

int JudgeHitBulletTriangleD(int x, int y)
{
	int hit = 0;
	if (this.x < ((x * 16) + 8) * 0x200
		&& this.x > ((x * 16) - 8) * 0x200
		&& this.y - (2 * 0x200) < ((y * 16) * 0x200) + ((this.x - ((x * 16) * 0x200)) / 2) + (4 * 0x200)
		&& this.y + (2 * 0x200) > ((y * 16) - 8) * 0x200)
	{
		if ((this.bbits & 8)!=0)
			this.y = ((y * 16) * 0x200) + ((this.x - ((x * 16) * 0x200)) / 2) + (6 * 0x200);
		else
			Vanish();

		hit |= 0x42;
	}

	return hit;
}

int JudgeHitBulletTriangleE(int x, int y)
{
	int hit = 0;
	if (this.x < ((x * 16) + 8) * 0x200
		&& this.x - (1 * 0x200) > ((x * 16) - 8) * 0x200
		&& this.y + (2 * 0x200) > ((y * 16) * 0x200) + ((this.x - ((x * 16) * 0x200)) / 2) - (4 * 0x200)
		&& this.y - (2 * 0x200) < ((y * 16) + 8) * 0x200)
	{
		if ((this.bbits & 8)!=0)
			this.y = ((y * 16) * 0x200) + ((this.x - ((x * 16) * 0x200)) / 2) - (6 * 0x200);
		else
			Vanish();

		hit |= 0x28;
	}

	return hit;
}

int JudgeHitBulletTriangleF(int x, int y)
{
	int hit = 0;
	if (this.x < ((x * 16) + 8) * 0x200
		&& this.x > ((x * 16) - 8) * 0x200
		&& this.y + (2 * 0x200) > ((y * 16) * 0x200) + ((this.x - ((x * 16) * 0x200)) / 2) + (4 * 0x200)
		&& this.y - (2 * 0x200) < ((y * 16) + 8) * 0x200)
	{
		if ((this.bbits & 8)!=0)
			this.y = ((y * 16) * 0x200) + ((this.x - ((x * 16) * 0x200)) / 2) + (2 * 0x200);
		else
			Vanish();

		hit |= 0x28;
	}

	return hit;
}

int JudgeHitBulletTriangleG(int x, int y)
{
	int hit = 0;
	if (this.x < ((x * 16) + 8) * 0x200
		&& this.x > ((x * 16) - 8) * 0x200
		&& this.y + (2 * 0x200) > ((y * 16) * 0x200) - ((this.x - ((x * 16) * 0x200)) / 2) + (4 * 0x200)
		&& this.y - (2 * 0x200) < ((y * 16) + 8) * 0x200)
	{
		if ((this.bbits & 8)!=0)
			this.y = ((y * 16) * 0x200) - ((this.x - ((x * 16) * 0x200)) / 2) + (2 * 0x200);
		else
			Vanish();

		hit |= 0x18;
	}

	return hit;
}

int JudgeHitBulletTriangleH(int x, int y)
{
	int hit = 0;
	if (this.x < ((x * 16) + 8) * 0x200
		&& this.x > ((x * 16) - 8) * 0x200
		&& this.y + (2 * 0x200) > ((y * 16) * 0x200) - ((this.x - ((x * 16) * 0x200)) / 2) - (4 * 0x200)
		&& this.y - (2 * 0x200) < ((y * 16) + 8) * 0x200)
	{
		if ((this.bbits & 8)!=0)
			this.y = ((y * 16) * 0x200) - ((this.x - ((x * 16) * 0x200)) / 2) - (6 * 0x200);
		else
			Vanish();

		hit |= 0x18;
	}

	return hit;
}
}}}
