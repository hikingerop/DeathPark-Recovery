//Type is in global namespace

[Token(Token = "0x20000A2")]
public class BedsideTableBox : MonoBehaviour, IInteractiveItem, IInteractable
{
	[CompilerGenerated]
	[Token(Token = "0x20000A3")]
	private sealed class <MoveFromTo>d__4 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40002CD")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40002CE")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40002CF")]
		public float speed; //Field offset: 0x20
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x40002D0")]
		public Vector3 a; //Field offset: 0x24
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40002D1")]
		public Vector3 b; //Field offset: 0x30
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x40002D2")]
		public Transform objectToMove; //Field offset: 0x40
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x40002D3")]
		public BedsideTableBox <>4__this; //Field offset: 0x48
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x40002D4")]
		private float <step>5__2; //Field offset: 0x50
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x40002D5")]
		private float <t>5__3; //Field offset: 0x54

		[Token(Token = "0x1700006F")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xE2A9E8", Offset = "0xE2A9E8", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x60002F8")]
			private get { } //Length: 8
		}

		[Token(Token = "0x17000070")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xE2AA28", Offset = "0xE2AA28", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x60002FA")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xE2A7CC", Offset = "0xE2A7CC", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x60002F5")]
		public <MoveFromTo>d__4(int <>1__state) { }

		[Address(RVA = "0xE2A810", Offset = "0xE2A810", Length = "0x1D8")]
		[Token(Token = "0x60002F7")]
		private override bool MoveNext() { }

		[Address(RVA = "0xE2A9E8", Offset = "0xE2A9E8", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x60002F8")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xE2AA28", Offset = "0xE2AA28", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x60002FA")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xE2A9F0", Offset = "0xE2A9F0", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x60002F9")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xE2A80C", Offset = "0xE2A80C", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x60002F6")]
		private override void System.IDisposable.Dispose() { }

	}

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40002CA")]
	private float speed; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x40002CB")]
	private bool _opended; //Field offset: 0x24
	[FieldOffset(Offset = "0x25")]
	[Token(Token = "0x40002CC")]
	private bool _CanUse; //Field offset: 0x25

	[Address(RVA = "0xE2A7F4", Offset = "0xE2A7F4", Length = "0x18")]
	[Token(Token = "0x60002F4")]
	public BedsideTableBox() { }

	[Address(RVA = "0xE2A714", Offset = "0xE2A714", Length = "0xB8")]
	[IteratorStateMachine(typeof(<MoveFromTo>d__4))]
	[Token(Token = "0x60002F3")]
	private IEnumerator MoveFromTo(Transform objectToMove, Vector3 a, Vector3 b, float speed) { }

	[Address(RVA = "0xE2A4AC", Offset = "0xE2A4AC", Length = "0x268")]
	[Token(Token = "0x60002F2")]
	public override void Operate() { }

}

