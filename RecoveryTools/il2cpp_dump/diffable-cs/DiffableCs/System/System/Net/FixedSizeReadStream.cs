namespace System.Net;

[Token(Token = "0x2000248")]
internal class FixedSizeReadStream : WebReadStream
{
	[CompilerGenerated]
	[Token(Token = "0x2000249")]
	private struct <ProcessReadAsync>d__5 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400090C")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400090D")]
		public AsyncTaskMethodBuilder<Int32> <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400090E")]
		public CancellationToken cancellationToken; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400090F")]
		public FixedSizeReadStream <>4__this; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000910")]
		public int size; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000911")]
		public Byte[] buffer; //Field offset: 0x38
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000912")]
		public int offset; //Field offset: 0x40
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000913")]
		private ConfiguredTaskAwaiter<Int32> <>u__1; //Field offset: 0x48

		[Address(RVA = "0x177B304", Offset = "0x177B304", Length = "0x33C")]
		[Token(Token = "0x6000EF4")]
		private override void MoveNext() { }

		[Address(RVA = "0x177B640", Offset = "0x177B640", Length = "0x7C")]
		[DebuggerHidden]
		[Token(Token = "0x6000EF5")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400090A")]
	private readonly long <ContentLength>k__BackingField; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x400090B")]
	private long position; //Field offset: 0x48

	[Token(Token = "0x17000339")]
	public long ContentLength
	{
		[Address(RVA = "0x177B1B4", Offset = "0x177B1B4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000EF1")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x177B1BC", Offset = "0x177B1BC", Length = "0x28")]
	[Token(Token = "0x6000EF2")]
	public FixedSizeReadStream(WebOperation operation, Stream innerStream, long contentLength) { }

	[Address(RVA = "0x177B1B4", Offset = "0x177B1B4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000EF1")]
	public long get_ContentLength() { }

	[Address(RVA = "0x177B1E4", Offset = "0x177B1E4", Length = "0x120")]
	[AsyncStateMachine(typeof(<ProcessReadAsync>d__5))]
	[Token(Token = "0x6000EF3")]
	protected virtual Task<Int32> ProcessReadAsync(Byte[] buffer, int offset, int size, CancellationToken cancellationToken) { }

}

