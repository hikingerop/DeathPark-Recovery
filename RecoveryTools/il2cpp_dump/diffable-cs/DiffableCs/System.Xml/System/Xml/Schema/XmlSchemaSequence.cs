namespace System.Xml.Schema;

[Token(Token = "0x200023D")]
public class XmlSchemaSequence : XmlSchemaGroupBase
{
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000BC2")]
	private XmlSchemaObjectCollection items; //Field offset: 0x78

	[Token(Token = "0x17000635")]
	internal virtual bool IsEmpty
	{
		[Address(RVA = "0x15BD744", Offset = "0x15BD744", Length = "0x3C")]
		[Token(Token = "0x600163E")]
		internal get { } //Length: 60
	}

	[Token(Token = "0x17000634")]
	[XmlElement("element", typeof(XmlSchemaElement))]
	[XmlElement("choice", typeof(XmlSchemaChoice))]
	[XmlElement("sequence", typeof(XmlSchemaSequence))]
	[XmlElement("any", typeof(XmlSchemaAny))]
	[XmlElement("group", typeof(XmlSchemaGroupRef))]
	public virtual XmlSchemaObjectCollection Items
	{
		[Address(RVA = "0x15BD73C", Offset = "0x15BD73C", Length = "0x8")]
		[Token(Token = "0x600163D")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x15BD788", Offset = "0x15BD788", Length = "0x60")]
	[Token(Token = "0x6001640")]
	public XmlSchemaSequence() { }

	[Address(RVA = "0x15BD744", Offset = "0x15BD744", Length = "0x3C")]
	[Token(Token = "0x600163E")]
	internal virtual bool get_IsEmpty() { }

	[Address(RVA = "0x15BD73C", Offset = "0x15BD73C", Length = "0x8")]
	[Token(Token = "0x600163D")]
	public virtual XmlSchemaObjectCollection get_Items() { }

	[Address(RVA = "0x15BD780", Offset = "0x15BD780", Length = "0x8")]
	[Token(Token = "0x600163F")]
	internal virtual void SetItems(XmlSchemaObjectCollection newItems) { }

}

