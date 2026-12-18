namespace System.Net;

[Token(Token = "0x2000258")]
internal class MonoChunkStream : WebReadStream
{
	[CompilerGenerated]
	[Token(Token = "0x200025A")]
	private struct <FinishReading>d__8 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40009A9")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40009AA")]
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40009AB")]
		public MonoChunkStream <>4__this; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40009AC")]
		public CancellationToken cancellationToken; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40009AD")]
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x30
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x40009AE")]
		private Byte[] <buffer>5__2; //Field offset: 0x40
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x40009AF")]
		private ConfiguredTaskAwaiter<Int32> <>u__2; //Field offset: 0x48

		[Address(RVA = "0x17837F0", Offset = "0x17837F0", Length = "0x470")]
		[Token(Token = "0x6000F7E")]
		private override void MoveNext() { }

		[Address(RVA = "0x1783C60", Offset = "0x1783C60", Length = "0x68")]
		[DebuggerHidden]
		[Token(Token = "0x6000F7F")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000259")]
	private struct <ProcessReadAsync>d__7 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40009A0")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40009A1")]
		public AsyncTaskMethodBuilder<Int32> <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40009A2")]
		public CancellationToken cancellationToken; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40009A3")]
		public MonoChunkStream <>4__this; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40009A4")]
		public Byte[] buffer; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x40009A5")]
		public int offset; //Field offset: 0x38
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x40009A6")]
		public int size; //Field offset: 0x3C
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x40009A7")]
		private Byte[] <moreBytes>5__2; //Field offset: 0x40
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x40009A8")]
		private ConfiguredTaskAwaiter<Int32> <>u__1; //Field offset: 0x48

		[Address(RVA = "0x178335C", Offset = "0x178335C", Length = "0x418")]
		[Token(Token = "0x6000F7C")]
		private override void MoveNext() { }

		[Address(RVA = "0x1783774", Offset = "0x1783774", Length = "0x7C")]
		[DebuggerHidden]
		[Token(Token = "0x6000F7D")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400099E")]
	private readonly WebHeaderCollection <Headers>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x400099F")]
	private readonly MonoChunkParser <Decoder>k__BackingField; //Field offset: 0x48

	[Token(Token = "0x17000367")]
	protected MonoChunkParser Decoder
	{
		[Address(RVA = "0x1782F0C", Offset = "0x1782F0C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000F76")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1782F14", Offset = "0x1782F14", Length = "0x88")]
	[Token(Token = "0x6000F77")]
	public MonoChunkStream(WebOperation operation, Stream innerStream, WebHeaderCollection headers) { }

	[Address(RVA = "0x1783254", Offset = "0x1783254", Length = "0x4")]
	[CompilerGenerated]
	[DebuggerHidden]
	[Token(Token = "0x6000F7B")]
	private Task <>n__0(CancellationToken cancellationToken) { }

	[Address(RVA = "0x1783128", Offset = "0x1783128", Length = "0xD4")]
	[AsyncStateMachine(typeof(<FinishReading>d__8))]
	[Token(Token = "0x6000F79")]
	internal virtual Task FinishReading(CancellationToken cancellationToken) { }

	[Address(RVA = "0x1782F0C", Offset = "0x1782F0C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000F76")]
	protected MonoChunkParser get_Decoder() { }

	[Address(RVA = "0x178300C", Offset = "0x178300C", Length = "0x11C")]
	[AsyncStateMachine(typeof(<ProcessReadAsync>d__7))]
	[Token(Token = "0x6000F78")]
	protected virtual Task<Int32> ProcessReadAsync(Byte[] buffer, int offset, int size, CancellationToken cancellationToken) { }

	[Address(RVA = "0x17831FC", Offset = "0x17831FC", Length = "0x58")]
	[Token(Token = "0x6000F7A")]
	private static void ThrowExpectingChunkTrailer() { }

}

