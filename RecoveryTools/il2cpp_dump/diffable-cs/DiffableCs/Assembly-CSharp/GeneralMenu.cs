//Type is in global namespace

[Token(Token = "0x20001F9")]
public class GeneralMenu : MonoBehaviour
{
	[CompilerGenerated]
	[Token(Token = "0x20001FA")]
	private sealed class <ShowWindow>d__6 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400080A")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400080B")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400080C")]
		public GameObject window; //Field offset: 0x20

		[Token(Token = "0x170001AB")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xE78698", Offset = "0xE78698", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000A80")]
			private get { } //Length: 8
		}

		[Token(Token = "0x170001AC")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xE786D8", Offset = "0xE786D8", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000A82")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xE78530", Offset = "0xE78530", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x6000A7D")]
		public <ShowWindow>d__6(int <>1__state) { }

		[Address(RVA = "0xE78564", Offset = "0xE78564", Length = "0x134")]
		[Token(Token = "0x6000A7F")]
		private override bool MoveNext() { }

		[Address(RVA = "0xE78698", Offset = "0xE78698", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000A80")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xE786D8", Offset = "0xE786D8", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000A82")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xE786A0", Offset = "0xE786A0", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x6000A81")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xE78560", Offset = "0xE78560", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x6000A7E")]
		private override void System.IDisposable.Dispose() { }

	}

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000808")]
	private bool _isQuitting; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000809")]
	public GameObject connectionError; //Field offset: 0x28

	[Address(RVA = "0xE78558", Offset = "0xE78558", Length = "0x8")]
	[Token(Token = "0x6000A7C")]
	public GeneralMenu() { }

	[Address(RVA = "0xE78230", Offset = "0xE78230", Length = "0xC")]
	[Token(Token = "0x6000A77")]
	private void OnApplicationQuit() { }

	[Address(RVA = "0xE784AC", Offset = "0xE784AC", Length = "0x24")]
	[Token(Token = "0x6000A7A")]
	private void OnConnectionError() { }

	[Address(RVA = "0xE78368", Offset = "0xE78368", Length = "0x144")]
	[Token(Token = "0x6000A79")]
	private void OnDisable() { }

	[Address(RVA = "0xE7823C", Offset = "0xE7823C", Length = "0x12C")]
	[Token(Token = "0x6000A78")]
	private void OnEnable() { }

	[Address(RVA = "0xE784D0", Offset = "0xE784D0", Length = "0x60")]
	[IteratorStateMachine(typeof(<ShowWindow>d__6))]
	[Token(Token = "0x6000A7B")]
	private IEnumerator ShowWindow(GameObject window) { }

}

