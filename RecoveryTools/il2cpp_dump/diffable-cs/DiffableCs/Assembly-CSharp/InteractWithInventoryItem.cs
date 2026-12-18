//Type is in global namespace

[Token(Token = "0x2000085")]
public abstract class InteractWithInventoryItem : MonoBehaviour
{
	[CompilerGenerated]
	[Token(Token = "0x2000086")]
	private sealed class <FlashObject>d__22 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000264")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000265")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000266")]
		public InteractWithInventoryItem <>4__this; //Field offset: 0x20

		[Token(Token = "0x1700005D")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xE2645C", Offset = "0xE2645C", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000278")]
			private get { } //Length: 8
		}

		[Token(Token = "0x1700005E")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xE2649C", Offset = "0xE2649C", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x600027A")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xE26278", Offset = "0xE26278", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x6000275")]
		public <FlashObject>d__22(int <>1__state) { }

		[Address(RVA = "0xE262F4", Offset = "0xE262F4", Length = "0x168")]
		[Token(Token = "0x6000277")]
		private override bool MoveNext() { }

		[Address(RVA = "0xE2645C", Offset = "0xE2645C", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000278")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xE2649C", Offset = "0xE2649C", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x600027A")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xE26464", Offset = "0xE26464", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x6000279")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xE262F0", Offset = "0xE262F0", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x6000276")]
		private override void System.IDisposable.Dispose() { }

	}

	[Token(Token = "0x4000262")]
	public static float flashSpeed; //Field offset: 0x0
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000255")]
	private Renderer _renderer; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000256")]
	private Shader _mobileXShader; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000257")]
	private Color32 _realColor; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000258")]
	private Coroutine _flashCoroutine; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000259")]
	private bool _isQuitting; //Field offset: 0x40
	[FieldOffset(Offset = "0x41")]
	[Token(Token = "0x400025A")]
	private bool _isFlashing; //Field offset: 0x41
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x400025B")]
	public ItemData[] itemsToInteract; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x400025C")]
	public Boolean[] usedList; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x400025D")]
	public string messageHint; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x400025E")]
	public bool flashingIn; //Field offset: 0x60
	[FieldOffset(Offset = "0x64")]
	[Token(Token = "0x400025F")]
	public int redCol; //Field offset: 0x64
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000260")]
	public int greenCol; //Field offset: 0x68
	[FieldOffset(Offset = "0x6C")]
	[Token(Token = "0x4000261")]
	public int blueCol; //Field offset: 0x6C
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000263")]
	public bool notFlashing; //Field offset: 0x70

	[Address(RVA = "0xE262A0", Offset = "0xE262A0", Length = "0x50")]
	[Token(Token = "0x6000274")]
	private static InteractWithInventoryItem() { }

	[Address(RVA = "0xE23A28", Offset = "0xE23A28", Length = "0x10")]
	[Token(Token = "0x6000273")]
	protected InteractWithInventoryItem() { }

	[Address(RVA = "0xE26124", Offset = "0xE26124", Length = "0x60")]
	[IteratorStateMachine(typeof(<FlashObject>d__22))]
	[Token(Token = "0x6000272")]
	private IEnumerator FlashObject() { }

	[Address(RVA = "0xE26184", Offset = "0xE26184", Length = "0xF4")]
	[Token(Token = "0x6000271")]
	private void OffHighlightItem() { }

	[Address(RVA = "0xE25C58", Offset = "0xE25C58", Length = "0xC")]
	[Token(Token = "0x600026D")]
	private void OnApplicationQuit() { }

	[Address(RVA = "0xE25E54", Offset = "0xE25E54", Length = "0x20C")]
	[Token(Token = "0x600026F")]
	private void OnDisable() { }

	[Address(RVA = "0xE25C64", Offset = "0xE25C64", Length = "0x1F0")]
	[Token(Token = "0x600026E")]
	private void OnEnable() { }

	[Address(RVA = "0xE26060", Offset = "0xE26060", Length = "0xC4")]
	[Token(Token = "0x6000270")]
	private void OnHighlightItem(InteractWithInventoryItem item) { }

	[Token(Token = "0x600026B")]
	public abstract bool Operate(InventoryCell item) { }

	[Address(RVA = "0xE2354C", Offset = "0xE2354C", Length = "0x1AC")]
	[Token(Token = "0x600026C")]
	public override void Start() { }

}

