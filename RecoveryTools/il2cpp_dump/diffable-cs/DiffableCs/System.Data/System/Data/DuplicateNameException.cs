namespace System.Data;

[Token(Token = "0x2000010")]
public class DuplicateNameException : DataException
{

	[Address(RVA = "0x1457F2C", Offset = "0x1457F2C", Length = "0x8")]
	[Token(Token = "0x60000AC")]
	protected DuplicateNameException(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x1457F34", Offset = "0x1457F34", Length = "0x5C")]
	[Token(Token = "0x60000AD")]
	public DuplicateNameException() { }

	[Address(RVA = "0x1457F90", Offset = "0x1457F90", Length = "0x24")]
	[Token(Token = "0x60000AE")]
	public DuplicateNameException(string s) { }

}

