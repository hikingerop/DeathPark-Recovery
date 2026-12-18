namespace System.Data;

[Token(Token = "0x200000E")]
public class ConstraintException : DataException
{

	[Address(RVA = "0x1457E1C", Offset = "0x1457E1C", Length = "0x8")]
	[Token(Token = "0x60000A6")]
	protected ConstraintException(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x1457E24", Offset = "0x1457E24", Length = "0x5C")]
	[Token(Token = "0x60000A7")]
	public ConstraintException() { }

	[Address(RVA = "0x1457E80", Offset = "0x1457E80", Length = "0x24")]
	[Token(Token = "0x60000A8")]
	public ConstraintException(string s) { }

}

