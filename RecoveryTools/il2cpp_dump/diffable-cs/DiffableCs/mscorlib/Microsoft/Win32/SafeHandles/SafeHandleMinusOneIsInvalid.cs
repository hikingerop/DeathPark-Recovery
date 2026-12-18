namespace Microsoft.Win32.SafeHandles;

[Token(Token = "0x200005D")]
public abstract class SafeHandleMinusOneIsInvalid : SafeHandle
{

	[Token(Token = "0x17000031")]
	public virtual bool IsInvalid
	{
		[Address(RVA = "0x1141124", Offset = "0x1141124", Length = "0x38")]
		[Token(Token = "0x60001EE")]
		 get { } //Length: 56
	}

	[Address(RVA = "0x11410E0", Offset = "0x11410E0", Length = "0x44")]
	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::MayFail (1))]
	[Token(Token = "0x60001ED")]
	protected SafeHandleMinusOneIsInvalid(bool ownsHandle) { }

	[Address(RVA = "0x1141124", Offset = "0x1141124", Length = "0x38")]
	[Token(Token = "0x60001EE")]
	public virtual bool get_IsInvalid() { }

}

