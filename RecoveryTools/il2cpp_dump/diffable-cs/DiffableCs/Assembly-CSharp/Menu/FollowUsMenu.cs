namespace Menu;

[Token(Token = "0x20002C9")]
public class FollowUsMenu : MonoBehaviour
{
	[CompilerGenerated]
	[Token(Token = "0x20002CA")]
	private sealed class <ShowThanksWindow>d__21 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000B9B")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000B9C")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000B9D")]
		public FollowUsMenu <>4__this; //Field offset: 0x20

		[Token(Token = "0x170002D8")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xEA4968", Offset = "0xEA4968", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000F6C")]
			private get { } //Length: 8
		}

		[Token(Token = "0x170002D9")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xEA49A8", Offset = "0xEA49A8", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000F6E")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xEA4638", Offset = "0xEA4638", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x6000F69")]
		public <ShowThanksWindow>d__21(int <>1__state) { }

		[Address(RVA = "0xEA4824", Offset = "0xEA4824", Length = "0x144")]
		[Token(Token = "0x6000F6B")]
		private override bool MoveNext() { }

		[Address(RVA = "0xEA4968", Offset = "0xEA4968", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000F6C")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xEA49A8", Offset = "0xEA49A8", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000F6E")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xEA4970", Offset = "0xEA4970", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x6000F6D")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xEA4820", Offset = "0xEA4820", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x6000F6A")]
		private override void System.IDisposable.Dispose() { }

	}

	[Token(Token = "0x4000B98")]
	private const int COINS = 50; //Field offset: 0x0
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000B92")]
	public Button facebook; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000B93")]
	public Button vk; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000B94")]
	public Button instagram; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000B95")]
	public Button youtube; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000B96")]
	public Button resume; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000B97")]
	public GameObject thanksWindow; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000B99")]
	private bool showFollowThanks; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000B9A")]
	private readonly List<String> openedUrls; //Field offset: 0x58

	[Token(Token = "0x170002D7")]
	private Player Player
	{
		[Address(RVA = "0xEA3F60", Offset = "0xEA3F60", Length = "0x58")]
		[Token(Token = "0x6000F5B")]
		private get { } //Length: 88
	}

	[Address(RVA = "0xEA47A4", Offset = "0xEA47A4", Length = "0x7C")]
	[Token(Token = "0x6000F68")]
	public FollowUsMenu() { }

	[Address(RVA = "0xEA4660", Offset = "0xEA4660", Length = "0x144")]
	[Token(Token = "0x6000F67")]
	private void AddCoins() { }

	[Address(RVA = "0xEA3F60", Offset = "0xEA3F60", Length = "0x58")]
	[Token(Token = "0x6000F5B")]
	private Player get_Player() { }

	[Address(RVA = "0xEA4300", Offset = "0xEA4300", Length = "0x38")]
	[Token(Token = "0x6000F5F")]
	private void OnApplicationFocus(bool hasFocus) { }

	[Address(RVA = "0xEA4070", Offset = "0xEA4070", Length = "0xB8")]
	[Token(Token = "0x6000F5D")]
	private void OnDisable() { }

	[Address(RVA = "0xEA3FB8", Offset = "0xEA3FB8", Length = "0xB8")]
	[Token(Token = "0x6000F5C")]
	private void OnEnable() { }

	[Address(RVA = "0xEA4398", Offset = "0xEA4398", Length = "0x48")]
	[Token(Token = "0x6000F60")]
	private void OnFacebookClick() { }

	[Address(RVA = "0xEA44F0", Offset = "0xEA44F0", Length = "0x48")]
	[Token(Token = "0x6000F62")]
	private void OnInstagramClick() { }

	[Address(RVA = "0xEA4580", Offset = "0xEA4580", Length = "0xB8")]
	[Token(Token = "0x6000F64")]
	private void OnResumeClick() { }

	[Address(RVA = "0xEA44A8", Offset = "0xEA44A8", Length = "0x48")]
	[Token(Token = "0x6000F61")]
	private void OnVkClick() { }

	[Address(RVA = "0xEA4538", Offset = "0xEA4538", Length = "0x48")]
	[Token(Token = "0x6000F63")]
	private void OnYoutubeClick() { }

	[Address(RVA = "0xEA43E0", Offset = "0xEA43E0", Length = "0xC8")]
	[Token(Token = "0x6000F65")]
	private void OpenUrl(string url) { }

	[Address(RVA = "0xEA4338", Offset = "0xEA4338", Length = "0x60")]
	[IteratorStateMachine(typeof(<ShowThanksWindow>d__21))]
	[Token(Token = "0x6000F66")]
	private IEnumerator ShowThanksWindow() { }

	[Address(RVA = "0xEA4128", Offset = "0xEA4128", Length = "0x1D8")]
	[Token(Token = "0x6000F5E")]
	private void Start() { }

}

