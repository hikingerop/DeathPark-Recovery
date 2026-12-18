namespace Purchasing.Utilities;

[AddComponentMenu(null)]
[HideInInspector]
[Token(Token = "0x2000009")]
internal class MonoBehaviourUtil : MonoBehaviour, IMonoBehaviourUtil
{
	[CompilerGenerated]
	[Token(Token = "0x200000A")]
	private sealed class <DelayedCoroutine>d__1 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000005")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000006")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000007")]
		public int delay; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000008")]
		public MonoBehaviourUtil <>4__this; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000009")]
		public IEnumerator coroutine; //Field offset: 0x30

		[Token(Token = "0x17000003")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0x18D25CC", Offset = "0x18D25CC", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000014")]
			private get { } //Length: 8
		}

		[Token(Token = "0x17000004")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0x18D260C", Offset = "0x18D260C", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000016")]
			private get { } //Length: 8
		}

		[Address(RVA = "0x18D24DC", Offset = "0x18D24DC", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x6000011")]
		public <DelayedCoroutine>d__1(int <>1__state) { }

		[Address(RVA = "0x18D2518", Offset = "0x18D2518", Length = "0xB4")]
		[Token(Token = "0x6000013")]
		private override bool MoveNext() { }

		[Address(RVA = "0x18D25CC", Offset = "0x18D25CC", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000014")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0x18D260C", Offset = "0x18D260C", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000016")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0x18D25D4", Offset = "0x18D25D4", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x6000015")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0x18D2514", Offset = "0x18D2514", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x6000012")]
		private override void System.IDisposable.Dispose() { }

	}


	[Address(RVA = "0x18D250C", Offset = "0x18D250C", Length = "0x8")]
	[Token(Token = "0x6000010")]
	public MonoBehaviourUtil() { }

	[Address(RVA = "0x18D2468", Offset = "0x18D2468", Length = "0x74")]
	[IteratorStateMachine(typeof(<DelayedCoroutine>d__1))]
	[Token(Token = "0x600000E")]
	public override IEnumerator DelayedCoroutine(IEnumerator coroutine, int delay) { }

	[Address(RVA = "0x18D23FC", Offset = "0x18D23FC", Length = "0x6C")]
	[Token(Token = "0x600000D")]
	public override GameObject[] GetGameObjects() { }

	[Address(RVA = "0x18D2504", Offset = "0x18D2504", Length = "0x8")]
	[Token(Token = "0x600000F")]
	private override Coroutine Purchasing.Utilities.IMonoBehaviourUtil.StartCoroutine(IEnumerator start) { }

}

