namespace Microsoft.Win32.SafeHandles;

[Token(Token = "0x200005A")]
public sealed class SafeFileHandle : SafeHandleZeroOrMinusOneIsInvalid
{

	[Address(RVA = "0x1140F8C", Offset = "0x1140F8C", Length = "0x2C")]
	[Token(Token = "0x60001E7")]
	public SafeFileHandle(IntPtr preexistingHandle, bool ownsHandle) { }

	[Address(RVA = "0x1140FC8", Offset = "0x1140FC8", Length = "0x7C")]
	[Token(Token = "0x60001E8")]
	protected virtual bool ReleaseHandle() { }

}

