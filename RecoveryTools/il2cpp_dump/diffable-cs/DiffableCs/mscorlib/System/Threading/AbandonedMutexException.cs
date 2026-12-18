namespace System.Threading;

[Token(Token = "0x20001C2")]
public class AbandonedMutexException : SystemException
{
	[FieldOffset(Offset = "0x8C")]
	[Token(Token = "0x40008D8")]
	private int _mutexIndex; //Field offset: 0x8C
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x40008D9")]
	private Mutex _mutex; //Field offset: 0x90

	[Address(RVA = "0x12F6964", Offset = "0x12F6964", Length = "0x64")]
	[Token(Token = "0x60010CA")]
	public AbandonedMutexException() { }

	[Address(RVA = "0x12F69C8", Offset = "0x12F69C8", Length = "0xB8")]
	[Token(Token = "0x60010CB")]
	public AbandonedMutexException(int location, WaitHandle handle) { }

	[Address(RVA = "0x12F6AEC", Offset = "0x12F6AEC", Length = "0x10")]
	[Token(Token = "0x60010CC")]
	protected AbandonedMutexException(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x12F6A80", Offset = "0x12F6A80", Length = "0x6C")]
	[Token(Token = "0x60010CD")]
	private void SetupException(int location, WaitHandle handle) { }

}

