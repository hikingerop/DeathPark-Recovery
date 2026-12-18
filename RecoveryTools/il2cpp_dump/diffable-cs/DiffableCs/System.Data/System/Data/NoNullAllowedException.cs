namespace System.Data;

[Token(Token = "0x2000013")]
public class NoNullAllowedException : DataException
{

	[Address(RVA = "0x14580C4", Offset = "0x14580C4", Length = "0x8")]
	[Token(Token = "0x60000B5")]
	protected NoNullAllowedException(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x14580CC", Offset = "0x14580CC", Length = "0x5C")]
	[Token(Token = "0x60000B6")]
	public NoNullAllowedException() { }

	[Address(RVA = "0x1458128", Offset = "0x1458128", Length = "0x24")]
	[Token(Token = "0x60000B7")]
	public NoNullAllowedException(string s) { }

}

