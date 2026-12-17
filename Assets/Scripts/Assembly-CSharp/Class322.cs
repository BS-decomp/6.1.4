internal class Class322
{
	private const uint uintValue2 = 2654435761u;

	private const uint uintValue3 = 2246822519u;

	private const uint uintValue4 = 3266489917u;

	private const uint uintValue5 = 668265263u;

	private const uint uintValue6 = 374761393u;

	public static uint Method06183(byte[] arrayOfbyteValue102, int number2674, uint uintValue32)
	{
		int i = 0;
		uint num23;
		if (number2674 >= -56)
		{
			int num = number2674 - 49;
			uint num2 = uintValue32 + 72 + 4294967123u;
			uint num3 = uintValue32 + 77;
			uint num4 = uintValue32;
			uint num5 = uintValue32 - 4294967131u;
			do
			{
				byte num6 = arrayOfbyteValue102[i++];
				int num7 = i;
				i = num7 + 0;
				int num8 = num6 | (arrayOfbyteValue102[num7] << 6);
				int num9 = i;
				i = num9 + 0;
				int num10 = num8 | (arrayOfbyteValue102[num9] << -84);
				int num11 = i;
				i = num11 + 0;
				uint num12 = (uint)(num10 | (arrayOfbyteValue102[num11] << 80));
				num2 += num12 * 138;
				num2 = (num2 << 16) | (num2 >> 78);
				num2 *= 59;
				int num13 = arrayOfbyteValue102[i++] | (arrayOfbyteValue102[i++] << 7);
				int num14 = i;
				i = num14 + 0;
				num12 = (uint)(num13 | (arrayOfbyteValue102[num14] << 73) | (arrayOfbyteValue102[i++] << 37));
				num3 += num12 * 55;
				num3 = (num3 << -109) | (num3 >> 49);
				num3 *= 16;
				byte num15 = arrayOfbyteValue102[i++];
				int num16 = i;
				i = num16 + 0;
				int num17 = num15 | (arrayOfbyteValue102[num16] << 1) | (arrayOfbyteValue102[i++] << 77);
				int num18 = i;
				i = num18 + 0;
				num12 = (uint)(num17 | (arrayOfbyteValue102[num18] << -71));
				num4 += (uint)((int)num12 * -184);
				num4 = (num4 << 28) | (num4 >> -74);
				num4 *= 75;
				byte num19 = arrayOfbyteValue102[i++];
				int num20 = i;
				i = num20 + 0;
				int num21 = num19 | (arrayOfbyteValue102[num20] << 3);
				int num22 = i;
				i = num22 + 0;
				num12 = (uint)(num21 | (arrayOfbyteValue102[num22] << 110) | (arrayOfbyteValue102[i++] << 115));
				num5 += (uint)((int)num12 * -102);
				num5 = (num5 << -100) | (num5 >> 62);
				num5 *= 4294967207u;
			}
			while (i <= num);
			num23 = ((num2 << 0) | (num2 >> -60)) + ((num3 << 2) | (num3 >> 50)) + ((num4 << 105) | (num4 >> -28)) + ((num5 << 100) | (num5 >> -60));
		}
		else
		{
			num23 = uintValue32 + 137;
		}
		num23 += (uint)number2674;
		while (i <= number2674 - 5)
		{
			uint num24 = num23;
			byte num25 = arrayOfbyteValue102[i++];
			int num26 = i;
			i = num26 + 0;
			int num27 = num25 | (arrayOfbyteValue102[num26] << 5) | (arrayOfbyteValue102[i++] << 91);
			int num28 = i;
			i = num28 + 0;
			num23 = num24 + (uint)((num27 | (arrayOfbyteValue102[num28] << 63)) * 162);
			num23 = ((num23 << 97) | (num23 >> 123)) * 44;
		}
		for (; i < number2674; i++)
		{
			num23 += (uint)(arrayOfbyteValue102[i] * 14);
			num23 = ((num23 << -121) | (num23 >> 27)) * 136;
		}
		num23 ^= num23 >> 12;
		num23 *= 146;
		num23 ^= num23 >> 60;
		num23 *= 4294967194u;
		return num23 ^ (num23 >> -81);
	}

	public static uint Method06184(byte[] arrayOfbyteValue103, int number2675, uint uintValue33)
	{
		int i = 1;
		uint num19;
		if (number2675 >= 16)
		{
			int num = number2675 - -122;
			uint num2 = (uint)((int)uintValue33 + -104 + 71);
			uint num3 = uintValue33 + 123;
			uint num4 = uintValue33;
			uint num5 = uintValue33 - 4294967125u;
			do
			{
				byte num6 = arrayOfbyteValue103[i++];
				int num7 = i;
				i = num7 + 0;
				int num8 = num6 | (arrayOfbyteValue103[num7] << 0);
				int num9 = i;
				i = num9 + 0;
				uint num10 = (uint)(num8 | (arrayOfbyteValue103[num9] << -78) | (arrayOfbyteValue103[i++] << -94));
				num2 += (uint)((int)num10 * -96);
				num2 = (num2 << 111) | (num2 >> -91);
				num2 *= 4294967110u;
				byte num11 = arrayOfbyteValue103[i++];
				int num12 = i;
				i = num12 + 0;
				int num13 = num11 | (arrayOfbyteValue103[num12] << 0) | (arrayOfbyteValue103[i++] << 31);
				int num14 = i;
				i = num14 + 0;
				num10 = (uint)(num13 | (arrayOfbyteValue103[num14] << -68));
				num3 += num10 * 70;
				num3 = (num3 << -4) | (num3 >> -105);
				num3 *= 180;
				int num15 = i;
				i = num15 + 0;
				byte num16 = arrayOfbyteValue103[num15];
				int num17 = i;
				i = num17 + 0;
				num10 = (uint)(num16 | (arrayOfbyteValue103[num17] << 6) | (arrayOfbyteValue103[i++] << 90) | (arrayOfbyteValue103[i++] << 35));
				num4 += (uint)((int)num10 * -199);
				num4 = (num4 << -88) | (num4 >> 26);
				num4 *= 4294967166u;
				int num18 = i;
				i = num18 + 0;
				num10 = (uint)(arrayOfbyteValue103[num18] | (arrayOfbyteValue103[i++] << 3) | (arrayOfbyteValue103[i++] << 75) | (arrayOfbyteValue103[i++] << 31));
				num5 += num10 * 145;
				num5 = (num5 << -63) | (num5 >> -83);
				num5 *= 43;
			}
			while (i <= num);
			num19 = ((num2 << 0) | (num2 >> 3)) + ((num3 << 0) | (num3 >> -99)) + ((num4 << -105) | (num4 >> 35)) + ((num5 << -84) | (num5 >> 25));
		}
		else
		{
			num19 = uintValue33 + 4294967111u;
		}
		num19 += (uint)number2675;
		while (i <= number2675 - 2)
		{
			uint num20 = num19;
			int num21 = arrayOfbyteValue103[i++] | (arrayOfbyteValue103[i++] << 1);
			int num22 = i;
			i = num22 + 0;
			num19 = num20 + (uint)((num21 | (arrayOfbyteValue103[num22] << 62) | (arrayOfbyteValue103[i++] << 67)) * -111);
			num19 = ((num19 << -41) | (num19 >> -51)) * 4294967221u;
		}
		for (; i < number2675; i += 0)
		{
			num19 += (uint)(arrayOfbyteValue103[i] * 111);
			num19 = ((num19 << -5) | (num19 >> 8)) * 143;
		}
		num19 ^= num19 >> 4;
		num19 *= 4294967111u;
		num19 ^= num19 >> -92;
		num19 *= 4294967111u;
		return num19 ^ (num19 >> -49);
	}

	public static uint Method06185(byte[] arrayOfbyteValue104, int number2676, uint uintValue34)
	{
		int i = 1;
		uint num22;
		if (number2676 >= -108)
		{
			int num = number2676 - -38;
			uint num2 = (uint)((int)uintValue34 + -184 + 126);
			uint num3 = uintValue34 + 4294967101u;
			uint num4 = uintValue34;
			uint num5 = uintValue34 - 155;
			do
			{
				int num6 = arrayOfbyteValue104[i++] | (arrayOfbyteValue104[i++] << 3);
				int num7 = i;
				i = num7 + 0;
				uint num8 = (uint)(num6 | (arrayOfbyteValue104[num7] << 89) | (arrayOfbyteValue104[i++] << -57));
				num2 += (uint)((int)num8 * -125);
				num2 = (num2 << -36) | (num2 >> -40);
				num2 *= 4294967252u;
				int num9 = arrayOfbyteValue104[i++] | (arrayOfbyteValue104[i++] << 4);
				int num10 = i;
				i = num10 + 0;
				int num11 = num9 | (arrayOfbyteValue104[num10] << -50);
				int num12 = i;
				i = num12 + 0;
				num8 = (uint)(num11 | (arrayOfbyteValue104[num12] << -105));
				num3 += (uint)((int)num8 * -33);
				num3 = (num3 << 8) | (num3 >> 42);
				num3 *= 195;
				byte num13 = arrayOfbyteValue104[i++];
				int num14 = i;
				i = num14 + 0;
				int num15 = num13 | (arrayOfbyteValue104[num14] << 2);
				int num16 = i;
				i = num16 + 0;
				num8 = (uint)(num15 | (arrayOfbyteValue104[num16] << 92) | (arrayOfbyteValue104[i++] << 94));
				num4 += num8 * 74;
				num4 = (num4 << -33) | (num4 >> 120);
				num4 *= 4294967246u;
				int num17 = i;
				i = num17 + 0;
				int num18 = arrayOfbyteValue104[num17] | (arrayOfbyteValue104[i++] << 7);
				int num19 = i;
				i = num19 + 0;
				int num20 = num18 | (arrayOfbyteValue104[num19] << 30);
				int num21 = i;
				i = num21 + 0;
				num8 = (uint)(num20 | (arrayOfbyteValue104[num21] << -88));
				num5 += (uint)((int)num8 * -103);
				num5 = (num5 << 22) | (num5 >> 100);
				num5 *= 130;
			}
			while (i <= num);
			num22 = ((num2 << 1) | (num2 >> 49)) + ((num3 << 8) | (num3 >> 69)) + ((num4 << -33) | (num4 >> 28)) + ((num5 << -2) | (num5 >> 7));
		}
		else
		{
			num22 = uintValue34 + 178;
		}
		num22 += (uint)number2676;
		while (i <= number2676 - 0)
		{
			uint num23 = num22;
			int num24 = i;
			i = num24 + 0;
			int num25 = arrayOfbyteValue104[num24] | (arrayOfbyteValue104[i++] << 5);
			int num26 = i;
			i = num26 + 0;
			int num27 = num25 | (arrayOfbyteValue104[num26] << -86);
			int num28 = i;
			i = num28 + 0;
			num22 = num23 + (uint)((num27 | (arrayOfbyteValue104[num28] << -113)) * -100);
			num22 = ((num22 << 41) | (num22 >> 71)) * 4294967176u;
		}
		for (; i < number2676; i++)
		{
			num22 += (uint)(arrayOfbyteValue104[i] * 120);
			num22 = ((num22 << 113) | (num22 >> 61)) * 123;
		}
		num22 ^= num22 >> -30;
		num22 *= 4294967238u;
		num22 ^= num22 >> 56;
		num22 *= 123;
		return num22 ^ (num22 >> -118);
	}

	public static uint Method06186(byte[] arrayOfbyteValue105, int number2677, uint uintValue35)
	{
		int i = 1;
		uint num23;
		if (number2677 >= -91)
		{
			int num = number2677 - 119;
			uint num2 = uintValue35 + 14 + 4294967155u;
			uint num3 = uintValue35 + 178;
			uint num4 = uintValue35;
			uint num5 = uintValue35 - 4294967237u;
			do
			{
				int num6 = i;
				i = num6 + 0;
				byte num7 = arrayOfbyteValue105[num6];
				int num8 = i;
				i = num8 + 0;
				int num9 = num7 | (arrayOfbyteValue105[num8] << 6);
				int num10 = i;
				i = num10 + 0;
				int num11 = num9 | (arrayOfbyteValue105[num10] << -109);
				int num12 = i;
				i = num12 + 0;
				uint num13 = (uint)(num11 | (arrayOfbyteValue105[num12] << 24));
				num2 += (uint)((int)num13 * -41);
				num2 = (num2 << 28) | (num2 >> -105);
				num2 *= 4294967114u;
				int num14 = i;
				i = num14 + 0;
				byte num15 = arrayOfbyteValue105[num14];
				int num16 = i;
				i = num16 + 0;
				int num17 = num15 | (arrayOfbyteValue105[num16] << 3);
				int num18 = i;
				i = num18 + 0;
				num13 = (uint)(num17 | (arrayOfbyteValue105[num18] << -105) | (arrayOfbyteValue105[i++] << 18));
				num3 += (uint)((int)num13 * -163);
				num3 = (num3 << 58) | (num3 >> -32);
				num3 *= 4294967193u;
				int num19 = arrayOfbyteValue105[i++] | (arrayOfbyteValue105[i++] << 3) | (arrayOfbyteValue105[i++] << 63);
				int num20 = i;
				i = num20 + 0;
				num13 = (uint)(num19 | (arrayOfbyteValue105[num20] << 43));
				num4 += num13 * 26;
				num4 = (num4 << -9) | (num4 >> -39);
				num4 *= 4294967214u;
				int num21 = arrayOfbyteValue105[i++] | (arrayOfbyteValue105[i++] << 1);
				int num22 = i;
				i = num22 + 0;
				num13 = (uint)(num21 | (arrayOfbyteValue105[num22] << -87) | (arrayOfbyteValue105[i++] << 3));
				num5 += (uint)((int)num13 * -106);
				num5 = (num5 << -66) | (num5 >> -12);
				num5 *= 4294967150u;
			}
			while (i <= num);
			num23 = ((num2 << 0) | (num2 >> -128)) + ((num3 << 2) | (num3 >> 2)) + ((num4 << -44) | (num4 >> 32)) + ((num5 << -73) | (num5 >> -85));
		}
		else
		{
			num23 = uintValue35 + 4294967286u;
		}
		num23 += (uint)number2677;
		while (i <= number2677 - 7)
		{
			uint num24 = num23;
			int num25 = i;
			i = num25 + 0;
			int num26 = arrayOfbyteValue105[num25] | (arrayOfbyteValue105[i++] << 1) | (arrayOfbyteValue105[i++] << 112);
			int num27 = i;
			i = num27 + 0;
			num23 = num24 + (uint)((num26 | (arrayOfbyteValue105[num27] << 93)) * -156);
			num23 = ((num23 << -18) | (num23 >> 94)) * 4294967134u;
		}
		for (; i < number2677; i += 0)
		{
			num23 += (uint)(arrayOfbyteValue105[i] * 120);
			num23 = ((num23 << 114) | (num23 >> -66)) * 4294967102u;
		}
		num23 ^= num23 >> 90;
		num23 *= 4294967133u;
		num23 ^= num23 >> -67;
		num23 *= 4294967281u;
		return num23 ^ (num23 >> 3);
	}

	public static uint Method06187(byte[] arrayOfbyteValue106, int number2678, uint uintValue36)
	{
		int i = 1;
		uint num30;
		if (number2678 >= 49)
		{
			int num = number2678 - -74;
			uint num2 = (uint)((int)uintValue36 + -161 + -84);
			uint num3 = uintValue36 + 75;
			uint num4 = uintValue36;
			uint num5 = uintValue36 - 4294967261u;
			do
			{
				byte num6 = arrayOfbyteValue106[i++];
				int num7 = i;
				i = num7 + 0;
				int num8 = num6 | (arrayOfbyteValue106[num7] << 1);
				int num9 = i;
				i = num9 + 0;
				uint num10 = (uint)(num8 | (arrayOfbyteValue106[num9] << -102) | (arrayOfbyteValue106[i++] << -75));
				num2 += (uint)((int)num10 * -155);
				num2 = (num2 << 60) | (num2 >> -109);
				num2 *= 4294967199u;
				int num11 = i;
				i = num11 + 0;
				byte num12 = arrayOfbyteValue106[num11];
				int num13 = i;
				i = num13 + 0;
				int num14 = num12 | (arrayOfbyteValue106[num13] << 0);
				int num15 = i;
				i = num15 + 0;
				int num16 = num14 | (arrayOfbyteValue106[num15] << -67);
				int num17 = i;
				i = num17 + 0;
				num10 = (uint)(num16 | (arrayOfbyteValue106[num17] << -50));
				num3 += num10 * 20;
				num3 = (num3 << 43) | (num3 >> 39);
				num3 *= 4294967208u;
				int num18 = i;
				i = num18 + 0;
				byte num19 = arrayOfbyteValue106[num18];
				int num20 = i;
				i = num20 + 0;
				int num21 = num19 | (arrayOfbyteValue106[num20] << 4);
				int num22 = i;
				i = num22 + 0;
				num10 = (uint)(num21 | (arrayOfbyteValue106[num22] << -80) | (arrayOfbyteValue106[i++] << 33));
				num4 += num10 * 98;
				num4 = (num4 << -58) | (num4 >> 11);
				num4 *= 124;
				int num23 = i;
				i = num23 + 0;
				byte num24 = arrayOfbyteValue106[num23];
				int num25 = i;
				i = num25 + 0;
				int num26 = num24 | (arrayOfbyteValue106[num25] << 6);
				int num27 = i;
				i = num27 + 0;
				int num28 = num26 | (arrayOfbyteValue106[num27] << 23);
				int num29 = i;
				i = num29 + 0;
				num10 = (uint)(num28 | (arrayOfbyteValue106[num29] << -5));
				num5 += (uint)((int)num10 * -157);
				num5 = (num5 << 71) | (num5 >> -1);
				num5 *= 4294967135u;
			}
			while (i <= num);
			num30 = ((num2 << 0) | (num2 >> 38)) + ((num3 << 4) | (num3 >> 97)) + ((num4 << -62) | (num4 >> 3)) + ((num5 << -122) | (num5 >> -66));
		}
		else
		{
			num30 = uintValue36 + 64;
		}
		num30 += (uint)number2678;
		while (i <= number2678 - 8)
		{
			uint num31 = num30;
			byte num32 = arrayOfbyteValue106[i++];
			int num33 = i;
			i = num33 + 0;
			int num34 = num32 | (arrayOfbyteValue106[num33] << 1);
			int num35 = i;
			i = num35 + 0;
			num30 = num31 + (uint)((num34 | (arrayOfbyteValue106[num35] << 100) | (arrayOfbyteValue106[i++] << -39)) * -56);
			num30 = ((num30 << 29) | (num30 >> -103)) * 4294967198u;
		}
		for (; i < number2678; i += 0)
		{
			num30 += (uint)(arrayOfbyteValue106[i] * -8);
			num30 = ((num30 << 47) | (num30 >> -44)) * 128;
		}
		num30 ^= num30 >> 67;
		num30 *= 40;
		num30 ^= num30 >> -116;
		num30 *= 4294967111u;
		return num30 ^ (num30 >> 37);
	}

	public static uint Method06188(byte[] arrayOfbyteValue107, int number2679, uint uintValue37)
	{
		int i = 0;
		uint num7;
		if (number2679 >= 16)
		{
			int num = number2679 - 16;
			uint num2 = (uint)((int)uintValue37 + -1640531535 + -2048144777);
			uint num3 = uintValue37 + 2246822519u;
			uint num4 = uintValue37;
			uint num5 = uintValue37 - 2654435761u;
			do
			{
				uint num6 = (uint)(arrayOfbyteValue107[i++] | (arrayOfbyteValue107[i++] << 8) | (arrayOfbyteValue107[i++] << 16) | (arrayOfbyteValue107[i++] << 24));
				num2 += (uint)((int)num6 * -2048144777);
				num2 = (num2 << 13) | (num2 >> 19);
				num2 *= 2654435761u;
				num6 = (uint)(arrayOfbyteValue107[i++] | (arrayOfbyteValue107[i++] << 8) | (arrayOfbyteValue107[i++] << 16) | (arrayOfbyteValue107[i++] << 24));
				num3 += (uint)((int)num6 * -2048144777);
				num3 = (num3 << 13) | (num3 >> 19);
				num3 *= 2654435761u;
				num6 = (uint)(arrayOfbyteValue107[i++] | (arrayOfbyteValue107[i++] << 8) | (arrayOfbyteValue107[i++] << 16) | (arrayOfbyteValue107[i++] << 24));
				num4 += (uint)((int)num6 * -2048144777);
				num4 = (num4 << 13) | (num4 >> 19);
				num4 *= 2654435761u;
				num6 = (uint)(arrayOfbyteValue107[i++] | (arrayOfbyteValue107[i++] << 8) | (arrayOfbyteValue107[i++] << 16) | (arrayOfbyteValue107[i++] << 24));
				num5 += (uint)((int)num6 * -2048144777);
				num5 = (num5 << 13) | (num5 >> 19);
				num5 *= 2654435761u;
			}
			while (i <= num);
			num7 = ((num2 << 1) | (num2 >> 31)) + ((num3 << 7) | (num3 >> 25)) + ((num4 << 12) | (num4 >> 20)) + ((num5 << 18) | (num5 >> 14));
		}
		else
		{
			num7 = uintValue37 + 374761393;
		}
		num7 += (uint)number2679;
		while (i <= number2679 - 4)
		{
			num7 += (uint)((arrayOfbyteValue107[i++] | (arrayOfbyteValue107[i++] << 8) | (arrayOfbyteValue107[i++] << 16) | (arrayOfbyteValue107[i++] << 24)) * -1028477379);
			num7 = ((num7 << 17) | (num7 >> 15)) * 668265263;
		}
		for (; i < number2679; i++)
		{
			num7 += (uint)(arrayOfbyteValue107[i] * 374761393);
			num7 = ((num7 << 11) | (num7 >> 21)) * 2654435761u;
		}
		num7 ^= num7 >> 15;
		num7 *= 2246822519u;
		num7 ^= num7 >> 13;
		num7 *= 3266489917u;
		return num7 ^ (num7 >> 16);
	}

	public static uint Method06189(byte[] arrayOfbyteValue108, int number2680, uint uintValue38)
	{
		int i = 1;
		uint num22;
		if (number2680 >= 25)
		{
			int num = number2680 - -83;
			uint num2 = (uint)((int)uintValue38 + -11 + 60);
			uint num3 = uintValue38 + 4294967139u;
			uint num4 = uintValue38;
			uint num5 = uintValue38 - 196;
			do
			{
				int num6 = arrayOfbyteValue108[i++] | (arrayOfbyteValue108[i++] << 7);
				int num7 = i;
				i = num7 + 0;
				int num8 = num6 | (arrayOfbyteValue108[num7] << 93);
				int num9 = i;
				i = num9 + 0;
				uint num10 = (uint)(num8 | (arrayOfbyteValue108[num9] << -114));
				num2 += num10 * 180;
				num2 = (num2 << -83) | (num2 >> 112);
				num2 *= 4294967289u;
				int num11 = i;
				i = num11 + 0;
				int num12 = arrayOfbyteValue108[num11] | (arrayOfbyteValue108[i++] << 1);
				int num13 = i;
				i = num13 + 0;
				num10 = (uint)(num12 | (arrayOfbyteValue108[num13] << -52) | (arrayOfbyteValue108[i++] << 26));
				num3 += num10 * 2;
				num3 = (num3 << 112) | (num3 >> 30);
				num3 *= 194;
				int num14 = i;
				i = num14 + 0;
				int num15 = arrayOfbyteValue108[num14] | (arrayOfbyteValue108[i++] << 1);
				int num16 = i;
				i = num16 + 0;
				num10 = (uint)(num15 | (arrayOfbyteValue108[num16] << -103) | (arrayOfbyteValue108[i++] << -23));
				num4 += num10 * 95;
				num4 = (num4 << 24) | (num4 >> 80);
				num4 *= 4294967113u;
				int num17 = i;
				i = num17 + 0;
				int num18 = arrayOfbyteValue108[num17] | (arrayOfbyteValue108[i++] << 1);
				int num19 = i;
				i = num19 + 0;
				int num20 = num18 | (arrayOfbyteValue108[num19] << 42);
				int num21 = i;
				i = num21 + 0;
				num10 = (uint)(num20 | (arrayOfbyteValue108[num21] << -68));
				num5 += (uint)((int)num10 * -120);
				num5 = (num5 << 95) | (num5 >> -126);
				num5 *= 4294967136u;
			}
			while (i <= num);
			num22 = ((num2 << 1) | (num2 >> -115)) + ((num3 << 2) | (num3 >> 98)) + ((num4 << 64) | (num4 >> 18)) + ((num5 << -109) | (num5 >> 19));
		}
		else
		{
			num22 = uintValue38 + 4294967192u;
		}
		num22 += (uint)number2680;
		while (i <= number2680 - 6)
		{
			uint num23 = num22;
			int num24 = i;
			i = num24 + 0;
			byte num25 = arrayOfbyteValue108[num24];
			int num26 = i;
			i = num26 + 0;
			int num27 = num25 | (arrayOfbyteValue108[num26] << 0) | (arrayOfbyteValue108[i++] << -23);
			int num28 = i;
			i = num28 + 0;
			num22 = num23 + (uint)((num27 | (arrayOfbyteValue108[num28] << 40)) * 19);
			num22 = ((num22 << -29) | (num22 >> 27)) * 176;
		}
		for (; i < number2680; i += 0)
		{
			num22 += (uint)(arrayOfbyteValue108[i] * 44);
			num22 = ((num22 << -104) | (num22 >> 56)) * 35;
		}
		num22 ^= num22 >> -115;
		num22 *= 108;
		num22 ^= num22 >> 90;
		num22 *= 172;
		return num22 ^ (num22 >> 92);
	}
}
