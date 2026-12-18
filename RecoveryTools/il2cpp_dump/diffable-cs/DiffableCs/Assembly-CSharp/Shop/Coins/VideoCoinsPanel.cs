namespace Shop.Coins;

[Token(Token = "0x20002BA")]
public class VideoCoinsPanel : MonoBehaviour
{
	[CompilerGenerated]
	[Token(Token = "0x20002BB")]
	private sealed class <CheckVideo>d__15 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000B56")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000B57")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000B58")]
		public VideoCoinsPanel <>4__this; //Field offset: 0x20

		[Token(Token = "0x170002C6")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xEA0BF8", Offset = "0xEA0BF8", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000F13")]
			private get { } //Length: 8
		}

		[Token(Token = "0x170002C7")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xEA0C38", Offset = "0xEA0C38", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000F15")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xEA0380", Offset = "0xEA0380", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x6000F10")]
		public <CheckVideo>d__15(int <>1__state) { }

		[Address(RVA = "0xEA0A70", Offset = "0xEA0A70", Length = "0x188")]
		[Token(Token = "0x6000F12")]
		private override bool MoveNext() { }

		[Address(RVA = "0xEA0BF8", Offset = "0xEA0BF8", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000F13")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xEA0C38", Offset = "0xEA0C38", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000F15")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xEA0C00", Offset = "0xEA0C00", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x6000F14")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xEA0A6C", Offset = "0xEA0A6C", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x6000F11")]
		private override void System.IDisposable.Dispose() { }

	}

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000B4C")]
	private bool _isQuitting; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000B4D")]
	private Color _colorOn; //Field offset: 0x24
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x4000B4E")]
	private Color _colorOff; //Field offset: 0x34
	[FieldOffset(Offset = "0x44")]
	[Token(Token = "0x4000B4F")]
	private int _curIndex; //Field offset: 0x44
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000B50")]
	private Coroutine _checkVideo; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000B51")]
	private float _delayAds; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000B52")]
	private DateTime _lastAdsTime; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000B53")]
	public Button videoButton; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000B54")]
	public Text[] quantities; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000B55")]
	public Image[] arrows; //Field offset: 0x70

	[Token(Token = "0x170002C4")]
	private int CurrentCoins
	{
		[Address(RVA = "0xEA016C", Offset = "0xEA016C", Length = "0xA4")]
		[Token(Token = "0x6000F05")]
		private get { } //Length: 164
	}

	[Token(Token = "0x170002C5")]
	private string GetCurrentPlacement
	{
		[Address(RVA = "0xEA0210", Offset = "0xEA0210", Length = "0x80")]
		[Token(Token = "0x6000F06")]
		private get { } //Length: 128
	}

	[Address(RVA = "0xEA0A44", Offset = "0xEA0A44", Length = "0x28")]
	[Token(Token = "0x6000F0F")]
	public VideoCoinsPanel() { }

	[Address(RVA = "0xEA0320", Offset = "0xEA0320", Length = "0x60")]
	[IteratorStateMachine(typeof(<CheckVideo>d__15))]
	[Token(Token = "0x6000F08")]
	private IEnumerator CheckVideo() { }

	[Address(RVA = "0xEA016C", Offset = "0xEA016C", Length = "0xA4")]
	[Token(Token = "0x6000F05")]
	private int get_CurrentCoins() { }

	[Address(RVA = "0xEA0210", Offset = "0xEA0210", Length = "0x80")]
	[Token(Token = "0x6000F06")]
	private string get_GetCurrentPlacement() { }

	[Address(RVA = "0xEA074C", Offset = "0xEA074C", Length = "0x164")]
	[Token(Token = "0x6000F0D")]
	private void OnAddCoins() { }

	[Address(RVA = "0xEA03A8", Offset = "0xEA03A8", Length = "0xC")]
	[Token(Token = "0x6000F09")]
	private void OnApplicationQuit() { }

	[Address(RVA = "0xEA0500", Offset = "0xEA0500", Length = "0x154")]
	[Token(Token = "0x6000F0B")]
	private void OnDisable() { }

	[Address(RVA = "0xEA03B4", Offset = "0xEA03B4", Length = "0x14C")]
	[Token(Token = "0x6000F0A")]
	private void OnEnable() { }

	[Address(RVA = "0xEA0654", Offset = "0xEA0654", Length = "0xF8")]
	[Token(Token = "0x6000F0C")]
	private void OnVideoButtonClick() { }

	[Address(RVA = "0xEA0290", Offset = "0xEA0290", Length = "0x90")]
	[Token(Token = "0x6000F07")]
	private void Start() { }

	[Address(RVA = "0xEA08B0", Offset = "0xEA08B0", Length = "0x194")]
	[Token(Token = "0x6000F0E")]
	private void UpdateQuantities() { }

}

