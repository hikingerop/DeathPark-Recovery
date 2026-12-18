//Type is in global namespace

[Token(Token = "0x20000C6")]
public class RotateBox : MonoBehaviour, IInteractiveItem, IInteractable
{
	[CompilerGenerated]
	[Token(Token = "0x20000C7")]
	private sealed class <Rotate>d__4 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000347")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000348")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000349")]
		public RotateBox <>4__this; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400034A")]
		public Vector3 axis; //Field offset: 0x28
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x400034B")]
		public float angle; //Field offset: 0x34
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x400034C")]
		private Quaternion <from>5__2; //Field offset: 0x38
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x400034D")]
		private Quaternion <to>5__3; //Field offset: 0x48
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x400034E")]
		private float <elapsed>5__4; //Field offset: 0x58

		[Token(Token = "0x17000093")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xE30850", Offset = "0xE30850", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x60003B1")]
			private get { } //Length: 8
		}

		[Token(Token = "0x17000094")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xE30890", Offset = "0xE30890", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x60003B3")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xE305DC", Offset = "0xE305DC", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x60003AE")]
		public <Rotate>d__4(int <>1__state) { }

		[Address(RVA = "0xE30620", Offset = "0xE30620", Length = "0x230")]
		[Token(Token = "0x60003B0")]
		private override bool MoveNext() { }

		[Address(RVA = "0xE30850", Offset = "0xE30850", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x60003B1")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xE30890", Offset = "0xE30890", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x60003B3")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xE30858", Offset = "0xE30858", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x60003B2")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xE3061C", Offset = "0xE3061C", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x60003AF")]
		private override void System.IDisposable.Dispose() { }

	}

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000344")]
	public float speed; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000345")]
	private bool _opended; //Field offset: 0x24
	[FieldOffset(Offset = "0x25")]
	[Token(Token = "0x4000346")]
	private bool _CanUse; //Field offset: 0x25

	[Address(RVA = "0xE30604", Offset = "0xE30604", Length = "0x18")]
	[Token(Token = "0x60003AD")]
	public RotateBox() { }

	[Address(RVA = "0xE303DC", Offset = "0xE303DC", Length = "0x178")]
	[Token(Token = "0x60003AB")]
	public override void Operate() { }

	[Address(RVA = "0xE30554", Offset = "0xE30554", Length = "0x88")]
	[IteratorStateMachine(typeof(<Rotate>d__4))]
	[Token(Token = "0x60003AC")]
	private IEnumerator Rotate(Vector3 axis, float angle) { }

}

