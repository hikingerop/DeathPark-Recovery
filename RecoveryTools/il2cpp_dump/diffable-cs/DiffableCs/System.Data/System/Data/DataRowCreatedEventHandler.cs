namespace System.Data;

[Token(Token = "0x2000042")]
internal sealed class DataRowCreatedEventHandler : MulticastDelegate
{

	[Address(RVA = "0x147FE6C", Offset = "0x147FE6C", Length = "0x104")]
	[Token(Token = "0x6000484")]
	public DataRowCreatedEventHandler(object object, IntPtr method) { }

	[Address(RVA = "0x147FF70", Offset = "0x147FF70", Length = "0x14")]
	[Token(Token = "0x6000485")]
	public override void Invoke(object sender, DataRow r) { }

}

