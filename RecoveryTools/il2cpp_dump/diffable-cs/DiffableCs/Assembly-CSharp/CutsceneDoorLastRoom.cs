//Type is in global namespace

[Token(Token = "0x20000AA")]
public class CutsceneDoorLastRoom : MonoBehaviour, IInteractiveItem, IInteractable, IDoorActions
{
	[CompilerGenerated]
	[Token(Token = "0x20000AB")]
	private sealed class <ShowRoom>d__11 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40002F2")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40002F3")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40002F4")]
		public CutsceneDoorLastRoom <>4__this; //Field offset: 0x20

		[Token(Token = "0x17000077")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xE2C1B4", Offset = "0xE2C1B4", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000324")]
			private get { } //Length: 8
		}

		[Token(Token = "0x17000078")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xE2C1F4", Offset = "0xE2C1F4", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000326")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xE2C074", Offset = "0xE2C074", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x6000321")]
		public <ShowRoom>d__11(int <>1__state) { }

		[Address(RVA = "0xE2C0A8", Offset = "0xE2C0A8", Length = "0x10C")]
		[Token(Token = "0x6000323")]
		private override bool MoveNext() { }

		[Address(RVA = "0xE2C1B4", Offset = "0xE2C1B4", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000324")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xE2C1F4", Offset = "0xE2C1F4", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000326")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xE2C1BC", Offset = "0xE2C1BC", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x6000325")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xE2C0A4", Offset = "0xE2C0A4", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x6000322")]
		private override void System.IDisposable.Dispose() { }

	}

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40002EB")]
	private PlayableDirector _director; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40002EC")]
	public bool Locked; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40002ED")]
	public GameObject timeline; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40002EE")]
	public Camera cutCamera; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40002EF")]
	private GameObject _roomLast; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40002F0")]
	private GameObject _lastDoor; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40002F1")]
	public GameObject lastScene; //Field offset: 0x50

	[Address(RVA = "0xE2C09C", Offset = "0xE2C09C", Length = "0x8")]
	[Token(Token = "0x6000320")]
	public CutsceneDoorLastRoom() { }

	[Address(RVA = "0xE2BF98", Offset = "0xE2BF98", Length = "0xD4")]
	[Token(Token = "0x600031D")]
	private void CutsceneStopped(PlayableDirector obj) { }

	[Address(RVA = "0xE2BDA8", Offset = "0xE2BDA8", Length = "0x190")]
	[Token(Token = "0x600031C")]
	public override void Operate() { }

	[Address(RVA = "0xE2BF38", Offset = "0xE2BF38", Length = "0x60")]
	[IteratorStateMachine(typeof(<ShowRoom>d__11))]
	[Token(Token = "0x600031F")]
	private IEnumerator ShowRoom() { }

	[Address(RVA = "0xE2BC68", Offset = "0xE2BC68", Length = "0x140")]
	[Token(Token = "0x600031B")]
	private void Start() { }

	[Address(RVA = "0xE2C06C", Offset = "0xE2C06C", Length = "0x8")]
	[Token(Token = "0x600031E")]
	public override void Unlock() { }

}

