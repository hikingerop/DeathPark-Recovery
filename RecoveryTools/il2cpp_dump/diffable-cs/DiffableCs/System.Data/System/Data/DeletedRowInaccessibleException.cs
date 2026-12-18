namespace System.Data;

[Token(Token = "0x200000F")]
public class DeletedRowInaccessibleException : DataException
{

	[Address(RVA = "0x1457EA4", Offset = "0x1457EA4", Length = "0x8")]
	[Token(Token = "0x60000A9")]
	protected DeletedRowInaccessibleException(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x1457EAC", Offset = "0x1457EAC", Length = "0x5C")]
	[Token(Token = "0x60000AA")]
	public DeletedRowInaccessibleException() { }

	[Address(RVA = "0x1457F08", Offset = "0x1457F08", Length = "0x24")]
	[Token(Token = "0x60000AB")]
	public DeletedRowInaccessibleException(string s) { }

}

