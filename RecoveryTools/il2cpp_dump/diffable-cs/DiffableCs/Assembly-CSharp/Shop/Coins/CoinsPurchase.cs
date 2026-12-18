namespace Shop.Coins;

[Token(Token = "0x20002B8")]
public class CoinsPurchase : MonoBehaviour
{
	[CompilerGenerated]
	[Token(Token = "0x20002B9")]
	private sealed class <TryGetPriceFromStore>d__11 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000B48")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000B49")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000B4A")]
		public CoinsPurchase <>4__this; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000B4B")]
		private string <price>5__2; //Field offset: 0x28

		[Token(Token = "0x170002C2")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xEA0124", Offset = "0xEA0124", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000F02")]
			private get { } //Length: 8
		}

		[Token(Token = "0x170002C3")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xEA0164", Offset = "0xEA0164", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000F04")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xE9FF94", Offset = "0xE9FF94", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x6000EFF")]
		public <TryGetPriceFromStore>d__11(int <>1__state) { }

		[Address(RVA = "0xE9FFC8", Offset = "0xE9FFC8", Length = "0x15C")]
		[Token(Token = "0x6000F01")]
		private override bool MoveNext() { }

		[Address(RVA = "0xEA0124", Offset = "0xEA0124", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000F02")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xEA0164", Offset = "0xEA0164", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000F04")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xEA012C", Offset = "0xEA012C", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x6000F03")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xE9FFC4", Offset = "0xE9FFC4", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x6000F00")]
		private override void System.IDisposable.Dispose() { }

	}

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000B42")]
	private bool _isQuitting; //Field offset: 0x20
	[FieldOffset(Offset = "0x21")]
	[Token(Token = "0x4000B43")]
	private bool _priceIsExists; //Field offset: 0x21
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000B44")]
	private Text _price; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000B45")]
	private Coroutine _getPrice; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000B46")]
	public Product productType; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000B47")]
	public Button buyButton; //Field offset: 0x40

	[Address(RVA = "0xE9FFBC", Offset = "0xE9FFBC", Length = "0x8")]
	[Token(Token = "0x6000EFE")]
	public CoinsPurchase() { }

	[Address(RVA = "0xE9FE30", Offset = "0xE9FE30", Length = "0xC")]
	[Token(Token = "0x6000EFA")]
	private void OnApplicationQuit() { }

	[Address(RVA = "0xE9FDD0", Offset = "0xE9FDD0", Length = "0x60")]
	[Token(Token = "0x6000EF9")]
	private void OnBuyButtonClick() { }

	[Address(RVA = "0xE9FF78", Offset = "0xE9FF78", Length = "0x1C")]
	[Token(Token = "0x6000EFC")]
	private void OnDisable() { }

	[Address(RVA = "0xE9FE3C", Offset = "0xE9FE3C", Length = "0xDC")]
	[Token(Token = "0x6000EFB")]
	private void OnEnable() { }

	[Address(RVA = "0xE9FD40", Offset = "0xE9FD40", Length = "0x90")]
	[Token(Token = "0x6000EF8")]
	private void Start() { }

	[Address(RVA = "0xE9FF18", Offset = "0xE9FF18", Length = "0x60")]
	[IteratorStateMachine(typeof(<TryGetPriceFromStore>d__11))]
	[Token(Token = "0x6000EFD")]
	private IEnumerator TryGetPriceFromStore() { }

}

