namespace System.Xml;

[Token(Token = "0x20000A6")]
public sealed class XmlNodeChangedEventHandler : MulticastDelegate
{

	[Address(RVA = "0x163EA74", Offset = "0x163EA74", Length = "0x104")]
	[Token(Token = "0x600091F")]
	public XmlNodeChangedEventHandler(object object, IntPtr method) { }

	[Address(RVA = "0x163EB78", Offset = "0x163EB78", Length = "0x14")]
	[Token(Token = "0x6000920")]
	public override void Invoke(object sender, XmlNodeChangedEventArgs e) { }

}

