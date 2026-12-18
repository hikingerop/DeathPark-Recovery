namespace System.Data;

[Token(Token = "0x2000015")]
public class RowNotInTableException : DataException
{

	[Address(RVA = "0x14581D4", Offset = "0x14581D4", Length = "0x8")]
	[Token(Token = "0x60000BB")]
	protected RowNotInTableException(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x14581DC", Offset = "0x14581DC", Length = "0x5C")]
	[Token(Token = "0x60000BC")]
	public RowNotInTableException() { }

	[Address(RVA = "0x1458238", Offset = "0x1458238", Length = "0x24")]
	[Token(Token = "0x60000BD")]
	public RowNotInTableException(string s) { }

}

