namespace System.Threading;

[Token(Token = "0x20001CA")]
public class LockRecursionException : Exception
{

	[Address(RVA = "0x12F6B88", Offset = "0x12F6B88", Length = "0x58")]
	[Token(Token = "0x60010DE")]
	public LockRecursionException() { }

	[Address(RVA = "0x12F6BE0", Offset = "0x12F6BE0", Length = "0x68")]
	[Token(Token = "0x60010DF")]
	public LockRecursionException(string message) { }

	[Address(RVA = "0x12F6C48", Offset = "0x12F6C48", Length = "0x80")]
	[Token(Token = "0x60010E0")]
	protected LockRecursionException(SerializationInfo info, StreamingContext context) { }

}

