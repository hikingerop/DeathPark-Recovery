namespace System.Threading;

[Token(Token = "0x20001FE")]
public class SynchronizationContext
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000969")]
	private SynchronizationContextProperties _props; //Field offset: 0x10

	[Token(Token = "0x170001AC")]
	public static SynchronizationContext Current
	{
		[Address(RVA = "0x12F75B0", Offset = "0x12F75B0", Length = "0x30")]
		[Token(Token = "0x60011EF")]
		 get { } //Length: 48
	}

	[Token(Token = "0x170001AE")]
	internal static SynchronizationContext CurrentExplicit
	{
		[Address(RVA = "0x12FFFD4", Offset = "0x12FFFD4", Length = "0x4")]
		[Token(Token = "0x60011F3")]
		internal get { } //Length: 4
	}

	[Token(Token = "0x170001AD")]
	internal static SynchronizationContext CurrentNoFlow
	{
		[Address(RVA = "0x12FFDF8", Offset = "0x12FFDF8", Length = "0x30")]
		[FriendAccessAllowed]
		[Token(Token = "0x60011F0")]
		internal get { } //Length: 48
	}

	[Address(RVA = "0x12FFAD4", Offset = "0x12FFAD4", Length = "0x8")]
	[Token(Token = "0x60011E6")]
	public SynchronizationContext() { }

	[Address(RVA = "0x12FFF80", Offset = "0x12FFF80", Length = "0x54")]
	[Token(Token = "0x60011F2")]
	public override SynchronizationContext CreateCopy() { }

	[Address(RVA = "0x12F75B0", Offset = "0x12F75B0", Length = "0x30")]
	[Token(Token = "0x60011EF")]
	public static SynchronizationContext get_Current() { }

	[Address(RVA = "0x12FFFD4", Offset = "0x12FFFD4", Length = "0x4")]
	[Token(Token = "0x60011F3")]
	internal static SynchronizationContext get_CurrentExplicit() { }

	[Address(RVA = "0x12FFDF8", Offset = "0x12FFDF8", Length = "0x30")]
	[FriendAccessAllowed]
	[Token(Token = "0x60011F0")]
	internal static SynchronizationContext get_CurrentNoFlow() { }

	[Address(RVA = "0x12FFDAC", Offset = "0x12FFDAC", Length = "0x4C")]
	[Token(Token = "0x60011F1")]
	private static SynchronizationContext GetThreadLocalContext() { }

	[Address(RVA = "0x12FFADC", Offset = "0x12FFADC", Length = "0xC")]
	[Token(Token = "0x60011E7")]
	public bool IsWaitNotificationRequired() { }

	[Address(RVA = "0x12FFC94", Offset = "0x12FFC94", Length = "0x4")]
	[Token(Token = "0x60011EB")]
	public override void OperationCompleted() { }

	[Address(RVA = "0x12FFC90", Offset = "0x12FFC90", Length = "0x4")]
	[Token(Token = "0x60011EA")]
	public override void OperationStarted() { }

	[Address(RVA = "0x12FFB0C", Offset = "0x12FFB0C", Length = "0x84")]
	[Token(Token = "0x60011E9")]
	public override void Post(SendOrPostCallback d, object state) { }

	[Address(RVA = "0x12FFAE8", Offset = "0x12FFAE8", Length = "0x24")]
	[Token(Token = "0x60011E8")]
	public override void Send(SendOrPostCallback d, object state) { }

	[Address(RVA = "0x12FFD84", Offset = "0x12FFD84", Length = "0x28")]
	[Token(Token = "0x60011EE")]
	public static void SetSynchronizationContext(SynchronizationContext syncContext) { }

	[Address(RVA = "0x12FFC98", Offset = "0x12FFC98", Length = "0x60")]
	[CLSCompliant(False)]
	[PrePrepareMethod]
	[Token(Token = "0x60011EC")]
	public override int Wait(IntPtr[] waitHandles, bool waitAll, int millisecondsTimeout) { }

	[Address(RVA = "0x12FFCF8", Offset = "0x12FFCF8", Length = "0x8C")]
	[CLSCompliant(False)]
	[PrePrepareMethod]
	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::MayFail (1))]
	[Token(Token = "0x60011ED")]
	protected static int WaitHelper(IntPtr[] waitHandles, bool waitAll, int millisecondsTimeout) { }

}

