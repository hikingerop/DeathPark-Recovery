namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x2000036")]
public class InvalidCartException : IapException
{

	[Address(RVA = "0x1883B90", Offset = "0x1883B90", Length = "0x4")]
	[Token(Token = "0x6000090")]
	public InvalidCartException() { }

	[Address(RVA = "0x1883610", Offset = "0x1883610", Length = "0x4")]
	[Token(Token = "0x6000091")]
	public InvalidCartException(string message) { }

	[Address(RVA = "0x1883B94", Offset = "0x1883B94", Length = "0x4")]
	[Token(Token = "0x6000092")]
	protected InvalidCartException(SerializationInfo info, StreamingContext context) { }

}

