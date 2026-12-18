namespace Mono.Globalization.Unicode;

[Token(Token = "0x2000032")]
internal class TailoringInfo
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40000D9")]
	public readonly int LCID; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x40000DA")]
	public readonly int TailoringIndex; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40000DB")]
	public readonly int TailoringCount; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x40000DC")]
	public readonly bool FrenchSort; //Field offset: 0x1C

	[Address(RVA = "0x112A894", Offset = "0x112A894", Length = "0x44")]
	[Token(Token = "0x600009D")]
	public TailoringInfo(int lcid, int tailoringIndex, int tailoringCount, bool frenchSort) { }

}

