// Soft NPC collision ported from CSE2/src/MycHit.cpp; see CSE2/LICENCE.txt.
namespace NewGame.CaveStory { public sealed partial class OpeningGame {
private int ResolveSoftActor(StageActor npc)
{
	int hit = 0;

	if (Player.Y - 4096 < npc.y + npc.hit.bottom - (3 * 0x200)
		&& Player.Y + 4096 > npc.y - npc.hit.top + (3 * 0x200)
		&& Player.X - 2560 < npc.x + npc.hit.back
		&& Player.X - 2560 > npc.x)
	{
		if (Player.VX < 0x200)
			Player.VX += 0x200;
		hit |= 1;
	}

	if (Player.Y - 4096 < npc.y + npc.hit.bottom - (3 * 0x200)
		&& Player.Y + 4096 > npc.y - npc.hit.top + (3 * 0x200)
		&& Player.X + 2560 - 0x200 > npc.x - npc.hit.back
		&& Player.X + 2560 - 0x200 < npc.x)
	{
		if (Player.VX > -0x200)
			Player.VX -= 0x200;
		hit |= 4;
	}

	if (Player.X - 2560 < npc.x + npc.hit.back - (3 * 0x200)
		&& Player.X + 2560 > npc.x - npc.hit.back + (3 * 0x200)
		&& Player.Y - 4096 < npc.y + npc.hit.bottom
		&& Player.Y - 4096 > npc.y)
	{
		if (Player.VY < 0)
			Player.VY = 0;
		hit |= 2;
	}

	if (Player.X - 2560 < npc.x + npc.hit.back - (3 * 0x200)
		&& Player.X + 2560 > npc.x - npc.hit.back + (3 * 0x200)
		&& Player.Y + 4096 > npc.y - npc.hit.top
		&& 4096 + Player.Y < npc.y + (3 * 0x200))
	{
		if ((npc.bits & 16)!=0)
		{
			Player.VY = npc.ym - 0x200;
			hit |= 8;
		}
		else if ((Player.Flags & 8)==0 && Player.VY > npc.ym)
		{
			Player.Y = npc.y - npc.hit.top - 4096 + 0x200;
			Player.VY = npc.ym;
			Player.X += npc.xm;
			hit |= 8;
		}
	}

	return hit;
}
private int ResolveHardActor(StageActor npc)
{
	// CSE2 MycHit.cpp JudgeHitMyCharNPC4: resolve the dominant contact axis.
	int hit = 0;

	float fy1;
	float fx1;
	float fx2;
	float fy2;

	if (npc.x > Player.X)
		fx1 = (float)(npc.x - Player.X);
	else
		fx1 = (float)(Player.X - npc.x);

	if (npc.y > Player.Y)
		fy1 = (float)(npc.y - Player.Y);
	else
		fy1 = (float)(Player.Y - npc.y);

	fx2 = (float)npc.hit.back;
	fy2 = (float)npc.hit.top;

	if (fx1 == 0.0f)
		fx1 = 1.0f;
	if (fx2 == 0.0f)
		fx2 = 1.0f;

	if (fy1 / fx1 > fy2 / fx2)
	{
		if (Player.X - 2560 < npc.x + npc.hit.back && Player.X + 2560 > npc.x - npc.hit.back)
		{
			if (Player.Y - 4096 < npc.y + npc.hit.bottom && Player.Y - 4096 > npc.y)
			{
				if (Player.VY < npc.ym)
				{
					Player.Y = npc.y + npc.hit.bottom + 4096 + 0x200;
					Player.VY = npc.ym;
				}
				else
				{
					if (Player.VY < 0)
						Player.VY = 0;
				}

				hit |= 2;
			}

			if (Player.Y + 4096 > npc.y - npc.hit.top && 4096 + Player.Y < npc.y + (3 * 0x200))
			{
				if (Player.VY - npc.ym > 1024) Sound.Sound(23);
				if (MovementMode == 1)
				{
					Player.Y = npc.y - npc.hit.top - 4096 + 0x200;
					hit |= 8;
				}
				else if ((npc.bits & 16)!=0)
				{
					Player.VY = npc.ym - 0x200;
					hit |= 8;
				}
				else if ((Player.Flags & 8)==0 && Player.VY > npc.ym)
				{
					Player.Y = npc.y - npc.hit.top - 4096 + 0x200;
					Player.VY = npc.ym;
					Player.X += npc.xm;
					hit |= 8;
				}
			}
		}
	}
	else
	{
		if (Player.Y - 4096 < npc.y + npc.hit.bottom && Player.Y + 4096 > npc.y - npc.hit.top)
		{
			if (Player.X - 2560 < npc.x + npc.hit.back && Player.X > npc.x)
			{
				if (Player.VX < npc.xm)
					Player.VX = npc.xm;

				Player.X = npc.x + npc.hit.back + 2560;

				hit |= 1;
			}

			if (Player.X + 2560 > npc.x - npc.hit.back && Player.X < npc.x)
			{
				if (Player.VX > npc.xm)
					Player.VX = npc.xm;

				Player.X = npc.x - npc.hit.back - 2560;

				hit |= 4;
			}
		}
	}

	return hit;
}
}}
