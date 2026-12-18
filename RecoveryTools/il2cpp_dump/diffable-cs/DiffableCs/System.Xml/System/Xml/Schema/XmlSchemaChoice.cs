namespace System.Xml.Schema;

[Token(Token = "0x2000201")]
public class XmlSchemaChoice : XmlSchemaGroupBase
{
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000B0A")]
	private XmlSchemaObjectCollection items; //Field offset: 0x78

	[Token(Token = "0x1700058D")]
	internal virtual bool IsEmpty
	{
		[Address(RVA = "0x15B6764", Offset = "0x15B6764", Length = "0x8")]
		[Token(Token = "0x6001499")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x1700058C")]
	[XmlElement("any", typeof(XmlSchemaAny))]
	[XmlElement("group", typeof(XmlSchemaGroupRef))]
	[XmlElement("choice", typeof(XmlSchemaChoice))]
	[XmlElement("sequence", typeof(XmlSchemaSequence))]
	[XmlElement("element", typeof(XmlSchemaElement))]
	public virtual XmlSchemaObjectCollection Items
	{
		[Address(RVA = "0x15B675C", Offset = "0x15B675C", Length = "0x8")]
		[Token(Token = "0x6001498")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x15B6774", Offset = "0x15B6774", Length = "0x5C")]
	[Token(Token = "0x600149B")]
	public XmlSchemaChoice() { }

	[Address(RVA = "0x15B6764", Offset = "0x15B6764", Length = "0x8")]
	[Token(Token = "0x6001499")]
	internal virtual bool get_IsEmpty() { }

	[Address(RVA = "0x15B675C", Offset = "0x15B675C", Length = "0x8")]
	[Token(Token = "0x6001498")]
	public virtual XmlSchemaObjectCollection get_Items() { }

	[Address(RVA = "0x15B676C", Offset = "0x15B676C", Length = "0x8")]
	[Token(Token = "0x600149A")]
	internal virtual void SetItems(XmlSchemaObjectCollection newItems) { }

}

