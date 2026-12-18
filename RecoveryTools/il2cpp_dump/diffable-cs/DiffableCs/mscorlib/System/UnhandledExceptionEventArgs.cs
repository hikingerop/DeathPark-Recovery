namespace System;

[Token(Token = "0x2000124")]
public class UnhandledExceptionEventArgs : EventArgs
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40003DD")]
	private object _exception; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40003DE")]
	private bool _isTerminating; //Field offset: 0x18

	[Token(Token = "0x170000F0")]
	public object ExceptionObject
	{
		[Address(RVA = "0x12B5B10", Offset = "0x12B5B10", Length = "0x8")]
		[Token(Token = "0x6000B32")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170000F1")]
	public bool IsTerminating
	{
		[Address(RVA = "0x12B5B18", Offset = "0x12B5B18", Length = "0x8")]
		[Token(Token = "0x6000B33")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x12B5A98", Offset = "0x12B5A98", Length = "0x78")]
	[Token(Token = "0x6000B31")]
	public UnhandledExceptionEventArgs(object exception, bool isTerminating) { }

	[Address(RVA = "0x12B5B10", Offset = "0x12B5B10", Length = "0x8")]
	[Token(Token = "0x6000B32")]
	public object get_ExceptionObject() { }

	[Address(RVA = "0x12B5B18", Offset = "0x12B5B18", Length = "0x8")]
	[Token(Token = "0x6000B33")]
	public bool get_IsTerminating() { }

}

