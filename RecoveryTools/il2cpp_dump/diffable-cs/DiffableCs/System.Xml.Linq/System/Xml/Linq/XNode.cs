namespace System.Xml.Linq;

[Token(Token = "0x200001E")]
public abstract class XNode : XObject
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400004F")]
	internal XNode next; //Field offset: 0x20

	[Address(RVA = "0x1544308", Offset = "0x1544308", Length = "0x8")]
	[Token(Token = "0x60000B7")]
	internal XNode() { }

	[Address(RVA = "0x154AF80", Offset = "0x154AF80", Length = "0x4")]
	[Token(Token = "0x60000BB")]
	internal override void AppendText(StringBuilder sb) { }

	[Token(Token = "0x60000BC")]
	internal abstract XNode CloneNode() { }

	[Address(RVA = "0x154ABB8", Offset = "0x154ABB8", Length = "0x3C8")]
	[Token(Token = "0x60000BD")]
	private string GetXmlString(SaveOptions o) { }

	[Address(RVA = "0x154AA6C", Offset = "0x154AA6C", Length = "0x5C")]
	[Token(Token = "0x60000B8")]
	public void Remove() { }

	[Address(RVA = "0x154AAC8", Offset = "0x154AAC8", Length = "0x1C")]
	[Token(Token = "0x60000B9")]
	public virtual string ToString() { }

	[Token(Token = "0x60000BA")]
	public abstract void WriteTo(XmlWriter writer) { }

}

