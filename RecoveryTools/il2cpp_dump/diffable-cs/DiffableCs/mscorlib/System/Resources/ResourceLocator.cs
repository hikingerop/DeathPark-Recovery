namespace System.Resources;

[Token(Token = "0x2000496")]
internal struct ResourceLocator
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400122B")]
	internal object _value; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x400122C")]
	internal int _dataPos; //Field offset: 0x8

	[Token(Token = "0x17000412")]
	internal int DataPosition
	{
		[Address(RVA = "0x11DFBC4", Offset = "0x11DFBC4", Length = "0x8")]
		[Token(Token = "0x60020F4")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000413")]
	internal object Value
	{
		[Address(RVA = "0x11DFBCC", Offset = "0x11DFBCC", Length = "0x8")]
		[Token(Token = "0x60020F5")]
		internal get { } //Length: 8
		[Address(RVA = "0x11DFBD4", Offset = "0x11DFBD4", Length = "0x8")]
		[Token(Token = "0x60020F6")]
		internal set { } //Length: 8
	}

	[Address(RVA = "0x11DE7FC", Offset = "0x11DE7FC", Length = "0xC")]
	[Token(Token = "0x60020F3")]
	internal ResourceLocator(int dataPos, object value) { }

	[Address(RVA = "0x11DE7F0", Offset = "0x11DE7F0", Length = "0xC")]
	[Token(Token = "0x60020F7")]
	internal static bool CanCache(ResourceTypeCode value) { }

	[Address(RVA = "0x11DFBC4", Offset = "0x11DFBC4", Length = "0x8")]
	[Token(Token = "0x60020F4")]
	internal int get_DataPosition() { }

	[Address(RVA = "0x11DFBCC", Offset = "0x11DFBCC", Length = "0x8")]
	[Token(Token = "0x60020F5")]
	internal object get_Value() { }

	[Address(RVA = "0x11DFBD4", Offset = "0x11DFBD4", Length = "0x8")]
	[Token(Token = "0x60020F6")]
	internal void set_Value(object value) { }

}

