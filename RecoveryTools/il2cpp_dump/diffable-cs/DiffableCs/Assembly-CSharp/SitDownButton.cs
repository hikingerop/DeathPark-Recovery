//Type is in global namespace

[Token(Token = "0x2000167")]
public class SitDownButton : MonoBehaviour
{
	[CompilerGenerated]
	[Token(Token = "0x2000168")]
	private sealed class <BlockButton>d__5 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40005E0")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40005E1")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40005E2")]
		public SitDownButton <>4__this; //Field offset: 0x20

		[Token(Token = "0x1700012A")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xE4A7C8", Offset = "0xE4A7C8", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x60006CA")]
			private get { } //Length: 8
		}

		[Token(Token = "0x1700012B")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xE4A808", Offset = "0xE4A808", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x60006CC")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xE4A6C8", Offset = "0xE4A6C8", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x60006C7")]
		public <BlockButton>d__5(int <>1__state) { }

		[Address(RVA = "0xE4A6FC", Offset = "0xE4A6FC", Length = "0xCC")]
		[Token(Token = "0x60006C9")]
		private override bool MoveNext() { }

		[Address(RVA = "0xE4A7C8", Offset = "0xE4A7C8", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x60006CA")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xE4A808", Offset = "0xE4A808", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x60006CC")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xE4A7D0", Offset = "0xE4A7D0", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x60006CB")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xE4A6F8", Offset = "0xE4A6F8", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x60006C8")]
		private override void System.IDisposable.Dispose() { }

	}

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40005DF")]
	private Button _button; //Field offset: 0x20

	[Token(Token = "0x17000129")]
	private Player Player
	{
		[Address(RVA = "0xE4A2AC", Offset = "0xE4A2AC", Length = "0x58")]
		[Token(Token = "0x60006C1")]
		private get { } //Length: 88
	}

	[Address(RVA = "0xE4A6F0", Offset = "0xE4A6F0", Length = "0x8")]
	[Token(Token = "0x60006C6")]
	public SitDownButton() { }

	[Address(RVA = "0xE4A668", Offset = "0xE4A668", Length = "0x60")]
	[IteratorStateMachine(typeof(<BlockButton>d__5))]
	[Token(Token = "0x60006C4")]
	private IEnumerator BlockButton() { }

	[Address(RVA = "0xE4A2AC", Offset = "0xE4A2AC", Length = "0x58")]
	[Token(Token = "0x60006C1")]
	private Player get_Player() { }

	[Address(RVA = "0xE4A3D0", Offset = "0xE4A3D0", Length = "0x298")]
	[Token(Token = "0x60006C3")]
	private void OnClick() { }

	[Address(RVA = "0xE483A4", Offset = "0xE483A4", Length = "0xDC")]
	[Token(Token = "0x60006C5")]
	public void SetDirectionButton() { }

	[Address(RVA = "0xE4A304", Offset = "0xE4A304", Length = "0xCC")]
	[Token(Token = "0x60006C2")]
	private void Start() { }

}

