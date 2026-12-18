namespace System.Runtime.ExceptionServices;

[Token(Token = "0x200043E")]
public sealed class ExceptionDispatchInfo
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4001197")]
	private Exception m_Exception; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4001198")]
	private object m_stackTrace; //Field offset: 0x18

	[Token(Token = "0x170003F1")]
	internal object BinaryStackTraceArray
	{
		[Address(RVA = "0x11DA294", Offset = "0x11DA294", Length = "0x8")]
		[Token(Token = "0x6001FEF")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x170003F2")]
	public Exception SourceException
	{
		[Address(RVA = "0x11DA29C", Offset = "0x11DA29C", Length = "0x8")]
		[Token(Token = "0x6001FF1")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x11DA16C", Offset = "0x11DA16C", Length = "0x128")]
	[Token(Token = "0x6001FEE")]
	private ExceptionDispatchInfo(Exception exception) { }

	[Address(RVA = "0x11D9D48", Offset = "0x11D9D48", Length = "0xC0")]
	[Token(Token = "0x6001FF0")]
	public static ExceptionDispatchInfo Capture(Exception source) { }

	[Address(RVA = "0x11DA294", Offset = "0x11DA294", Length = "0x8")]
	[Token(Token = "0x6001FEF")]
	internal object get_BinaryStackTraceArray() { }

	[Address(RVA = "0x11DA29C", Offset = "0x11DA29C", Length = "0x8")]
	[Token(Token = "0x6001FF1")]
	public Exception get_SourceException() { }

	[Address(RVA = "0x11D9E08", Offset = "0x11D9E08", Length = "0x44")]
	[StackTraceHidden]
	[Token(Token = "0x6001FF2")]
	public void Throw() { }

	[Address(RVA = "0x11DA2A4", Offset = "0x11DA2A4", Length = "0x14")]
	[StackTraceHidden]
	[Token(Token = "0x6001FF3")]
	public static void Throw(Exception source) { }

}

