namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x2000037")]
public class InvalidCartItemException : IapException
{

	[Address(RVA = "0x1883B98", Offset = "0x1883B98", Length = "0x4")]
	[Token(Token = "0x6000093")]
	public InvalidCartItemException() { }

	[Address(RVA = "0x1883614", Offset = "0x1883614", Length = "0x4")]
	[Token(Token = "0x6000094")]
	public InvalidCartItemException(string message) { }

	[Address(RVA = "0x1883B9C", Offset = "0x1883B9C", Length = "0x4")]
	[Token(Token = "0x6000095")]
	protected InvalidCartItemException(SerializationInfo info, StreamingContext context) { }

}

