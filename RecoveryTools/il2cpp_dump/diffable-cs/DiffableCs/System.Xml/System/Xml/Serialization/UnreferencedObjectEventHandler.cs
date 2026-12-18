namespace System.Xml.Serialization;

[Token(Token = "0x20000F7")]
public sealed class UnreferencedObjectEventHandler : MulticastDelegate
{

	[Address(RVA = "0x1660BCC", Offset = "0x1660BCC", Length = "0x104")]
	[Token(Token = "0x6000BEA")]
	public UnreferencedObjectEventHandler(object object, IntPtr method) { }

	[Address(RVA = "0x1660CD0", Offset = "0x1660CD0", Length = "0x14")]
	[Token(Token = "0x6000BEB")]
	public override void Invoke(object sender, UnreferencedObjectEventArgs e) { }

}

