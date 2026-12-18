namespace System.ComponentModel;

[Token(Token = "0x200013D")]
public sealed class RefreshEventHandler : MulticastDelegate
{

	[Address(RVA = "0x1725D78", Offset = "0x1725D78", Length = "0x100")]
	[Token(Token = "0x60007A3")]
	public RefreshEventHandler(object object, IntPtr method) { }

	[Address(RVA = "0x1725E78", Offset = "0x1725E78", Length = "0x14")]
	[Token(Token = "0x60007A4")]
	public override void Invoke(RefreshEventArgs e) { }

}

