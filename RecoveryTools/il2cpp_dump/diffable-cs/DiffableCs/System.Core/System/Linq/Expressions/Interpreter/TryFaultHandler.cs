namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x200018C")]
internal sealed class TryFaultHandler
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400033F")]
	internal readonly int TryStartIndex; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000340")]
	internal readonly int TryEndIndex; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000341")]
	internal readonly int FinallyStartIndex; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000342")]
	internal readonly int FinallyEndIndex; //Field offset: 0x1C

	[Address(RVA = "0x13F3514", Offset = "0x13F3514", Length = "0x40")]
	[Token(Token = "0x6000845")]
	internal TryFaultHandler(int tryStart, int tryEnd, int finallyStart, int finallyEnd) { }

}

