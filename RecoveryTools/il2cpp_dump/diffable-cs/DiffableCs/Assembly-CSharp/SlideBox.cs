//Type is in global namespace

[Token(Token = "0x20000CE")]
public class SlideBox : MonoBehaviour, IInteractiveItem, IInteractable
{
	[CompilerGenerated]
	[Token(Token = "0x20000CF")]
	private sealed class <MoveFromTo>d__6 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000376")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000377")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000378")]
		public float speed; //Field offset: 0x20
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000379")]
		public Vector3 a; //Field offset: 0x24
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x400037A")]
		public Vector3 b; //Field offset: 0x30
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x400037B")]
		public Transform objectToMove; //Field offset: 0x40
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x400037C")]
		public SlideBox <>4__this; //Field offset: 0x48
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x400037D")]
		private float <step>5__2; //Field offset: 0x50
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x400037E")]
		private float <t>5__3; //Field offset: 0x54

		[Token(Token = "0x1700009A")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xE31D08", Offset = "0xE31D08", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x60003D9")]
			private get { } //Length: 8
		}

		[Token(Token = "0x1700009B")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xE31D48", Offset = "0xE31D48", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x60003DB")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xE31AE0", Offset = "0xE31AE0", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x60003D6")]
		public <MoveFromTo>d__6(int <>1__state) { }

		[Address(RVA = "0xE31B30", Offset = "0xE31B30", Length = "0x1D8")]
		[Token(Token = "0x60003D8")]
		private override bool MoveNext() { }

		[Address(RVA = "0xE31D08", Offset = "0xE31D08", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x60003D9")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xE31D48", Offset = "0xE31D48", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x60003DB")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xE31D10", Offset = "0xE31D10", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x60003DA")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xE31B2C", Offset = "0xE31B2C", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x60003D7")]
		private override void System.IDisposable.Dispose() { }

	}

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000371")]
	public float speed; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000372")]
	public float distance; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000373")]
	private bool _opended; //Field offset: 0x28
	[FieldOffset(Offset = "0x29")]
	[Token(Token = "0x4000374")]
	private bool _CanUse; //Field offset: 0x29
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4000375")]
	public float invert; //Field offset: 0x2C

	[Address(RVA = "0xE31B08", Offset = "0xE31B08", Length = "0x24")]
	[Token(Token = "0x60003D5")]
	public SlideBox() { }

	[Address(RVA = "0xE31A28", Offset = "0xE31A28", Length = "0xB8")]
	[IteratorStateMachine(typeof(<MoveFromTo>d__6))]
	[Token(Token = "0x60003D4")]
	private IEnumerator MoveFromTo(Transform objectToMove, Vector3 a, Vector3 b, float speed) { }

	[Address(RVA = "0xE317A0", Offset = "0xE317A0", Length = "0x288")]
	[Token(Token = "0x60003D3")]
	public override void Operate() { }

}

