namespace Microsoft.Win32.SafeHandles;

[Token(Token = "0x200005B")]
public sealed class SafeWaitHandle : SafeHandleZeroOrMinusOneIsInvalid
{

	[Address(RVA = "0x1141044", Offset = "0x1141044", Length = "0x2C")]
	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::MayFail (1))]
	[Token(Token = "0x60001E9")]
	public SafeWaitHandle(IntPtr existingHandle, bool ownsHandle) { }

	[Address(RVA = "0x1141070", Offset = "0x1141070", Length = "0x1C")]
	[Token(Token = "0x60001EA")]
	protected virtual bool ReleaseHandle() { }

}

