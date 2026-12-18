//Type is in global namespace

[Token(Token = "0x20000A4")]
public class CodeLock : MonoBehaviour, IInteractiveItem, IInteractable
{
	[CompilerGenerated]
	[Token(Token = "0x20000A5")]
	private sealed class <OpenDoorWithDuration>d__7 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40002DB")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40002DC")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40002DD")]
		public CodeLock <>4__this; //Field offset: 0x20

		[Token(Token = "0x17000071")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xE2B170", Offset = "0xE2B170", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000303")]
			private get { } //Length: 8
		}

		[Token(Token = "0x17000072")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xE2B1B0", Offset = "0xE2B1B0", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000305")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xE2AF78", Offset = "0xE2AF78", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x6000300")]
		public <OpenDoorWithDuration>d__7(int <>1__state) { }

		[Address(RVA = "0xE2B060", Offset = "0xE2B060", Length = "0x110")]
		[Token(Token = "0x6000302")]
		private override bool MoveNext() { }

		[Address(RVA = "0xE2B170", Offset = "0xE2B170", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000303")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xE2B1B0", Offset = "0xE2B1B0", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000305")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xE2B178", Offset = "0xE2B178", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x6000304")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xE2B05C", Offset = "0xE2B05C", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x6000301")]
		private override void System.IDisposable.Dispose() { }

	}

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40002D6")]
	private BoxCollider _boxCollider; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40002D7")]
	private Material _buttonMaterial; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40002D8")]
	public ChangeLevelDoor door; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40002D9")]
	public GameObject signalLamp; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40002DA")]
	public string messageHint; //Field offset: 0x40

	[Address(RVA = "0xE2B054", Offset = "0xE2B054", Length = "0x8")]
	[Token(Token = "0x60002FF")]
	public CodeLock() { }

	[Address(RVA = "0xE2AB64", Offset = "0xE2AB64", Length = "0x3C")]
	[Token(Token = "0x60002FE")]
	private void OpenDoor() { }

	[Address(RVA = "0xE2AF18", Offset = "0xE2AF18", Length = "0x60")]
	[IteratorStateMachine(typeof(<OpenDoorWithDuration>d__7))]
	[Token(Token = "0x60002FD")]
	private IEnumerator OpenDoorWithDuration() { }

	[Address(RVA = "0xE2ABA0", Offset = "0xE2ABA0", Length = "0x378")]
	[Token(Token = "0x60002FC")]
	public override void Operate() { }

	[Address(RVA = "0xE2AA30", Offset = "0xE2AA30", Length = "0x134")]
	[Token(Token = "0x60002FB")]
	private void Start() { }

}

