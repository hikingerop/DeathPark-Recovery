//Type is in global namespace

[Token(Token = "0x200020D")]
public class ShopMenu : MonoBehaviour
{
	[CompilerGenerated]
	[Token(Token = "0x200020E")]
	private sealed class <>c__DisplayClass13_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400089A")]
		public Product product; //Field offset: 0x10

		[Address(RVA = "0xE80620", Offset = "0xE80620", Length = "0x8")]
		[Token(Token = "0x6000B27")]
		public <>c__DisplayClass13_0() { }

		[Address(RVA = "0xE80700", Offset = "0xE80700", Length = "0x20")]
		[Token(Token = "0x6000B28")]
		internal bool <OnPurchaseNonConsumable>b__0(Ticket x) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200020F")]
	private sealed class <ShowWindow>d__15 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400089B")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400089C")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400089D")]
		public GameObject window; //Field offset: 0x20

		[Token(Token = "0x170001BE")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xE80858", Offset = "0xE80858", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000B2C")]
			private get { } //Length: 8
		}

		[Token(Token = "0x170001BF")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xE80898", Offset = "0xE80898", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000B2E")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xE806D0", Offset = "0xE806D0", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x6000B29")]
		public <ShowWindow>d__15(int <>1__state) { }

		[Address(RVA = "0xE80724", Offset = "0xE80724", Length = "0x134")]
		[Token(Token = "0x6000B2B")]
		private override bool MoveNext() { }

		[Address(RVA = "0xE80858", Offset = "0xE80858", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000B2C")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xE80898", Offset = "0xE80898", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000B2E")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xE80860", Offset = "0xE80860", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x6000B2D")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xE80720", Offset = "0xE80720", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x6000B2A")]
		private override void System.IDisposable.Dispose() { }

	}

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000893")]
	private bool _isQuitting; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000894")]
	public Button back; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000895")]
	public Button restorePurchases; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000896")]
	public GameObject prevMenu; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000897")]
	public GameObject successWindow; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000898")]
	public GameObject errorWindow; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000899")]
	public List<Ticket> tickets; //Field offset: 0x50

	[Address(RVA = "0xE806F8", Offset = "0xE806F8", Length = "0x8")]
	[Token(Token = "0x6000B26")]
	public ShopMenu() { }

	[Address(RVA = "0xE8027C", Offset = "0xE8027C", Length = "0xC")]
	[Token(Token = "0x6000B20")]
	private void OnApplicationQuit() { }

	[Address(RVA = "0xE801E8", Offset = "0xE801E8", Length = "0x3C")]
	[Token(Token = "0x6000B1E")]
	private void OnBackClick() { }

	[Address(RVA = "0xE803A0", Offset = "0xE803A0", Length = "0x130")]
	[Token(Token = "0x6000B22")]
	private void OnDisable() { }

	[Address(RVA = "0xE80288", Offset = "0xE80288", Length = "0x118")]
	[Token(Token = "0x6000B21")]
	private void OnEnable() { }

	[Address(RVA = "0xE80688", Offset = "0xE80688", Length = "0x48")]
	[Token(Token = "0x6000B24")]
	private void OnPurchaseFailed() { }

	[Address(RVA = "0xE804D0", Offset = "0xE804D0", Length = "0x150")]
	[Token(Token = "0x6000B23")]
	private void OnPurchaseNonConsumable(Product product) { }

	[Address(RVA = "0xE80224", Offset = "0xE80224", Length = "0x58")]
	[Token(Token = "0x6000B1F")]
	private void OnRestorePurchasesClick() { }

	[Address(RVA = "0xE80628", Offset = "0xE80628", Length = "0x60")]
	[IteratorStateMachine(typeof(<ShowWindow>d__15))]
	[Token(Token = "0x6000B25")]
	private IEnumerator ShowWindow(GameObject window) { }

	[Address(RVA = "0xE80138", Offset = "0xE80138", Length = "0xB0")]
	[Token(Token = "0x6000B1D")]
	private void Start() { }

}

