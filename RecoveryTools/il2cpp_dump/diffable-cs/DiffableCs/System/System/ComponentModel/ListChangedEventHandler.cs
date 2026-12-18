namespace System.ComponentModel;

[Token(Token = "0x2000131")]
public sealed class ListChangedEventHandler : MulticastDelegate
{

	[Address(RVA = "0x1720A20", Offset = "0x1720A20", Length = "0x104")]
	[Token(Token = "0x600072E")]
	public ListChangedEventHandler(object object, IntPtr method) { }

	[Address(RVA = "0x1720B24", Offset = "0x1720B24", Length = "0x14")]
	[Token(Token = "0x600072F")]
	public override void Invoke(object sender, ListChangedEventArgs e) { }

}

