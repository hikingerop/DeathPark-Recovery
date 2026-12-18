//Type is in global namespace

[Token(Token = "0x20000D0")]
public class TableBox : MonoBehaviour, IInteractiveItem, IInteractable
{
	[CompilerGenerated]
	[Token(Token = "0x20000D1")]
	private sealed class <MoveFromTo>d__5 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000383")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000384")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000385")]
		public float speed; //Field offset: 0x20
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000386")]
		public Vector3 a; //Field offset: 0x24
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000387")]
		public Vector3 b; //Field offset: 0x30
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000388")]
		public Transform objectToMove; //Field offset: 0x40
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000389")]
		public TableBox <>4__this; //Field offset: 0x48
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x400038A")]
		private float <step>5__2; //Field offset: 0x50
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x400038B")]
		private float <t>5__3; //Field offset: 0x54

		[Token(Token = "0x1700009C")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xE322A8", Offset = "0xE322A8", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x60003E2")]
			private get { } //Length: 8
		}

		[Token(Token = "0x1700009D")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xE322E8", Offset = "0xE322E8", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x60003E4")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xE32084", Offset = "0xE32084", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x60003DF")]
		public <MoveFromTo>d__5(int <>1__state) { }

		[Address(RVA = "0xE320D0", Offset = "0xE320D0", Length = "0x1D8")]
		[Token(Token = "0x60003E1")]
		private override bool MoveNext() { }

		[Address(RVA = "0xE322A8", Offset = "0xE322A8", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x60003E2")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xE322E8", Offset = "0xE322E8", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x60003E4")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xE322B0", Offset = "0xE322B0", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x60003E3")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xE320CC", Offset = "0xE320CC", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x60003E0")]
		private override void System.IDisposable.Dispose() { }

	}

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400037F")]
	private float speed; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000380")]
	private bool _opended; //Field offset: 0x24
	[FieldOffset(Offset = "0x25")]
	[Token(Token = "0x4000381")]
	private bool _CanUse; //Field offset: 0x25
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000382")]
	public float invert; //Field offset: 0x28

	[Address(RVA = "0xE320AC", Offset = "0xE320AC", Length = "0x20")]
	[Token(Token = "0x60003DE")]
	public TableBox() { }

	[Address(RVA = "0xE31FCC", Offset = "0xE31FCC", Length = "0xB8")]
	[IteratorStateMachine(typeof(<MoveFromTo>d__5))]
	[Token(Token = "0x60003DD")]
	private IEnumerator MoveFromTo(Transform objectToMove, Vector3 a, Vector3 b, float speed) { }

	[Address(RVA = "0xE31D50", Offset = "0xE31D50", Length = "0x27C")]
	[Token(Token = "0x60003DC")]
	public override void Operate() { }

}

