namespace System.Runtime.InteropServices;

[Token(Token = "0x2000430")]
public abstract class SafeHandle : CriticalFinalizerObject, IDisposable
{
	[Token(Token = "0x4001184")]
	private const int RefCount_Mask = 2147483644; //Field offset: 0x0
	[Token(Token = "0x4001185")]
	private const int RefCount_One = 4; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4001180")]
	protected IntPtr handle; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4001181")]
	private int _state; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4001182")]
	private bool _ownsHandle; //Field offset: 0x1C
	[FieldOffset(Offset = "0x1D")]
	[Token(Token = "0x4001183")]
	private bool _fullyInitialized; //Field offset: 0x1D

	[Token(Token = "0x170003EC")]
	public bool IsClosed
	{
		[Address(RVA = "0x11D7EE4", Offset = "0x11D7EE4", Length = "0xC")]
		[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
		[Token(Token = "0x6001F8F")]
		 get { } //Length: 12
	}

	[Token(Token = "0x170003ED")]
	public abstract bool IsInvalid
	{
		[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
		[Token(Token = "0x6001F90")]
		 get { } //Length: 0
	}

	[Address(RVA = "0x11D7DA4", Offset = "0x11D7DA4", Length = "0x98")]
	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::MayFail (1))]
	[Token(Token = "0x6001F8B")]
	protected SafeHandle(IntPtr invalidHandleValue, bool ownsHandle) { }

	[Address(RVA = "0x11D7EF0", Offset = "0x11D7EF0", Length = "0x10")]
	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
	[Token(Token = "0x6001F91")]
	public void Close() { }

	[Address(RVA = "0x11D75A8", Offset = "0x11D75A8", Length = "0xBC")]
	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::MayFail (1))]
	[Token(Token = "0x6001F96")]
	public void DangerousAddRef(ref bool success) { }

	[Address(RVA = "0x11D7EDC", Offset = "0x11D7EDC", Length = "0x8")]
	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
	[Token(Token = "0x6001F8E")]
	public IntPtr DangerousGetHandle() { }

	[Address(RVA = "0x11D770C", Offset = "0x11D770C", Length = "0x8")]
	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
	[Token(Token = "0x6001F97")]
	public void DangerousRelease() { }

	[Address(RVA = "0x11D8058", Offset = "0x11D8058", Length = "0x138")]
	[Token(Token = "0x6001F9A")]
	private void DangerousReleaseInternal(bool dispose) { }

	[Address(RVA = "0x11D7F00", Offset = "0x11D7F00", Length = "0x10")]
	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
	[Token(Token = "0x6001F92")]
	public override void Dispose() { }

	[Address(RVA = "0x11D7F10", Offset = "0x11D7F10", Length = "0x1C")]
	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
	[Token(Token = "0x6001F93")]
	protected override void Dispose(bool disposing) { }

	[Address(RVA = "0x11D7E44", Offset = "0x11D7E44", Length = "0x90")]
	[Token(Token = "0x6001F8C")]
	protected virtual void Finalize() { }

	[Address(RVA = "0x11D7EE4", Offset = "0x11D7EE4", Length = "0xC")]
	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
	[Token(Token = "0x6001F8F")]
	public bool get_IsClosed() { }

	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
	[Token(Token = "0x6001F90")]
	public abstract bool get_IsInvalid() { }

	[Address(RVA = "0x11D7F2C", Offset = "0x11D7F2C", Length = "0xA0")]
	[Token(Token = "0x6001F98")]
	private void InternalDispose() { }

	[Address(RVA = "0x11D7FCC", Offset = "0x11D7FCC", Length = "0x14")]
	[Token(Token = "0x6001F99")]
	private void InternalFinalize() { }

	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
	[Token(Token = "0x6001F94")]
	protected abstract bool ReleaseHandle() { }

	[Address(RVA = "0x11D7ED4", Offset = "0x11D7ED4", Length = "0x8")]
	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
	[Token(Token = "0x6001F8D")]
	protected void SetHandle(IntPtr handle) { }

	[Address(RVA = "0x11D7FE0", Offset = "0x11D7FE0", Length = "0x78")]
	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
	[Token(Token = "0x6001F95")]
	public void SetHandleAsInvalid() { }

}

