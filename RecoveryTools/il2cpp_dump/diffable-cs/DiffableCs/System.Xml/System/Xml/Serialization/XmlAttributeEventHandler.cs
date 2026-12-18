namespace System.Xml.Serialization;

[Token(Token = "0x20000F1")]
public sealed class XmlAttributeEventHandler : MulticastDelegate
{

	[Address(RVA = "0x16606D8", Offset = "0x16606D8", Length = "0x104")]
	[Token(Token = "0x6000BE1")]
	public XmlAttributeEventHandler(object object, IntPtr method) { }

	[Address(RVA = "0x16607DC", Offset = "0x16607DC", Length = "0x14")]
	[Token(Token = "0x6000BE2")]
	public override void Invoke(object sender, XmlAttributeEventArgs e) { }

}

