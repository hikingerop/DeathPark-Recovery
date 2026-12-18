namespace System.Data;

[Token(Token = "0x2000012")]
public class InvalidConstraintException : DataException
{

	[Address(RVA = "0x145803C", Offset = "0x145803C", Length = "0x8")]
	[Token(Token = "0x60000B2")]
	protected InvalidConstraintException(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x1458044", Offset = "0x1458044", Length = "0x5C")]
	[Token(Token = "0x60000B3")]
	public InvalidConstraintException() { }

	[Address(RVA = "0x14580A0", Offset = "0x14580A0", Length = "0x24")]
	[Token(Token = "0x60000B4")]
	public InvalidConstraintException(string s) { }

}

