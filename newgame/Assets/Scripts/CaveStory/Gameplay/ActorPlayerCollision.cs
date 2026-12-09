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

}}
