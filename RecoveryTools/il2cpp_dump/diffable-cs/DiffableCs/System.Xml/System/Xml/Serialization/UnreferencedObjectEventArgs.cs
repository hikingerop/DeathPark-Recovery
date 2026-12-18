namespace System.Xml.Serialization;

[Token(Token = "0x20000F8")]
public class UnreferencedObjectEventArgs : EventArgs
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40005DF")]
	private object o; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40005E0")]
	private string id; //Field offset: 0x18

	[Address(RVA = "0x1660CE4", Offset = "0x1660CE4", Length = "0x70")]
	[Token(Token = "0x6000BEC")]
	public UnreferencedObjectEventArgs(object o, string id) { }

}

