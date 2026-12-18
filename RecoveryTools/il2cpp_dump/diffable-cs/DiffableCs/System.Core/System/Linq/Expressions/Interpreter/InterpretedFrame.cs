namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x2000161")]
internal sealed class InterpretedFrame
{
	[CompilerGenerated]
	[Token(Token = "0x2000162")]
	private sealed class <GetStackTraceDebugInfo>d__29 : IEnumerable<InterpretedFrameInfo>, IEnumerable, IEnumerator<InterpretedFrameInfo>, IDisposable, IEnumerator
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40002DA")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40002DB")]
		private InterpretedFrameInfo <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40002DC")]
		private int <>l__initialThreadId; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40002DD")]
		public InterpretedFrame <>4__this; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x40002DE")]
		private InterpretedFrame <frame>5__2; //Field offset: 0x38

		[Token(Token = "0x170001B6")]
		private override InterpretedFrameInfo System.Collections.Generic.IEnumerator<System.Linq.Expressions.Interpreter.InterpretedFrameInfo>.Current
		{
			[Address(RVA = "0x13F0380", Offset = "0x13F0380", Length = "0xC")]
			[DebuggerHidden]
			[Token(Token = "0x60007CD")]
			private get { } //Length: 12
		}

		[Token(Token = "0x170001B7")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0x13F03C4", Offset = "0x13F03C4", Length = "0x5C")]
			[DebuggerHidden]
			[Token(Token = "0x60007CF")]
			private get { } //Length: 92
		}

		[Address(RVA = "0x13EFB3C", Offset = "0x13EFB3C", Length = "0x34")]
		[DebuggerHidden]
		[Token(Token = "0x60007CA")]
		public <GetStackTraceDebugInfo>d__29(int <>1__state) { }

		[Address(RVA = "0x13F02EC", Offset = "0x13F02EC", Length = "0x8C")]
		[Token(Token = "0x60007CC")]
		private override bool MoveNext() { }

		[Address(RVA = "0x13F0420", Offset = "0x13F0420", Length = "0x9C")]
		[DebuggerHidden]
		[Token(Token = "0x60007D0")]
		private override IEnumerator<InterpretedFrameInfo> System.Collections.Generic.IEnumerable<System.Linq.Expressions.Interpreter.InterpretedFrameInfo>.GetEnumerator() { }

		[Address(RVA = "0x13F0380", Offset = "0x13F0380", Length = "0xC")]
		[DebuggerHidden]
		[Token(Token = "0x60007CD")]
		private override InterpretedFrameInfo System.Collections.Generic.IEnumerator<System.Linq.Expressions.Interpreter.InterpretedFrameInfo>.get_Current() { }

		[Address(RVA = "0x13F04BC", Offset = "0x13F04BC", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x60007D1")]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[Address(RVA = "0x13F03C4", Offset = "0x13F03C4", Length = "0x5C")]
		[DebuggerHidden]
		[Token(Token = "0x60007CF")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0x13F038C", Offset = "0x13F038C", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x60007CE")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0x13F02E8", Offset = "0x13F02E8", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x60007CB")]
		private override void System.IDisposable.Dispose() { }

	}

	[ThreadStatic]
	[Token(Token = "0x40002CF")]
	private static InterpretedFrame s_currentFrame; //Field offset: 0x80000000
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40002D0")]
	internal readonly Interpreter Interpreter; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40002D1")]
	internal InterpretedFrame _parent; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40002D2")]
	private readonly Int32[] _continuations; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40002D3")]
	private int _continuationIndex; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x40002D4")]
	private int _pendingContinuation; //Field offset: 0x2C
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40002D5")]
	private object _pendingValue; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40002D6")]
	public readonly Object[] Data; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40002D7")]
	public readonly IStrongBox[] Closure; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40002D8")]
	public int StackIndex; //Field offset: 0x48
	[FieldOffset(Offset = "0x4C")]
	[Token(Token = "0x40002D9")]
	public int InstructionIndex; //Field offset: 0x4C

	[Token(Token = "0x170001B4")]
	public string Name
	{
		[Address(RVA = "0x13EF934", Offset = "0x13EF934", Length = "0x18")]
		[Token(Token = "0x60007B1")]
		 get { } //Length: 24
	}

	[Token(Token = "0x170001B5")]
	public InterpretedFrame Parent
	{
		[Address(RVA = "0x13EFAC0", Offset = "0x13EFAC0", Length = "0x8")]
		[Token(Token = "0x60007BD")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13EF6F4", Offset = "0x13EF6F4", Length = "0xF0")]
	[Token(Token = "0x60007AF")]
	internal InterpretedFrame(Interpreter interpreter, IStrongBox[] closure) { }

	[Address(RVA = "0x13EFA34", Offset = "0x13EFA34", Length = "0x8C")]
	[Token(Token = "0x60007BC")]
	public void Dup() { }

	[Address(RVA = "0x13EFDB4", Offset = "0x13EFDB4", Length = "0x6C")]
	[Token(Token = "0x60007C0")]
	internal InterpretedFrame Enter() { }

	[Address(RVA = "0x13EF934", Offset = "0x13EF934", Length = "0x18")]
	[Token(Token = "0x60007B1")]
	public string get_Name() { }

	[Address(RVA = "0x13EFAC0", Offset = "0x13EFAC0", Length = "0x8")]
	[Token(Token = "0x60007BD")]
	public InterpretedFrame get_Parent() { }

	[Address(RVA = "0x13EF7E4", Offset = "0x13EF7E4", Length = "0x6C")]
	[Token(Token = "0x60007B0")]
	public DebugInfo GetDebugInfo(int instructionIndex) { }

	[Address(RVA = "0x13EFAC8", Offset = "0x13EFAC8", Length = "0x74")]
	[IteratorStateMachine(typeof(<GetStackTraceDebugInfo>d__29))]
	[Token(Token = "0x60007BE")]
	public IEnumerable<InterpretedFrameInfo> GetStackTraceDebugInfo() { }

	[Address(RVA = "0x13F01B4", Offset = "0x13F01B4", Length = "0x134")]
	[Token(Token = "0x60007C9")]
	public int Goto(int labelIndex, object value, bool gotoExceptionHandler) { }

	[Address(RVA = "0x13EFE70", Offset = "0x13EFE70", Length = "0x10")]
	[Token(Token = "0x60007C2")]
	internal bool IsJumpHappened() { }

	[Address(RVA = "0x13EFE20", Offset = "0x13EFE20", Length = "0x50")]
	[Token(Token = "0x60007C1")]
	internal void Leave(InterpretedFrame prevFrame) { }

	[Address(RVA = "0x13EF9FC", Offset = "0x13EF9FC", Length = "0x38")]
	[Token(Token = "0x60007BB")]
	public object Peek() { }

	[Address(RVA = "0x13E5868", Offset = "0x13E5868", Length = "0x3C")]
	[Token(Token = "0x60007B9")]
	public object Pop() { }

	[Address(RVA = "0x13F015C", Offset = "0x13F015C", Length = "0x58")]
	[Token(Token = "0x60007C8")]
	internal void PopPendingContinuation() { }

	[Address(RVA = "0x13E9008", Offset = "0x13E9008", Length = "0x90")]
	[Token(Token = "0x60007B7")]
	public void Push(short value) { }

	[Address(RVA = "0x13EF94C", Offset = "0x13EF94C", Length = "0x90")]
	[Token(Token = "0x60007B6")]
	public void Push(sbyte value) { }

	[Address(RVA = "0x13E58A4", Offset = "0x13E58A4", Length = "0x6C")]
	[Token(Token = "0x60007B2")]
	public void Push(object value) { }

	[Address(RVA = "0x13E5910", Offset = "0x13E5910", Length = "0x90")]
	[Token(Token = "0x60007B5")]
	public void Push(byte value) { }

	[Address(RVA = "0x13E5A6C", Offset = "0x13E5A6C", Length = "0x90")]
	[Token(Token = "0x60007B8")]
	public void Push(ushort value) { }

	[Address(RVA = "0x13E5D8C", Offset = "0x13E5D8C", Length = "0xD8")]
	[Token(Token = "0x60007B3")]
	public void Push(bool value) { }

	[Address(RVA = "0x13E9108", Offset = "0x13E9108", Length = "0x78")]
	[Token(Token = "0x60007B4")]
	public void Push(int value) { }

	[Address(RVA = "0x13EFE90", Offset = "0x13EFE90", Length = "0x3C")]
	[Token(Token = "0x60007C4")]
	public void PushContinuation(int continuation) { }

	[Address(RVA = "0x13F00DC", Offset = "0x13F00DC", Length = "0x80")]
	[Token(Token = "0x60007C7")]
	internal void PushPendingContinuation() { }

	[Address(RVA = "0x13EFE80", Offset = "0x13EFE80", Length = "0x10")]
	[Token(Token = "0x60007C3")]
	public void RemoveContinuation() { }

	[Address(RVA = "0x13EFB70", Offset = "0x13EFB70", Length = "0x244")]
	[Token(Token = "0x60007BF")]
	internal void SaveTraceToException(Exception exception) { }

	[Address(RVA = "0x13EF9DC", Offset = "0x13EF9DC", Length = "0x20")]
	[Token(Token = "0x60007BA")]
	internal void SetStackDepth(int depth) { }

	[Address(RVA = "0x13EFECC", Offset = "0x13EFECC", Length = "0x7C")]
	[Token(Token = "0x60007C5")]
	public int YieldToCurrentContinuation() { }

	[Address(RVA = "0x13EFF48", Offset = "0x13EFF48", Length = "0x194")]
	[Token(Token = "0x60007C6")]
	public int YieldToPendingContinuation() { }

}

