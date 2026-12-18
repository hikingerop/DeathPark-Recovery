//Type is in global namespace

[Extension]
[Token(Token = "0x2000141")]
public static class MonoBehaviourExtention
{
	[CompilerGenerated]
	[Token(Token = "0x2000142")]
	private sealed class <InvokeImpl>d__1 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400057D")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400057E")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400057F")]
		public float time; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000580")]
		public Action action; //Field offset: 0x28

		[Token(Token = "0x17000103")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xE43CB0", Offset = "0xE43CB0", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x600060C")]
			private get { } //Length: 8
		}

		[Token(Token = "0x17000104")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xE43CF0", Offset = "0xE43CF0", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x600060E")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xE43BCC", Offset = "0xE43BCC", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x6000609")]
		public <InvokeImpl>d__1(int <>1__state) { }

		[Address(RVA = "0xE43BF8", Offset = "0xE43BF8", Length = "0xB8")]
		[Token(Token = "0x600060B")]
		private override bool MoveNext() { }

		[Address(RVA = "0xE43CB0", Offset = "0xE43CB0", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x600060C")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xE43CF0", Offset = "0xE43CF0", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x600060E")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xE43CB8", Offset = "0xE43CB8", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x600060D")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xE43BF4", Offset = "0xE43BF4", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x600060A")]
		private override void System.IDisposable.Dispose() { }

	}


	[Address(RVA = "0xE43B30", Offset = "0xE43B30", Length = "0x2C")]
	[Extension]
	[Token(Token = "0x6000607")]
	public static Coroutine Invoke(MonoBehaviour monoBehaviour, Action action, float time = 0) { }

	[Address(RVA = "0xE43B5C", Offset = "0xE43B5C", Length = "0x70")]
	[IteratorStateMachine(typeof(<InvokeImpl>d__1))]
	[Token(Token = "0x6000608")]
	private static IEnumerator InvokeImpl(Action action, float time) { }

}

