namespace System.Data;

[Token(Token = "0x2000072")]
public sealed class MergeFailedEventHandler : MulticastDelegate
{

	[Address(RVA = "0x149921C", Offset = "0x149921C", Length = "0x104")]
	[Token(Token = "0x6000638")]
	public MergeFailedEventHandler(object object, IntPtr method) { }

	[Address(RVA = "0x1499320", Offset = "0x1499320", Length = "0x14")]
	[Token(Token = "0x6000639")]
	public override void Invoke(object sender, MergeFailedEventArgs e) { }

}

