namespace System.Runtime.Remoting.Messaging;

[ComVisible(True)]
[Token(Token = "0x200038D")]
public sealed class HeaderHandler : MulticastDelegate
{

	[Address(RVA = "0x11B1300", Offset = "0x11B1300", Length = "0x100")]
	[Token(Token = "0x6001C1B")]
	public HeaderHandler(object object, IntPtr method) { }

	[Address(RVA = "0x11B1400", Offset = "0x11B1400", Length = "0x14")]
	[Token(Token = "0x6001C1C")]
	public override object Invoke(Header[] headers) { }

}

