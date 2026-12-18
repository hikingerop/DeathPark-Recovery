namespace Unity.Services.Core.Registration;

[Token(Token = "0x2000002")]
internal class CorePackageInitializer : IInitializablePackageV2, IInitializablePackage, IDiagnosticsComponentProvider
{
	[CompilerGenerated]
	[Token(Token = "0x2000003")]
	private struct <GenerateProjectConfigurationAsync>d__53 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400000D")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400000E")]
		public AsyncTaskMethodBuilder<ProjectConfiguration> <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400000F")]
		public InitializationOptions options; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000010")]
		public CorePackageInitializer <>4__this; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000011")]
		private TaskAwaiter<SerializableProjectConfiguration> <>u__1; //Field offset: 0x30

		[Address(RVA = "0x19A2938", Offset = "0x19A2938", Length = "0x334")]
		[Token(Token = "0x6000028")]
		private override void MoveNext() { }

		[Address(RVA = "0x19A2C6C", Offset = "0x19A2C6C", Length = "0x7C")]
		[DebuggerHidden]
		[Token(Token = "0x6000029")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000004")]
	private struct <GetSerializedConfigOrEmptyAsync>d__54 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000012")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000013")]
		public AsyncTaskMethodBuilder<SerializableProjectConfiguration> <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000014")]
		private TaskAwaiter<SerializableProjectConfiguration> <>u__1; //Field offset: 0x20

		[Address(RVA = "0x19A2CE8", Offset = "0x19A2CE8", Length = "0x458")]
		[Token(Token = "0x600002A")]
		private override void MoveNext() { }

		[Address(RVA = "0x19A3140", Offset = "0x19A3140", Length = "0x7C")]
		[DebuggerHidden]
		[Token(Token = "0x600002B")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000005")]
	private struct <InitializeComponents>d__47 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000015")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000016")]
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000017")]
		public CorePackageInitializer <>4__this; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000018")]
		private TaskAwaiter <>u__1; //Field offset: 0x28

		[Address(RVA = "0x19A31BC", Offset = "0x19A31BC", Length = "0x410")]
		[Token(Token = "0x600002C")]
		private override void MoveNext() { }

		[Address(RVA = "0x19A35CC", Offset = "0x19A35CC", Length = "0x68")]
		[DebuggerHidden]
		[Token(Token = "0x600002D")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000006")]
	private struct <InitializeProjectConfigAsync>d__52 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000019")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400001A")]
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400001B")]
		public CorePackageInitializer <>4__this; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400001C")]
		public InitializationOptions options; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x400001D")]
		private TaskAwaiter<ProjectConfiguration> <>u__1; //Field offset: 0x30

		[Address(RVA = "0x19A3634", Offset = "0x19A3634", Length = "0x28C")]
		[Token(Token = "0x600002E")]
		private override void MoveNext() { }

		[Address(RVA = "0x19A38C0", Offset = "0x19A38C0", Length = "0x68")]
		[DebuggerHidden]
		[Token(Token = "0x600002F")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000001")]
	private ActionScheduler <ActionScheduler>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000002")]
	private InstallationId <InstallationId>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000003")]
	private ProjectConfiguration <ProjectConfig>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000004")]
	private Environments <Environments>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000005")]
	private ExternalUserId <ExternalUserId>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000006")]
	private ICloudProjectId <CloudProjectId>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000007")]
	private IDiagnosticsFactory <DiagnosticsFactory>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000008")]
	private IMetricsFactory <MetricsFactory>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000009")]
	private UnityThreadUtilsInternal <UnityThreadUtils>k__BackingField; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x400000A")]
	private CoreRegistry m_Registry; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x400000B")]
	private readonly IJsonSerializer m_Serializer; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x400000C")]
	private InitializationOptions m_CurrentInitializationOptions; //Field offset: 0x68

	[Token(Token = "0x17000001")]
	internal ActionScheduler ActionScheduler
	{
		[Address(RVA = "0x19A1B18", Offset = "0x19A1B18", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000001")]
		internal get { } //Length: 8
		[Address(RVA = "0x19A1B20", Offset = "0x19A1B20", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000002")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000006")]
	internal ICloudProjectId CloudProjectId
	{
		[Address(RVA = "0x19A1B68", Offset = "0x19A1B68", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600000B")]
		internal get { } //Length: 8
		[Address(RVA = "0x19A1B70", Offset = "0x19A1B70", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600000C")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000007")]
	internal IDiagnosticsFactory DiagnosticsFactory
	{
		[Address(RVA = "0x19A1B78", Offset = "0x19A1B78", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600000D")]
		internal get { } //Length: 8
		[Address(RVA = "0x19A1B80", Offset = "0x19A1B80", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600000E")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000004")]
	internal Environments Environments
	{
		[Address(RVA = "0x19A1B48", Offset = "0x19A1B48", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000007")]
		internal get { } //Length: 8
		[Address(RVA = "0x19A1B50", Offset = "0x19A1B50", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000008")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000005")]
	internal ExternalUserId ExternalUserId
	{
		[Address(RVA = "0x19A1B58", Offset = "0x19A1B58", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000009")]
		internal get { } //Length: 8
		[Address(RVA = "0x19A1B60", Offset = "0x19A1B60", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600000A")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000002")]
	internal InstallationId InstallationId
	{
		[Address(RVA = "0x19A1B28", Offset = "0x19A1B28", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000003")]
		internal get { } //Length: 8
		[Address(RVA = "0x19A1B30", Offset = "0x19A1B30", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000004")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000008")]
	internal IMetricsFactory MetricsFactory
	{
		[Address(RVA = "0x19A1B88", Offset = "0x19A1B88", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600000F")]
		internal get { } //Length: 8
		[Address(RVA = "0x19A1B90", Offset = "0x19A1B90", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000010")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000003")]
	internal ProjectConfiguration ProjectConfig
	{
		[Address(RVA = "0x19A1B38", Offset = "0x19A1B38", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000005")]
		internal get { } //Length: 8
		[Address(RVA = "0x19A1B40", Offset = "0x19A1B40", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000006")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000009")]
	internal UnityThreadUtilsInternal UnityThreadUtils
	{
		[Address(RVA = "0x19A1B98", Offset = "0x19A1B98", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000011")]
		internal get { } //Length: 8
		[Address(RVA = "0x19A1BA0", Offset = "0x19A1BA0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000012")]
		private set { } //Length: 8
	}

	[Address(RVA = "0x19A1C60", Offset = "0x19A1C60", Length = "0x28")]
	[Token(Token = "0x6000015")]
	public CorePackageInitializer(IJsonSerializer serializer) { }

	[Address(RVA = "0x19A279C", Offset = "0x19A279C", Length = "0x194")]
	[CompilerGenerated]
	[Token(Token = "0x6000026")]
	private void <InitializeComponents>g__RegisterProvidedComponents|47_0() { }

	[Address(RVA = "0x19A2930", Offset = "0x19A2930", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000027")]
	internal static bool <InitializeComponents>g__SendFailedInitDiagnostic|47_1(Exception reason) { }

	[Address(RVA = "0x19A1FF4", Offset = "0x19A1FF4", Length = "0xC")]
	[Token(Token = "0x600001A")]
	private void FreeOptionsDependantComponents() { }

	[Address(RVA = "0x19A21B8", Offset = "0x19A21B8", Length = "0xF8")]
	[AsyncStateMachine(typeof(<GenerateProjectConfigurationAsync>d__53))]
	[Token(Token = "0x600001E")]
	internal Task<ProjectConfiguration> GenerateProjectConfigurationAsync(InitializationOptions options) { }

	[Address(RVA = "0x19A1B18", Offset = "0x19A1B18", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000001")]
	internal ActionScheduler get_ActionScheduler() { }

	[Address(RVA = "0x19A1B68", Offset = "0x19A1B68", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600000B")]
	internal ICloudProjectId get_CloudProjectId() { }

	[Address(RVA = "0x19A1B78", Offset = "0x19A1B78", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600000D")]
	internal IDiagnosticsFactory get_DiagnosticsFactory() { }

	[Address(RVA = "0x19A1B48", Offset = "0x19A1B48", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000007")]
	internal Environments get_Environments() { }

	[Address(RVA = "0x19A1B58", Offset = "0x19A1B58", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000009")]
	internal ExternalUserId get_ExternalUserId() { }

	[Address(RVA = "0x19A1B28", Offset = "0x19A1B28", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000003")]
	internal InstallationId get_InstallationId() { }

	[Address(RVA = "0x19A1B88", Offset = "0x19A1B88", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600000F")]
	internal IMetricsFactory get_MetricsFactory() { }

	[Address(RVA = "0x19A1B38", Offset = "0x19A1B38", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000005")]
	internal ProjectConfiguration get_ProjectConfig() { }

	[Address(RVA = "0x19A1B98", Offset = "0x19A1B98", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000011")]
	internal UnityThreadUtilsInternal get_UnityThreadUtils() { }

	[Address(RVA = "0x19A22B0", Offset = "0x19A22B0", Length = "0xE0")]
	[AsyncStateMachine(typeof(<GetSerializedConfigOrEmptyAsync>d__54))]
	[Token(Token = "0x600001F")]
	internal static Task<SerializableProjectConfiguration> GetSerializedConfigOrEmptyAsync() { }

	[Address(RVA = "0x19A1F80", Offset = "0x19A1F80", Length = "0x74")]
	[Token(Token = "0x6000019")]
	private bool HaveInitOptionsChanged() { }

	[Address(RVA = "0x19A1EB4", Offset = "0x19A1EB4", Length = "0x8")]
	[Token(Token = "0x6000016")]
	public override Task Initialize(CoreRegistry registry) { }

	[Address(RVA = "0x19A2074", Offset = "0x19A2074", Length = "0x74")]
	[Token(Token = "0x600001C")]
	internal void InitializeActionScheduler() { }

	[Address(RVA = "0x19A26D4", Offset = "0x19A26D4", Length = "0x68")]
	[Token(Token = "0x6000024")]
	internal void InitializeCloudProjectId(ICloudProjectId cloudProjectId = null) { }

	[Address(RVA = "0x19A1EBC", Offset = "0x19A1EBC", Length = "0xBC")]
	[AsyncStateMachine(typeof(<InitializeComponents>d__47))]
	[Token(Token = "0x6000018")]
	private Task InitializeComponents() { }

	[Address(RVA = "0x19A2674", Offset = "0x19A2674", Length = "0x60")]
	[Token(Token = "0x6000023")]
	internal void InitializeDiagnostics() { }

	[Address(RVA = "0x19A24EC", Offset = "0x19A24EC", Length = "0x128")]
	[Token(Token = "0x6000021")]
	internal void InitializeEnvironments(IProjectConfiguration projectConfiguration) { }

	[Address(RVA = "0x19A2390", Offset = "0x19A2390", Length = "0x15C")]
	[Token(Token = "0x6000020")]
	internal void InitializeExternalUserId(IProjectConfiguration projectConfiguration) { }

	[Address(RVA = "0x19A2000", Offset = "0x19A2000", Length = "0x74")]
	[Token(Token = "0x600001B")]
	internal void InitializeInstallationId() { }

	[Address(RVA = "0x19A1F78", Offset = "0x19A1F78", Length = "0x8")]
	[Token(Token = "0x6000017")]
	public override Task InitializeInstanceAsync(CoreRegistry registry) { }

	[Address(RVA = "0x19A2614", Offset = "0x19A2614", Length = "0x60")]
	[Token(Token = "0x6000022")]
	internal void InitializeMetrics() { }

	[Address(RVA = "0x19A1BA8", Offset = "0x19A1BA8", Length = "0xB8")]
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::BeforeSceneLoad (1))]
	[Token(Token = "0x6000013")]
	private static void InitializeOnLoad() { }

	[Address(RVA = "0x19A20E8", Offset = "0x19A20E8", Length = "0xD0")]
	[AsyncStateMachine(typeof(<InitializeProjectConfigAsync>d__52))]
	[Token(Token = "0x600001D")]
	internal Task InitializeProjectConfigAsync(InitializationOptions options) { }

	[Address(RVA = "0x19A273C", Offset = "0x19A273C", Length = "0x60")]
	[Token(Token = "0x6000025")]
	internal void InitializeUnityThreadUtils() { }

	[Address(RVA = "0x19A1C88", Offset = "0x19A1C88", Length = "0x22C")]
	[Token(Token = "0x6000014")]
	public override void Register(CorePackageRegistry registry) { }

	[Address(RVA = "0x19A1B20", Offset = "0x19A1B20", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000002")]
	private void set_ActionScheduler(ActionScheduler value) { }

	[Address(RVA = "0x19A1B70", Offset = "0x19A1B70", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600000C")]
	private void set_CloudProjectId(ICloudProjectId value) { }

	[Address(RVA = "0x19A1B80", Offset = "0x19A1B80", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600000E")]
	private void set_DiagnosticsFactory(IDiagnosticsFactory value) { }

	[Address(RVA = "0x19A1B50", Offset = "0x19A1B50", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000008")]
	private void set_Environments(Environments value) { }

	[Address(RVA = "0x19A1B60", Offset = "0x19A1B60", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600000A")]
	private void set_ExternalUserId(ExternalUserId value) { }

	[Address(RVA = "0x19A1B30", Offset = "0x19A1B30", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000004")]
	private void set_InstallationId(InstallationId value) { }

	[Address(RVA = "0x19A1B90", Offset = "0x19A1B90", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000010")]
	private void set_MetricsFactory(IMetricsFactory value) { }

	[Address(RVA = "0x19A1B40", Offset = "0x19A1B40", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000006")]
	private void set_ProjectConfig(ProjectConfiguration value) { }

	[Address(RVA = "0x19A1BA0", Offset = "0x19A1BA0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000012")]
	private void set_UnityThreadUtils(UnityThreadUtilsInternal value) { }

}

