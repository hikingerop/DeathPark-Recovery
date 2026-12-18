//Type is in global namespace

[CreateAssetMenu(fileName = "LevelManager", menuName = "Managers/Level manager")]
[Token(Token = "0x20001CA")]
public class LevelManager : ScriptableObject
{
	[CompilerGenerated]
	[Token(Token = "0x20001CB")]
	private sealed class <>c
	{
		[Token(Token = "0x4000750")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x4000751")]
		public static Func<SceneInfo, Boolean> <>9__29_0; //Field offset: 0x8
		[Token(Token = "0x4000752")]
		public static Action<AsyncOperation> <>9__32_0; //Field offset: 0x10
		[Token(Token = "0x4000753")]
		public static Func<AsyncOperation, Boolean> <>9__33_0; //Field offset: 0x18
		[Token(Token = "0x4000754")]
		public static Func<SceneInfo, Boolean> <>9__34_0; //Field offset: 0x20
		[Token(Token = "0x4000755")]
		public static Func<SceneInfo, Boolean> <>9__37_0; //Field offset: 0x28

		[Address(RVA = "0xE67B28", Offset = "0xE67B28", Length = "0x5C")]
		[Token(Token = "0x6000909")]
		private static <>c() { }

		[Address(RVA = "0xE67B84", Offset = "0xE67B84", Length = "0x8")]
		[Token(Token = "0x600090A")]
		public <>c() { }

		[Address(RVA = "0xE67BA0", Offset = "0xE67BA0", Length = "0x1C")]
		[Token(Token = "0x600090C")]
		internal void <AllowLevelAsyncActivation>b__32_0(AsyncOperation x) { }

		[Address(RVA = "0xE67BBC", Offset = "0xE67BBC", Length = "0x18")]
		[Token(Token = "0x600090D")]
		internal bool <LevelAsyncIsDone>b__33_0(AsyncOperation x) { }

		[Address(RVA = "0xE67B8C", Offset = "0xE67B8C", Length = "0x14")]
		[Token(Token = "0x600090B")]
		internal bool <LoadLevelScenes>b__29_0(SceneInfo x) { }

		[Address(RVA = "0xE67BE8", Offset = "0xE67BE8", Length = "0x14")]
		[Token(Token = "0x600090F")]
		internal bool <StartFinalScene>b__37_0(SceneInfo x) { }

		[Address(RVA = "0xE67BD4", Offset = "0xE67BD4", Length = "0x14")]
		[Token(Token = "0x600090E")]
		internal bool <StartLevelAsync>b__34_0(SceneInfo x) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x20001CC")]
	private sealed class <>c__DisplayClass35_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000756")]
		public Scene activeScene; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000757")]
		public Func<SceneInfo, Boolean> <>9__1; //Field offset: 0x18

		[Address(RVA = "0xE67128", Offset = "0xE67128", Length = "0x8")]
		[Token(Token = "0x6000910")]
		public <>c__DisplayClass35_0() { }

		[Address(RVA = "0xE67BFC", Offset = "0xE67BFC", Length = "0xC4")]
		[Token(Token = "0x6000911")]
		internal bool <LoadLevelInEditor>b__0(LevelBase x) { }

		[Address(RVA = "0xE67CC0", Offset = "0xE67CC0", Length = "0x30")]
		[Token(Token = "0x6000912")]
		internal bool <LoadLevelInEditor>b__1(SceneInfo s) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x20001CD")]
	private sealed class <>c__DisplayClass36_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000758")]
		public SceneInfo scene; //Field offset: 0x10

		[Address(RVA = "0xE67130", Offset = "0xE67130", Length = "0x8")]
		[Token(Token = "0x6000913")]
		public <>c__DisplayClass36_0() { }

		[Address(RVA = "0xE67CF0", Offset = "0xE67CF0", Length = "0x44")]
		[Token(Token = "0x6000914")]
		internal bool <LoadFinalSceneAsync>b__0(Scene x) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x20001CE")]
	private sealed class <>c__DisplayClass39_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000759")]
		public SceneInfo scene; //Field offset: 0x10

		[Address(RVA = "0xE67348", Offset = "0xE67348", Length = "0x8")]
		[Token(Token = "0x6000915")]
		public <>c__DisplayClass39_0() { }

		[Address(RVA = "0xE67D34", Offset = "0xE67D34", Length = "0x44")]
		[Token(Token = "0x6000916")]
		internal bool <UnloadCurrentLevel>b__0(Scene x) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x20001CF")]
	private sealed class <>c__DisplayClass41_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400075A")]
		public Scene scene; //Field offset: 0x10

		[Address(RVA = "0xE67578", Offset = "0xE67578", Length = "0x8")]
		[Token(Token = "0x6000917")]
		public <>c__DisplayClass41_0() { }

		[Address(RVA = "0xE67D78", Offset = "0xE67D78", Length = "0x30")]
		[Token(Token = "0x6000918")]
		internal bool <OnSceneLoaded>b__0(SceneInfo x) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x20001D0")]
	private sealed class <HideLoading>d__42 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400075B")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400075C")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400075D")]
		public LevelManager <>4__this; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400075E")]
		private float <deltaTime>5__2; //Field offset: 0x28

		[Token(Token = "0x17000172")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xE680F8", Offset = "0xE680F8", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x600091C")]
			private get { } //Length: 8
		}

		[Token(Token = "0x17000173")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xE68138", Offset = "0xE68138", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x600091E")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xE675E0", Offset = "0xE675E0", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x6000919")]
		public <HideLoading>d__42(int <>1__state) { }

		[Address(RVA = "0xE67DAC", Offset = "0xE67DAC", Length = "0x34C")]
		[Token(Token = "0x600091B")]
		private override bool MoveNext() { }

		[Address(RVA = "0xE680F8", Offset = "0xE680F8", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x600091C")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xE68138", Offset = "0xE68138", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x600091E")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xE68100", Offset = "0xE68100", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x600091D")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xE67DA8", Offset = "0xE67DA8", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x600091A")]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	[Token(Token = "0x20001D1")]
	private sealed class <LoadLevelScenes>d__29 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400075F")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000760")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000761")]
		public LevelManager <>4__this; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000762")]
		public LevelBase level; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000763")]
		private Enumerator<SceneInfo> <>7__wrap1; //Field offset: 0x30
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000764")]
		private AsyncOperation <operation>5__3; //Field offset: 0x48

		[Token(Token = "0x17000174")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xE685FC", Offset = "0xE685FC", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000923")]
			private get { } //Length: 8
		}

		[Token(Token = "0x17000175")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xE6863C", Offset = "0xE6863C", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000925")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xE66968", Offset = "0xE66968", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x600091F")]
		public <LoadLevelScenes>d__29(int <>1__state) { }

		[Address(RVA = "0xE685AC", Offset = "0xE685AC", Length = "0x50")]
		[Token(Token = "0x6000922")]
		private void <>m__Finally1() { }

		[Address(RVA = "0xE6815C", Offset = "0xE6815C", Length = "0x450")]
		[Token(Token = "0x6000921")]
		private override bool MoveNext() { }

		[Address(RVA = "0xE685FC", Offset = "0xE685FC", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000923")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xE6863C", Offset = "0xE6863C", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000925")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xE68604", Offset = "0xE68604", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x6000924")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xE68140", Offset = "0xE68140", Length = "0x1C")]
		[DebuggerHidden]
		[Token(Token = "0x6000920")]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	[Token(Token = "0x20001D2")]
	private sealed class <ShowLives>d__25 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000765")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000766")]
		private object <>2__current; //Field offset: 0x18

		[Token(Token = "0x17000176")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xE68800", Offset = "0xE68800", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000929")]
			private get { } //Length: 8
		}

		[Token(Token = "0x17000177")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xE68840", Offset = "0xE68840", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x600092B")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xE66048", Offset = "0xE66048", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x6000926")]
		public <ShowLives>d__25(int <>1__state) { }

		[Address(RVA = "0xE68648", Offset = "0xE68648", Length = "0x1B8")]
		[Token(Token = "0x6000928")]
		private override bool MoveNext() { }

		[Address(RVA = "0xE68800", Offset = "0xE68800", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000929")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xE68840", Offset = "0xE68840", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x600092B")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xE68808", Offset = "0xE68808", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x600092A")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xE68644", Offset = "0xE68644", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x6000927")]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	[Token(Token = "0x20001D3")]
	private sealed class <ShowTarget>d__26 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000767")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000768")]
		private object <>2__current; //Field offset: 0x18

		[Token(Token = "0x17000178")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xE6898C", Offset = "0xE6898C", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x600092F")]
			private get { } //Length: 8
		}

		[Token(Token = "0x17000179")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xE689CC", Offset = "0xE689CC", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000931")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xE66070", Offset = "0xE66070", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x600092C")]
		public <ShowTarget>d__26(int <>1__state) { }

		[Address(RVA = "0xE6884C", Offset = "0xE6884C", Length = "0x140")]
		[Token(Token = "0x600092E")]
		private override bool MoveNext() { }

		[Address(RVA = "0xE6898C", Offset = "0xE6898C", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x600092F")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xE689CC", Offset = "0xE689CC", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000931")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xE68994", Offset = "0xE68994", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x6000930")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xE68848", Offset = "0xE68848", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x600092D")]
		private override void System.IDisposable.Dispose() { }

	}

	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000743")]
	private bool _isQuitting; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000744")]
	private PlayerLevel _playerNextLevel; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000745")]
	private SceneInfo _mainScene; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000746")]
	private int _sceneCount; //Field offset: 0x30
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x4000747")]
	private int _loadedSceneCount; //Field offset: 0x34
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000748")]
	private List<AsyncOperation> _sceneLoadingOperations; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000749")]
	private LevelBase _currentLevelAsync; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x400074A")]
	private LevelBase _finalScene; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x400074B")]
	private PlayerLevel _playerLevelAsync; //Field offset: 0x50
	[CompilerGenerated]
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x400074C")]
	private LevelBase <CurrentLevel>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x400074D")]
	private PlayerLevel <PlayerLevel>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x400074E")]
	private EventHandler<LevelEventArgs> levelLoaded; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x400074F")]
	public Action loaderFinish; //Field offset: 0x70

	[Token(Token = "0x14000009")]
	public event EventHandler<LevelEventArgs> levelLoaded
	{
		[Address(RVA = "0xE5E184", Offset = "0xE5E184", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x60008EB")]
		 add { } //Length: 176
		[Address(RVA = "0xE65278", Offset = "0xE65278", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x60008EC")]
		 remove { } //Length: 176
	}

	[Token(Token = "0x17000170")]
	public private LevelBase CurrentLevel
	{
		[Address(RVA = "0xE65258", Offset = "0xE65258", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60008E7")]
		 get { } //Length: 8
		[Address(RVA = "0xE65260", Offset = "0xE65260", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60008E8")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000171")]
	public private PlayerLevel PlayerLevel
	{
		[Address(RVA = "0xE65268", Offset = "0xE65268", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60008E9")]
		 get { } //Length: 8
		[Address(RVA = "0xE65270", Offset = "0xE65270", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60008EA")]
		private set { } //Length: 8
	}

	[Address(RVA = "0xE67B20", Offset = "0xE67B20", Length = "0x8")]
	[Token(Token = "0x6000908")]
	public LevelManager() { }

	[Address(RVA = "0xE66098", Offset = "0xE66098", Length = "0x1A4")]
	[Token(Token = "0x60008F3")]
	public void ActivateBedroom() { }

	[Address(RVA = "0xE5E184", Offset = "0xE5E184", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x60008EB")]
	public void add_levelLoaded(EventHandler<LevelEventArgs> value) { }

	[Address(RVA = "0xE667DC", Offset = "0xE667DC", Length = "0x108")]
	[Token(Token = "0x60008F8")]
	public void AllowLevelAsyncActivation() { }

	[Address(RVA = "0xE5C02C", Offset = "0xE5C02C", Length = "0x14")]
	[Token(Token = "0x60008ED")]
	public void ClearInfo() { }

	[Address(RVA = "0xE65258", Offset = "0xE65258", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60008E7")]
	public LevelBase get_CurrentLevel() { }

	[Address(RVA = "0xE65268", Offset = "0xE65268", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60008E9")]
	public PlayerLevel get_PlayerLevel() { }

	[Address(RVA = "0xE65328", Offset = "0xE65328", Length = "0xFC")]
	[Token(Token = "0x6000900")]
	private List<Scene> GetAllScenes() { }

	[Address(RVA = "0xE67580", Offset = "0xE67580", Length = "0x60")]
	[IteratorStateMachine(typeof(<HideLoading>d__42))]
	[Token(Token = "0x6000902")]
	private IEnumerator HideLoading() { }

	[Address(RVA = "0xE66C48", Offset = "0xE66C48", Length = "0x10C")]
	[Token(Token = "0x60008F9")]
	public bool LevelAsyncIsDone() { }

	[Address(RVA = "0xE65B24", Offset = "0xE65B24", Length = "0x474")]
	[Token(Token = "0x60008FC")]
	public void LoadFinalSceneAsync(LevelInfo level) { }

	[Address(RVA = "0xE65924", Offset = "0xE65924", Length = "0x200")]
	[Token(Token = "0x60008F4")]
	public void LoadLevel(PlayerLevel playerLevel) { }

	[Address(RVA = "0xE6652C", Offset = "0xE6652C", Length = "0x2B0")]
	[Token(Token = "0x60008F7")]
	public void LoadLevelAsync(LevelInfo level) { }

	[Address(RVA = "0xE66FC4", Offset = "0xE66FC4", Length = "0x164")]
	[Token(Token = "0x60008FB")]
	public void LoadLevelInEditor() { }

	[Address(RVA = "0xE668FC", Offset = "0xE668FC", Length = "0x6C")]
	[IteratorStateMachine(typeof(<LoadLevelScenes>d__29))]
	[Token(Token = "0x60008F5")]
	private IEnumerator LoadLevelScenes(LevelBase level) { }

	[Address(RVA = "0xE5C320", Offset = "0xE5C320", Length = "0x390")]
	[Token(Token = "0x60008EE")]
	public void LoadMenu() { }

	[Address(RVA = "0xE66990", Offset = "0xE66990", Length = "0x2B8")]
	[Token(Token = "0x60008F6")]
	public void LoadPlayerLevelAsync(PlayerLevel playerLevel) { }

	[Address(RVA = "0xE655B0", Offset = "0xE655B0", Length = "0x374")]
	[Token(Token = "0x60008F0")]
	public void LoadSavedGame(PlayerLevel playerLevel) { }

	[Address(RVA = "0xE67608", Offset = "0xE67608", Length = "0xC")]
	[Token(Token = "0x6000903")]
	private void OnApplicationQuit() { }

	[Address(RVA = "0xE67844", Offset = "0xE67844", Length = "0x24C")]
	[Token(Token = "0x6000905")]
	private void OnDisable() { }

	[Address(RVA = "0xE67614", Offset = "0xE67614", Length = "0x230")]
	[Token(Token = "0x6000904")]
	private void OnEnable() { }

	[Address(RVA = "0xE67A98", Offset = "0xE67A98", Length = "0x88")]
	[Token(Token = "0x6000907")]
	private void OnLevelChange() { }

	[Address(RVA = "0xE65424", Offset = "0xE65424", Length = "0x18C")]
	[Token(Token = "0x60008EF")]
	private void OnMenuLoaded(Scene scene, LoadSceneMode loadSceneMode) { }

	[Address(RVA = "0xE67A90", Offset = "0xE67A90", Length = "0x8")]
	[Token(Token = "0x6000906")]
	private void OnNextLevel(PlayerLevel nextLevel) { }

	[Address(RVA = "0xE67350", Offset = "0xE67350", Length = "0x228")]
	[Token(Token = "0x6000901")]
	private void OnSceneLoaded(Scene scene, LoadSceneMode loadSceneMode) { }

	[Address(RVA = "0xE65278", Offset = "0xE65278", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x60008EC")]
	public void remove_levelLoaded(EventHandler<LevelEventArgs> value) { }

	[Address(RVA = "0xE65260", Offset = "0xE65260", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60008E8")]
	private void set_CurrentLevel(LevelBase value) { }

	[Address(RVA = "0xE65270", Offset = "0xE65270", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60008EA")]
	private void set_PlayerLevel(PlayerLevel value) { }

	[Address(RVA = "0xE65F98", Offset = "0xE65F98", Length = "0x58")]
	[IteratorStateMachine(typeof(<ShowLives>d__25))]
	[Token(Token = "0x60008F1")]
	private IEnumerator ShowLives() { }

	[Address(RVA = "0xE65FF0", Offset = "0xE65FF0", Length = "0x58")]
	[IteratorStateMachine(typeof(<ShowTarget>d__26))]
	[Token(Token = "0x60008F2")]
	private IEnumerator ShowTarget() { }

	[Address(RVA = "0xE67138", Offset = "0xE67138", Length = "0x1A4")]
	[Token(Token = "0x60008FD")]
	public void StartFinalScene() { }

	[Address(RVA = "0xE66D54", Offset = "0xE66D54", Length = "0x1E4")]
	[Token(Token = "0x60008FA")]
	public void StartLevelAsync() { }

	[Address(RVA = "0xE6623C", Offset = "0xE6623C", Length = "0x2F0")]
	[Token(Token = "0x60008FF")]
	private void UnloadCurrentLevel() { }

	[Address(RVA = "0xE66F38", Offset = "0xE66F38", Length = "0x8C")]
	[Token(Token = "0x60008FE")]
	private void UpdateSubscribers() { }

}

