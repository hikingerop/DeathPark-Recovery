//Type is in global namespace

[Token(Token = "0x2000182")]
public class Message : MonoBehaviour
{
	[CompilerGenerated]
	[Token(Token = "0x2000183")]
	private sealed class <ShowBigMessage>d__13 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000658")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000659")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400065A")]
		public MessageInfo messageInfo; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400065B")]
		public Message <>4__this; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x400065C")]
		private String[] <>7__wrap1; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x400065D")]
		private int <>7__wrap2; //Field offset: 0x38

		[Token(Token = "0x1700013B")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xE53D10", Offset = "0xE53D10", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000764")]
			private get { } //Length: 8
		}

		[Token(Token = "0x1700013C")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xE53D50", Offset = "0xE53D50", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000766")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xE53B38", Offset = "0xE53B38", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x6000761")]
		public <ShowBigMessage>d__13(int <>1__state) { }

		[Address(RVA = "0xE53B6C", Offset = "0xE53B6C", Length = "0x1A4")]
		[Token(Token = "0x6000763")]
		private override bool MoveNext() { }

		[Address(RVA = "0xE53D10", Offset = "0xE53D10", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000764")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xE53D50", Offset = "0xE53D50", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000766")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xE53D18", Offset = "0xE53D18", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x6000765")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xE53B68", Offset = "0xE53B68", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x6000762")]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000184")]
	private sealed class <WaitIfNeed>d__12 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400065E")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400065F")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000660")]
		public Message <>4__this; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000661")]
		public MessageInfo messageInfo; //Field offset: 0x28

		[Token(Token = "0x1700013D")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xE53DC4", Offset = "0xE53DC4", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x600076A")]
			private get { } //Length: 8
		}

		[Token(Token = "0x1700013E")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xE53E04", Offset = "0xE53E04", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x600076C")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xE53AA4", Offset = "0xE53AA4", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x6000767")]
		public <WaitIfNeed>d__12(int <>1__state) { }

		[Address(RVA = "0xE53D5C", Offset = "0xE53D5C", Length = "0x68")]
		[Token(Token = "0x6000769")]
		private override bool MoveNext() { }

		[Address(RVA = "0xE53DC4", Offset = "0xE53DC4", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x600076A")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xE53E04", Offset = "0xE53E04", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x600076C")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xE53DCC", Offset = "0xE53DCC", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x600076B")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xE53D58", Offset = "0xE53D58", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x6000768")]
		private override void System.IDisposable.Dispose() { }

	}

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000655")]
	private bool _isQuitting; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000656")]
	private Text _text; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000657")]
	private bool _canUse; //Field offset: 0x30

	[Address(RVA = "0xE53B60", Offset = "0xE53B60", Length = "0x8")]
	[Token(Token = "0x6000760")]
	public Message() { }

	[Address(RVA = "0xE5393C", Offset = "0xE5393C", Length = "0xC")]
	[Token(Token = "0x600075A")]
	private void AfterDuration() { }

	[Address(RVA = "0xE530FC", Offset = "0xE530FC", Length = "0x68")]
	[Token(Token = "0x6000755")]
	private void Awake() { }

	[Address(RVA = "0xE53948", Offset = "0xE53948", Length = "0x60")]
	[Token(Token = "0x600075C")]
	private void HideMessage() { }

	[Address(RVA = "0xE53164", Offset = "0xE53164", Length = "0xC")]
	[Token(Token = "0x6000756")]
	private void OnApplicationQuit() { }

	[Address(RVA = "0xE534B4", Offset = "0xE534B4", Length = "0x3A8")]
	[Token(Token = "0x6000758")]
	private void OnDisable() { }

	[Address(RVA = "0xE53170", Offset = "0xE53170", Length = "0x344")]
	[Token(Token = "0x6000757")]
	private void OnEnable() { }

	[Address(RVA = "0xE53ACC", Offset = "0xE53ACC", Length = "0x6C")]
	[IteratorStateMachine(typeof(<ShowBigMessage>d__13))]
	[Token(Token = "0x600075F")]
	private IEnumerator ShowBigMessage(MessageInfo messageInfo) { }

	[Address(RVA = "0xE53A18", Offset = "0xE53A18", Length = "0x20")]
	[Token(Token = "0x600075D")]
	private void ShowBigMessageWithDuration(MessageInfo messageInfo) { }

	[Address(RVA = "0xE539A8", Offset = "0xE539A8", Length = "0x70")]
	[Token(Token = "0x600075B")]
	private void ShowMessage(string message) { }

	[Address(RVA = "0xE5385C", Offset = "0xE5385C", Length = "0xE0")]
	[Token(Token = "0x6000759")]
	private void ShowMessageWithDuration(MessageInfo messageInfo) { }

	[Address(RVA = "0xE53A38", Offset = "0xE53A38", Length = "0x6C")]
	[IteratorStateMachine(typeof(<WaitIfNeed>d__12))]
	[Token(Token = "0x600075E")]
	private IEnumerator WaitIfNeed(MessageInfo messageInfo) { }

}

