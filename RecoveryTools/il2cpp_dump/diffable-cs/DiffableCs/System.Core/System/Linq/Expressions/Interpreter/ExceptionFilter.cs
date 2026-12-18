namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x2000189")]
internal sealed class ExceptionFilter
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000331")]
	public readonly int LabelIndex; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000332")]
	public readonly int StartIndex; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000333")]
	public readonly int EndIndex; //Field offset: 0x18

	[Address(RVA = "0x13F2F6C", Offset = "0x13F2F6C", Length = "0x3C")]
	[Token(Token = "0x600083A")]
	internal ExceptionFilter(int labelIndex, int start, int end) { }

}

