namespace System.ComponentModel;

[Token(Token = "0x200014E")]
public sealed class PropertyChangedEventHandler : MulticastDelegate
{

	[Address(RVA = "0x17278D8", Offset = "0x17278D8", Length = "0x104")]
	[Token(Token = "0x60007E9")]
	public PropertyChangedEventHandler(object object, IntPtr method) { }

	[Address(RVA = "0x17279DC", Offset = "0x17279DC", Length = "0x14")]
	[Token(Token = "0x60007EA")]
	public override void Invoke(object sender, PropertyChangedEventArgs e) { }

}

