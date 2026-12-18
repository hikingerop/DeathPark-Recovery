namespace System.Data.SqlTypes;

[Token(Token = "0x20000BA")]
public sealed class SqlTruncateException : SqlTypeException
{

	[Address(RVA = "0x14EB518", Offset = "0x14EB518", Length = "0x38")]
	[Token(Token = "0x6000A45")]
	public SqlTruncateException() { }

	[Address(RVA = "0x14EB574", Offset = "0x14EB574", Length = "0x28")]
	[Token(Token = "0x6000A46")]
	public SqlTruncateException(string message) { }

	[Address(RVA = "0x14EB550", Offset = "0x14EB550", Length = "0x24")]
	[Token(Token = "0x6000A47")]
	public SqlTruncateException(string message, Exception e) { }

	[Address(RVA = "0x14EB59C", Offset = "0x14EB59C", Length = "0x60")]
	[Token(Token = "0x6000A48")]
	private SqlTruncateException(SerializationInfo si, StreamingContext sc) { }

	[Address(RVA = "0x14EB5FC", Offset = "0x14EB5FC", Length = "0xD4")]
	[Token(Token = "0x6000A49")]
	private static SerializationInfo SqlTruncateExceptionSerialization(SerializationInfo si, StreamingContext sc) { }

}

