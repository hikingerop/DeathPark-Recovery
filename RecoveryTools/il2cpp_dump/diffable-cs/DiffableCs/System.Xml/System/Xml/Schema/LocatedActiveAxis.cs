namespace System.Xml.Schema;

[Token(Token = "0x2000157")]
internal class LocatedActiveAxis : ActiveAxis
{
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400073A")]
	private int column; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x400073B")]
	internal bool isMatched; //Field offset: 0x2C
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400073C")]
	internal KeySequence Ks; //Field offset: 0x30

	[Token(Token = "0x170003D4")]
	internal int Column
	{
		[Address(RVA = "0x1690440", Offset = "0x1690440", Length = "0x8")]
		[Token(Token = "0x6000EC1")]
		internal get { } //Length: 8
	}

	[Address(RVA = "0x1690448", Offset = "0x1690448", Length = "0x30")]
	[Token(Token = "0x6000EC2")]
	internal LocatedActiveAxis(Asttree astfield, KeySequence ks, int column) { }

	[Address(RVA = "0x1690440", Offset = "0x1690440", Length = "0x8")]
	[Token(Token = "0x6000EC1")]
	internal int get_Column() { }

	[Address(RVA = "0x1690478", Offset = "0x1690478", Length = "0x18")]
	[Token(Token = "0x6000EC3")]
	internal void Reactivate(KeySequence ks) { }

}

