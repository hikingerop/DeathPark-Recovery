namespace System.Data;

[Token(Token = "0x2000093")]
internal sealed class ConstraintTable
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40002D8")]
	public DataTable table; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40002D9")]
	public XmlSchemaIdentityConstraint constraint; //Field offset: 0x18

	[Address(RVA = "0x14A9DB8", Offset = "0x14A9DB8", Length = "0x2C")]
	[Token(Token = "0x6000768")]
	public ConstraintTable(DataTable t, XmlSchemaIdentityConstraint c) { }

}

