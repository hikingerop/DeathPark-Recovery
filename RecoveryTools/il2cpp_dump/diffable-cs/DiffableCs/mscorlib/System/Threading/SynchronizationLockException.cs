namespace System.Threading;

[Token(Token = "0x20001CF")]
public class SynchronizationLockException : SystemException
{

	[Address(RVA = "0x12F6F50", Offset = "0x12F6F50", Length = "0x5C")]
	[Token(Token = "0x60010E8")]
	public SynchronizationLockException() { }

	[Address(RVA = "0x12F6FAC", Offset = "0x12F6FAC", Length = "0x24")]
	[Token(Token = "0x60010E9")]
	public SynchronizationLockException(string message) { }

	[Address(RVA = "0x12F6FD0", Offset = "0x12F6FD0", Length = "0x8")]
	[Token(Token = "0x60010EA")]
	protected SynchronizationLockException(SerializationInfo info, StreamingContext context) { }

}

