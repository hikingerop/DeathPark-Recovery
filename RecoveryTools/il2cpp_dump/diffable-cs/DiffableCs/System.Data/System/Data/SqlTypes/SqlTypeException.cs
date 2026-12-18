namespace System.Data.SqlTypes;

[Token(Token = "0x20000B8")]
public class SqlTypeException : SystemException
{

	[Address(RVA = "0x14EB1F0", Offset = "0x14EB1F0", Length = "0x60")]
	[Token(Token = "0x6000A3B")]
	public SqlTypeException() { }

	[Address(RVA = "0x14EA018", Offset = "0x14EA018", Length = "0x28")]
	[Token(Token = "0x6000A3C")]
	public SqlTypeException(string message) { }

	[Address(RVA = "0x14EB250", Offset = "0x14EB250", Length = "0x24")]
	[Token(Token = "0x6000A3D")]
	public SqlTypeException(string message, Exception e) { }

	[Address(RVA = "0x14EB274", Offset = "0x14EB274", Length = "0x50")]
	[Token(Token = "0x6000A3E")]
	protected SqlTypeException(SerializationInfo si, StreamingContext sc) { }

	[Address(RVA = "0x14EB2C4", Offset = "0x14EB2C4", Length = "0xD4")]
	[Token(Token = "0x6000A3F")]
	private static SerializationInfo SqlTypeExceptionSerialization(SerializationInfo si, StreamingContext sc) { }

}

