namespace System.Linq.Expressions.Interpreter;

[IsReadOnly]
[Token(Token = "0x2000190")]
internal struct InterpretedFrameInfo
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000349")]
	private readonly string _methodName; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x400034A")]
	private readonly DebugInfo _debugInfo; //Field offset: 0x8

	[Address(RVA = "0x13F0378", Offset = "0x13F0378", Length = "0x8")]
	[Token(Token = "0x600084D")]
	public InterpretedFrameInfo(string methodName, DebugInfo info) { }

	[Address(RVA = "0x13F3880", Offset = "0x13F3880", Length = "0x78")]
	[Token(Token = "0x600084E")]
	public virtual string ToString() { }

}

