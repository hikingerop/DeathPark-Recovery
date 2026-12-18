namespace System.Xml;

[Token(Token = "0x200000F")]
internal struct BinXmlSqlMoney
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000069")]
	private long data; //Field offset: 0x0

	[Address(RVA = "0x1534F1C", Offset = "0x1534F1C", Length = "0xC")]
	[Token(Token = "0x6000020")]
	public BinXmlSqlMoney(int v) { }

	[Address(RVA = "0x1534F28", Offset = "0x1534F28", Length = "0x8")]
	[Token(Token = "0x6000021")]
	public BinXmlSqlMoney(long v) { }

	[Address(RVA = "0x1534F30", Offset = "0x1534F30", Length = "0x64")]
	[Token(Token = "0x6000022")]
	public decimal ToDecimal() { }

	[Address(RVA = "0x1534F94", Offset = "0x1534F94", Length = "0xF0")]
	[Token(Token = "0x6000023")]
	public virtual string ToString() { }

}

