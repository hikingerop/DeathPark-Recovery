//Type is in global namespace

[Token(Token = "0x20001FC")]
public class HintMenu : MonoBehaviour
{
	[CompilerGenerated]
	[Token(Token = "0x20001FD")]
	private sealed class <ShowError>d__20 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400081A")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400081B")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400081C")]
		public HintMenu <>4__this; //Field offset: 0x20

		[Token(Token = "0x170001AD")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xE79504", Offset = "0xE79504", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000A95")]
			private get { } //Length: 8
		}

		[Token(Token = "0x170001AE")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xE79544", Offset = "0xE79544", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000A97")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xE79400", Offset = "0xE79400", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x6000A92")]
		public <ShowError>d__20(int <>1__state) { }

		[Address(RVA = "0xE79434", Offset = "0xE79434", Length = "0xD0")]
		[Token(Token = "0x6000A94")]
		private override bool MoveNext() { }

		[Address(RVA = "0xE79504", Offset = "0xE79504", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000A95")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xE79544", Offset = "0xE79544", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000A97")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xE7950C", Offset = "0xE7950C", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x6000A96")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xE79430", Offset = "0xE79430", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x6000A93")]
		private override void System.IDisposable.Dispose() { }

	}

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400080F")]
	private bool _isQuitting; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000810")]
	private int _price; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000811")]
	public GameObject connectionError; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000812")]
	public GameObject question; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000813")]
	public Button yes; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000814")]
	public Image video; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000815")]
	public Button no; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000816")]
	public Button resume; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000817")]
	public Text hintText; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000818")]
	public Text hintPrice; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000819")]
	public ShopMenu shopMenu; //Field offset: 0x68

	[Address(RVA = "0xE79428", Offset = "0xE79428", Length = "0x8")]
	[Token(Token = "0x6000A91")]
	public HintMenu() { }

	[Address(RVA = "0xE78E44", Offset = "0xE78E44", Length = "0xC")]
	[Token(Token = "0x6000A8B")]
	private void OnApplicationQuit() { }

	[Address(RVA = "0xE79380", Offset = "0xE79380", Length = "0x20")]
	[Token(Token = "0x6000A8F")]
	private void OnConnectionError() { }

	[Address(RVA = "0xE79190", Offset = "0xE79190", Length = "0x1F0")]
	[Token(Token = "0x6000A8D")]
	private void OnDisable() { }

	[Address(RVA = "0xE78E50", Offset = "0xE78E50", Length = "0x340")]
	[Token(Token = "0x6000A8C")]
	private void OnEnable() { }

	[Address(RVA = "0xE78BEC", Offset = "0xE78BEC", Length = "0xF4")]
	[Token(Token = "0x6000A89")]
	private void OnNoClick() { }

	[Address(RVA = "0xE78CE0", Offset = "0xE78CE0", Length = "0x164")]
	[Token(Token = "0x6000A8A")]
	private void OnResumeClick() { }

	[Address(RVA = "0xE78AD0", Offset = "0xE78AD0", Length = "0x11C")]
	[Token(Token = "0x6000A8E")]
	private void OnShowHint() { }

	[Address(RVA = "0xE78994", Offset = "0xE78994", Length = "0x13C")]
	[Token(Token = "0x6000A88")]
	private void OnYesClick() { }

	[Address(RVA = "0xE793A0", Offset = "0xE793A0", Length = "0x60")]
	[IteratorStateMachine(typeof(<ShowError>d__20))]
	[Token(Token = "0x6000A90")]
	private IEnumerator ShowError() { }

	[Address(RVA = "0xE7885C", Offset = "0xE7885C", Length = "0x138")]
	[Token(Token = "0x6000A87")]
	private void Start() { }

}

