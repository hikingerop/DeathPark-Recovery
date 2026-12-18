namespace Shop.Coins;

[Token(Token = "0x20002B3")]
public class BuyCoinsPanel : MonoBehaviour
{
	[CompilerGenerated]
	[Token(Token = "0x20002B4")]
	private sealed class <ShowWindow>d__8 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000B29")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000B2A")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000B2B")]
		public GameObject window; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000B2C")]
		public int coins; //Field offset: 0x28

		[Token(Token = "0x170002BC")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xE9E78C", Offset = "0xE9E78C", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000EDD")]
			private get { } //Length: 8
		}

		[Token(Token = "0x170002BD")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xE9E7CC", Offset = "0xE9E7CC", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000EDF")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xE9E4C8", Offset = "0xE9E4C8", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x6000EDA")]
		public <ShowWindow>d__8(int <>1__state) { }

		[Address(RVA = "0xE9E4FC", Offset = "0xE9E4FC", Length = "0x290")]
		[Token(Token = "0x6000EDC")]
		private override bool MoveNext() { }

		[Address(RVA = "0xE9E78C", Offset = "0xE9E78C", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000EDD")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xE9E7CC", Offset = "0xE9E7CC", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000EDF")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xE9E794", Offset = "0xE9E794", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x6000EDE")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xE9E4F8", Offset = "0xE9E4F8", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x6000EDB")]
		private override void System.IDisposable.Dispose() { }

	}

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000B26")]
	private bool _isQuitting; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000B27")]
	public GameObject successWindow; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000B28")]
	public GameObject errorWindow; //Field offset: 0x30

	[Address(RVA = "0xE9E4F0", Offset = "0xE9E4F0", Length = "0x8")]
	[Token(Token = "0x6000ED9")]
	public BuyCoinsPanel() { }

	[Address(RVA = "0xE9E118", Offset = "0xE9E118", Length = "0xC")]
	[Token(Token = "0x6000ED3")]
	private void OnApplicationQuit() { }

	[Address(RVA = "0xE9E23C", Offset = "0xE9E23C", Length = "0x130")]
	[Token(Token = "0x6000ED5")]
	private void OnDisable() { }

	[Address(RVA = "0xE9E124", Offset = "0xE9E124", Length = "0x118")]
	[Token(Token = "0x6000ED4")]
	private void OnEnable() { }

	[Address(RVA = "0xE9E36C", Offset = "0xE9E36C", Length = "0xA0")]
	[Token(Token = "0x6000ED6")]
	private void OnPurchaseConsumable(Product product) { }

	[Address(RVA = "0xE9E47C", Offset = "0xE9E47C", Length = "0x4C")]
	[Token(Token = "0x6000ED7")]
	private void OnPurchaseFailed() { }

	[Address(RVA = "0xE9E40C", Offset = "0xE9E40C", Length = "0x70")]
	[IteratorStateMachine(typeof(<ShowWindow>d__8))]
	[Token(Token = "0x6000ED8")]
	private IEnumerator ShowWindow(GameObject window, int coins = 0) { }

}

