namespace System.Threading;

[ComVisible(True)]
[Token(Token = "0x200021A")]
public sealed class ReaderWriterLock : CriticalFinalizerObject
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40009B0")]
	private int seq_num; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x40009B1")]
	private int state; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40009B2")]
	private int readers; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x40009B3")]
	private int writer_lock_owner; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40009B4")]
	private LockQueue writer_queue; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40009B5")]
	private Hashtable reader_locks; //Field offset: 0x28

	[Address(RVA = "0x1305C20", Offset = "0x1305C20", Length = "0xD0")]
	[Token(Token = "0x60012BF")]
	public ReaderWriterLock() { }

	[Address(RVA = "0x1305CF8", Offset = "0x1305CF8", Length = "0x8")]
	[Token(Token = "0x60012C1")]
	public void AcquireWriterLock(int millisecondsTimeout) { }

	[Address(RVA = "0x1305D00", Offset = "0x1305D00", Length = "0x1A8")]
	[Token(Token = "0x60012C2")]
	private void AcquireWriterLock(int millisecondsTimeout, int initialLockCount) { }

	[Address(RVA = "0x1305CF0", Offset = "0x1305CF0", Length = "0x8")]
	[Token(Token = "0x60012C0")]
	protected virtual void Finalize() { }

	[Address(RVA = "0x1305EA8", Offset = "0x1305EA8", Length = "0x34")]
	[Token(Token = "0x60012C5")]
	private bool HasWriterLock() { }

	[Address(RVA = "0x1305EDC", Offset = "0x1305EDC", Length = "0x128")]
	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
	[Token(Token = "0x60012C3")]
	public void ReleaseWriterLock() { }

	[Address(RVA = "0x1306004", Offset = "0x1306004", Length = "0x60")]
	[Token(Token = "0x60012C4")]
	private void ReleaseWriterLock(int releaseCount) { }

}

