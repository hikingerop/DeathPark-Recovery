//Type is in global namespace

[Token(Token = "0x20000D2")]
public class ValveRotate : MonoBehaviour, IInteractiveItem, IInteractable
{
	[CompilerGenerated]
	[Token(Token = "0x20000D3")]
	private sealed class <Rotate>d__4 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400038E")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400038F")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000390")]
		public ValveRotate <>4__this; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000391")]
		private float <duration>5__2; //Field offset: 0x28
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000392")]
		private float <t>5__3; //Field offset: 0x2C
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000393")]
		private Quaternion <rightTurn>5__4; //Field offset: 0x30

		[Token(Token = "0x1700009E")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xE327C0", Offset = "0xE327C0", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x60003ED")]
			private get { } //Length: 8
		}

		[Token(Token = "0x1700009F")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xE32800", Offset = "0xE32800", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x60003EF")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xE32628", Offset = "0xE32628", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x60003EA")]
		public <Rotate>d__4(int <>1__state) { }

		[Address(RVA = "0xE3265C", Offset = "0xE3265C", Length = "0x164")]
		[Token(Token = "0x60003EC")]
		private override bool MoveNext() { }

		[Address(RVA = "0xE327C0", Offset = "0xE327C0", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x60003ED")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xE32800", Offset = "0xE32800", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x60003EF")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xE327C8", Offset = "0xE327C8", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x60003EE")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xE32658", Offset = "0xE32658", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x60003EB")]
		private override void System.IDisposable.Dispose() { }

	}

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400038C")]
	private BoxCollider _boxCollider; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400038D")]
	public GameObject fog; //Field offset: 0x28

	[Address(RVA = "0xE32650", Offset = "0xE32650", Length = "0x8")]
	[Token(Token = "0x60003E9")]
	public ValveRotate() { }

	[Address(RVA = "0xE32454", Offset = "0xE32454", Length = "0x174")]
	[Token(Token = "0x60003E6")]
	public override void Operate() { }

	[Address(RVA = "0xE325C8", Offset = "0xE325C8", Length = "0x60")]
	[IteratorStateMachine(typeof(<Rotate>d__4))]
	[Token(Token = "0x60003E7")]
	private IEnumerator Rotate() { }

	[Address(RVA = "0xE322F0", Offset = "0xE322F0", Length = "0xF4")]
	[Token(Token = "0x60003E5")]
	private void Start() { }

	[Address(RVA = "0xE323E4", Offset = "0xE323E4", Length = "0x70")]
	[Token(Token = "0x60003E8")]
	private void TurnedOffFog() { }

}

