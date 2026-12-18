namespace System.Xml.Serialization;

[Token(Token = "0x20000F9")]
public interface IXmlSerializable
{

	[Token(Token = "0x6000BED")]
	public XmlSchema GetSchema() { }

	[Token(Token = "0x6000BEE")]
	public void ReadXml(XmlReader reader) { }

	[Token(Token = "0x6000BEF")]
	public void WriteXml(XmlWriter writer) { }

}

