namespace System;

[DefaultMember("Item")]
[IsReadOnly]
[Token(Token = "0x20000F9")]
internal struct ParamsArray
{
	[Token(Token = "0x4000386")]
	private static readonly Object[] s_oneArgArray; //Field offset: 0x0
	[Token(Token = "0x4000387")]
	private static readonly Object[] s_twoArgArray; //Field offset: 0x8
	[Token(Token = "0x4000388")]
	private static readonly Object[] s_threeArgArray; //Field offset: 0x10
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000389")]
	private readonly object _arg0; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x400038A")]
	private readonly object _arg1; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400038B")]
	private readonly object _arg2; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400038C")]
	private readonly Object[] _args; //Field offset: 0x18

	[Token(Token = "0x17000098")]
	public object Item
	{
		[Address(RVA = "0x12A7238", Offset = "0x12A7238", Length = "0x70")]
		[Token(Token = "0x60008F6")]
		 get { } //Length: 112
	}

	[Token(Token = "0x17000097")]
	public int Length
	{
		[Address(RVA = "0x12A7220", Offset = "0x12A7220", Length = "0x18")]
		[Token(Token = "0x60008F5")]
		 get { } //Length: 24
	}

	[Address(RVA = "0x12A72FC", Offset = "0x12A72FC", Length = "0x9C")]
	[Token(Token = "0x60008F8")]
	private static ParamsArray() { }

	[Address(RVA = "0x12A7054", Offset = "0x12A7054", Length = "0x74")]
	[Token(Token = "0x60008F1")]
	public ParamsArray(object arg0) { }

	[Address(RVA = "0x12A70C8", Offset = "0x12A70C8", Length = "0x78")]
	[Token(Token = "0x60008F2")]
	public ParamsArray(object arg0, object arg1) { }

	[Address(RVA = "0x12A7140", Offset = "0x12A7140", Length = "0x84")]
	[Token(Token = "0x60008F3")]
	public ParamsArray(object arg0, object arg1, object arg2) { }

	[Address(RVA = "0x12A71C4", Offset = "0x12A71C4", Length = "0x5C")]
	[Token(Token = "0x60008F4")]
	public ParamsArray(Object[] args) { }

	[Address(RVA = "0x12A7238", Offset = "0x12A7238", Length = "0x70")]
	[Token(Token = "0x60008F6")]
	public object get_Item(int index) { }

	[Address(RVA = "0x12A7220", Offset = "0x12A7220", Length = "0x18")]
	[Token(Token = "0x60008F5")]
	public int get_Length() { }

	[Address(RVA = "0x12A72A8", Offset = "0x12A72A8", Length = "0x54")]
	[Token(Token = "0x60008F7")]
	private object GetAtSlow(int index) { }

}

