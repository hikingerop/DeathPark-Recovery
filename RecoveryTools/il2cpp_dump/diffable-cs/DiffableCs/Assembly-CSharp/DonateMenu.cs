//Type is in global namespace

[Token(Token = "0x20001EA")]
public class DonateMenu : MonoBehaviour
{
	[CompilerGenerated]
	[Token(Token = "0x20001EB")]
	private sealed class <ShowWindow>d__18 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40007C0")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40007C1")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40007C2")]
		public GameObject window; //Field offset: 0x20

		[Token(Token = "0x1700019E")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xE73574", Offset = "0xE73574", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000A18")]
			private get { } //Length: 8
		}

		[Token(Token = "0x1700019F")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xE735B4", Offset = "0xE735B4", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000A1A")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xE7340C", Offset = "0xE7340C", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x6000A15")]
		public <ShowWindow>d__18(int <>1__state) { }

		[Address(RVA = "0xE73440", Offset = "0xE73440", Length = "0x134")]
		[Token(Token = "0x6000A17")]
		private override bool MoveNext() { }

		[Address(RVA = "0xE73574", Offset = "0xE73574", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000A18")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xE735B4", Offset = "0xE735B4", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000A1A")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xE7357C", Offset = "0xE7357C", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x6000A19")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xE7343C", Offset = "0xE7343C", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x6000A16")]
		private override void System.IDisposable.Dispose() { }

	}

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40007B8")]
	private bool _isQuitting; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40007B9")]
	public Button back; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40007BA")]
	public Button donate; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40007BB")]
	public DonateSlider slider; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40007BC")]
	public GameObject prevMenu; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40007BD")]
	public GameObject successWindow; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40007BE")]
	public GameObject errorWindow; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40007BF")]
	public bool needBanner; //Field offset: 0x58

	[Token(Token = "0x1700019D")]
	private AdsManager AdsManager
	{
		[Address(RVA = "0xE72E78", Offset = "0xE72E78", Length = "0x50")]
		[Token(Token = "0x6000A0A")]
		private get { } //Length: 80
	}

	[Address(RVA = "0xE73434", Offset = "0xE73434", Length = "0x8")]
	[Token(Token = "0x6000A14")]
	public DonateMenu() { }

	[Address(RVA = "0xE72E78", Offset = "0xE72E78", Length = "0x50")]
	[Token(Token = "0x6000A0A")]
	private AdsManager get_AdsManager() { }

	[Address(RVA = "0xE72FB0", Offset = "0xE72FB0", Length = "0xC")]
	[Token(Token = "0x6000A0C")]
	private void OnApplicationQuit() { }

	[Address(RVA = "0xE73234", Offset = "0xE73234", Length = "0x3C")]
	[Token(Token = "0x6000A0F")]
	private void OnBackClick() { }

	[Address(RVA = "0xE730E8", Offset = "0xE730E8", Length = "0x14C")]
	[Token(Token = "0x6000A0E")]
	private void OnDisable() { }

	[Address(RVA = "0xE73270", Offset = "0xE73270", Length = "0x68")]
	[Token(Token = "0x6000A10")]
	private void OnDonateClick() { }

	[Address(RVA = "0xE72FBC", Offset = "0xE72FBC", Length = "0x12C")]
	[Token(Token = "0x6000A0D")]
	private void OnEnable() { }

	[Address(RVA = "0xE732D8", Offset = "0xE732D8", Length = "0x8C")]
	[Token(Token = "0x6000A11")]
	private void OnPurchaseConsumable(Product product) { }

	[Address(RVA = "0xE733C4", Offset = "0xE733C4", Length = "0x48")]
	[Token(Token = "0x6000A12")]
	private void OnPurchaseFailed() { }

	[Address(RVA = "0xE73364", Offset = "0xE73364", Length = "0x60")]
	[IteratorStateMachine(typeof(<ShowWindow>d__18))]
	[Token(Token = "0x6000A13")]
	private IEnumerator ShowWindow(GameObject window) { }

	[Address(RVA = "0xE72EC8", Offset = "0xE72EC8", Length = "0xE8")]
	[Token(Token = "0x6000A0B")]
	private void Start() { }

}

