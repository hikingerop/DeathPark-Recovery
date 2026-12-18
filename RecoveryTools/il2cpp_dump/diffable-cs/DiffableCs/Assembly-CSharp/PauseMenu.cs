//Type is in global namespace

[Token(Token = "0x2000205")]
public class PauseMenu : MonoBehaviour
{
	[CompilerGenerated]
	[Token(Token = "0x2000206")]
	private sealed class <ShowWindow>d__32 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000865")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000866")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000867")]
		public GameObject window; //Field offset: 0x20

		[Token(Token = "0x170001B5")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xE7DB14", Offset = "0xE7DB14", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000AEC")]
			private get { } //Length: 8
		}

		[Token(Token = "0x170001B6")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xE7DB54", Offset = "0xE7DB54", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000AEE")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xE7D958", Offset = "0xE7D958", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x6000AE9")]
		public <ShowWindow>d__32(int <>1__state) { }

		[Address(RVA = "0xE7D9E0", Offset = "0xE7D9E0", Length = "0x134")]
		[Token(Token = "0x6000AEB")]
		private override bool MoveNext() { }

		[Address(RVA = "0xE7DB14", Offset = "0xE7DB14", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000AEC")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xE7DB54", Offset = "0xE7DB54", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000AEE")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xE7DB1C", Offset = "0xE7DB1C", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x6000AED")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xE7D9DC", Offset = "0xE7D9DC", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x6000AEA")]
		private override void System.IDisposable.Dispose() { }

	}

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000854")]
	private bool _sensitivityChange; //Field offset: 0x20
	[FieldOffset(Offset = "0x21")]
	[Token(Token = "0x4000855")]
	private bool _isQuitting; //Field offset: 0x21
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000856")]
	public Text progressText; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000857")]
	public GameObject question; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000858")]
	public Button yes; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000859")]
	public Button no; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x400085A")]
	public Button mainMenu; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x400085B")]
	public Button resume; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x400085C")]
	public Slider slider; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x400085D")]
	public Button privacyPolicy; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x400085E")]
	public Toggle enemyCheckbox; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x400085F")]
	public Button noAds; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000860")]
	public GameObject successWindow; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4000861")]
	public GameObject errorWindow; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x4000862")]
	public GameObject appodealMenu; //Field offset: 0x88
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x4000863")]
	public Toggle imageEffects; //Field offset: 0x90
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x4000864")]
	public Text targetMessage; //Field offset: 0x98

	[Address(RVA = "0xE7D9D4", Offset = "0xE7D9D4", Length = "0x8")]
	[Token(Token = "0x6000AE8")]
	public PauseMenu() { }

	[Address(RVA = "0xE7D078", Offset = "0xE7D078", Length = "0x50")]
	[Token(Token = "0x6000AE6")]
	private void DisableNoAds() { }

	[Address(RVA = "0xE7CB6C", Offset = "0xE7CB6C", Length = "0xC")]
	[Token(Token = "0x6000AD8")]
	private void OnApplicationQuit() { }

	[Address(RVA = "0xE7D0C8", Offset = "0xE7D0C8", Length = "0x2B0")]
	[Token(Token = "0x6000ADA")]
	private void OnDisable() { }

	[Address(RVA = "0xE7CB78", Offset = "0xE7CB78", Length = "0x500")]
	[Token(Token = "0x6000AD9")]
	private void OnEnable() { }

	[Address(RVA = "0xE7CA28", Offset = "0xE7CA28", Length = "0x144")]
	[Token(Token = "0x6000AD7")]
	private void OnImageEffectsChanged(bool value) { }

	[Address(RVA = "0xE7D510", Offset = "0xE7D510", Length = "0x1C")]
	[Token(Token = "0x6000ADD")]
	private void OnMainMenuClick() { }

	[Address(RVA = "0xE7D734", Offset = "0xE7D734", Length = "0x7C")]
	[Token(Token = "0x6000AE1")]
	private void OnNoAdsClick() { }

	[Address(RVA = "0xE7D4F4", Offset = "0xE7D4F4", Length = "0x1C")]
	[Token(Token = "0x6000ADC")]
	private void OnNoClick() { }

	[Address(RVA = "0xE7D7B0", Offset = "0xE7D7B0", Length = "0xB4")]
	[Token(Token = "0x6000AE2")]
	private void OnPaidSettingChanged(Product product) { }

	[Address(RVA = "0xE7D620", Offset = "0xE7D620", Length = "0x3C")]
	[Token(Token = "0x6000ADF")]
	private void OnPrivacyPolicyClick() { }

	[Address(RVA = "0xE7D910", Offset = "0xE7D910", Length = "0x48")]
	[Token(Token = "0x6000AE4")]
	private void OnPurchaseFailed() { }

	[Address(RVA = "0xE7D864", Offset = "0xE7D864", Length = "0x4C")]
	[Token(Token = "0x6000AE3")]
	private void OnPurchaseNonConsumable(Product product) { }

	[Address(RVA = "0xE7D52C", Offset = "0xE7D52C", Length = "0xF4")]
	[Token(Token = "0x6000ADE")]
	private void OnResumeClick() { }

	[Address(RVA = "0xE7D378", Offset = "0xE7D378", Length = "0x17C")]
	[Token(Token = "0x6000ADB")]
	private void OnYesClick() { }

	[Address(RVA = "0xE7D980", Offset = "0xE7D980", Length = "0x54")]
	[Token(Token = "0x6000AE7")]
	private void RaiseCheckbox() { }

	[Address(RVA = "0xE7D65C", Offset = "0xE7D65C", Length = "0xD8")]
	[Token(Token = "0x6000AE0")]
	private void SensitivityChange(float value) { }

	[Address(RVA = "0xE7D8B0", Offset = "0xE7D8B0", Length = "0x60")]
	[IteratorStateMachine(typeof(<ShowWindow>d__32))]
	[Token(Token = "0x6000AE5")]
	private IEnumerator ShowWindow(GameObject window) { }

	[Address(RVA = "0xE7C610", Offset = "0xE7C610", Length = "0x418")]
	[Token(Token = "0x6000AD6")]
	private void Start() { }

}

