namespace System.Data;

[Token(Token = "0x2000014")]
public class ReadOnlyException : DataException
{

	[Address(RVA = "0x145814C", Offset = "0x145814C", Length = "0x8")]
	[Token(Token = "0x60000B8")]
	protected ReadOnlyException(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x1458154", Offset = "0x1458154", Length = "0x5C")]
	[Token(Token = "0x60000B9")]
	public ReadOnlyException() { }

	[Address(RVA = "0x14581B0", Offset = "0x14581B0", Length = "0x24")]
	[Token(Token = "0x60000BA")]
	public ReadOnlyException(string s) { }

}

