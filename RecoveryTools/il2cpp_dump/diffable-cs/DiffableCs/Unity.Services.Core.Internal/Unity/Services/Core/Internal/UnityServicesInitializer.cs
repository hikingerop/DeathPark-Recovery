namespace Unity.Services.Core.Internal;

[Token(Token = "0x2000035")]
internal static class UnityServicesInitializer
{
	[CompilerGenerated]
	[Token(Token = "0x2000036")]
	private struct <EnableServicesInitializationAsync>d__2 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000042")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000043")]
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000044")]
		private TaskAwaiter <>u__1; //Field offset: 0x28

		[Address(RVA = "0x19A04B8", Offset = "0x19A04B8", Length = "0x23C")]
		[Token(Token = "0x6000085")]
		private override void MoveNext() { }

		[Address(RVA = "0x19A07B0", Offset = "0x19A07B0", Length = "0xC")]
		[DebuggerHidden]
		[Token(Token = "0x6000086")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[Token(Token = "0x4000041")]
	private static bool s_CreatedServices; //Field offset: 0x0

	[Address(RVA = "0x19A0364", Offset = "0x19A0364", Length = "0x148")]
	[Token(Token = "0x6000084")]
	internal static IUnityServices CreateInstance(string servicesId) { }

	[Address(RVA = "0x199FF70", Offset = "0x199FF70", Length = "0x334")]
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::AfterAssembliesLoaded (2))]
	[Token(Token = "0x6000082")]
	private static void CreateStaticInstance() { }

	[Address(RVA = "0x19A02E0", Offset = "0x19A02E0", Length = "0x84")]
	[AsyncStateMachine(typeof(<EnableServicesInitializationAsync>d__2))]
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::AfterSceneLoad (0))]
	[Token(Token = "0x6000083")]
	private static void EnableServicesInitializationAsync() { }

}

