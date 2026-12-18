namespace System.Runtime.InteropServices;

[Token(Token = "0x2000417")]
public abstract class SafeBuffer : SafeHandleZeroOrMinusOneIsInvalid
{
	[Token(Token = "0x40010FD")]
	private static readonly UIntPtr Uninitialized; //Field offset: 0x0
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40010FE")]
	private UIntPtr _numBytes; //Field offset: 0x20

	[Address(RVA = "0x11D7714", Offset = "0x11D7714", Length = "0x6C")]
	[Token(Token = "0x6001F6F")]
	private static SafeBuffer() { }

	[Address(RVA = "0x11D7468", Offset = "0x11D7468", Length = "0xD4")]
	[CLSCompliant(False)]
	[Token(Token = "0x6001F6C")]
	public void AcquirePointer(ref Byte* pointer) { }

	[Address(RVA = "0x11D753C", Offset = "0x11D753C", Length = "0x6C")]
	[Token(Token = "0x6001F6E")]
	private static InvalidOperationException NotInitialized() { }

	[Address(RVA = "0x11D7664", Offset = "0x11D7664", Length = "0xA8")]
	[Token(Token = "0x6001F6D")]
	public void ReleasePointer() { }

}

