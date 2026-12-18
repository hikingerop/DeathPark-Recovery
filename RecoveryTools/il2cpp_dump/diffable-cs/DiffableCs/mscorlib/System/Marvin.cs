namespace System;

[Token(Token = "0x20000E1")]
internal static class Marvin
{
	[CompilerGenerated]
	[Token(Token = "0x4000368")]
	private static readonly ulong <DefaultSeed>k__BackingField; //Field offset: 0x0

	[Token(Token = "0x1700008A")]
	public static ulong DefaultSeed
	{
		[Address(RVA = "0x12982CC", Offset = "0x12982CC", Length = "0x58")]
		[CompilerGenerated]
		[Token(Token = "0x60007F1")]
		 get { } //Length: 88
	}

	[Address(RVA = "0x12982C0", Offset = "0x12982C0", Length = "0xC")]
	[Token(Token = "0x60007F0")]
	private static uint _rotl(uint value, int shift) { }

	[Address(RVA = "0x1298330", Offset = "0x1298330", Length = "0x50")]
	[Token(Token = "0x60007F3")]
	private static Marvin() { }

	[Address(RVA = "0x1298238", Offset = "0x1298238", Length = "0x88")]
	[Token(Token = "0x60007EF")]
	private static void Block(ref uint rp0, ref uint rp1) { }

	[Address(RVA = "0x1297D98", Offset = "0x1297D98", Length = "0xAC")]
	[Token(Token = "0x60007ED")]
	public static int ComputeHash32(ReadOnlySpan<Byte> data, ulong seed) { }

	[Address(RVA = "0x1297E44", Offset = "0x1297E44", Length = "0x3F4")]
	[Token(Token = "0x60007EE")]
	public static int ComputeHash32(ref byte data, int count, ulong seed) { }

	[Address(RVA = "0x1298324", Offset = "0x1298324", Length = "0xC")]
	[Token(Token = "0x60007F2")]
	private static ulong GenerateSeed() { }

	[Address(RVA = "0x12982CC", Offset = "0x12982CC", Length = "0x58")]
	[CompilerGenerated]
	[Token(Token = "0x60007F1")]
	public static ulong get_DefaultSeed() { }

}

