namespace Shop;

[Token(Token = "0x20002AC")]
public class Ticket : MonoBehaviour
{
	[CompilerGenerated]
	[Token(Token = "0x20002AD")]
	private sealed class <TryGetPriceFromStore>d__17 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000B12")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000B13")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000B14")]
		public Ticket <>4__this; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000B15")]
		private string <priceShop>5__2; //Field offset: 0x28

		[Token(Token = "0x170002BA")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xE9CB58", Offset = "0xE9CB58", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000EB6")]
			private get { } //Length: 8
		}

		[Token(Token = "0x170002BB")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xE9CB98", Offset = "0xE9CB98", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000EB8")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xE9C9C8", Offset = "0xE9C9C8", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x6000EB3")]
		public <TryGetPriceFromStore>d__17(int <>1__state) { }

		[Address(RVA = "0xE9C9FC", Offset = "0xE9C9FC", Length = "0x15C")]
		[Token(Token = "0x6000EB5")]
		private override bool MoveNext() { }

		[Address(RVA = "0xE9CB58", Offset = "0xE9CB58", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000EB6")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xE9CB98", Offset = "0xE9CB98", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000EB8")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xE9CB60", Offset = "0xE9CB60", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x6000EB7")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xE9C9F8", Offset = "0xE9C9F8", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x6000EB4")]
		private override void System.IDisposable.Dispose() { }

	}

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000B0A")]
	private Image _image; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000B0B")]
	private bool _isQuitting; //Field offset: 0x28
	[FieldOffset(Offset = "0x29")]
	[Token(Token = "0x4000B0C")]
	private bool _priceIsExists; //Field offset: 0x29
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4000B0D")]
	public Product product; //Field offset: 0x2C
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000B0E")]
	public Sprite halfTicket; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000B0F")]
	public Button button; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000B10")]
	public Text price; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000B11")]
	public GameObject window; //Field offset: 0x48

	[Address(RVA = "0xE9C9F0", Offset = "0xE9C9F0", Length = "0x8")]
	[Token(Token = "0x6000EB2")]
	public Ticket() { }

	[Address(RVA = "0xE9C358", Offset = "0xE9C358", Length = "0xC8")]
	[Token(Token = "0x6000EA8")]
	private void Awake() { }

	[Address(RVA = "0xE9C840", Offset = "0xE9C840", Length = "0x128")]
	[Token(Token = "0x6000EB0")]
	private bool CheckBuyState() { }

	[Address(RVA = "0xE9C420", Offset = "0xE9C420", Length = "0xC")]
	[Token(Token = "0x6000EA9")]
	private void OnApplicationQuit() { }

	[Address(RVA = "0xE9C6E4", Offset = "0xE9C6E4", Length = "0xFC")]
	[Token(Token = "0x6000EAC")]
	private void OnClick() { }

	[Address(RVA = "0xE9C5E4", Offset = "0xE9C5E4", Length = "0x100")]
	[Token(Token = "0x6000EAB")]
	private void OnDisable() { }

	[Address(RVA = "0xE9C42C", Offset = "0xE9C42C", Length = "0xF4")]
	[Token(Token = "0x6000EAA")]
	private void OnEnable() { }

	[Address(RVA = "0xE9C83C", Offset = "0xE9C83C", Length = "0x4")]
	[Token(Token = "0x6000EAE")]
	private void OnPaidSettingChanged(Product obj) { }

	[Address(RVA = "0xE9C7E0", Offset = "0xE9C7E0", Length = "0x5C")]
	[Token(Token = "0x6000EAD")]
	public void SuccessPurchase() { }

	[Address(RVA = "0xE9C968", Offset = "0xE9C968", Length = "0x60")]
	[IteratorStateMachine(typeof(<TryGetPriceFromStore>d__17))]
	[Token(Token = "0x6000EB1")]
	private IEnumerator TryGetPriceFromStore() { }

	[Address(RVA = "0xE9C520", Offset = "0xE9C520", Length = "0xC4")]
	[Token(Token = "0x6000EAF")]
	private void UpdateState() { }

}

