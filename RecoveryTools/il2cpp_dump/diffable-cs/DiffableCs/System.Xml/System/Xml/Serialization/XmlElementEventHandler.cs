namespace System.Xml.Serialization;

[Token(Token = "0x20000F3")]
public sealed class XmlElementEventHandler : MulticastDelegate
{

	[Address(RVA = "0x1660884", Offset = "0x1660884", Length = "0x104")]
	[Token(Token = "0x6000BE4")]
	public XmlElementEventHandler(object object, IntPtr method) { }

	[Address(RVA = "0x1660988", Offset = "0x1660988", Length = "0x14")]
	[Token(Token = "0x6000BE5")]
	public override void Invoke(object sender, XmlElementEventArgs e) { }

}

