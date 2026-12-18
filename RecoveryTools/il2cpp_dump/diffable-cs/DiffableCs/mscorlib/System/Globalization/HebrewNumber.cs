namespace System.Globalization;

[Token(Token = "0x2000520")]
internal class HebrewNumber
{
	[Token(Token = "0x2000521")]
	private enum HebrewToken
	{
		Invalid = -1,
		Digit400 = 0,
		Digit200_300 = 1,
		Digit100 = 2,
		Digit10 = 3,
		Digit1 = 4,
		Digit6_7 = 5,
		Digit7 = 6,
		Digit9 = 7,
		SingleQuote = 8,
		DoubleQuote = 9,
	}

	[Token(Token = "0x2000522")]
	private struct HebrewValue
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400151A")]
		internal HebrewToken token; //Field offset: 0x0
		[FieldOffset(Offset = "0x2")]
		[Token(Token = "0x400151B")]
		internal short value; //Field offset: 0x2

		[Address(RVA = "0x1204990", Offset = "0x1204990", Length = "0xC")]
		[Token(Token = "0x60025DD")]
		internal HebrewValue(HebrewToken token, short value) { }

	}

	[Token(Token = "0x2000523")]
	public enum HS
	{
		_err = -1,
		Start = 0,
		S400 = 1,
		S400_400 = 2,
		S400_X00 = 3,
		S400_X0 = 4,
		X00_DQ = 5,
		S400_X00_X0 = 6,
		X0_DQ = 7,
		X = 8,
		X0 = 9,
		X00 = 10,
		S400_DQ = 11,
		S400_400_DQ = 12,
		S400_400_100 = 13,
		S9 = 14,
		X00_S9 = 15,
		S9_DQ = 16,
		END = 100,
	}

	[Token(Token = "0x400150B")]
	private static readonly HebrewValue[] s_hebrewValues; //Field offset: 0x0
	[Token(Token = "0x400150C")]
	private static char s_maxHebrewNumberCh; //Field offset: 0x8
	[Token(Token = "0x400150D")]
	private static readonly HS[] s_numberPasingState; //Field offset: 0x10

	[Address(RVA = "0x12046E0", Offset = "0x12046E0", Length = "0x2B0")]
	[Token(Token = "0x60025DC")]
	private static HebrewNumber() { }

	[Address(RVA = "0x1204614", Offset = "0x1204614", Length = "0xCC")]
	[Token(Token = "0x60025DB")]
	internal static bool IsDigit(char ch) { }

	[Address(RVA = "0x120447C", Offset = "0x120447C", Length = "0x198")]
	[Token(Token = "0x60025DA")]
	internal static HebrewNumberParsingState ParseByChar(char ch, ref HebrewNumberParsingContext context) { }

	[Address(RVA = "0x12041D0", Offset = "0x12041D0", Length = "0x2AC")]
	[Token(Token = "0x60025D9")]
	internal static string ToString(int Number) { }

}

