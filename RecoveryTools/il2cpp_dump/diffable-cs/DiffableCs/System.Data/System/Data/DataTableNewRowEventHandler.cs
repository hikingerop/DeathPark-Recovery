namespace System.Data;

[Token(Token = "0x200004D")]
public sealed class DataTableNewRowEventHandler : MulticastDelegate
{

	[Address(RVA = "0x1482B90", Offset = "0x1482B90", Length = "0x104")]
	[Token(Token = "0x60004C2")]
	public DataTableNewRowEventHandler(object object, IntPtr method) { }

	[Address(RVA = "0x1482C94", Offset = "0x1482C94", Length = "0x14")]
	[Token(Token = "0x60004C3")]
	public override void Invoke(object sender, DataTableNewRowEventArgs e) { }

}

