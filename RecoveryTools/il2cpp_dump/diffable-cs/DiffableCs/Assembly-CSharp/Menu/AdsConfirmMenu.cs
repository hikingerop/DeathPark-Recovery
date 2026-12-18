namespace Menu;

[Token(Token = "0x20002C5")]
public class AdsConfirmMenu : MonoBehaviour
{
	[CompilerGenerated]
	[Token(Token = "0x20002C6")]
	private sealed class <ShowWindow>d__11 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000B8C")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000B8D")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000B8E")]
		public GameObject window; //Field offset: 0x20

		[Token(Token = "0x170002D2")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xEA3A3C", Offset = "0xEA3A3C", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000F4D")]
			private get { } //Length: 8
		}

		[Token(Token = "0x170002D3")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xEA3A7C", Offset = "0xEA3A7C", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000F4F")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xEA3854", Offset = "0xEA3854", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x6000F4A")]
		public <ShowWindow>d__11(int <>1__state) { }

		[Address(RVA = "0xEA3908", Offset = "0xEA3908", Length = "0x134")]
		[Token(Token = "0x6000F4C")]
		private override bool MoveNext() { }

		[Address(RVA = "0xEA3A3C", Offset = "0xEA3A3C", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000F4D")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xEA3A7C", Offset = "0xEA3A7C", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000F4F")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xEA3A44", Offset = "0xEA3A44", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x6000F4E")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xEA3904", Offset = "0xEA3904", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x6000F4B")]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	[Token(Token = "0x20002C7")]
	private sealed class <TryGetPriceFromStore>d__10 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000B8F")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000B90")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000B91")]
		public AdsConfirmMenu <>4__this; //Field offset: 0x20

		[Token(Token = "0x170002D4")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xEA3C04", Offset = "0xEA3C04", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000F53")]
			private get { } //Length: 8
		}

		[Token(Token = "0x170002D5")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xEA3C44", Offset = "0xEA3C44", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000F55")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xEA382C", Offset = "0xEA382C", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x6000F50")]
		public <TryGetPriceFromStore>d__10(int <>1__state) { }

		[Address(RVA = "0xEA3A88", Offset = "0xEA3A88", Length = "0x17C")]
		[Token(Token = "0x6000F52")]
		private override bool MoveNext() { }

		[Address(RVA = "0xEA3C04", Offset = "0xEA3C04", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000F53")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xEA3C44", Offset = "0xEA3C44", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000F55")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xEA3C0C", Offset = "0xEA3C0C", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x6000F54")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xEA3A84", Offset = "0xEA3A84", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x6000F51")]
		private override void System.IDisposable.Dispose() { }

	}

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000B87")]
	public Button buttonYes; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000B88")]
	public Button buttonNo; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000B89")]
	public Text priceText; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000B8A")]
	public GameObject successWindow; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000B8B")]
	public GameObject errorWindow; //Field offset: 0x40

	[Address(RVA = "0xEA38FC", Offset = "0xEA38FC", Length = "0x8")]
	[Token(Token = "0x6000F49")]
	public AdsConfirmMenu() { }

	[Address(RVA = "0xEA38D8", Offset = "0xEA38D8", Length = "0x24")]
	[Token(Token = "0x6000F48")]
	private void Close() { }

	[Address(RVA = "0xEA352C", Offset = "0xEA352C", Length = "0x118")]
	[Token(Token = "0x6000F42")]
	private void OnDisable() { }

	[Address(RVA = "0xEA3384", Offset = "0xEA3384", Length = "0x148")]
	[Token(Token = "0x6000F41")]
	private void OnEnable() { }

	[Address(RVA = "0xEA37E4", Offset = "0xEA37E4", Length = "0x48")]
	[Token(Token = "0x6000F44")]
	private void OnPurchaseFailed() { }

	[Address(RVA = "0xEA3644", Offset = "0xEA3644", Length = "0x140")]
	[Token(Token = "0x6000F43")]
	private void OnPurchaseNonConsumable(Product product) { }

	[Address(RVA = "0xEA387C", Offset = "0xEA387C", Length = "0x5C")]
	[Token(Token = "0x6000F47")]
	private void PurchaseNoAds() { }

	[Address(RVA = "0xEA3784", Offset = "0xEA3784", Length = "0x60")]
	[IteratorStateMachine(typeof(<ShowWindow>d__11))]
	[Token(Token = "0x6000F46")]
	private IEnumerator ShowWindow(GameObject window) { }

	[Address(RVA = "0xEA329C", Offset = "0xEA329C", Length = "0xE8")]
	[Token(Token = "0x6000F40")]
	private void Start() { }

	[Address(RVA = "0xEA34CC", Offset = "0xEA34CC", Length = "0x60")]
	[IteratorStateMachine(typeof(<TryGetPriceFromStore>d__10))]
	[Token(Token = "0x6000F45")]
	private IEnumerator TryGetPriceFromStore() { }

}

