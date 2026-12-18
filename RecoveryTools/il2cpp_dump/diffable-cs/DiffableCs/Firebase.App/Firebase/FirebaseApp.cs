namespace Firebase;

[Token(Token = "0x200001A")]
public sealed class FirebaseApp : IDisposable
{
	[CompilerGenerated]
	[Token(Token = "0x200001D")]
	private sealed class <>c
	{
		[Token(Token = "0x4000053")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x4000054")]
		public static CreateDelegate <>9__15_0; //Field offset: 0x8
		[Token(Token = "0x4000055")]
		public static Func<Boolean> <>9__48_0; //Field offset: 0x10
		[Token(Token = "0x4000056")]
		public static Func<DependencyStatus> <>9__56_0; //Field offset: 0x18
		[Token(Token = "0x4000057")]
		public static Func<Task, Task`1<DependencyStatus>> <>9__57_1; //Field offset: 0x20
		[Token(Token = "0x4000058")]
		public static Func<Task`1<DependencyStatus>, Task`1<DependencyStatus>> <>9__57_0; //Field offset: 0x28
		[Token(Token = "0x4000059")]
		public static Action<Task> <>9__60_1; //Field offset: 0x30

		[Address(RVA = "0xEDFDD8", Offset = "0xEDFDD8", Length = "0x5C")]
		[Token(Token = "0x60000CC")]
		private static <>c() { }

		[Address(RVA = "0xEDFE34", Offset = "0xEDFE34", Length = "0x8")]
		[Token(Token = "0x60000CD")]
		public <>c() { }

		[Address(RVA = "0xEDFF54", Offset = "0xEDFF54", Length = "0x184")]
		[Token(Token = "0x60000D1")]
		internal Task<DependencyStatus> <CheckAndFixDependenciesAsync>b__57_0(Task<DependencyStatus> checkTask) { }

		[Address(RVA = "0xEE00D8", Offset = "0xEE00D8", Length = "0x4C")]
		[Token(Token = "0x60000D2")]
		internal Task<DependencyStatus> <CheckAndFixDependenciesAsync>b__57_1(Task t) { }

		[Address(RVA = "0xEDFED4", Offset = "0xEDFED4", Length = "0x80")]
		[Token(Token = "0x60000D0")]
		internal DependencyStatus <CheckDependenciesAsync>b__56_0() { }

		[Address(RVA = "0xEDFE3C", Offset = "0xEDFE3C", Length = "0x4C")]
		[Token(Token = "0x60000CE")]
		internal FirebaseApp <Create>b__15_0() { }

		[Address(RVA = "0xEDFE88", Offset = "0xEDFE88", Length = "0x4C")]
		[Token(Token = "0x60000CF")]
		internal bool <CreateAndTrack>b__48_0() { }

		[Address(RVA = "0xEE0124", Offset = "0xEE0124", Length = "0x98")]
		[Token(Token = "0x60000D3")]
		internal void <FixDependenciesAsync>b__60_1(Task t) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200001E")]
	private sealed class <>c__DisplayClass58_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400005A")]
		public DependencyStatus status; //Field offset: 0x10

		[Address(RVA = "0xEDF23C", Offset = "0xEDF23C", Length = "0x8")]
		[Token(Token = "0x60000D4")]
		public <>c__DisplayClass58_0() { }

		[Address(RVA = "0xEE01BC", Offset = "0xEE01BC", Length = "0x58")]
		[Token(Token = "0x60000D5")]
		internal void <CheckDependencies>b__0() { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200001F")]
	private sealed class <>c__DisplayClass60_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400005B")]
		public Task task; //Field offset: 0x10

		[Address(RVA = "0xEDF5F0", Offset = "0xEDF5F0", Length = "0x8")]
		[Token(Token = "0x60000D6")]
		public <>c__DisplayClass60_0() { }

		[Address(RVA = "0xEE0214", Offset = "0xEE0214", Length = "0x100")]
		[Token(Token = "0x60000D7")]
		internal void <FixDependenciesAsync>b__0() { }

	}

	[Token(Token = "0x200001C")]
	private sealed class CreateDelegate : MulticastDelegate
	{

		[Address(RVA = "0xEDC5C4", Offset = "0xEDC5C4", Length = "0x88")]
		[Token(Token = "0x60000CA")]
		public CreateDelegate(object object, IntPtr method) { }

		[Address(RVA = "0xEDFDC4", Offset = "0xEDFDC4", Length = "0x14")]
		[Token(Token = "0x60000CB")]
		public override FirebaseApp Invoke() { }

	}

	[Token(Token = "0x200001B")]
	internal class EnableModuleParams
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000050")]
		private string <CppModuleName>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000051")]
		private string <CSharpClassName>k__BackingField; //Field offset: 0x18
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000052")]
		private bool <AlwaysEnable>k__BackingField; //Field offset: 0x20

		[Token(Token = "0x1700001D")]
		public bool AlwaysEnable
		{
			[Address(RVA = "0xEDFDB4", Offset = "0xEDFDB4", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x60000C7")]
			 get { } //Length: 8
			[Address(RVA = "0xEDFDBC", Offset = "0xEDFDBC", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x60000C8")]
			 set { } //Length: 8
		}

		[Token(Token = "0x1700001B")]
		public string CppModuleName
		{
			[Address(RVA = "0xEDFD94", Offset = "0xEDFD94", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x60000C3")]
			 get { } //Length: 8
			[Address(RVA = "0xEDFD9C", Offset = "0xEDFD9C", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x60000C4")]
			 set { } //Length: 8
		}

		[Token(Token = "0x1700001C")]
		public string CSharpClassName
		{
			[Address(RVA = "0xEDFDA4", Offset = "0xEDFDA4", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x60000C5")]
			 get { } //Length: 8
			[Address(RVA = "0xEDFDAC", Offset = "0xEDFDAC", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x60000C6")]
			 set { } //Length: 8
		}

		[Address(RVA = "0xEDE320", Offset = "0xEDE320", Length = "0x3C")]
		[Token(Token = "0x60000C9")]
		public EnableModuleParams(string csharp, string cpp, bool always = false) { }

		[Address(RVA = "0xEDFDB4", Offset = "0xEDFDB4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000C7")]
		public bool get_AlwaysEnable() { }

		[Address(RVA = "0xEDFD94", Offset = "0xEDFD94", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000C3")]
		public string get_CppModuleName() { }

		[Address(RVA = "0xEDFDA4", Offset = "0xEDFDA4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000C5")]
		public string get_CSharpClassName() { }

		[Address(RVA = "0xEDFDBC", Offset = "0xEDFDBC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000C8")]
		public void set_AlwaysEnable(bool value) { }

		[Address(RVA = "0xEDFD9C", Offset = "0xEDFD9C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000C4")]
		public void set_CppModuleName(string value) { }

		[Address(RVA = "0xEDFDAC", Offset = "0xEDFDAC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000C6")]
		public void set_CSharpClassName(string value) { }

	}

	[Token(Token = "0x4000043")]
	internal static readonly object disposeLock; //Field offset: 0x0
	[Token(Token = "0x4000046")]
	private static Dictionary<String, FirebaseApp> nameToProxy; //Field offset: 0x8
	[Token(Token = "0x4000047")]
	private static Dictionary<IntPtr, FirebaseApp> cPtrToProxy; //Field offset: 0x10
	[Token(Token = "0x4000048")]
	private static bool AppUtilCallbacksInitialized; //Field offset: 0x18
	[Token(Token = "0x4000049")]
	private static object AppUtilCallbacksLock; //Field offset: 0x20
	[Token(Token = "0x400004A")]
	private static bool PreventOnAllAppsDestroyed; //Field offset: 0x28
	[Token(Token = "0x400004B")]
	private static bool crashlyticsInitializationAttempted; //Field offset: 0x29
	[Token(Token = "0x400004C")]
	private static bool userAgentRegistered; //Field offset: 0x2A
	[Token(Token = "0x400004D")]
	private static int CheckDependenciesThread; //Field offset: 0x2C
	[Token(Token = "0x400004E")]
	private static object CheckDependenciesThreadLock; //Field offset: 0x30
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000041")]
	private HandleRef swigCPtr; //Field offset: 0x10
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000042")]
	private bool swigCMemOwn; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000044")]
	private string name; //Field offset: 0x28
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000045")]
	private EventHandler AppDisposed; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400004F")]
	private FirebaseAppPlatform appPlatform; //Field offset: 0x38

	[Token(Token = "0x14000001")]
	internal event EventHandler AppDisposed
	{
		[Address(RVA = "0xEDD348", Offset = "0xEDD348", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x60000AA")]
		internal add { } //Length: 156
		[Address(RVA = "0xEDD3E4", Offset = "0xEDD3E4", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x60000AB")]
		internal remove { } //Length: 156
	}

	[Token(Token = "0x17000016")]
	public static FirebaseApp DefaultInstance
	{
		[Address(RVA = "0xEDC030", Offset = "0xEDC030", Length = "0x74")]
		[Token(Token = "0x60000A5")]
		 get { } //Length: 116
	}

	[Token(Token = "0x1700001A")]
	public static string DefaultName
	{
		[Address(RVA = "0xEDC0A4", Offset = "0xEDC0A4", Length = "0xB8")]
		[Token(Token = "0x60000C2")]
		 get { } //Length: 184
	}

	[Token(Token = "0x17000018")]
	public static LogLevel LogLevel
	{
		[Address(RVA = "0xEDD298", Offset = "0xEDD298", Length = "0x4C")]
		[Token(Token = "0x60000A9")]
		 get { } //Length: 76
	}

	[Token(Token = "0x17000017")]
	public string Name
	{
		[Address(RVA = "0xEDD214", Offset = "0xEDD214", Length = "0x2C")]
		[Token(Token = "0x60000A8")]
		 get { } //Length: 44
	}

	[Token(Token = "0x17000019")]
	internal string NameInternal
	{
		[Address(RVA = "0xEDB9E8", Offset = "0xEDB9E8", Length = "0xC8")]
		[Token(Token = "0x60000BC")]
		internal get { } //Length: 200
	}

	[Address(RVA = "0xEDBD54", Offset = "0xEDBD54", Length = "0x190")]
	[Token(Token = "0x60000A3")]
	private static FirebaseApp() { }

	[Address(RVA = "0xEDB7CC", Offset = "0xEDB7CC", Length = "0x58")]
	[Token(Token = "0x600009E")]
	internal FirebaseApp(IntPtr cPtr, bool cMemoryOwn) { }

	[Address(RVA = "0xEDD348", Offset = "0xEDD348", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x60000AA")]
	internal void add_AppDisposed(EventHandler value) { }

	[Address(RVA = "0xEDD480", Offset = "0xEDD480", Length = "0x1A4")]
	[Token(Token = "0x60000AC")]
	private void AddReference() { }

	[Address(RVA = "0xEDE9E0", Offset = "0xEDE9E0", Length = "0xB4")]
	[Token(Token = "0x60000C1")]
	internal static void AppSetDefaultConfigPath(string path) { }

	[Address(RVA = "0xEDF028", Offset = "0xEDF028", Length = "0x144")]
	[Token(Token = "0x60000B7")]
	public static Task<DependencyStatus> CheckAndFixDependenciesAsync() { }

	[Address(RVA = "0xEDF16C", Offset = "0xEDF16C", Length = "0xD0")]
	[Token(Token = "0x60000B8")]
	private static DependencyStatus CheckDependencies() { }

	[Address(RVA = "0xEDEE8C", Offset = "0xEDEE8C", Length = "0x19C")]
	[Token(Token = "0x60000B6")]
	public static Task<DependencyStatus> CheckDependenciesAsync() { }

	[Address(RVA = "0xEDF244", Offset = "0xEDF244", Length = "0x224")]
	[Token(Token = "0x60000B9")]
	private static DependencyStatus CheckDependenciesInternal() { }

	[Address(RVA = "0xEDC31C", Offset = "0xEDC31C", Length = "0xFC")]
	[Token(Token = "0x60000A7")]
	public static FirebaseApp Create() { }

	[Address(RVA = "0xEDC64C", Offset = "0xEDC64C", Length = "0xBC8")]
	[Token(Token = "0x60000B2")]
	private static FirebaseApp CreateAndTrack(CreateDelegate createDelegate, FirebaseApp existingProxy) { }

	[Address(RVA = "0xEDF9F8", Offset = "0xEDF9F8", Length = "0x118")]
	[Token(Token = "0x60000BD")]
	internal static FirebaseApp CreateInternal() { }

	[Address(RVA = "0xEDB984", Offset = "0xEDB984", Length = "0x64")]
	[Token(Token = "0x60000A1")]
	public override void Dispose() { }

	[Address(RVA = "0xEDB8F0", Offset = "0xEDB8F0", Length = "0x94")]
	[Token(Token = "0x60000A2")]
	public void Dispose(bool disposing) { }

	[Address(RVA = "0xEDB868", Offset = "0xEDB868", Length = "0x88")]
	[Token(Token = "0x60000A0")]
	protected virtual void Finalize() { }

	[Address(RVA = "0xEDF520", Offset = "0xEDF520", Length = "0xD0")]
	[Token(Token = "0x60000BA")]
	public static Task FixDependenciesAsync() { }

	[Address(RVA = "0xEDC030", Offset = "0xEDC030", Length = "0x74")]
	[Token(Token = "0x60000A5")]
	public static FirebaseApp get_DefaultInstance() { }

	[Address(RVA = "0xEDC0A4", Offset = "0xEDC0A4", Length = "0xB8")]
	[Token(Token = "0x60000C2")]
	public static string get_DefaultName() { }

	[Address(RVA = "0xEDD298", Offset = "0xEDD298", Length = "0x4C")]
	[Token(Token = "0x60000A9")]
	public static LogLevel get_LogLevel() { }

	[Address(RVA = "0xEDD214", Offset = "0xEDD214", Length = "0x2C")]
	[Token(Token = "0x60000A8")]
	public string get_Name() { }

	[Address(RVA = "0xEDB9E8", Offset = "0xEDB9E8", Length = "0xC8")]
	[Token(Token = "0x60000BC")]
	internal string get_NameInternal() { }

	[Address(RVA = "0xEDB824", Offset = "0xEDB824", Length = "0x44")]
	[Token(Token = "0x600009F")]
	internal static HandleRef getCPtr(FirebaseApp obj) { }

	[Address(RVA = "0xEDC15C", Offset = "0xEDC15C", Length = "0x1C0")]
	[Token(Token = "0x60000A6")]
	public static FirebaseApp GetInstance(string name) { }

	[Address(RVA = "0xEDD8CC", Offset = "0xEDD8CC", Length = "0xA54")]
	[Token(Token = "0x60000AF")]
	private static void InitializeAppUtilCallbacks() { }

	[Address(RVA = "0xEDE594", Offset = "0xEDE594", Length = "0x2AC")]
	[Token(Token = "0x60000B1")]
	private static bool InitializeCrashlyticsIfPresent() { }

	[Address(RVA = "0xEDEB80", Offset = "0xEDEB80", Length = "0x124")]
	[Token(Token = "0x60000B5")]
	private static bool IsCheckDependenciesRunning() { }

	[Address(RVA = "0xEDEA94", Offset = "0xEDEA94", Length = "0xEC")]
	[Token(Token = "0x60000C0")]
	internal static void LogHeartbeatInternal(FirebaseApp app) { }

	[Address(RVA = "0xEDD710", Offset = "0xEDD710", Length = "0x1BC")]
	[Token(Token = "0x60000B0")]
	private static void OnAllAppsDestroyed() { }

	[Address(RVA = "0xEDE918", Offset = "0xEDE918", Length = "0xC8")]
	[Token(Token = "0x60000BF")]
	internal static void RegisterLibrariesInternal(StringStringMap libraries) { }

	[Address(RVA = "0xEDD624", Offset = "0xEDD624", Length = "0xEC")]
	[Token(Token = "0x60000BE")]
	internal static void ReleaseReferenceInternal(FirebaseApp app) { }

	[Address(RVA = "0xEDD3E4", Offset = "0xEDD3E4", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x60000AB")]
	internal void remove_AppDisposed(EventHandler value) { }

	[Address(RVA = "0xEDBAB0", Offset = "0xEDBAB0", Length = "0x2A4")]
	[Token(Token = "0x60000AD")]
	private void RemoveReference() { }

	[Address(RVA = "0xEDF5F8", Offset = "0xEDF5F8", Length = "0x1B0")]
	[Token(Token = "0x60000BB")]
	private static void ResetDefaultAppCPtr() { }

	[Address(RVA = "0xEDECA4", Offset = "0xEDECA4", Length = "0x1E8")]
	[Token(Token = "0x60000B3")]
	private static void SetCheckDependenciesThread(int threadId) { }

	[Address(RVA = "0xEDC418", Offset = "0xEDC418", Length = "0x1AC")]
	[Token(Token = "0x60000B4")]
	private static void ThrowIfCheckDependenciesRunning() { }

	[Address(RVA = "0xEDD240", Offset = "0xEDD240", Length = "0x58")]
	[Token(Token = "0x60000AE")]
	private void ThrowIfNull() { }

	[Address(RVA = "0xEDBEE4", Offset = "0xEDBEE4", Length = "0x14C")]
	[Token(Token = "0x60000A4")]
	internal static void TranslateDllNotFoundException(Action closureToExecute) { }

}

