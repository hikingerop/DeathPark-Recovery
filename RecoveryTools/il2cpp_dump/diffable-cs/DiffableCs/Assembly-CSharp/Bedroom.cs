//Type is in global namespace

[Token(Token = "0x2000032")]
public class Bedroom : MonoBehaviour
{
	[CompilerGenerated]
	[Token(Token = "0x2000033")]
	private sealed class <>c
	{
		[Token(Token = "0x4000132")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x4000133")]
		public static Func<InventoryCell, Boolean> <>9__8_0; //Field offset: 0x8
		[Token(Token = "0x4000134")]
		public static Func<Boolean> <>9__9_0; //Field offset: 0x10
		[Token(Token = "0x4000135")]
		public static Func<InventoryCell, Boolean> <>9__9_1; //Field offset: 0x18
		[Token(Token = "0x4000136")]
		public static Func<InventoryCell, Boolean> <>9__9_2; //Field offset: 0x20

		[Address(RVA = "0xE15524", Offset = "0xE15524", Length = "0x5C")]
		[Token(Token = "0x60000CC")]
		private static <>c() { }

		[Address(RVA = "0xE15580", Offset = "0xE15580", Length = "0x8")]
		[Token(Token = "0x60000CD")]
		public <>c() { }

		[Address(RVA = "0xE15588", Offset = "0xE15588", Length = "0x8C")]
		[Token(Token = "0x60000CE")]
		internal bool <CutsceneStopped>b__8_0(InventoryCell x) { }

		[Address(RVA = "0xE15614", Offset = "0xE15614", Length = "0x60")]
		[Token(Token = "0x60000CF")]
		internal bool <ShowHints>b__9_0() { }

		[Address(RVA = "0xE15674", Offset = "0xE15674", Length = "0x54")]
		[Token(Token = "0x60000D0")]
		internal bool <ShowHints>b__9_1(InventoryCell x) { }

		[Address(RVA = "0xE156C8", Offset = "0xE156C8", Length = "0x54")]
		[Token(Token = "0x60000D1")]
		internal bool <ShowHints>b__9_2(InventoryCell x) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000034")]
	private sealed class <ShowHints>d__9 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000137")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000138")]
		private object <>2__current; //Field offset: 0x18

		[Token(Token = "0x17000020")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xE15DD0", Offset = "0xE15DD0", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x60000D5")]
			private get { } //Length: 8
		}

		[Token(Token = "0x17000021")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xE15E10", Offset = "0xE15E10", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x60000D7")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xE14D74", Offset = "0xE14D74", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x60000D2")]
		public <ShowHints>d__9(int <>1__state) { }

		[Address(RVA = "0xE15720", Offset = "0xE15720", Length = "0x6B0")]
		[Token(Token = "0x60000D4")]
		private override bool MoveNext() { }

		[Address(RVA = "0xE15DD0", Offset = "0xE15DD0", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x60000D5")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xE15E10", Offset = "0xE15E10", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x60000D7")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xE15DD8", Offset = "0xE15DD8", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x60000D6")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xE1571C", Offset = "0xE1571C", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x60000D3")]
		private override void System.IDisposable.Dispose() { }

	}

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400012B")]
	private bool _isQuitting; //Field offset: 0x20
	[FieldOffset(Offset = "0x21")]
	[Token(Token = "0x400012C")]
	private bool _isSkip; //Field offset: 0x21
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400012D")]
	public GameObject room; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400012E")]
	public GameObject barrier; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400012F")]
	public PlayableDirector wakeUp; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000130")]
	public PlayableDirector wakeUpAfterDead; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000131")]
	public Button skip; //Field offset: 0x48

	[Address(RVA = "0xE1551C", Offset = "0xE1551C", Length = "0x8")]
	[Token(Token = "0x60000CB")]
	public Bedroom() { }

	[Address(RVA = "0xE146D4", Offset = "0xE146D4", Length = "0x648")]
	[Token(Token = "0x60000C3")]
	private void CutsceneStopped(PlayableDirector obj) { }

	[Address(RVA = "0xE15168", Offset = "0xE15168", Length = "0x120")]
	[Token(Token = "0x60000C8")]
	private void OnActivate() { }

	[Address(RVA = "0xE14D9C", Offset = "0xE14D9C", Length = "0xC")]
	[Token(Token = "0x60000C5")]
	private void OnApplicationQuit() { }

	[Address(RVA = "0xE14F78", Offset = "0xE14F78", Length = "0x1F0")]
	[Token(Token = "0x60000C7")]
	private void OnDisable() { }

	[Address(RVA = "0xE14DA8", Offset = "0xE14DA8", Length = "0x1D0")]
	[Token(Token = "0x60000C6")]
	private void OnEnable() { }

	[Address(RVA = "0xE153A4", Offset = "0xE153A4", Length = "0x178")]
	[Token(Token = "0x60000CA")]
	private void OnSkipClick() { }

	[Address(RVA = "0xE15288", Offset = "0xE15288", Length = "0x11C")]
	[Token(Token = "0x60000C9")]
	private void OnWakeUpAfterDead() { }

	[Address(RVA = "0xE14D1C", Offset = "0xE14D1C", Length = "0x58")]
	[IteratorStateMachine(typeof(<ShowHints>d__9))]
	[Token(Token = "0x60000C4")]
	private IEnumerator ShowHints() { }

	[Address(RVA = "0xE14518", Offset = "0xE14518", Length = "0x1BC")]
	[Token(Token = "0x60000C2")]
	private void Start() { }

}

