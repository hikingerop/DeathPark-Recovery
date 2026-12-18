namespace System.Data;

[Token(Token = "0x200006C")]
internal sealed class Operators
{
	[Token(Token = "0x4000235")]
	private static readonly Int32[] s_priority; //Field offset: 0x0
	[Token(Token = "0x4000236")]
	private static readonly String[] s_looks; //Field offset: 0x8

	[Address(RVA = "0x1495094", Offset = "0x1495094", Length = "0x62C")]
	[Token(Token = "0x60005F6")]
	private static Operators() { }

	[Address(RVA = "0x148F754", Offset = "0x148F754", Length = "0x1C")]
	[Token(Token = "0x60005F1")]
	internal static bool IsArithmetical(int op) { }

	[Address(RVA = "0x148F734", Offset = "0x148F734", Length = "0x20")]
	[Token(Token = "0x60005F2")]
	internal static bool IsLogical(int op) { }

	[Address(RVA = "0x148F724", Offset = "0x148F724", Length = "0x10")]
	[Token(Token = "0x60005F3")]
	internal static bool IsRelational(int op) { }

	[Address(RVA = "0x1493298", Offset = "0x1493298", Length = "0xAC")]
	[Token(Token = "0x60005F4")]
	internal static int Priority(int op) { }

	[Address(RVA = "0x14931D8", Offset = "0x14931D8", Length = "0xC0")]
	[Token(Token = "0x60005F5")]
	internal static string ToString(int op) { }

}

