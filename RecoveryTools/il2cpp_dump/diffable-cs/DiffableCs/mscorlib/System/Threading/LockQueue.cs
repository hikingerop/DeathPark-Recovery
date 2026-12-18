namespace System.Threading;

[Token(Token = "0x2000217")]
internal class LockQueue
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40009AE")]
	private ReaderWriterLock rwlock; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40009AF")]
	private int lockCount; //Field offset: 0x18

	[Token(Token = "0x170001BF")]
	public bool IsEmpty
	{
		[Address(RVA = "0x1305880", Offset = "0x1305880", Length = "0xC4")]
		[Token(Token = "0x60012B6")]
		 get { } //Length: 196
	}

	[Address(RVA = "0x13056C4", Offset = "0x13056C4", Length = "0x28")]
	[Token(Token = "0x60012B4")]
	public LockQueue(ReaderWriterLock rwlock) { }

	[Address(RVA = "0x1305880", Offset = "0x1305880", Length = "0xC4")]
	[Token(Token = "0x60012B6")]
	public bool get_IsEmpty() { }

	[Address(RVA = "0x1305944", Offset = "0x1305944", Length = "0xB8")]
	[Token(Token = "0x60012B7")]
	public void Pulse() { }

	[Address(RVA = "0x13056EC", Offset = "0x13056EC", Length = "0x194")]
	[Token(Token = "0x60012B5")]
	public bool Wait(int timeout) { }

}

