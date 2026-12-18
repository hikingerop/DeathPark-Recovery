namespace System.Xml.Schema;

[Token(Token = "0x2000225")]
public abstract class XmlSchemaGroupBase : XmlSchemaParticle
{

	[Token(Token = "0x170005F7")]
	[XmlIgnore]
	public abstract XmlSchemaObjectCollection Items
	{
		[Token(Token = "0x600159F")]
		 get { } //Length: 0
	}

	[Address(RVA = "0x15B519C", Offset = "0x15B519C", Length = "0x58")]
	[Token(Token = "0x60015A1")]
	protected XmlSchemaGroupBase() { }

	[Token(Token = "0x600159F")]
	public abstract XmlSchemaObjectCollection get_Items() { }

	[Token(Token = "0x60015A0")]
	internal abstract void SetItems(XmlSchemaObjectCollection newItems) { }

}

