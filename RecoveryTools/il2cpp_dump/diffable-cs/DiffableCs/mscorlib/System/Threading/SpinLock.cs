namespace System.Threading;

[ComVisible(False)]
[DebuggerDisplay("IsHeld = {IsHeld}")]
[DebuggerTypeProxy(typeof(SystemThreading_SpinLockDebugView))]
[Token(Token = "0x20001ED")]
public struct SpinLock
{
	[Token(Token = "0x20001EE")]
	public class SystemThreading_SpinLockDebugView
	{

	}

	[Token(Token = "0x400093D")]
	private static int MAXIMUM_WAITERS; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400093C")]
	private int m_owner; //Field offset: 0x0

	[Token(Token = "0x1700019C")]
	public bool IsHeldByCurrentThread
	{
		[Address(RVA = "0x12FDBA8", Offset = "0x12FDBA8", Length = "0xD0")]
		[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
		[Token(Token = "0x6001186")]
		 get { } //Length: 208
	}

	[Token(Token = "0x1700019D")]
	public bool IsThreadOwnerTrackingEnabled
	{
		[Address(RVA = "0x12FD63C", Offset = "0x12FD63C", Length = "0x1C")]
		[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
		[Token(Token = "0x6001187")]
		 get { } //Length: 28
	}

	[Address(RVA = "0x12FDC78", Offset = "0x12FDC78", Length = "0x4C")]
	[Token(Token = "0x6001188")]
	private static SpinLock() { }

	[Address(RVA = "0x12FCF14", Offset = "0x12FCF14", Length = "0x38")]
	[Token(Token = "0x600117D")]
	public SpinLock(bool enableThreadOwnerTracking) { }

	[Address(RVA = "0x12FD050", Offset = "0x12FD050", Length = "0x4CC")]
	[Token(Token = "0x6001180")]
	private void ContinueTryEnter(int millisecondsTimeout, ref bool lockTaken) { }

	[Address(RVA = "0x12FD658", Offset = "0x12FD658", Length = "0x16C")]
	[Token(Token = "0x6001182")]
	private void ContinueTryEnterWithThreadTracking(int millisecondsTimeout, uint startTime, ref bool lockTaken) { }

	[Address(RVA = "0x12FD7C4", Offset = "0x12FD7C4", Length = "0xA4")]
	[Token(Token = "0x6001181")]
	private void DecrementWaiters() { }

	[Address(RVA = "0x12FCF4C", Offset = "0x12FCF4C", Length = "0xB4")]
	[Token(Token = "0x600117E")]
	public void Enter(ref bool lockTaken) { }

	[Address(RVA = "0x12FD994", Offset = "0x12FD994", Length = "0x7C")]
	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
	[Token(Token = "0x6001183")]
	public void Exit() { }

	[Address(RVA = "0x12FDB20", Offset = "0x12FDB20", Length = "0x88")]
	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
	[Token(Token = "0x6001184")]
	public void Exit(bool useMemoryBarrier) { }

	[Address(RVA = "0x12FDA10", Offset = "0x12FDA10", Length = "0x110")]
	[Token(Token = "0x6001185")]
	private void ExitSlowPath(bool useMemoryBarrier) { }

	[Address(RVA = "0x12FDBA8", Offset = "0x12FDBA8", Length = "0xD0")]
	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
	[Token(Token = "0x6001186")]
	public bool get_IsHeldByCurrentThread() { }

	[Address(RVA = "0x12FD63C", Offset = "0x12FD63C", Length = "0x1C")]
	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
	[Token(Token = "0x6001187")]
	public bool get_IsThreadOwnerTrackingEnabled() { }

	[Address(RVA = "0x12FD51C", Offset = "0x12FD51C", Length = "0xD0")]
	[Token(Token = "0x600117F")]
	public void TryEnter(int millisecondsTimeout, ref bool lockTaken) { }

}

