namespace System.Linq.Expressions.Interpreter;

[DebuggerTypeProxy(typeof(DebugView))]
[IsReadOnly]
[Token(Token = "0x200015C")]
internal struct InstructionArray
{
	[Token(Token = "0x200015D")]
	public sealed class DebugView
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40002B0")]
		private readonly InstructionArray _array; //Field offset: 0x10

		[Address(RVA = "0x13E95B8", Offset = "0x13E95B8", Length = "0xAC")]
		[Token(Token = "0x6000737")]
		public DebugView(InstructionArray array) { }

		[Address(RVA = "0x13E9D7C", Offset = "0x13E9D7C", Length = "0x34")]
		[CompilerGenerated]
		[Token(Token = "0x6000739")]
		private int <GetInstructionViews>b__4_0(int index) { }

		[Address(RVA = "0x13E9664", Offset = "0x13E9664", Length = "0xA0")]
		[Token(Token = "0x6000738")]
		public InstructionView[] GetInstructionViews(bool includeDebugCookies = false) { }

	}

	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40002AA")]
	internal readonly int MaxStackDepth; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x40002AB")]
	internal readonly int MaxContinuationDepth; //Field offset: 0x4
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x40002AC")]
	internal readonly Instruction[] Instructions; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40002AD")]
	internal readonly Object[] Objects; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40002AE")]
	internal readonly RuntimeLabel[] Labels; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40002AF")]
	internal readonly List<KeyValuePair`2<Int32, Object>> DebugCookies; //Field offset: 0x20

	[Address(RVA = "0x13E95A8", Offset = "0x13E95A8", Length = "0x10")]
	[Token(Token = "0x6000736")]
	internal InstructionArray(int maxStackDepth, int maxContinuationDepth, Instruction[] instructions, Object[] objects, RuntimeLabel[] labels, List<KeyValuePair`2<Int32, Object>> debugCookies) { }

}

