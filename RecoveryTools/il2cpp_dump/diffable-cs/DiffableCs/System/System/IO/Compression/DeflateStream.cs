namespace System.IO.Compression;

[Token(Token = "0x20001BE")]
public class DeflateStream : Stream
{
	[Token(Token = "0x20001BF")]
	private sealed class ReadMethod : MulticastDelegate
	{

		[Address(RVA = "0x174A1DC", Offset = "0x174A1DC", Length = "0xA0")]
		[Token(Token = "0x6000B98")]
		public ReadMethod(object object, IntPtr method) { }

		[Address(RVA = "0x174A27C", Offset = "0x174A27C", Length = "0x84")]
		[Token(Token = "0x6000B9A")]
		public override IAsyncResult BeginInvoke(Byte[] array, int offset, int count, AsyncCallback callback, object object) { }

		[Address(RVA = "0x174A7C4", Offset = "0x174A7C4", Length = "0x28")]
		[Token(Token = "0x6000B9B")]
		public override int EndInvoke(IAsyncResult result) { }

		[Address(RVA = "0x174AA8C", Offset = "0x174AA8C", Length = "0x14")]
		[Token(Token = "0x6000B99")]
		public override int Invoke(Byte[] array, int offset, int count) { }

	}

	[Token(Token = "0x20001C0")]
	private sealed class WriteMethod : MulticastDelegate
	{

		[Address(RVA = "0x174A564", Offset = "0x174A564", Length = "0xA0")]
		[Token(Token = "0x6000B9C")]
		public WriteMethod(object object, IntPtr method) { }

		[Address(RVA = "0x174A604", Offset = "0x174A604", Length = "0x84")]
		[Token(Token = "0x6000B9E")]
		public override IAsyncResult BeginInvoke(Byte[] array, int offset, int count, AsyncCallback callback, object object) { }

		[Address(RVA = "0x174A92C", Offset = "0x174A92C", Length = "0xC")]
		[Token(Token = "0x6000B9F")]
		public override void EndInvoke(IAsyncResult result) { }

		[Address(RVA = "0x174AAA0", Offset = "0x174AAA0", Length = "0x14")]
		[Token(Token = "0x6000B9D")]
		public override void Invoke(Byte[] array, int offset, int count) { }

	}

	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000650")]
	private Stream base_stream; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000651")]
	private CompressionMode mode; //Field offset: 0x30
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x4000652")]
	private bool leaveOpen; //Field offset: 0x34
	[FieldOffset(Offset = "0x35")]
	[Token(Token = "0x4000653")]
	private bool disposed; //Field offset: 0x35
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000654")]
	private DeflateStreamNative native; //Field offset: 0x38

	[Token(Token = "0x17000263")]
	public virtual bool CanRead
	{
		[Address(RVA = "0x174A970", Offset = "0x174A970", Length = "0x34")]
		[Token(Token = "0x6000B92")]
		 get { } //Length: 52
	}

	[Token(Token = "0x17000264")]
	public virtual bool CanSeek
	{
		[Address(RVA = "0x174A9A4", Offset = "0x174A9A4", Length = "0x8")]
		[Token(Token = "0x6000B93")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000265")]
	public virtual bool CanWrite
	{
		[Address(RVA = "0x174A9AC", Offset = "0x174A9AC", Length = "0x38")]
		[Token(Token = "0x6000B94")]
		 get { } //Length: 56
	}

	[Token(Token = "0x17000266")]
	public virtual long Length
	{
		[Address(RVA = "0x174A9E4", Offset = "0x174A9E4", Length = "0x38")]
		[Token(Token = "0x6000B95")]
		 get { } //Length: 56
	}

	[Token(Token = "0x17000267")]
	public virtual long Position
	{
		[Address(RVA = "0x174AA1C", Offset = "0x174AA1C", Length = "0x38")]
		[Token(Token = "0x6000B96")]
		 get { } //Length: 56
		[Address(RVA = "0x174AA54", Offset = "0x174AA54", Length = "0x38")]
		[Token(Token = "0x6000B97")]
		 set { } //Length: 56
	}

	[Address(RVA = "0x174947C", Offset = "0x174947C", Length = "0xC")]
	[Token(Token = "0x6000B7F")]
	public DeflateStream(Stream stream, CompressionMode mode) { }

	[Address(RVA = "0x1748A58", Offset = "0x1748A58", Length = "0x8")]
	[Token(Token = "0x6000B80")]
	internal DeflateStream(Stream stream, CompressionMode mode, bool leaveOpen, int windowsBits) { }

	[Address(RVA = "0x1749488", Offset = "0x1749488", Length = "0x160")]
	[Token(Token = "0x6000B81")]
	internal DeflateStream(Stream compressedStream, CompressionMode mode, bool leaveOpen, bool gzip) { }

	[Address(RVA = "0x1749F78", Offset = "0x1749F78", Length = "0x264")]
	[Token(Token = "0x6000B8D")]
	public virtual IAsyncResult BeginRead(Byte[] array, int offset, int count, AsyncCallback asyncCallback, object asyncState) { }

	[Address(RVA = "0x174A300", Offset = "0x174A300", Length = "0x264")]
	[Token(Token = "0x6000B8E")]
	public virtual IAsyncResult BeginWrite(Byte[] array, int offset, int count, AsyncCallback asyncCallback, object asyncState) { }

	[Address(RVA = "0x17497B8", Offset = "0x17497B8", Length = "0xB8")]
	[Token(Token = "0x6000B83")]
	protected virtual void Dispose(bool disposing) { }

	[Address(RVA = "0x174A688", Offset = "0x174A688", Length = "0x13C")]
	[Token(Token = "0x6000B8F")]
	public virtual int EndRead(IAsyncResult asyncResult) { }

	[Address(RVA = "0x174A7EC", Offset = "0x174A7EC", Length = "0x140")]
	[Token(Token = "0x6000B90")]
	public virtual void EndWrite(IAsyncResult asyncResult) { }

	[Address(RVA = "0x1749724", Offset = "0x1749724", Length = "0x94")]
	[Token(Token = "0x6000B82")]
	protected virtual void Finalize() { }

	[Address(RVA = "0x1749E74", Offset = "0x1749E74", Length = "0xB0")]
	[Token(Token = "0x6000B8C")]
	public virtual void Flush() { }

	[Address(RVA = "0x174A970", Offset = "0x174A970", Length = "0x34")]
	[Token(Token = "0x6000B92")]
	public virtual bool get_CanRead() { }

	[Address(RVA = "0x174A9A4", Offset = "0x174A9A4", Length = "0x8")]
	[Token(Token = "0x6000B93")]
	public virtual bool get_CanSeek() { }

	[Address(RVA = "0x174A9AC", Offset = "0x174A9AC", Length = "0x38")]
	[Token(Token = "0x6000B94")]
	public virtual bool get_CanWrite() { }

	[Address(RVA = "0x174A9E4", Offset = "0x174A9E4", Length = "0x38")]
	[Token(Token = "0x6000B95")]
	public virtual long get_Length() { }

	[Address(RVA = "0x174AA1C", Offset = "0x174AA1C", Length = "0x38")]
	[Token(Token = "0x6000B96")]
	public virtual long get_Position() { }

	[Address(RVA = "0x1749A20", Offset = "0x1749A20", Length = "0x1D0")]
	[Token(Token = "0x6000B87")]
	public virtual int Read(Byte[] array, int offset, int count) { }

	[Address(RVA = "0x174932C", Offset = "0x174932C", Length = "0x8")]
	[Token(Token = "0x6000B85")]
	internal ValueTask<Int32> ReadAsyncMemory(Memory<Byte> destination, CancellationToken cancellationToken) { }

	[Address(RVA = "0x1748E30", Offset = "0x1748E30", Length = "0x128")]
	[Token(Token = "0x6000B86")]
	internal int ReadCore(Span<Byte> destination) { }

	[Address(RVA = "0x1749968", Offset = "0x1749968", Length = "0x40")]
	[Token(Token = "0x6000B84")]
	private int ReadInternal(Byte[] array, int offset, int count) { }

	[Address(RVA = "0x174A938", Offset = "0x174A938", Length = "0x38")]
	[Token(Token = "0x6000B91")]
	public virtual long Seek(long offset, SeekOrigin origin) { }

	[Address(RVA = "0x174AA54", Offset = "0x174AA54", Length = "0x38")]
	[Token(Token = "0x6000B97")]
	public virtual void set_Position(long value) { }

	[Address(RVA = "0x1749C98", Offset = "0x1749C98", Length = "0x1DC")]
	[Token(Token = "0x6000B8B")]
	public virtual void Write(Byte[] array, int offset, int count) { }

	[Address(RVA = "0x1749424", Offset = "0x1749424", Length = "0x8")]
	[Token(Token = "0x6000B89")]
	internal ValueTask WriteAsyncMemory(ReadOnlyMemory<Byte> source, CancellationToken cancellationToken) { }

	[Address(RVA = "0x174910C", Offset = "0x174910C", Length = "0x84")]
	[Token(Token = "0x6000B8A")]
	internal void WriteCore(ReadOnlySpan<Byte> source) { }

	[Address(RVA = "0x1749BF0", Offset = "0x1749BF0", Length = "0x3C")]
	[Token(Token = "0x6000B88")]
	private void WriteInternal(Byte[] array, int offset, int count) { }

}

