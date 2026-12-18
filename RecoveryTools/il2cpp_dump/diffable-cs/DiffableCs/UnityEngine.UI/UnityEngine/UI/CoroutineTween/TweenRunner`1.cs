namespace UnityEngine.UI.CoroutineTween;

[Token(Token = "0x2000090")]
internal class TweenRunner
{
	[CompilerGenerated]
	[Token(Token = "0x2000091")]
	private sealed class <Start>d__2 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000288")]
		private int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000289")]
		private object <>2__current; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400028A")]
		public T tweenInfo; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400028B")]
		private float <elapsedTime>5__2; //Field offset: 0x0

		[Token(Token = "0x17000167")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xF7FBF0", Offset = "0xF7FBF0", Length = "0x28")]
			[DebuggerHidden]
			[Token(Token = "0x6000589")]
			private get { } //Length: 40
		}

		[Token(Token = "0x17000168")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xF7FC4C", Offset = "0xF7FC4C", Length = "0x28")]
			[DebuggerHidden]
			[Token(Token = "0x600058B")]
			private get { } //Length: 40
		}

		[Address(RVA = "0xF7F4FC", Offset = "0xF7F4FC", Length = "0x54")]
		[DebuggerHidden]
		[Token(Token = "0x6000586")]
		public <Start>d__2(int <>1__state) { }

		[Address(RVA = "0xF7F554", Offset = "0xF7F554", Length = "0x69C")]
		[Token(Token = "0x6000588")]
		private override bool MoveNext() { }

		[Address(RVA = "0xF7FBF0", Offset = "0xF7FBF0", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x6000589")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xF7FC4C", Offset = "0xF7FC4C", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x600058B")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xF7FC18", Offset = "0xF7FC18", Length = "0x34")]
		[DebuggerHidden]
		[Token(Token = "0x600058A")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xF7F550", Offset = "0xF7F550", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x6000587")]
		private override void System.IDisposable.Dispose() { }

	}

	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000286")]
	protected MonoBehaviour m_CoroutineContainer; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000287")]
	protected IEnumerator m_Tween; //Field offset: 0x0

	[Address(RVA = "0x107A2F0", Offset = "0x107A2F0", Length = "0x8")]
	[Token(Token = "0x6000585")]
	public TweenRunner`1() { }

	[Address(RVA = "0x107A040", Offset = "0x107A040", Length = "0x8")]
	[Token(Token = "0x6000582")]
	public void Init(MonoBehaviour coroutineContainer) { }

	[Address(RVA = "0x1079EDC", Offset = "0x1079EDC", Length = "0x164")]
	[IteratorStateMachine(typeof(<Start>d__2))]
	[Token(Token = "0x6000581")]
	private static IEnumerator Start(T tweenInfo) { }

	[Address(RVA = "0x107A048", Offset = "0x107A048", Length = "0x278")]
	[Token(Token = "0x6000583")]
	public void StartTween(T info) { }

	[Address(RVA = "0x107A2C0", Offset = "0x107A2C0", Length = "0x30")]
	[Token(Token = "0x6000584")]
	public void StopTween() { }

}

