namespace GooglePlayGames.Android;

[Token(Token = "0x200005A")]
internal class AndroidSavedGameClient : ISavedGameClient
{
	[CompilerGenerated]
	[Token(Token = "0x200005C")]
	private sealed class <>c__DisplayClass10_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40000E5")]
		public Action<SavedGameRequestStatus, List`1<ISavedGameMetadata>> callback; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40000E6")]
		public AndroidSavedGameClient <>4__this; //Field offset: 0x18

		[Address(RVA = "0x10EC30C", Offset = "0x10EC30C", Length = "0x8")]
		[Token(Token = "0x60001C6")]
		public <>c__DisplayClass10_0() { }

		[Address(RVA = "0x10ED768", Offset = "0x10ED768", Length = "0x634")]
		[Token(Token = "0x60001C7")]
		internal void <FetchAllSavedGames>b__0(AndroidJavaObject annotatedData) { }

		[Address(RVA = "0x10EDD9C", Offset = "0x10EDD9C", Length = "0x1D8")]
		[Token(Token = "0x60001C8")]
		internal void <FetchAllSavedGames>b__1(AndroidJavaObject exception) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200005D")]
	private sealed class <>c__DisplayClass12_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40000E7")]
		public ConflictCallback conflictCallback; //Field offset: 0x10

		[Address(RVA = "0x10EC4E4", Offset = "0x10EC4E4", Length = "0x8")]
		[Token(Token = "0x60001C9")]
		public <>c__DisplayClass12_0() { }

		[Address(RVA = "0x10EDF74", Offset = "0x10EDF74", Length = "0x140")]
		[Token(Token = "0x60001CA")]
		internal void <ToOnGameThread>b__0(IConflictResolver resolver, ISavedGameMetadata original, Byte[] originalData, ISavedGameMetadata unmerged, Byte[] unmergedData) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200005E")]
	private sealed class <>c__DisplayClass12_1
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40000E8")]
		public IConflictResolver resolver; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40000E9")]
		public ISavedGameMetadata original; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40000EA")]
		public Byte[] originalData; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40000EB")]
		public ISavedGameMetadata unmerged; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40000EC")]
		public Byte[] unmergedData; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x40000ED")]
		public <>c__DisplayClass12_0 CS$<>8__locals1; //Field offset: 0x38

		[Address(RVA = "0x10EE0B4", Offset = "0x10EE0B4", Length = "0x8")]
		[Token(Token = "0x60001CB")]
		public <>c__DisplayClass12_1() { }

		[Address(RVA = "0x10EE0BC", Offset = "0x10EE0BC", Length = "0x3C")]
		[Token(Token = "0x60001CC")]
		internal void <ToOnGameThread>b__1() { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200005F")]
	private sealed class <>c__DisplayClass16_0
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000EE")]
		public Action<T1, T2> toConvert; //Field offset: 0x0

		[Address(RVA = "0xF6C3DC", Offset = "0xF6C3DC", Length = "0x8")]
		[Token(Token = "0x60001CD")]
		public <>c__DisplayClass16_0`2() { }

		[Address(RVA = "0xF6C3E4", Offset = "0xF6C3E4", Length = "0x224")]
		[Token(Token = "0x60001CE")]
		internal void <ToOnGameThread>b__0(T1 val1, T2 val2) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000060")]
	private sealed class <>c__DisplayClass16_1
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000EF")]
		public T1 val1; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000F0")]
		public T2 val2; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000F1")]
		public <>c__DisplayClass16_0<T1, T2> CS$<>8__locals1; //Field offset: 0x0

		[Address(RVA = "0xF6C608", Offset = "0xF6C608", Length = "0x8")]
		[Token(Token = "0x60001CF")]
		public <>c__DisplayClass16_1`2() { }

		[Address(RVA = "0xF6C610", Offset = "0xF6C610", Length = "0x164")]
		[Token(Token = "0x60001D0")]
		internal void <ToOnGameThread>b__1() { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000061")]
	private sealed class <>c__DisplayClass4_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40000F2")]
		public ConflictResolutionStrategy resolutionStrategy; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40000F3")]
		public Action<SavedGameRequestStatus, ISavedGameMetadata> completedCallback; //Field offset: 0x18

		[Address(RVA = "0x10EA3C4", Offset = "0x10EA3C4", Length = "0x8")]
		[Token(Token = "0x60001D1")]
		public <>c__DisplayClass4_0() { }

		[Address(RVA = "0x10EE0F8", Offset = "0x10EE0F8", Length = "0x39C")]
		[Token(Token = "0x60001D2")]
		internal void <OpenWithAutomaticConflictResolution>b__0(IConflictResolver resolver, ISavedGameMetadata original, Byte[] originalData, ISavedGameMetadata unmerged, Byte[] unmergedData) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000062")]
	private sealed class <>c__DisplayClass6_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40000F4")]
		public AndroidSavedGameClient <>4__this; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40000F5")]
		public Action<SavedGameRequestStatus, ISavedGameMetadata> completedCallback; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40000F6")]
		public string filename; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40000F7")]
		public DataSource source; //Field offset: 0x28
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x40000F8")]
		public ConflictResolutionStrategy resolutionStrategy; //Field offset: 0x2C
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40000F9")]
		public bool prefetchDataOnConflict; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x40000FA")]
		public ConflictCallback conflictCallback; //Field offset: 0x38
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x40000FB")]
		public Action <>9__2; //Field offset: 0x40

		[Address(RVA = "0x10EAA54", Offset = "0x10EAA54", Length = "0x8")]
		[Token(Token = "0x60001D3")]
		public <>c__DisplayClass6_0() { }

		[Address(RVA = "0x10EE494", Offset = "0x10EE494", Length = "0x708")]
		[Token(Token = "0x60001D4")]
		internal void <InternalOpen>b__0(AndroidJavaObject dataOrConflict) { }

		[Address(RVA = "0x10EED54", Offset = "0x10EED54", Length = "0x194")]
		[Token(Token = "0x60001D6")]
		internal void <InternalOpen>b__1(AndroidJavaObject exception) { }

		[Address(RVA = "0x10EED2C", Offset = "0x10EED2C", Length = "0x28")]
		[Token(Token = "0x60001D5")]
		internal void <InternalOpen>b__2() { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000063")]
	private sealed class <>c__DisplayClass9_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40000FC")]
		public Action<SavedGameRequestStatus, ISavedGameMetadata> callback; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40000FD")]
		public AndroidSavedGameClient <>4__this; //Field offset: 0x18

		[Address(RVA = "0x10EB5F8", Offset = "0x10EB5F8", Length = "0x8")]
		[Token(Token = "0x60001D7")]
		public <>c__DisplayClass9_0() { }

		[Address(RVA = "0x10EEEE8", Offset = "0x10EEEE8", Length = "0xD4")]
		[Token(Token = "0x60001D8")]
		internal void <CommitUpdate>b__0(AndroidJavaObject snapshotMetadata) { }

		[Address(RVA = "0x10EEFBC", Offset = "0x10EEFBC", Length = "0x194")]
		[Token(Token = "0x60001D9")]
		internal void <CommitUpdate>b__1(AndroidJavaObject exception) { }

	}

	[Token(Token = "0x200005B")]
	private class AndroidConflictResolver : IConflictResolver
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40000DE")]
		private readonly AndroidJavaObject mSnapshotsClient; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40000DF")]
		private readonly AndroidJavaObject mConflict; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40000E0")]
		private readonly AndroidSnapshotMetadata mOriginal; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40000E1")]
		private readonly AndroidSnapshotMetadata mUnmerged; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40000E2")]
		private readonly Action<SavedGameRequestStatus, ISavedGameMetadata> mCompleteCallback; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x40000E3")]
		private readonly Action mRetryFileOpen; //Field offset: 0x38
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x40000E4")]
		private readonly AndroidSavedGameClient mAndroidSavedGameClient; //Field offset: 0x40

		[Address(RVA = "0x10EC57C", Offset = "0x10EC57C", Length = "0x160")]
		[Token(Token = "0x60001BF")]
		internal AndroidConflictResolver(AndroidSavedGameClient androidSavedGameClient, AndroidJavaObject snapshotClient, AndroidJavaObject conflict, AndroidSnapshotMetadata original, AndroidSnapshotMetadata unmerged, Action<SavedGameRequestStatus, ISavedGameMetadata> completeCallback, Action retryOpen) { }

		[Address(RVA = "0x10ED5B4", Offset = "0x10ED5B4", Length = "0x20")]
		[CompilerGenerated]
		[Token(Token = "0x60001C4")]
		private void <ChooseMetadata>b__9_0(AndroidJavaObject dataOrConflict) { }

		[Address(RVA = "0x10ED5D4", Offset = "0x10ED5D4", Length = "0x194")]
		[CompilerGenerated]
		[Token(Token = "0x60001C5")]
		private void <ChooseMetadata>b__9_1(AndroidJavaObject exception) { }

		[Address(RVA = "0x10ED400", Offset = "0x10ED400", Length = "0x20")]
		[CompilerGenerated]
		[Token(Token = "0x60001C2")]
		private void <ResolveConflict>b__8_0(AndroidJavaObject dataOrConflict) { }

		[Address(RVA = "0x10ED420", Offset = "0x10ED420", Length = "0x194")]
		[CompilerGenerated]
		[Token(Token = "0x60001C3")]
		private void <ResolveConflict>b__8_1(AndroidJavaObject exception) { }

		[Address(RVA = "0x10ECFD4", Offset = "0x10ECFD4", Length = "0x42C")]
		[Token(Token = "0x60001C1")]
		public override void ChooseMetadata(ISavedGameMetadata chosenMetadata) { }

		[Address(RVA = "0x10EC6DC", Offset = "0x10EC6DC", Length = "0x8F8")]
		[Token(Token = "0x60001C0")]
		public override void ResolveConflict(ISavedGameMetadata chosenMetadata, SavedGameMetadataUpdate metadataUpdate, Byte[] updatedData) { }

	}

	[Token(Token = "0x40000DB")]
	private static readonly Regex ValidFilenameRegex; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40000DC")]
	private AndroidJavaObject mSnapshotsClient; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40000DD")]
	private AndroidClient mAndroidClient; //Field offset: 0x18

	[Address(RVA = "0x10EC4EC", Offset = "0x10EC4EC", Length = "0x90")]
	[Token(Token = "0x60001BE")]
	private static AndroidSavedGameClient() { }

	[Address(RVA = "0x10DC85C", Offset = "0x10DC85C", Length = "0x234")]
	[Token(Token = "0x60001B1")]
	public AndroidSavedGameClient(AndroidClient androidClient) { }

	[Address(RVA = "0x10EB600", Offset = "0x10EB600", Length = "0x9C8")]
	[Token(Token = "0x60001BC")]
	private static AndroidJavaObject AsMetadataChange(SavedGameMetadataUpdate update) { }

	[Address(RVA = "0x10EAF54", Offset = "0x10EAF54", Length = "0x6A4")]
	[Token(Token = "0x60001B7")]
	public override void CommitUpdate(ISavedGameMetadata metadata, SavedGameMetadataUpdate updateForMetadata, Byte[] updatedBinaryData, Action<SavedGameRequestStatus, ISavedGameMetadata> callback) { }

	[Address(RVA = "0x10EC314", Offset = "0x10EC314", Length = "0x1D0")]
	[Token(Token = "0x60001B9")]
	public override void Delete(ISavedGameMetadata metadata) { }

	[Address(RVA = "0x10EBFC8", Offset = "0x10EBFC8", Length = "0x344")]
	[Token(Token = "0x60001B8")]
	public override void FetchAllSavedGames(DataSource source, Action<SavedGameRequestStatus, List`1<ISavedGameMetadata>> callback) { }

	[Address(RVA = "0x10EA4F4", Offset = "0x10EA4F4", Length = "0x384")]
	[Token(Token = "0x60001B4")]
	private void InternalOpen(string filename, DataSource source, ConflictResolutionStrategy resolutionStrategy, bool prefetchDataOnConflict, ConflictCallback conflictCallback, Action<SavedGameRequestStatus, ISavedGameMetadata> completedCallback) { }

	[Address(RVA = "0x10EA474", Offset = "0x10EA474", Length = "0x80")]
	[Token(Token = "0x60001BB")]
	internal static bool IsValidFilename(string filename) { }

	[Address(RVA = "0x10EA17C", Offset = "0x10EA17C", Length = "0x248")]
	[Token(Token = "0x60001B2")]
	public override void OpenWithAutomaticConflictResolution(string filename, DataSource source, ConflictResolutionStrategy resolutionStrategy, Action<SavedGameRequestStatus, ISavedGameMetadata> completedCallback) { }

	[Address(RVA = "0x10EA878", Offset = "0x10EA878", Length = "0x1DC")]
	[Token(Token = "0x60001B3")]
	public override void OpenWithManualConflictResolution(string filename, DataSource source, bool prefetchDataOnConflict, ConflictCallback conflictCallback, Action<SavedGameRequestStatus, ISavedGameMetadata> completedCallback) { }

	[Address(RVA = "0x10EAA5C", Offset = "0x10EAA5C", Length = "0x28C")]
	[Token(Token = "0x60001B5")]
	public override void ReadBinaryData(ISavedGameMetadata metadata, Action<SavedGameRequestStatus, Byte[]> completedCallback) { }

	[Address(RVA = "0x10EADE0", Offset = "0x10EADE0", Length = "0x174")]
	[Token(Token = "0x60001B6")]
	public override void ShowSelectSavedGameUI(string uiTitle, uint maxDisplayedSavedGames, bool showCreateSaveUI, bool showDeleteSaveUI, Action<SelectUIStatus, ISavedGameMetadata> callback) { }

	[Address(RVA = "0x10EA3CC", Offset = "0x10EA3CC", Length = "0xA8")]
	[Token(Token = "0x60001BA")]
	private ConflictCallback ToOnGameThread(ConflictCallback conflictCallback) { }

	[Address(RVA = "0xEF89F8", Offset = "0xEF89F8", Length = "0x98")]
	[Token(Token = "0x60001BD")]
	private static Action<T1, T2> ToOnGameThread(Action<T1, T2> toConvert) { }

}

