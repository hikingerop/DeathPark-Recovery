namespace Unity.Services.Core.Internal;

[Token(Token = "0x2000037")]
internal class UnityServicesInternal : IUnityServices
{
	[CompilerGenerated]
	[Token(Token = "0x2000038")]
	private sealed class <>c__DisplayClass33_0
	{
		[Token(Token = "0x2000039")]
		private struct <<InitializeServicesAsync>g__InitializePackagesAsync|1>d : IAsyncStateMachine
		{
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400004F")]
			public int <>1__state; //Field offset: 0x0
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000050")]
			public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
			[FieldOffset(Offset = "0x20")]
			[Token(Token = "0x4000051")]
			public <>c__DisplayClass33_0 <>4__this; //Field offset: 0x20
			[FieldOffset(Offset = "0x28")]
			[Token(Token = "0x4000052")]
			private TaskAwaiter<List`1<PackageInitializationInfo>> <>u__1; //Field offset: 0x28

			[Address(RVA = "0x19A0A90", Offset = "0x19A0A90", Length = "0x27C")]
			[Token(Token = "0x6000093")]
			private override void MoveNext() { }

			[Address(RVA = "0x19A0D0C", Offset = "0x19A0D0C", Length = "0x68")]
			[DebuggerHidden]
			[Token(Token = "0x6000094")]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400004B")]
		public DependencyTree dependencyTree; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400004C")]
		public List<Int32> sortedPackageTypeHashes; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400004D")]
		public UnityServicesInternal <>4__this; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400004E")]
		public Stopwatch initStopwatch; //Field offset: 0x28

		[Address(RVA = "0x19A089C", Offset = "0x19A089C", Length = "0x8")]
		[Token(Token = "0x600008E")]
		public <>c__DisplayClass33_0() { }

		[Address(RVA = "0x19A098C", Offset = "0x19A098C", Length = "0x7C")]
		[Token(Token = "0x6000091")]
		internal void <InitializeServicesAsync>g__FailServicesInitialization|2(Exception reason) { }

		[Address(RVA = "0x19A08D0", Offset = "0x19A08D0", Length = "0xBC")]
		[AsyncStateMachine(typeof(<<InitializeServicesAsync>g__InitializePackagesAsync|1>d))]
		[Token(Token = "0x6000090")]
		internal Task <InitializeServicesAsync>g__InitializePackagesAsync|1() { }

		[Address(RVA = "0x19A08A4", Offset = "0x19A08A4", Length = "0x2C")]
		[Token(Token = "0x600008F")]
		internal void <InitializeServicesAsync>g__SortPackages|0() { }

		[Address(RVA = "0x19A0A08", Offset = "0x19A0A08", Length = "0x88")]
		[Token(Token = "0x6000092")]
		internal void <InitializeServicesAsync>g__SucceedServicesInitialization|3() { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200003A")]
	private struct <EnableInitializationAsync>d__36 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000053")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000054")]
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000055")]
		public UnityServicesInternal <>4__this; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000056")]
		private TaskAwaiter <>u__1; //Field offset: 0x28

		[Address(RVA = "0x19A0D74", Offset = "0x19A0D74", Length = "0x248")]
		[Token(Token = "0x6000095")]
		private override void MoveNext() { }

		[Address(RVA = "0x19A0FBC", Offset = "0x19A0FBC", Length = "0x68")]
		[DebuggerHidden]
		[Token(Token = "0x6000096")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200003B")]
	private struct <InitializeServicesAsync>d__33 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000057")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000058")]
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000059")]
		public UnityServicesInternal <>4__this; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400005A")]
		private <>c__DisplayClass33_0 <>8__1; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x400005B")]
		private TaskAwaiter <>u__1; //Field offset: 0x30

		[Address(RVA = "0x19A1024", Offset = "0x19A1024", Length = "0x538")]
		[Token(Token = "0x6000097")]
		private override void MoveNext() { }

		[Address(RVA = "0x19A155C", Offset = "0x19A155C", Length = "0x68")]
		[DebuggerHidden]
		[Token(Token = "0x6000098")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000045")]
	private ServicesInitializationState <State>k__BackingField; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000046")]
	internal bool CanInitialize; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000047")]
	private TaskCompletionSource<Object> m_Initialization; //Field offset: 0x18
	[CompilerGenerated]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000048")]
	private readonly CoreRegistry <Registry>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000049")]
	private readonly CoreMetrics <Metrics>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400004A")]
	private readonly CoreDiagnostics <Diagnostics>k__BackingField; //Field offset: 0x30

	[NotNull]
	[Token(Token = "0x17000019")]
	internal CoreRegistry Registry
	{
		[Address(RVA = "0x19A07C4", Offset = "0x19A07C4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000088")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000018")]
	private ServicesInitializationState State
	{
		[Address(RVA = "0x19A07BC", Offset = "0x19A07BC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000087")]
		private set { } //Length: 8
	}

	[Address(RVA = "0x19A02A4", Offset = "0x19A02A4", Length = "0x3C")]
	[Token(Token = "0x6000089")]
	public UnityServicesInternal(CoreRegistry registry, CoreMetrics coreMetrics, CoreDiagnostics coreDiagnostics) { }

	[Address(RVA = "0x19A04AC", Offset = "0x19A04AC", Length = "0xC")]
	[Token(Token = "0x600008C")]
	internal void EnableInitialization() { }

	[Address(RVA = "0x19A06F4", Offset = "0x19A06F4", Length = "0xBC")]
	[AsyncStateMachine(typeof(<EnableInitializationAsync>d__36))]
	[Token(Token = "0x600008D")]
	internal Task EnableInitializationAsync() { }

	[Address(RVA = "0x19A07C4", Offset = "0x19A07C4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000088")]
	internal CoreRegistry get_Registry() { }

	[Address(RVA = "0x19A07CC", Offset = "0x19A07CC", Length = "0x10")]
	[Token(Token = "0x600008A")]
	private bool HasRequestedInitialization() { }

	[Address(RVA = "0x19A07DC", Offset = "0x19A07DC", Length = "0xC0")]
	[AsyncStateMachine(typeof(<InitializeServicesAsync>d__33))]
	[Token(Token = "0x600008B")]
	private Task InitializeServicesAsync() { }

	[Address(RVA = "0x19A07BC", Offset = "0x19A07BC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000087")]
	private void set_State(ServicesInitializationState value) { }

}

