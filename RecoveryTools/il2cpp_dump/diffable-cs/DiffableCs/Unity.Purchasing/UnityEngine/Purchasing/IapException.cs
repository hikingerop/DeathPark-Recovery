namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x200000E")]
public abstract class IapException : Exception
{

	[Address(RVA = "0x187EEB0", Offset = "0x187EEB0", Length = "0x58")]
	[Token(Token = "0x6000022")]
	internal IapException() { }

	[Address(RVA = "0x187EF08", Offset = "0x187EF08", Length = "0x68")]
	[Token(Token = "0x6000023")]
	internal IapException(string message) { }

	[Address(RVA = "0x187EF70", Offset = "0x187EF70", Length = "0x80")]
	[Token(Token = "0x6000024")]
	protected IapException(SerializationInfo info, StreamingContext context) { }

}

