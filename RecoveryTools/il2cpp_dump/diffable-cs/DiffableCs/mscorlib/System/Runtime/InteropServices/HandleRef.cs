namespace System.Runtime.InteropServices;

[IsReadOnly]
[Token(Token = "0x2000413")]
public struct HandleRef
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40010F6")]
	private readonly object _wrapper; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x40010F7")]
	private readonly IntPtr _handle; //Field offset: 0x8

	[Token(Token = "0x170003EA")]
	public IntPtr Handle
	{
		[Address(RVA = "0x11D73D8", Offset = "0x11D73D8", Length = "0x8")]
		[Token(Token = "0x6001F5F")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x11D73D0", Offset = "0x11D73D0", Length = "0x8")]
	[Token(Token = "0x6001F5E")]
	public HandleRef(object wrapper, IntPtr handle) { }

	[Address(RVA = "0x11D73D8", Offset = "0x11D73D8", Length = "0x8")]
	[Token(Token = "0x6001F5F")]
	public IntPtr get_Handle() { }

}

