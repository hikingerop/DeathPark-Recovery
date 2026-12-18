//Type is in global namespace

[Token(Token = "0x2000160")]
public class HintButton : MonoBehaviour
{
	[CompilerGenerated]
	[Token(Token = "0x2000161")]
	private sealed class <Fill>d__10 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40005D4")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40005D5")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40005D6")]
		public HintButton <>4__this; //Field offset: 0x20

		[Token(Token = "0x17000127")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xE4979C", Offset = "0xE4979C", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x60006AF")]
			private get { } //Length: 8
		}

		[Token(Token = "0x17000128")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xE497DC", Offset = "0xE497DC", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x60006B1")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xE496B0", Offset = "0xE496B0", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x60006AC")]
		public <Fill>d__10(int <>1__state) { }

		[Address(RVA = "0xE496EC", Offset = "0xE496EC", Length = "0xB0")]
		[Token(Token = "0x60006AE")]
		private override bool MoveNext() { }

		[Address(RVA = "0xE4979C", Offset = "0xE4979C", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x60006AF")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xE497DC", Offset = "0xE497DC", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x60006B1")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xE497A4", Offset = "0xE497A4", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x60006B0")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xE496E8", Offset = "0xE496E8", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x60006AD")]
		private override void System.IDisposable.Dispose() { }

	}

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40005CE")]
	private Button _button; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40005CF")]
	private Image _image; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40005D0")]
	private bool _isActive; //Field offset: 0x30
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x40005D1")]
	private float _counter; //Field offset: 0x34
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40005D2")]
	public float time; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40005D3")]
	public Image background; //Field offset: 0x40

	[Address(RVA = "0xE496D8", Offset = "0xE496D8", Length = "0x10")]
	[Token(Token = "0x60006AB")]
	public HintButton() { }

	[Address(RVA = "0xE48494", Offset = "0xE48494", Length = "0xF0")]
	[Token(Token = "0x60006A9")]
	public void DisableHint() { }

	[Address(RVA = "0xE49498", Offset = "0xE49498", Length = "0x60")]
	[IteratorStateMachine(typeof(<Fill>d__10))]
	[Token(Token = "0x60006AA")]
	private IEnumerator Fill() { }

	[Address(RVA = "0xE494F8", Offset = "0xE494F8", Length = "0x1B8")]
	[Token(Token = "0x60006A8")]
	private void OnClick() { }

	[Address(RVA = "0xE49468", Offset = "0xE49468", Length = "0x30")]
	[Token(Token = "0x60006A7")]
	private void OnEnable() { }

	[Address(RVA = "0xE49318", Offset = "0xE49318", Length = "0x150")]
	[Token(Token = "0x60006A6")]
	private void Start() { }

}

