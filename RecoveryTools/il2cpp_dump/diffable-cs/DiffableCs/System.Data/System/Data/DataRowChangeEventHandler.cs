namespace System.Data;

[Token(Token = "0x200003F")]
public sealed class DataRowChangeEventHandler : MulticastDelegate
{

	[Address(RVA = "0x147F5A4", Offset = "0x147F5A4", Length = "0x104")]
	[Token(Token = "0x6000471")]
	public DataRowChangeEventHandler(object object, IntPtr method) { }

	[Address(RVA = "0x147F6A8", Offset = "0x147F6A8", Length = "0x14")]
	[Token(Token = "0x6000472")]
	public override void Invoke(object sender, DataRowChangeEventArgs e) { }

}

