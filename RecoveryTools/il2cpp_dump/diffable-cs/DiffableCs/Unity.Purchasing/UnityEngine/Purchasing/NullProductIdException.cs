namespace UnityEngine.Purchasing;

[Token(Token = "0x2000069")]
public class NullProductIdException : ReceiptParserException
{

	[Address(RVA = "0x18881F4", Offset = "0x18881F4", Length = "0x4")]
	[Token(Token = "0x600012B")]
	public NullProductIdException() { }

	[Address(RVA = "0x18887E0", Offset = "0x18887E0", Length = "0x4")]
	[Token(Token = "0x600012C")]
	protected NullProductIdException(SerializationInfo info, StreamingContext context) { }

}

