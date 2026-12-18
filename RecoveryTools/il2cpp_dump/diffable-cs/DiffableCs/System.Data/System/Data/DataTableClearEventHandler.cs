namespace System.Data;

[Token(Token = "0x200004A")]
public sealed class DataTableClearEventHandler : MulticastDelegate
{

	[Address(RVA = "0x14807DC", Offset = "0x14807DC", Length = "0x104")]
	[Token(Token = "0x60004A0")]
	public DataTableClearEventHandler(object object, IntPtr method) { }

	[Address(RVA = "0x14808E0", Offset = "0x14808E0", Length = "0x14")]
	[Token(Token = "0x60004A1")]
	public override void Invoke(object sender, DataTableClearEventArgs e) { }

}

