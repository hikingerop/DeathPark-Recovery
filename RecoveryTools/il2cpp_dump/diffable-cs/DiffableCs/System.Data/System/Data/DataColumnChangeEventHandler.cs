namespace System.Data;

[Token(Token = "0x2000030")]
public sealed class DataColumnChangeEventHandler : MulticastDelegate
{

	[Address(RVA = "0x14724C4", Offset = "0x14724C4", Length = "0x104")]
	[Token(Token = "0x600037A")]
	public DataColumnChangeEventHandler(object object, IntPtr method) { }

	[Address(RVA = "0x14725C8", Offset = "0x14725C8", Length = "0x14")]
	[Token(Token = "0x600037B")]
	public override void Invoke(object sender, DataColumnChangeEventArgs e) { }

}

