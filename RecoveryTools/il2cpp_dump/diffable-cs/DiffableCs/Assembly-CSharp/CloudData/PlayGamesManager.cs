namespace CloudData;

[Token(Token = "0x20002E7")]
public class PlayGamesManager
{
	[CompilerGenerated]
	[Token(Token = "0x20002E8")]
	private sealed class <>c__DisplayClass10_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000C2C")]
		public TaskCompletionSource<Boolean> promise; //Field offset: 0x10

		[Address(RVA = "0xEAACD0", Offset = "0xEAACD0", Length = "0x8")]
		[Token(Token = "0x6001007")]
		public <>c__DisplayClass10_0() { }

		[Address(RVA = "0xEAACD8", Offset = "0xEAACD8", Length = "0x68")]
		[Token(Token = "0x6001008")]
		internal void <AuthenticateAsync>b__0(SignInStatus result) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x20002E9")]
	private sealed class <>c__DisplayClass12_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000C2D")]
		public TaskCompletionSource<ISavedGameMetadata> promise; //Field offset: 0x10

		[Address(RVA = "0xEAAD40", Offset = "0xEAAD40", Length = "0x8")]
		[Token(Token = "0x6001009")]
		public <>c__DisplayClass12_0() { }

		[Address(RVA = "0xEAAD48", Offset = "0xEAAD48", Length = "0x88")]
		[Token(Token = "0x600100A")]
		internal void <OpenGameAsync>b__0(SavedGameRequestStatus status, ISavedGameMetadata game) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x20002EA")]
	private sealed class <>c__DisplayClass13_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000C2E")]
		public TaskCompletionSource<Byte[]> promise; //Field offset: 0x10

		[Address(RVA = "0xEAADD0", Offset = "0xEAADD0", Length = "0x8")]
		[Token(Token = "0x600100B")]
		public <>c__DisplayClass13_0() { }

		[Address(RVA = "0xEAADD8", Offset = "0xEAADD8", Length = "0x88")]
		[Token(Token = "0x600100C")]
		internal void <LoadGameDataAsync>b__0(SavedGameRequestStatus status, Byte[] bytes) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x20002EB")]
	private sealed class <>c__DisplayClass15_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000C2F")]
		public TaskCompletionSource<ISavedGameMetadata> promise; //Field offset: 0x10

		[Address(RVA = "0xEAAE60", Offset = "0xEAAE60", Length = "0x8")]
		[Token(Token = "0x600100D")]
		public <>c__DisplayClass15_0() { }

		[Address(RVA = "0xEAAE68", Offset = "0xEAAE68", Length = "0x88")]
		[Token(Token = "0x600100E")]
		internal void <SaveGameDataAsync>b__0(SavedGameRequestStatus status, ISavedGameMetadata m) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x20002EC")]
	private struct <AuthenticateAsync>d__10 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000C30")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000C31")]
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000C32")]
		public PlayGamesManager <>4__this; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000C33")]
		private TaskAwaiter<Boolean> <>u__1; //Field offset: 0x28

		[Address(RVA = "0xEAAEF0", Offset = "0xEAAEF0", Length = "0x328")]
		[Token(Token = "0x600100F")]
		private override void MoveNext() { }

		[Address(RVA = "0xEAB218", Offset = "0xEAB218", Length = "0x68")]
		[DebuggerHidden]
		[Token(Token = "0x6001010")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x20002ED")]
	private struct <DeleteGame>d__16 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000C34")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000C35")]
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000C36")]
		public PlayGamesManager <>4__this; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000C37")]
		public string filename; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000C38")]
		private TaskAwaiter<ISavedGameMetadata> <>u__1; //Field offset: 0x38

		[Address(RVA = "0xEAB280", Offset = "0xEAB280", Length = "0x290")]
		[Token(Token = "0x6001011")]
		private override void MoveNext() { }

		[Address(RVA = "0xEAB510", Offset = "0xEAB510", Length = "0xC")]
		[DebuggerHidden]
		[Token(Token = "0x6001012")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x20002EE")]
	private struct <LoadGameAsync>d__11 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000C39")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000C3A")]
		public AsyncTaskMethodBuilder<Byte[]> <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000C3B")]
		public PlayGamesManager <>4__this; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000C3C")]
		public string filename; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000C3D")]
		private TaskAwaiter<ISavedGameMetadata> <>u__1; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000C3E")]
		private TaskAwaiter<Byte[]> <>u__2; //Field offset: 0x38

		[Address(RVA = "0xEAB51C", Offset = "0xEAB51C", Length = "0x364")]
		[Token(Token = "0x6001013")]
		private override void MoveNext() { }

		[Address(RVA = "0xEAB880", Offset = "0xEAB880", Length = "0x7C")]
		[DebuggerHidden]
		[Token(Token = "0x6001014")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x20002EF")]
	private struct <LoadGameDataAsync>d__13 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000C3F")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000C40")]
		public AsyncTaskMethodBuilder<Byte[]> <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000C41")]
		public PlayGamesManager <>4__this; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000C42")]
		public ISavedGameMetadata game; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000C43")]
		private TaskAwaiter<Byte[]> <>u__1; //Field offset: 0x30

		[Address(RVA = "0xEAB8FC", Offset = "0xEAB8FC", Length = "0x3E0")]
		[Token(Token = "0x6001015")]
		private override void MoveNext() { }

		[Address(RVA = "0xEABCDC", Offset = "0xEABCDC", Length = "0x7C")]
		[DebuggerHidden]
		[Token(Token = "0x6001016")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x20002F0")]
	private struct <OpenGameAsync>d__12 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000C44")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000C45")]
		public AsyncTaskMethodBuilder<ISavedGameMetadata> <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000C46")]
		public PlayGamesManager <>4__this; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000C47")]
		public string filename; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000C48")]
		private TaskAwaiter<ISavedGameMetadata> <>u__1; //Field offset: 0x30

		[Address(RVA = "0xEABD58", Offset = "0xEABD58", Length = "0x3E4")]
		[Token(Token = "0x6001017")]
		private override void MoveNext() { }

		[Address(RVA = "0xEAC13C", Offset = "0xEAC13C", Length = "0x7C")]
		[DebuggerHidden]
		[Token(Token = "0x6001018")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x20002F1")]
	private struct <SaveGameAsync>d__14 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000C49")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000C4A")]
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000C4B")]
		public PlayGamesManager <>4__this; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000C4C")]
		public string filename; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000C4D")]
		public Byte[] data; //Field offset: 0x38
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000C4E")]
		private TaskAwaiter<ISavedGameMetadata> <>u__1; //Field offset: 0x40
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000C4F")]
		private TaskAwaiter <>u__2; //Field offset: 0x48

		[Address(RVA = "0xEAC1B8", Offset = "0xEAC1B8", Length = "0x2A4")]
		[Token(Token = "0x6001019")]
		private override void MoveNext() { }

		[Address(RVA = "0xEAC45C", Offset = "0xEAC45C", Length = "0xC")]
		[DebuggerHidden]
		[Token(Token = "0x600101A")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x20002F2")]
	private struct <SaveGameDataAsync>d__15 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000C50")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000C51")]
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000C52")]
		public PlayGamesManager <>4__this; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000C53")]
		public ISavedGameMetadata game; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000C54")]
		public Byte[] data; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000C55")]
		private TaskAwaiter<ISavedGameMetadata> <>u__1; //Field offset: 0x38

		[Address(RVA = "0xEAC468", Offset = "0xEAC468", Length = "0x4B0")]
		[Token(Token = "0x600101B")]
		private override void MoveNext() { }

		[Address(RVA = "0xEAC918", Offset = "0xEAC918", Length = "0x68")]
		[DebuggerHidden]
		[Token(Token = "0x600101C")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x4000C2A")]
	private static readonly PlayGamesManager <Default>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000C2B")]
	private PlayGamesPlatform <PlayGamesPlatform>k__BackingField; //Field offset: 0x10

	[Token(Token = "0x170002EB")]
	public static PlayGamesManager Default
	{
		[Address(RVA = "0xEAA828", Offset = "0xEAA828", Length = "0x58")]
		[CompilerGenerated]
		[Token(Token = "0x6000FF7")]
		 get { } //Length: 88
	}

	[Token(Token = "0x170002EC")]
	private PlayGamesPlatform PlayGamesPlatform
	{
		[Address(RVA = "0xEAA880", Offset = "0xEAA880", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000FF8")]
		private get { } //Length: 8
		[Address(RVA = "0xEAA888", Offset = "0xEAA888", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000FF9")]
		private set { } //Length: 8
	}

	[Token(Token = "0x170002ED")]
	private ISavedGameClient SavedGameClient
	{
		[Address(RVA = "0xEAA890", Offset = "0xEAA890", Length = "0x18")]
		[Token(Token = "0x6000FFA")]
		private get { } //Length: 24
	}

	[Address(RVA = "0xEAAC74", Offset = "0xEAAC74", Length = "0x5C")]
	[Token(Token = "0x6001006")]
	private static PlayGamesManager() { }

	[Address(RVA = "0xEAAC6C", Offset = "0xEAAC6C", Length = "0x8")]
	[Token(Token = "0x6001005")]
	public PlayGamesManager() { }

	[Address(RVA = "0xEAA6F0", Offset = "0xEAA6F0", Length = "0xBC")]
	[AsyncStateMachine(typeof(<AuthenticateAsync>d__10))]
	[Token(Token = "0x6000FFC")]
	public Task AuthenticateAsync() { }

	[Address(RVA = "0xEA8AF0", Offset = "0xEA8AF0", Length = "0x98")]
	[AsyncStateMachine(typeof(<DeleteGame>d__16))]
	[Token(Token = "0x6001002")]
	public void DeleteGame(string filename) { }

	[Address(RVA = "0xEAA828", Offset = "0xEAA828", Length = "0x58")]
	[CompilerGenerated]
	[Token(Token = "0x6000FF7")]
	public static PlayGamesManager get_Default() { }

	[Address(RVA = "0xEAA880", Offset = "0xEAA880", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000FF8")]
	private PlayGamesPlatform get_PlayGamesPlatform() { }

	[Address(RVA = "0xEAA890", Offset = "0xEAA890", Length = "0x18")]
	[Token(Token = "0x6000FFA")]
	private ISavedGameClient get_SavedGameClient() { }

	[Address(RVA = "0xEAA680", Offset = "0xEAA680", Length = "0x70")]
	[Token(Token = "0x6000FFB")]
	public void Init() { }

	[Address(RVA = "0xEA9690", Offset = "0xEA9690", Length = "0xF4")]
	[AsyncStateMachine(typeof(<LoadGameAsync>d__11))]
	[Token(Token = "0x6000FFD")]
	public Task<Byte[]> LoadGameAsync(string filename) { }

	[Address(RVA = "0xEAA9A0", Offset = "0xEAA9A0", Length = "0xF8")]
	[AsyncStateMachine(typeof(<LoadGameDataAsync>d__13))]
	[Token(Token = "0x6000FFF")]
	private Task<Byte[]> LoadGameDataAsync(ISavedGameMetadata game) { }

	[Address(RVA = "0xEAAB68", Offset = "0xEAAB68", Length = "0x104")]
	[Token(Token = "0x6001003")]
	private static void OnAuthRequestComplete(SignInStatus status, TaskCompletionSource<Boolean> promise) { }

	[Address(RVA = "0xF44298", Offset = "0xF44298", Length = "0x174")]
	[Token(Token = "0x6001004")]
	private static void OnSavedGameRequestComplete(SavedGameRequestStatus status, TResult result, TaskCompletionSource<TResult> promise) { }

	[Address(RVA = "0xEAA8A8", Offset = "0xEAA8A8", Length = "0xF8")]
	[AsyncStateMachine(typeof(<OpenGameAsync>d__12))]
	[Token(Token = "0x6000FFE")]
	private Task<ISavedGameMetadata> OpenGameAsync(string filename) { }

	[Address(RVA = "0xEA88F0", Offset = "0xEA88F0", Length = "0xA4")]
	[AsyncStateMachine(typeof(<SaveGameAsync>d__14))]
	[Token(Token = "0x6001000")]
	public void SaveGameAsync(string filename, Byte[] data) { }

	[Address(RVA = "0xEAAA98", Offset = "0xEAAA98", Length = "0xD0")]
	[AsyncStateMachine(typeof(<SaveGameDataAsync>d__15))]
	[Token(Token = "0x6001001")]
	private Task SaveGameDataAsync(ISavedGameMetadata game, Byte[] data) { }

	[Address(RVA = "0xEAA888", Offset = "0xEAA888", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000FF9")]
	private void set_PlayGamesPlatform(PlayGamesPlatform value) { }

}

