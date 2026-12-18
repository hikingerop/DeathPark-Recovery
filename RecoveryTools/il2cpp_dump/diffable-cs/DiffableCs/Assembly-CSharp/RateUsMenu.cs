//Type is in global namespace

[Token(Token = "0x2000207")]
public class RateUsMenu : MonoBehaviour
{
	[CompilerGenerated]
	[Token(Token = "0x2000208")]
	private sealed class <ShowThanks>d__20 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000872")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000873")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000874")]
		public RateUsMenu <>4__this; //Field offset: 0x20

		[Token(Token = "0x170001B8")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xE7E7BC", Offset = "0xE7E7BC", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000AFD")]
			private get { } //Length: 8
		}

		[Token(Token = "0x170001B9")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xE7E7FC", Offset = "0xE7E7FC", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000AFF")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xE7E62C", Offset = "0xE7E62C", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x6000AFA")]
		public <ShowThanks>d__20(int <>1__state) { }

		[Address(RVA = "0xE7E660", Offset = "0xE7E660", Length = "0x15C")]
		[Token(Token = "0x6000AFC")]
		private override bool MoveNext() { }

		[Address(RVA = "0xE7E7BC", Offset = "0xE7E7BC", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000AFD")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xE7E7FC", Offset = "0xE7E7FC", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000AFF")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xE7E7C4", Offset = "0xE7E7C4", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x6000AFE")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xE7E65C", Offset = "0xE7E65C", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x6000AFB")]
		private override void System.IDisposable.Dispose() { }

	}

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000868")]
	public Button never; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000869")]
	public Button later; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400086A")]
	public Button rate; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400086B")]
	public GameObject title; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400086C")]
	public GameObject description; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x400086D")]
	public RateStar[] stars; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x400086E")]
	public GameObject thanks; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x400086F")]
	public GameObject review; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000870")]
	private int _rating; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000871")]
	private Text _rateText; //Field offset: 0x68

	[Token(Token = "0x170001B7")]
	private Player Player
	{
		[Address(RVA = "0xE7DB5C", Offset = "0xE7DB5C", Length = "0x58")]
		[Token(Token = "0x6000AEF")]
		private get { } //Length: 88
	}

	[Address(RVA = "0xE7E654", Offset = "0xE7E654", Length = "0x8")]
	[Token(Token = "0x6000AF9")]
	public RateUsMenu() { }

	[Address(RVA = "0xE7DB5C", Offset = "0xE7DB5C", Length = "0x58")]
	[Token(Token = "0x6000AEF")]
	private Player get_Player() { }

	[Address(RVA = "0xE7DF18", Offset = "0xE7DF18", Length = "0x100")]
	[Token(Token = "0x6000AF2")]
	private void OnDisable() { }

	[Address(RVA = "0xE7DE20", Offset = "0xE7DE20", Length = "0xF8")]
	[Token(Token = "0x6000AF1")]
	private void OnEnable() { }

	[Address(RVA = "0xE7E18C", Offset = "0xE7E18C", Length = "0x24")]
	[Token(Token = "0x6000AF4")]
	private void OnLaterClick() { }

	[Address(RVA = "0xE7E0D8", Offset = "0xE7E0D8", Length = "0xB4")]
	[Token(Token = "0x6000AF3")]
	private void OnNeverClick() { }

	[Address(RVA = "0xE7E1B0", Offset = "0xE7E1B0", Length = "0x3CC")]
	[Token(Token = "0x6000AF5")]
	private void OnRateClick() { }

	[Address(RVA = "0xE7E5DC", Offset = "0xE7E5DC", Length = "0x50")]
	[Token(Token = "0x6000AF6")]
	private void OnStarClick(int rating) { }

	[Address(RVA = "0xE7E018", Offset = "0xE7E018", Length = "0xC0")]
	[Token(Token = "0x6000AF7")]
	private void SetVisibleReview(bool isVisible) { }

	[Address(RVA = "0xE7E57C", Offset = "0xE7E57C", Length = "0x60")]
	[IteratorStateMachine(typeof(<ShowThanks>d__20))]
	[Token(Token = "0x6000AF8")]
	private IEnumerator ShowThanks() { }

	[Address(RVA = "0xE7DBB4", Offset = "0xE7DBB4", Length = "0x26C")]
	[Token(Token = "0x6000AF0")]
	private void Start() { }

}

