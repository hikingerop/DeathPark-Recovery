namespace System.Data.SqlTypes;

[Token(Token = "0x20000B9")]
public sealed class SqlNullValueException : SqlTypeException
{

	[Address(RVA = "0x14E82C4", Offset = "0x14E82C4", Length = "0x38")]
	[Token(Token = "0x6000A40")]
	public SqlNullValueException() { }

	[Address(RVA = "0x14EB3BC", Offset = "0x14EB3BC", Length = "0x28")]
	[Token(Token = "0x6000A41")]
	public SqlNullValueException(string message) { }

	[Address(RVA = "0x14EB398", Offset = "0x14EB398", Length = "0x24")]
	[Token(Token = "0x6000A42")]
	public SqlNullValueException(string message, Exception e) { }

	[Address(RVA = "0x14EB3E4", Offset = "0x14EB3E4", Length = "0x60")]
	[Token(Token = "0x6000A43")]
	private SqlNullValueException(SerializationInfo si, StreamingContext sc) { }

	[Address(RVA = "0x14EB444", Offset = "0x14EB444", Length = "0xD4")]
	[Token(Token = "0x6000A44")]
	private static SerializationInfo SqlNullValueExceptionSerialization(SerializationInfo si, StreamingContext sc) { }

}

