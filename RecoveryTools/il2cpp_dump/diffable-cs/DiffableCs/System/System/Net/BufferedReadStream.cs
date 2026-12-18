namespace System.Net;

[Token(Token = "0x200023D")]
internal class BufferedReadStream : WebReadStream
{
	[CompilerGenerated]
	[Token(Token = "0x200023E")]
	private struct <ProcessReadAsync>d__2 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40008EE")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40008EF")]
		public AsyncTaskMethodBuilder<Int32> <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40008F0")]
		public CancellationToken cancellationToken; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40008F1")]
		public BufferedReadStream <>4__this; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40008F2")]
		public int size; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x40008F3")]
		public Byte[] buffer; //Field offset: 0x38
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x40008F4")]
		public int offset; //Field offset: 0x40
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x40008F5")]
		private ConfiguredTaskAwaiter<Int32> <>u__1; //Field offset: 0x48

		[Address(RVA = "0x1777B7C", Offset = "0x1777B7C", Length = "0x350")]
		[Token(Token = "0x6000EB7")]
		private override void MoveNext() { }

		[Address(RVA = "0x1777ECC", Offset = "0x1777ECC", Length = "0x7C")]
		[DebuggerHidden]
		[Token(Token = "0x6000EB8")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40008ED")]
	private readonly BufferOffsetSize readBuffer; //Field offset: 0x40

	[Address(RVA = "0x17779A4", Offset = "0x17779A4", Length = "0x28")]
	[Token(Token = "0x6000EB4")]
	public BufferedReadStream(WebOperation operation, Stream innerStream, BufferOffsetSize readBuffer) { }

	[Address(RVA = "0x17779CC", Offset = "0x17779CC", Length = "0x120")]
	[AsyncStateMachine(typeof(<ProcessReadAsync>d__2))]
	[Token(Token = "0x6000EB5")]
	protected virtual Task<Int32> ProcessReadAsync(Byte[] buffer, int offset, int size, CancellationToken cancellationToken) { }

	[Address(RVA = "0x1777AEC", Offset = "0x1777AEC", Length = "0x90")]
	[Token(Token = "0x6000EB6")]
	internal bool TryReadFromBuffer(Byte[] buffer, int offset, int size, out int result) { }

}

