namespace Unity.Services.Core.Configuration;

[Token(Token = "0x200000A")]
internal class StreamingAssetsConfigurationLoader : IConfigurationLoader
{
	[CompilerGenerated]
	[Token(Token = "0x200000B")]
	private struct <GetConfigAsync>d__2 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000009")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400000A")]
		public AsyncTaskMethodBuilder<SerializableProjectConfiguration> <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400000B")]
		public StreamingAssetsConfigurationLoader <>4__this; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400000C")]
		private TaskAwaiter<String> <>u__1; //Field offset: 0x28

		[Address(RVA = "0x1999598", Offset = "0x1999598", Length = "0x318")]
		[Token(Token = "0x6000016")]
		private override void MoveNext() { }

		[Address(RVA = "0x1999948", Offset = "0x1999948", Length = "0x7C")]
		[DebuggerHidden]
		[Token(Token = "0x6000017")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000008")]
	private readonly IJsonSerializer m_Serializer; //Field offset: 0x10

	[Address(RVA = "0x1999274", Offset = "0x1999274", Length = "0x28")]
	[Token(Token = "0x6000014")]
	public StreamingAssetsConfigurationLoader(IJsonSerializer serializer) { }

	[Address(RVA = "0x19994AC", Offset = "0x19994AC", Length = "0xEC")]
	[AsyncStateMachine(typeof(<GetConfigAsync>d__2))]
	[Token(Token = "0x6000015")]
	public override Task<SerializableProjectConfiguration> GetConfigAsync() { }

}

