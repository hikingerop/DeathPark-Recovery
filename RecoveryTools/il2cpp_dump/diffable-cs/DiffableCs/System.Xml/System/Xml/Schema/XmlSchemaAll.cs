namespace System.Xml.Schema;

[Token(Token = "0x20001F8")]
public class XmlSchemaAll : XmlSchemaGroupBase
{
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000AE7")]
	private XmlSchemaObjectCollection items; //Field offset: 0x78

	[Token(Token = "0x17000560")]
	internal virtual bool IsEmpty
	{
		[Address(RVA = "0x15B50F8", Offset = "0x15B50F8", Length = "0x40")]
		[Token(Token = "0x6001437")]
		internal get { } //Length: 64
	}

	[Token(Token = "0x1700055F")]
	[XmlElement("element", typeof(XmlSchemaElement))]
	public virtual XmlSchemaObjectCollection Items
	{
		[Address(RVA = "0x15B50F0", Offset = "0x15B50F0", Length = "0x8")]
		[Token(Token = "0x6001436")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x15B5140", Offset = "0x15B5140", Length = "0x5C")]
	[Token(Token = "0x6001439")]
	public XmlSchemaAll() { }

	[Address(RVA = "0x15B50F8", Offset = "0x15B50F8", Length = "0x40")]
	[Token(Token = "0x6001437")]
	internal virtual bool get_IsEmpty() { }

	[Address(RVA = "0x15B50F0", Offset = "0x15B50F0", Length = "0x8")]
	[Token(Token = "0x6001436")]
	public virtual XmlSchemaObjectCollection get_Items() { }

	[Address(RVA = "0x15B5138", Offset = "0x15B5138", Length = "0x8")]
	[Token(Token = "0x6001438")]
	internal virtual void SetItems(XmlSchemaObjectCollection newItems) { }

}

