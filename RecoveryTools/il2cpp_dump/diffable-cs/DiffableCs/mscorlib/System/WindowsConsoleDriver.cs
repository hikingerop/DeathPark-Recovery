namespace System;

[Token(Token = "0x20001B9")]
internal class WindowsConsoleDriver : IConsoleDriver
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40008A6")]
	private IntPtr inputHandle; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40008A7")]
	private IntPtr outputHandle; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40008A8")]
	private short defaultAttribute; //Field offset: 0x20

	[Address(RVA = "0x12EF188", Offset = "0x12EF188", Length = "0x5C")]
	[Token(Token = "0x600102C")]
	public WindowsConsoleDriver() { }

	[Address(RVA = "0x12EF268", Offset = "0x12EF268", Length = "0x94")]
	[Token(Token = "0x6001030")]
	private static bool GetConsoleScreenBufferInfo(IntPtr handle, out ConsoleScreenBufferInfo info) { }

	[Address(RVA = "0x12EF1E4", Offset = "0x12EF1E4", Length = "0x84")]
	[Token(Token = "0x600102F")]
	private static IntPtr GetStdHandle(Handles handle) { }

	[Address(RVA = "0x12EF544", Offset = "0x12EF544", Length = "0x34")]
	[Token(Token = "0x600102E")]
	private static bool IsModifierKey(short virtualKeyCode) { }

	[Address(RVA = "0x12EF43C", Offset = "0x12EF43C", Length = "0x108")]
	[Token(Token = "0x6001031")]
	private static bool ReadConsoleInput(IntPtr handle, out InputRecord record, int length, out int nread) { }

	[Address(RVA = "0x12EF2FC", Offset = "0x12EF2FC", Length = "0x140")]
	[Token(Token = "0x600102D")]
	public override ConsoleKeyInfo ReadKey(bool intercept) { }

}

