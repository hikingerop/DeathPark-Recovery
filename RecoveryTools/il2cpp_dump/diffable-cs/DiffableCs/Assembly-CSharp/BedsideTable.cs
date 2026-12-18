//Type is in global namespace

[Token(Token = "0x2000077")]
public class BedsideTable : InteractWithInventoryItem
{
	[CompilerGenerated]
	[Token(Token = "0x2000078")]
	private sealed class <LoadEndScene>d__6 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000235")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000236")]
		private object <>2__current; //Field offset: 0x18

		[Token(Token = "0x17000057")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xE23F4C", Offset = "0xE23F4C", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000235")]
			private get { } //Length: 8
		}

		[Token(Token = "0x17000058")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xE23F8C", Offset = "0xE23F8C", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000237")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xE239A0", Offset = "0xE239A0", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x6000232")]
		public <LoadEndScene>d__6(int <>1__state) { }

		[Address(RVA = "0xE23A3C", Offset = "0xE23A3C", Length = "0x510")]
		[Token(Token = "0x6000234")]
		private override bool MoveNext() { }

		[Address(RVA = "0xE23F4C", Offset = "0xE23F4C", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000235")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xE23F8C", Offset = "0xE23F8C", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000237")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xE23F54", Offset = "0xE23F54", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x6000236")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xE23A38", Offset = "0xE23A38", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x6000233")]
		private override void System.IDisposable.Dispose() { }

	}

	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000232")]
	public GameObject objectToShow; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4000233")]
	public PlayableDirector _director; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x4000234")]
	public Skybox skybox; //Field offset: 0x88

	[Address(RVA = "0xE239C8", Offset = "0xE239C8", Length = "0x60")]
	[Token(Token = "0x6000231")]
	public BedsideTable() { }

	[Address(RVA = "0xE2389C", Offset = "0xE2389C", Length = "0x104")]
	[Token(Token = "0x600022F")]
	private void CutsceneStopped(PlayableDirector obj) { }

	[Address(RVA = "0xE23844", Offset = "0xE23844", Length = "0x58")]
	[IteratorStateMachine(typeof(<LoadEndScene>d__6))]
	[Token(Token = "0x6000230")]
	private IEnumerator LoadEndScene() { }

	[Address(RVA = "0xE236F8", Offset = "0xE236F8", Length = "0x14C")]
	[Token(Token = "0x600022E")]
	public virtual bool Operate(InventoryCell item) { }

	[Address(RVA = "0xE234B4", Offset = "0xE234B4", Length = "0x98")]
	[Token(Token = "0x600022D")]
	public virtual void Start() { }

}

