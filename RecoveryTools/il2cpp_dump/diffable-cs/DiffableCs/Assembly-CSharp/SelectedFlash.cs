//Type is in global namespace

[Token(Token = "0x2000228")]
public class SelectedFlash : MonoBehaviour
{
	[CompilerGenerated]
	[Token(Token = "0x2000229")]
	private sealed class <FlashObject>d__10 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40008FF")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000900")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000901")]
		public SelectedFlash <>4__this; //Field offset: 0x20

		[Token(Token = "0x170001D1")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xE839C8", Offset = "0xE839C8", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000B9E")]
			private get { } //Length: 8
		}

		[Token(Token = "0x170001D2")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xE83A08", Offset = "0xE83A08", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000BA0")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xE838A0", Offset = "0xE838A0", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x6000B9B")]
		public <FlashObject>d__10(int <>1__state) { }

		[Address(RVA = "0xE838DC", Offset = "0xE838DC", Length = "0xEC")]
		[Token(Token = "0x6000B9D")]
		private override bool MoveNext() { }

		[Address(RVA = "0xE839C8", Offset = "0xE839C8", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000B9E")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xE83A08", Offset = "0xE83A08", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000BA0")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xE839D0", Offset = "0xE839D0", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x6000B9F")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xE838D8", Offset = "0xE838D8", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x6000B9C")]
		private override void System.IDisposable.Dispose() { }

	}

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40008F7")]
	public GameObject selectedObject; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40008F8")]
	public int redCol; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x40008F9")]
	public int greenCol; //Field offset: 0x2C
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40008FA")]
	public int blueCol; //Field offset: 0x30
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x40008FB")]
	public bool lookingAtObject; //Field offset: 0x34
	[FieldOffset(Offset = "0x35")]
	[Token(Token = "0x40008FC")]
	public bool flashingIn; //Field offset: 0x35
	[FieldOffset(Offset = "0x36")]
	[Token(Token = "0x40008FD")]
	public bool startedFlashing; //Field offset: 0x36
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40008FE")]
	private Shader standardShader; //Field offset: 0x38

	[Address(RVA = "0xE838C8", Offset = "0xE838C8", Length = "0x10")]
	[Token(Token = "0x6000B9A")]
	public SelectedFlash() { }

	[Address(RVA = "0xE835F8", Offset = "0xE835F8", Length = "0x50")]
	[Token(Token = "0x6000B97")]
	private void Awake() { }

	[Address(RVA = "0xE83840", Offset = "0xE83840", Length = "0x60")]
	[IteratorStateMachine(typeof(<FlashObject>d__10))]
	[Token(Token = "0x6000B99")]
	private IEnumerator FlashObject() { }

	[Address(RVA = "0xE83648", Offset = "0xE83648", Length = "0x1F8")]
	[Token(Token = "0x6000B98")]
	private void Update() { }

}

