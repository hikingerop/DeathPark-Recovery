//Type is in global namespace

[Token(Token = "0x20000BD")]
public class Lever : MonoBehaviour, IInteractiveItem, IInteractable
{
	[CompilerGenerated]
	[Token(Token = "0x20000BE")]
	private sealed class <TurnOffCoroutine>d__18 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000328")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000329")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400032A")]
		public Lever <>4__this; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400032B")]
		private float <elapsed>5__2; //Field offset: 0x28

		[Token(Token = "0x1700008B")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xE2F6DC", Offset = "0xE2F6DC", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x600038B")]
			private get { } //Length: 8
		}

		[Token(Token = "0x1700008C")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xE2F71C", Offset = "0xE2F71C", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x600038D")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xE2F4C8", Offset = "0xE2F4C8", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x6000388")]
		public <TurnOffCoroutine>d__18(int <>1__state) { }

		[Address(RVA = "0xE2F510", Offset = "0xE2F510", Length = "0x160")]
		[Token(Token = "0x600038A")]
		private override bool MoveNext() { }

		[Address(RVA = "0xE2F6DC", Offset = "0xE2F6DC", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x600038B")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xE2F71C", Offset = "0xE2F71C", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x600038D")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xE2F6E4", Offset = "0xE2F6E4", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x600038C")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xE2F50C", Offset = "0xE2F50C", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x6000389")]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	[Token(Token = "0x20000BF")]
	private sealed class <TurnOnCoroutine>d__15 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400032C")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400032D")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400032E")]
		public Lever <>4__this; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400032F")]
		private float <elapsed>5__2; //Field offset: 0x28

		[Token(Token = "0x1700008D")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xE2F890", Offset = "0xE2F890", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000391")]
			private get { } //Length: 8
		}

		[Token(Token = "0x1700008E")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xE2F8D0", Offset = "0xE2F8D0", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000393")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xE2F314", Offset = "0xE2F314", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x600038E")]
		public <TurnOnCoroutine>d__15(int <>1__state) { }

		[Address(RVA = "0xE2F728", Offset = "0xE2F728", Length = "0x168")]
		[Token(Token = "0x6000390")]
		private override bool MoveNext() { }

		[Address(RVA = "0xE2F890", Offset = "0xE2F890", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000391")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xE2F8D0", Offset = "0xE2F8D0", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000393")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xE2F898", Offset = "0xE2F898", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x6000392")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xE2F724", Offset = "0xE2F724", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x600038F")]
		private override void System.IDisposable.Dispose() { }

	}

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000320")]
	private Quaternion _offPosition; //Field offset: 0x20
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000321")]
	private Quaternion _onPosition; //Field offset: 0x30
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000322")]
	private float _duration; //Field offset: 0x40
	[FieldOffset(Offset = "0x44")]
	[Token(Token = "0x4000323")]
	private float _angle; //Field offset: 0x44
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000324")]
	private bool _canUse; //Field offset: 0x48
	[FieldOffset(Offset = "0x4C")]
	[Token(Token = "0x4000325")]
	public LeverType leverType; //Field offset: 0x4C
	[CompilerGenerated]
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000326")]
	private EventHandler<LeverEventArgs> TurnedOn; //Field offset: 0x50
	[CompilerGenerated]
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000327")]
	private EventHandler<LeverEventArgs> TurnedOff; //Field offset: 0x58

	[Token(Token = "0x14000003")]
	public event EventHandler<LeverEventArgs> TurnedOff
	{
		[Address(RVA = "0xE2EEC0", Offset = "0xE2EEC0", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x600037E")]
		 add { } //Length: 176
		[Address(RVA = "0xE2EF70", Offset = "0xE2EF70", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x600037F")]
		 remove { } //Length: 176
	}

	[Token(Token = "0x14000002")]
	public event EventHandler<LeverEventArgs> TurnedOn
	{
		[Address(RVA = "0xE2ED60", Offset = "0xE2ED60", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x600037C")]
		 add { } //Length: 176
		[Address(RVA = "0xE2EE10", Offset = "0xE2EE10", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x600037D")]
		 remove { } //Length: 176
	}

	[Address(RVA = "0xE2F4F0", Offset = "0xE2F4F0", Length = "0x1C")]
	[Token(Token = "0x6000387")]
	public Lever() { }

	[Address(RVA = "0xE2EEC0", Offset = "0xE2EEC0", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x600037E")]
	public void add_TurnedOff(EventHandler<LeverEventArgs> value) { }

	[Address(RVA = "0xE2ED60", Offset = "0xE2ED60", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x600037C")]
	public void add_TurnedOn(EventHandler<LeverEventArgs> value) { }

	[Address(RVA = "0xE2F020", Offset = "0xE2F020", Length = "0x168")]
	[Token(Token = "0x6000380")]
	private void Awake() { }

	[Address(RVA = "0xE2F188", Offset = "0xE2F188", Length = "0x88")]
	[Token(Token = "0x6000381")]
	public override void Operate() { }

	[Address(RVA = "0xE2EF70", Offset = "0xE2EF70", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x600037F")]
	public void remove_TurnedOff(EventHandler<LeverEventArgs> value) { }

	[Address(RVA = "0xE2EE10", Offset = "0xE2EE10", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x600037D")]
	public void remove_TurnedOn(EventHandler<LeverEventArgs> value) { }

	[Address(RVA = "0xE2F440", Offset = "0xE2F440", Length = "0x88")]
	[Token(Token = "0x6000385")]
	public void SetOnPosition() { }

	[Address(RVA = "0xE2F33C", Offset = "0xE2F33C", Length = "0xA4")]
	[Token(Token = "0x6000384")]
	public void TurnOff() { }

	[Address(RVA = "0xE2F3E0", Offset = "0xE2F3E0", Length = "0x60")]
	[IteratorStateMachine(typeof(<TurnOffCoroutine>d__18))]
	[Token(Token = "0x6000386")]
	private IEnumerator TurnOffCoroutine() { }

	[Address(RVA = "0xE2F210", Offset = "0xE2F210", Length = "0xA4")]
	[Token(Token = "0x6000382")]
	public void TurnOn() { }

	[Address(RVA = "0xE2F2B4", Offset = "0xE2F2B4", Length = "0x60")]
	[IteratorStateMachine(typeof(<TurnOnCoroutine>d__15))]
	[Token(Token = "0x6000383")]
	private IEnumerator TurnOnCoroutine() { }

}

