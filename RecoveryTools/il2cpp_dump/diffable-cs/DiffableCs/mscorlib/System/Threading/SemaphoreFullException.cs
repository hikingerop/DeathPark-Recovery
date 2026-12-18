namespace System.Threading;

[Token(Token = "0x20001CD")]
public class SemaphoreFullException : SystemException
{

	[Address(RVA = "0x12F6DE8", Offset = "0x12F6DE8", Length = "0x4C")]
	[Token(Token = "0x60010E4")]
	public SemaphoreFullException() { }

	[Address(RVA = "0x12F6E34", Offset = "0x12F6E34", Length = "0x8")]
	[Token(Token = "0x60010E5")]
	protected SemaphoreFullException(SerializationInfo info, StreamingContext context) { }

}

