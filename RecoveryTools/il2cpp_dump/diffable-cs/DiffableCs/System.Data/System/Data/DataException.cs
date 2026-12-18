namespace System.Data;

[Token(Token = "0x200000D")]
public class DataException : SystemException
{

	[Address(RVA = "0x1457D8C", Offset = "0x1457D8C", Length = "0x8")]
	[Token(Token = "0x60000A2")]
	protected DataException(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x1457D94", Offset = "0x1457D94", Length = "0x5C")]
	[Token(Token = "0x60000A3")]
	public DataException() { }

	[Address(RVA = "0x1457DF0", Offset = "0x1457DF0", Length = "0x24")]
	[Token(Token = "0x60000A4")]
	public DataException(string s) { }

	[Address(RVA = "0x1457E14", Offset = "0x1457E14", Length = "0x8")]
	[Token(Token = "0x60000A5")]
	public DataException(string s, Exception innerException) { }

}

