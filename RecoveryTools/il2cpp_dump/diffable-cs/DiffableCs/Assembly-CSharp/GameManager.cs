//Type is in global namespace

[Token(Token = "0x20001AD")]
public class GameManager : Singleton<GameManager>
{
	[CompilerGenerated]
	[Token(Token = "0x20001AE")]
	private sealed class <>c
	{
		[Token(Token = "0x40006EE")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x40006EF")]
		public static Func<Task`1<Boolean>, Boolean> <>9__35_0; //Field offset: 0x8
		[Token(Token = "0x40006F0")]
		public static Func<InventoryCell, Boolean> <>9__40_0; //Field offset: 0x10
		[Token(Token = "0x40006F1")]
		public static Func<Boolean> <>9__44_0; //Field offset: 0x18

		[Address(RVA = "0xE5D9C8", Offset = "0xE5D9C8", Length = "0x5C")]
		[Token(Token = "0x6000856")]
		private static <>c() { }

		[Address(RVA = "0xE5DA24", Offset = "0xE5DA24", Length = "0x8")]
		[Token(Token = "0x6000857")]
		public <>c() { }

		[Address(RVA = "0xE5DB64", Offset = "0xE5DB64", Length = "0x1C")]
		[Token(Token = "0x600085A")]
		internal bool <CheckInternetRoutine>b__44_0() { }

		[Address(RVA = "0xE5DB10", Offset = "0xE5DB10", Length = "0x54")]
		[Token(Token = "0x6000859")]
		internal bool <SetTarget>b__40_0(InventoryCell x) { }

		[Address(RVA = "0xE5DA2C", Offset = "0xE5DA2C", Length = "0xE4")]
		[Token(Token = "0x6000858")]
		internal bool <Start>b__35_0(Task<Boolean> task) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x20001AF")]
	private sealed class <CheckInternetRoutine>d__44 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40006F2")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40006F3")]
		private object <>2__current; //Field offset: 0x18

		[Token(Token = "0x17000167")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xE5DE24", Offset = "0xE5DE24", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x600085E")]
			private get { } //Length: 8
		}

		[Token(Token = "0x17000168")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xE5DE64", Offset = "0xE5DE64", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000860")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xE5D924", Offset = "0xE5D924", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x600085B")]
		public <CheckInternetRoutine>d__44(int <>1__state) { }

		[Address(RVA = "0xE5DB84", Offset = "0xE5DB84", Length = "0x2A0")]
		[Token(Token = "0x600085D")]
		private override bool MoveNext() { }

		[Address(RVA = "0xE5DE24", Offset = "0xE5DE24", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x600085E")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xE5DE64", Offset = "0xE5DE64", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000860")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xE5DE2C", Offset = "0xE5DE2C", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x600085F")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xE5DB80", Offset = "0xE5DB80", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x600085C")]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	[Token(Token = "0x20001B0")]
	private struct <StartGame>d__37 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40006F4")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40006F5")]
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40006F6")]
		public GameManager <>4__this; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40006F7")]
		private TaskAwaiter <>u__1; //Field offset: 0x30

		[Address(RVA = "0xE5DE6C", Offset = "0xE5DE6C", Length = "0x318")]
		[Token(Token = "0x6000861")]
		private override void MoveNext() { }

		[Address(RVA = "0xE5E234", Offset = "0xE5E234", Length = "0xC")]
		[DebuggerHidden]
		[Token(Token = "0x6000862")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x20001B1")]
	private sealed class <WaitMenuRewarded>d__34 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40006F8")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40006F9")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40006FA")]
		public GameManager <>4__this; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40006FB")]
		public string placement; //Field offset: 0x28

		[Token(Token = "0x17000169")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xE5E3C4", Offset = "0xE5E3C4", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000866")]
			private get { } //Length: 8
		}

		[Token(Token = "0x1700016A")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xE5E404", Offset = "0xE5E404", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000868")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xE5C774", Offset = "0xE5C774", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x6000863")]
		public <WaitMenuRewarded>d__34(int <>1__state) { }

		[Address(RVA = "0xE5E244", Offset = "0xE5E244", Length = "0x180")]
		[Token(Token = "0x6000865")]
		private override bool MoveNext() { }

		[Address(RVA = "0xE5E3C4", Offset = "0xE5E3C4", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000866")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xE5E404", Offset = "0xE5E404", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000868")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xE5E3CC", Offset = "0xE5E3CC", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x6000867")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xE5E240", Offset = "0xE5E240", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x6000864")]
		private override void System.IDisposable.Dispose() { }

	}

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40006D5")]
	public bool editorMode; //Field offset: 0x20
	[FieldOffset(Offset = "0x21")]
	[Token(Token = "0x40006D6")]
	public bool postProcessing; //Field offset: 0x21
	[FieldOffset(Offset = "0x22")]
	[Token(Token = "0x40006D7")]
	public bool offAds; //Field offset: 0x22
	[FieldOffset(Offset = "0x23")]
	[Token(Token = "0x40006D8")]
	public bool withoutRateUs; //Field offset: 0x23
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x40006D9")]
	public bool withoutShop; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40006DA")]
	public AdsManager Ads; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40006DB")]
	public IapManager Iap; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40006DC")]
	public PlayerManager Player; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40006DD")]
	public InventoryManager Inventory; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40006DE")]
	public EnemyManager Enemy; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40006DF")]
	public AudioManager Audio; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40006E0")]
	public LevelManager Level; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x40006E1")]
	public MessageManager Message; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x40006E2")]
	public MusicManager Music; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x40006E3")]
	public SoundManager HitSound; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x40006E4")]
	public HintManager Hint; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x40006E5")]
	public TargetManager Target; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x40006E6")]
	public GoldManager Gold; //Field offset: 0x88
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x40006E7")]
	public ServerManager Server; //Field offset: 0x90
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x40006E8")]
	public RemoteSettingsManager RemoteManager; //Field offset: 0x98
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x40006E9")]
	public float defaultTimeScale; //Field offset: 0xA0
	[CompilerGenerated]
	[FieldOffset(Offset = "0xA4")]
	[Token(Token = "0x40006EA")]
	private bool <WasAdsConfirm>k__BackingField; //Field offset: 0xA4
	[CompilerGenerated]
	[FieldOffset(Offset = "0xA5")]
	[Token(Token = "0x40006EB")]
	private bool <WasRewardedMenu>k__BackingField; //Field offset: 0xA5
	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x40006EC")]
	private IEnumerator rewMenuCoroutine; //Field offset: 0xA8
	[FieldOffset(Offset = "0xB0")]
	[Token(Token = "0x40006ED")]
	private Coroutine checkInternetCoroutine; //Field offset: 0xB0

	[Token(Token = "0x17000165")]
	public bool WasAdsConfirm
	{
		[Address(RVA = "0xE5C6B0", Offset = "0xE5C6B0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000843")]
		 get { } //Length: 8
		[Address(RVA = "0xE5C6B8", Offset = "0xE5C6B8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000844")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000166")]
	public bool WasRewardedMenu
	{
		[Address(RVA = "0xE5C6C0", Offset = "0xE5C6C0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000845")]
		 get { } //Length: 8
		[Address(RVA = "0xE5C6C8", Offset = "0xE5C6C8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000846")]
		 set { } //Length: 8
	}

	[Address(RVA = "0xE5D94C", Offset = "0xE5D94C", Length = "0x50")]
	[Token(Token = "0x6000854")]
	public GameManager() { }

	[Address(RVA = "0xE5D99C", Offset = "0xE5D99C", Length = "0x2C")]
	[CompilerGenerated]
	[Token(Token = "0x6000855")]
	private bool <WaitMenuRewarded>b__34_0() { }

	[Address(RVA = "0xE5D8CC", Offset = "0xE5D8CC", Length = "0x58")]
	[IteratorStateMachine(typeof(<CheckInternetRoutine>d__44))]
	[Token(Token = "0x6000853")]
	private IEnumerator CheckInternetRoutine() { }

	[Address(RVA = "0xE5D484", Offset = "0xE5D484", Length = "0x154")]
	[Token(Token = "0x6000851")]
	private void CreateEnemy(LevelInfo level) { }

	[Address(RVA = "0xE5C6B0", Offset = "0xE5C6B0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000843")]
	public bool get_WasAdsConfirm() { }

	[Address(RVA = "0xE5C6C0", Offset = "0xE5C6C0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000845")]
	public bool get_WasRewardedMenu() { }

	[Address(RVA = "0xE5CC10", Offset = "0xE5CC10", Length = "0x2C4")]
	[Token(Token = "0x600084B")]
	private void GetPlayerInfoCallback(bool result, string message) { }

	[Address(RVA = "0xE5D464", Offset = "0xE5D464", Length = "0x20")]
	[Token(Token = "0x6000850")]
	private LocationType GetSettingsType(LevelInfo level) { }

	[Address(RVA = "0xE5CED4", Offset = "0xE5CED4", Length = "0x3BC")]
	[Token(Token = "0x600084D")]
	private void OnLevelLoaded(object sender, LevelEventArgs args) { }

	[Address(RVA = "0xE5D5D8", Offset = "0xE5D5D8", Length = "0x44")]
	[Token(Token = "0x600084E")]
	private void OnLoaderFinish() { }

	[Address(RVA = "0xE5BF8C", Offset = "0xE5BF8C", Length = "0xA0")]
	[Token(Token = "0x6000842")]
	public void RestartGame() { }

	[Address(RVA = "0xE5C6B8", Offset = "0xE5C6B8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000844")]
	public void set_WasAdsConfirm(bool value) { }

	[Address(RVA = "0xE5C6C8", Offset = "0xE5C6C8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000846")]
	public void set_WasRewardedMenu(bool value) { }

	[Address(RVA = "0xE5D61C", Offset = "0xE5D61C", Length = "0x274")]
	[Token(Token = "0x600084F")]
	private void SetTarget() { }

	[Address(RVA = "0xE5C6D0", Offset = "0xE5C6D0", Length = "0x24")]
	[Token(Token = "0x6000847")]
	public void ShowMenuRewarded(string placement) { }

	[Address(RVA = "0xE5C79C", Offset = "0xE5C79C", Length = "0x3E4")]
	[Token(Token = "0x600084A")]
	private void Start() { }

	[Address(RVA = "0xE5D890", Offset = "0xE5D890", Length = "0x3C")]
	[Token(Token = "0x6000852")]
	public void StartCheckInternet() { }

	[Address(RVA = "0xE5CB80", Offset = "0xE5CB80", Length = "0x90")]
	[AsyncStateMachine(typeof(<StartGame>d__37))]
	[Token(Token = "0x600084C")]
	private void StartGame() { }

	[Address(RVA = "0xE5C760", Offset = "0xE5C760", Length = "0x14")]
	[Token(Token = "0x6000848")]
	public void StopMenuRewarded() { }

	[Address(RVA = "0xE5C6F4", Offset = "0xE5C6F4", Length = "0x6C")]
	[IteratorStateMachine(typeof(<WaitMenuRewarded>d__34))]
	[Token(Token = "0x6000849")]
	private IEnumerator WaitMenuRewarded(string placement) { }

}

