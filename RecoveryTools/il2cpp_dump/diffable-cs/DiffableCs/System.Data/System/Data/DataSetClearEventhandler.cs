namespace System.Data;

[Token(Token = "0x2000043")]
internal sealed class DataSetClearEventhandler : MulticastDelegate
{

	[Address(RVA = "0x147FF84", Offset = "0x147FF84", Length = "0x104")]
	[Token(Token = "0x6000486")]
	public DataSetClearEventhandler(object object, IntPtr method) { }

	[Address(RVA = "0x1480088", Offset = "0x1480088", Length = "0x14")]
	[Token(Token = "0x6000487")]
	public override void Invoke(object sender, DataTable table) { }

}

