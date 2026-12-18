namespace System;

[Token(Token = "0x200014E")]
internal sealed class LocalDataStoreElement
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40004CD")]
	private object m_value; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40004CE")]
	private long m_cookie; //Field offset: 0x18

	[Token(Token = "0x17000119")]
	public long Cookie
	{
		[Address(RVA = "0x12C0030", Offset = "0x12C0030", Length = "0x8")]
		[Token(Token = "0x6000CE7")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000118")]
	public object Value
	{
		[Address(RVA = "0x12C0020", Offset = "0x12C0020", Length = "0x8")]
		[Token(Token = "0x6000CE5")]
		 get { } //Length: 8
		[Address(RVA = "0x12C0028", Offset = "0x12C0028", Length = "0x8")]
		[Token(Token = "0x6000CE6")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x12BFFF8", Offset = "0x12BFFF8", Length = "0x28")]
	[Token(Token = "0x6000CE4")]
	public LocalDataStoreElement(long cookie) { }

	[Address(RVA = "0x12C0030", Offset = "0x12C0030", Length = "0x8")]
	[Token(Token = "0x6000CE7")]
	public long get_Cookie() { }

	[Address(RVA = "0x12C0020", Offset = "0x12C0020", Length = "0x8")]
	[Token(Token = "0x6000CE5")]
	public object get_Value() { }

	[Address(RVA = "0x12C0028", Offset = "0x12C0028", Length = "0x8")]
	[Token(Token = "0x6000CE6")]
	public void set_Value(object value) { }

}

