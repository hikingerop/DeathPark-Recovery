namespace System.Xml.Serialization;

[Token(Token = "0x20000F5")]
public sealed class XmlNodeEventHandler : MulticastDelegate
{

	[Address(RVA = "0x1660A30", Offset = "0x1660A30", Length = "0x104")]
	[Token(Token = "0x6000BE7")]
	public XmlNodeEventHandler(object object, IntPtr method) { }

	[Address(RVA = "0x1660B34", Offset = "0x1660B34", Length = "0x14")]
	[Token(Token = "0x6000BE8")]
	public override void Invoke(object sender, XmlNodeEventArgs e) { }

}

