namespace System.Xml.Schema;

[Token(Token = "0x20001E4")]
public class ValidationEventArgs : EventArgs
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000A42")]
	private XmlSchemaException ex; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000A43")]
	private XmlSeverityType severity; //Field offset: 0x18

	[Token(Token = "0x17000535")]
	public XmlSchemaException Exception
	{
		[Address(RVA = "0x15A846C", Offset = "0x15A846C", Length = "0x8")]
		[Token(Token = "0x6001360")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000534")]
	public XmlSeverityType Severity
	{
		[Address(RVA = "0x15A8464", Offset = "0x15A8464", Length = "0x8")]
		[Token(Token = "0x600135F")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x15A8380", Offset = "0x15A8380", Length = "0x70")]
	[Token(Token = "0x600135D")]
	internal ValidationEventArgs(XmlSchemaException ex) { }

	[Address(RVA = "0x15A83F0", Offset = "0x15A83F0", Length = "0x74")]
	[Token(Token = "0x600135E")]
	internal ValidationEventArgs(XmlSchemaException ex, XmlSeverityType severity) { }

	[Address(RVA = "0x15A846C", Offset = "0x15A846C", Length = "0x8")]
	[Token(Token = "0x6001360")]
	public XmlSchemaException get_Exception() { }

	[Address(RVA = "0x15A8464", Offset = "0x15A8464", Length = "0x8")]
	[Token(Token = "0x600135F")]
	public XmlSeverityType get_Severity() { }

}

