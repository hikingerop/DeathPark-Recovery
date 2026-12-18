namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x2000099")]
public class StoreException : Exception
{

	[Address(RVA = "0x188F97C", Offset = "0x188F97C", Length = "0x68")]
	[Token(Token = "0x60001D6")]
	public StoreException(string message) { }

	[Address(RVA = "0x188F9E4", Offset = "0x188F9E4", Length = "0x70")]
	[Token(Token = "0x60001D7")]
	public StoreException(string message, Exception innerException) { }

}

