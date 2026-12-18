namespace Unity.Services.Core.Internal;

[Token(Token = "0x200001B")]
internal class CoreRegistryInitializer
{
	[CompilerGenerated]
	[Token(Token = "0x200001C")]
	private sealed class <>c__DisplayClass3_0
	{
		[Token(Token = "0x200001D")]
		private struct <<InitializeRegistryAsync>g__InitializePackageAsync|2>d : IAsyncStateMachine
		{
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000017")]
			public int <>1__state; //Field offset: 0x0
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000018")]
			public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
			[FieldOffset(Offset = "0x20")]
			[Token(Token = "0x4000019")]
			public <>c__DisplayClass3_0 <>4__this; //Field offset: 0x20
			[FieldOffset(Offset = "0x28")]
			[Token(Token = "0x400001A")]
			public IInitializablePackage package; //Field offset: 0x28
			[FieldOffset(Offset = "0x30")]
			[Token(Token = "0x400001B")]
			private TaskAwaiter <>u__1; //Field offset: 0x30

			[Address(RVA = "0x199C3CC", Offset = "0x199C3CC", Length = "0x40C")]
			[Token(Token = "0x6000041")]
			private override void MoveNext() { }

			[Address(RVA = "0x199C7D8", Offset = "0x199C7D8", Length = "0x68")]
			[DebuggerHidden]
			[Token(Token = "0x6000042")]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		[Token(Token = "0x200001E")]
		private struct <<InitializeRegistryAsync>g__TryInitializePackageAsync|0>d : IAsyncStateMachine
		{
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400001C")]
			public int <>1__state; //Field offset: 0x0
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x400001D")]
			public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
			[FieldOffset(Offset = "0x20")]
			[Token(Token = "0x400001E")]
			public <>c__DisplayClass3_0 <>4__this; //Field offset: 0x20
			[FieldOffset(Offset = "0x28")]
			[Token(Token = "0x400001F")]
			public IInitializablePackage package; //Field offset: 0x28
			[FieldOffset(Offset = "0x30")]
			[Token(Token = "0x4000020")]
			private TaskAwaiter <>u__1; //Field offset: 0x30

			[Address(RVA = "0x199C840", Offset = "0x199C840", Length = "0x404")]
			[Token(Token = "0x6000043")]
			private override void MoveNext() { }

			[Address(RVA = "0x199CC4C", Offset = "0x199CC4C", Length = "0x68")]
			[DebuggerHidden]
			[Token(Token = "0x6000044")]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000012")]
		public Stopwatch stopwatch; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000013")]
		public List<PackageInitializationInfo> packagesInitInfos; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000014")]
		public List<Exception> failureReasons; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000015")]
		public CoreRegistryInitializer <>4__this; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000016")]
		public DependencyTree dependencyTree; //Field offset: 0x30

		[Address(RVA = "0x199C0FC", Offset = "0x199C0FC", Length = "0x8")]
		[Token(Token = "0x600003C")]
		public <>c__DisplayClass3_0() { }

		[Address(RVA = "0x199C354", Offset = "0x199C354", Length = "0x78")]
		[Token(Token = "0x6000040")]
		internal void <InitializeRegistryAsync>g__Fail|3() { }

		[Address(RVA = "0x199C1D4", Offset = "0x199C1D4", Length = "0xB0")]
		[Token(Token = "0x600003E")]
		internal IInitializablePackage <InitializeRegistryAsync>g__GetPackageAt|1(int index) { }

		[Address(RVA = "0x199C284", Offset = "0x199C284", Length = "0xD0")]
		[AsyncStateMachine(typeof(<<InitializeRegistryAsync>g__InitializePackageAsync|2>d))]
		[Token(Token = "0x600003F")]
		internal Task <InitializeRegistryAsync>g__InitializePackageAsync|2(IInitializablePackage package) { }

		[Address(RVA = "0x199C104", Offset = "0x199C104", Length = "0xD0")]
		[AsyncStateMachine(typeof(<<InitializeRegistryAsync>g__TryInitializePackageAsync|0>d))]
		[Token(Token = "0x600003D")]
		internal Task <InitializeRegistryAsync>g__TryInitializePackageAsync|0(IInitializablePackage package) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200001F")]
	private struct <InitializeRegistryAsync>d__3 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000021")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000022")]
		public AsyncTaskMethodBuilder<List`1<PackageInitializationInfo>> <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000023")]
		public CoreRegistryInitializer <>4__this; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000024")]
		private <>c__DisplayClass3_0 <>8__1; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000025")]
		private int <i>5__2; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000026")]
		private TaskAwaiter <>u__1; //Field offset: 0x38

		[Address(RVA = "0x199CCB4", Offset = "0x199CCB4", Length = "0x628")]
		[Token(Token = "0x6000045")]
		private override void MoveNext() { }

		[Address(RVA = "0x199D2DC", Offset = "0x199D2DC", Length = "0x7C")]
		[DebuggerHidden]
		[Token(Token = "0x6000046")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[FieldOffset(Offset = "0x10")]
	[NotNull]
	[Token(Token = "0x4000010")]
	private readonly CoreRegistry m_Registry; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[NotNull]
	[Token(Token = "0x4000011")]
	private readonly List<Int32> m_SortedPackageTypeHashes; //Field offset: 0x18

	[Address(RVA = "0x199BFE4", Offset = "0x199BFE4", Length = "0x2C")]
	[Token(Token = "0x600003A")]
	public CoreRegistryInitializer(CoreRegistry registry, List<Int32> sortedPackageTypeHashes) { }

	[Address(RVA = "0x199C010", Offset = "0x199C010", Length = "0xEC")]
	[AsyncStateMachine(typeof(<InitializeRegistryAsync>d__3))]
	[Token(Token = "0x600003B")]
	public Task<List`1<PackageInitializationInfo>> InitializeRegistryAsync() { }

}

