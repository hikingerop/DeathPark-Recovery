namespace System;

[IsByRefLike]
[Obsolete("Types with embedded references are not supported in this version of your compiler.", True)]
[Token(Token = "0x2000147")]
internal struct ByReference
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40004BE")]
	private IntPtr _value; //Field offset: 0x0

	[Token(Token = "0x17000116")]
	public T Value
	{
		[Address(RVA = "0xFA0EC4", Offset = "0xFA0EC4", Length = "0x34")]
		[Intrinsic]
		[Token(Token = "0x6000CDA")]
		 get { } //Length: 52
	}

	[Address(RVA = "0xFA0E90", Offset = "0xFA0E90", Length = "0x34")]
	[Intrinsic]
	[Token(Token = "0x6000CD9")]
	public ByReference`1(ref T value) { }

	[Address(RVA = "0xFA0EC4", Offset = "0xFA0EC4", Length = "0x34")]
	[Intrinsic]
	[Token(Token = "0x6000CDA")]
	public T get_Value() { }

}

