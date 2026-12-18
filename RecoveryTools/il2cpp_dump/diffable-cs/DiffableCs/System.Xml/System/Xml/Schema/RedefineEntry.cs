namespace System.Xml.Schema;

[Token(Token = "0x20001D0")]
internal class RedefineEntry
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40008A8")]
	internal XmlSchemaRedefine redefine; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40008A9")]
	internal XmlSchema schemaToUpdate; //Field offset: 0x18

	[Address(RVA = "0x156B748", Offset = "0x156B748", Length = "0x2C")]
	[Token(Token = "0x60011C1")]
	public RedefineEntry(XmlSchemaRedefine external, XmlSchema schema) { }

}

