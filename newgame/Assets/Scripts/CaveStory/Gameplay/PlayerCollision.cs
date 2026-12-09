// Collision formulas adapted from CSE2/src/MycHit.cpp. See CSE2/LICENCE.txt.
namespace NewGame.CaveStory { public sealed partial class CavePlayer {
int JudgeHitMyCharBlock(int x, int y)
{
	int hit = 0;

	// Left wall
	if (Y - 4096 < (y * 0x10 + 4) * 0x200
		&& Y + 4096 > (y * 0x10 - 4) * 0x200
		&& X - 2560 < (x * 0x10 + 8) * 0x200
		&& X - 2560 > x * 0x10 * 0x200)
	{
		// Clip
		X = ((x * 0x10 + 8) * 0x200) + 2560;

		// Halt momentum
		if (VX < -0x180)
			VX = -0x180;
		if (!Left && VX < 0)
			VX = 0;

		// Set that a left wall was hit
		hit |= 1;
	}

	// Right wall
	if (Y - 4096 < (y * 0x10 + 4) * 0x200
		&& Y + 4096 > (y * 0x10 - 4) * 0x200
		&& X + 2560 > (x * 0x10 - 8) * 0x200
		&& X + 2560 < x * 0x10 * 0x200)
	{
		// Clip
		X = ((x * 0x10 - 8) * 0x200) - 2560;

		// Halt momentum
		if (VX > 0x180)
			VX = 0x180;
		if (!Right && VX > 0)
			VX = 0;

		// Set that a right wall was hit
		hit |= 4;
	}

	// Ceiling
	if (X - 2560 < (x * 0x10 + 5) * 0x200
		&& X + 2560 > (x * 0x10 - 5) * 0x200
		&& Y - 4096 < (y * 0x10 + 8) * 0x200
		&& Y - 4096 > y * 0x10 * 0x200)
	{
		// Clip
		Y = ((y * 0x10 + 8) * 0x200) + 4096;

		// Halt momentum
		if (VY < 0)
			VY = 0;

		// Set that a ceiling was hit
		hit |= 2;
	}

	// Floor
	if (X - 2560 < (x * 0x10 + 5) * 0x200
		&& X + 2560 > ((x * 0x10 - 5) * 0x200)
		&& Y + 4096 > (y * 0x10 - 8) * 0x200
		&& Y + 4096 < y * 0x10 * 0x200)
	{
		// Clip
		Y = ((y * 0x10 - 8) * 0x200) - 4096;

		// Halt momentum
		if (VY > 0)
			VY = 0;

		// Set that a floor was hit
		hit |= 8;
	}

	return hit;
}

int JudgeHitMyCharTriangleA(int x, int y)
{
	int hit = 0;

	if (X < (x * 0x10 + 8) * 0x200
		&& X > (x * 0x10 - 8) * 0x200
		&& Y - 4096 < (y * 0x10 * 0x200) - (X - x * 0x10 * 0x200) / 2 + 0x800
		&& Y + 4096 > (y * 0x10 - 8) * 0x200)
	{
		// Clip
		Y = (y * 0x10 * 0x200) - ((X - x * 0x10 * 0x200) / 2) + 0x800 + 4096;

		// Halt momentum
		if (VY < 0)
			VY = 0;

		// Set that hit a ceiling
		hit |= 2;
	}

	return hit;
}

int JudgeHitMyCharTriangleB(int x, int y)
{
	int hit = 0;

	if (X < (x * 0x10 + 8) * 0x200
		&& X > (x * 0x10 - 8) * 0x200
		&& Y - 4096 < (y * 0x10 * 0x200) - ((X - x * 0x10 * 0x200) / 2) - 0x800
		&& Y + 4096 > (y * 0x10 - 8) * 0x200)
	{
		// Clip
		Y = (y * 0x10 * 0x200) - ((X - x * 0x10 * 0x200) / 2) - 0x800 + 4096;

		// Halt momentum
		if (VY < 0)
			VY = 0;

		// Set that hit a ceiling
		hit |= 2;
	}

	return hit;
}

int JudgeHitMyCharTriangleC(int x, int y)
{
	int hit = 0;

	if (X < (x * 0x10 + 8) * 0x200
		&& X > (x * 0x10 - 8) * 0x200
		&& Y - 4096 < (y * 0x10 * 0x200) + ((X - x * 0x10 * 0x200) / 2) - 0x800
		&& Y + 4096 > (y * 0x10 - 8) * 0x200)
	{
		// Clip
		Y = (y * 0x10 * 0x200) + ((X - x * 0x10 * 0x200) / 2) - 0x800 + 4096;

		// Halt momentum
		if (VY < 0)
			VY = 0;

		// Set that hit a ceiling
		hit |= 2;
	}

	return hit;
}

int JudgeHitMyCharTriangleD(int x, int y)
{
	int hit = 0;

	if (X < (x * 0x10 + 8) * 0x200
		&& X > (x * 0x10 - 8) * 0x200
		&& Y - 4096 < (y * 0x10 * 0x200) + ((X - x * 0x10 * 0x200) / 2) + 0x800
		&& Y + 4096 > (y * 0x10 - 8) * 0x200)
	{
		// Clip
		Y = (y * 0x10 * 0x200) + ((X - x * 0x10 * 0x200) / 2) + 0x800 + 4096;

		// Halt momentum
		if (VY < 0)
			VY = 0;

		// Set that hit a ceiling
		hit |= 2;
	}

	return hit;
}

int JudgeHitMyCharTriangleE(int x, int y)
{
	int hit = 0;

	hit |= 0x10000;

	if (X < (x * 0x10 + 8) * 0x200
		&& X > (x * 0x10 - 8) * 0x200
		&& Y + 4096 > (y * 0x10 * 0x200) + ((X - x * 0x10 * 0x200) / 2) - 0x800
		&& Y - 4096 < (y * 0x10 + 8) * 0x200)
	{
		// Clip
		Y = (y * 0x10 * 0x200) + ((X - x * 0x10 * 0x200) / 2) - 0x800 - 4096;

		// Halt momentum
		if (VY > 0)
			VY = 0;

		// Set that hit this slope
		hit |= 0x28;
	}

	return hit;
}

int JudgeHitMyCharTriangleF(int x, int y)
{
	int hit = 0;

	hit |= 0x20000;

	if (X < (x * 0x10 + 8) * 0x200
		&& X > (x * 0x10 - 8) * 0x200
		&& Y + 4096 > (y * 0x10 * 0x200) + ((X - x * 0x10 * 0x200) / 2) + 0x800
		&& Y - 4096 < (y * 0x10 + 8) * 0x200)
	{
		// Clip
		Y = (y * 0x10 * 0x200) + ((X - x * 0x10 * 0x200) / 2) + 0x800 - 4096;

		// Halt momentum
		if (VY > 0)
			VY = 0;

		// Set that hit this slope
		hit |= 0x28;
	}

	return hit;
}

int JudgeHitMyCharTriangleG(int x, int y)
{
	int hit = 0;

	hit |= 0x40000;

	if (X < (x * 0x10 + 8) * 0x200
		&& X > (x * 0x10 - 8) * 0x200
		&& Y + 4096 > (y * 0x10 * 0x200) - ((X - x * 0x10 * 0x200) / 2) + 0x800
		&& Y - 4096 < (y * 0x10 + 8) * 0x200)
	{
		// Clip
		Y = (y * 0x10 * 0x200) - ((X - x * 0x10 * 0x200) / 2) + 0x800 - 4096;

		// Halt momentum
		if (VY > 0)
			VY = 0;

		// Set that hit this slope
		hit |= 0x18;
	}

	return hit;
}

int JudgeHitMyCharTriangleH(int x, int y)
{
	int hit = 0;

	hit |= 0x80000;

	if (X < (x * 0x10 + 8) * 0x200
		&& X > (x * 0x10 - 8) * 0x200
		&& Y + 4096 > (y * 0x10 * 0x200) - ((X - x * 0x10 * 0x200) / 2) - 0x800
		&& Y - 4096 < (y * 0x10 + 8) * 0x200)
	{
		// Clip
		Y = (y * 0x10 * 0x200) - ((X - x * 0x10 * 0x200) / 2) - 0x800 - 4096;

		// Halt momentum
		if (VY > 0)
			VY = 0;

		// Set that hit this slope
		hit |= 0x18;
	}

	return hit;
}

int JudgeHitMyCharWater(int x, int y)
{
	int hit = 0;

	if (X - 2560 < (x * 0x10 + 5) * 0x200
		&& X + 2560 > ((x * 0x10 - 5) * 0x200)
		&& Y - 4096 < ((y * 0x10 + 5) * 0x200)
		&& Y + 4096 > y * 0x10 * 0x200)
		hit |= 0x100;

	return hit;
}


}}