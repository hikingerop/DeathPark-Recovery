namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x200018B")]
internal sealed class TryCatchFinallyHandler
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000339")]
	internal readonly int TryStartIndex; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x400033A")]
	internal readonly int TryEndIndex; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400033B")]
	internal readonly int FinallyStartIndex; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x400033C")]
	internal readonly int FinallyEndIndex; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400033D")]
	internal readonly int GotoEndTargetIndex; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400033E")]
	private readonly ExceptionHandler[] _handlers; //Field offset: 0x28

	[Token(Token = "0x170001CA")]
	internal ExceptionHandler[] Handlers
	{
		[Address(RVA = "0x13F3120", Offset = "0x13F3120", Length = "0x8")]
		[Token(Token = "0x600083F")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x170001CB")]
	internal bool IsCatchBlockExist
	{
		[Address(RVA = "0x13F3128", Offset = "0x13F3128", Length = "0x10")]
		[Token(Token = "0x6000840")]
		internal get { } //Length: 16
	}

	[Token(Token = "0x170001C9")]
	internal bool IsFinallyBlockExist
	{
		[Address(RVA = "0x13F310C", Offset = "0x13F310C", Length = "0x14")]
		[Token(Token = "0x600083E")]
		internal get { } //Length: 20
	}

	[Address(RVA = "0x13F3138", Offset = "0x13F3138", Length = "0x4C")]
	[Token(Token = "0x6000841")]
	internal TryCatchFinallyHandler(int tryStart, int tryEnd, int gotoEndTargetIndex, ExceptionHandler[] handlers) { }

	[Address(RVA = "0x13F3184", Offset = "0x13F3184", Length = "0x58")]
	[Token(Token = "0x6000842")]
	internal TryCatchFinallyHandler(int tryStart, int tryEnd, int gotoEndLabelIndex, int finallyStart, int finallyEnd, ExceptionHandler[] handlers) { }

	[Address(RVA = "0x13F3330", Offset = "0x13F3330", Length = "0x1E4")]
	[Token(Token = "0x6000844")]
	private static bool FilterPasses(InterpretedFrame frame, ref object exception, ExceptionFilter filter) { }

	[Address(RVA = "0x13F3120", Offset = "0x13F3120", Length = "0x8")]
	[Token(Token = "0x600083F")]
	internal ExceptionHandler[] get_Handlers() { }

	[Address(RVA = "0x13F3128", Offset = "0x13F3128", Length = "0x10")]
	[Token(Token = "0x6000840")]
	internal bool get_IsCatchBlockExist() { }

	[Address(RVA = "0x13F310C", Offset = "0x13F310C", Length = "0x14")]
	[Token(Token = "0x600083E")]
	internal bool get_IsFinallyBlockExist() { }

	[Address(RVA = "0x13F31DC", Offset = "0x13F31DC", Length = "0x154")]
	[Token(Token = "0x6000843")]
	internal bool HasHandler(InterpretedFrame frame, Exception exception, out ExceptionHandler handler, out object unwrappedException) { }

}

