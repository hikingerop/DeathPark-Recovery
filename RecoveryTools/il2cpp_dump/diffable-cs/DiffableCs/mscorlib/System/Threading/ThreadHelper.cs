namespace System.Threading;

[Token(Token = "0x2000203")]
internal class ThreadHelper
{
	[Token(Token = "0x4000973")]
	internal static ContextCallback _ccb; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000970")]
	private Delegate _start; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000971")]
	private object _startArg; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000972")]
	private ExecutionContext _executionContext; //Field offset: 0x20

	[Address(RVA = "0x1300934", Offset = "0x1300934", Length = "0x90")]
	[Token(Token = "0x6001209")]
	private static ThreadHelper() { }

	[Address(RVA = "0x1300614", Offset = "0x1300614", Length = "0x28")]
	[Token(Token = "0x6001204")]
	internal ThreadHelper(Delegate start) { }

	[Address(RVA = "0x130063C", Offset = "0x130063C", Length = "0x8")]
	[Token(Token = "0x6001205")]
	internal void SetExecutionContextHelper(ExecutionContext ec) { }

	[Address(RVA = "0x1300740", Offset = "0x1300740", Length = "0x100")]
	[Token(Token = "0x6001207")]
	internal void ThreadStart(object obj) { }

	[Address(RVA = "0x1300840", Offset = "0x1300840", Length = "0xF4")]
	[Token(Token = "0x6001208")]
	internal void ThreadStart() { }

	[Address(RVA = "0x1300644", Offset = "0x1300644", Length = "0xFC")]
	[Token(Token = "0x6001206")]
	private static void ThreadStart_Context(object state) { }

}

