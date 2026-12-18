namespace Microsoft.Win32.SafeHandles;

[Token(Token = "0x200005C")]
public abstract class SafeHandleZeroOrMinusOneIsInvalid : SafeHandle
{

	[Token(Token = "0x17000030")]
	public virtual bool IsInvalid
	{
		[Address(RVA = "0x114108C", Offset = "0x114108C", Length = "0x54")]
		[Token(Token = "0x60001EC")]
		 get { } //Length: 84
	}

	[Address(RVA = "0x1140FB8", Offset = "0x1140FB8", Length = "0x10")]
	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::MayFail (1))]
	[Token(Token = "0x60001EB")]
	protected SafeHandleZeroOrMinusOneIsInvalid(bool ownsHandle) { }

	[Address(RVA = "0x114108C", Offset = "0x114108C", Length = "0x54")]
	[Token(Token = "0x60001EC")]
	public virtual bool get_IsInvalid() { }

}

