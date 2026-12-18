namespace System.IO.Compression;

[Token(Token = "0x20001BD")]
public class GZipStream : Stream
{
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400064F")]
	private DeflateStream _deflateStream; //Field offset: 0x28

	[Token(Token = "0x1700025E")]
	public virtual bool CanRead
	{
		[Address(RVA = "0x1748A60", Offset = "0x1748A60", Length = "0x18")]
		[Token(Token = "0x6000B67")]
		 get { } //Length: 24
	}

	[Token(Token = "0x17000260")]
	public virtual bool CanSeek
	{
		[Address(RVA = "0x1748A90", Offset = "0x1748A90", Length = "0x18")]
		[Token(Token = "0x6000B69")]
		 get { } //Length: 24
	}

	[Token(Token = "0x1700025F")]
	public virtual bool CanWrite
	{
		[Address(RVA = "0x1748A78", Offset = "0x1748A78", Length = "0x18")]
		[Token(Token = "0x6000B68")]
		 get { } //Length: 24
	}

	[Token(Token = "0x17000261")]
	public virtual long Length
	{
		[Address(RVA = "0x1748AA8", Offset = "0x1748AA8", Length = "0x4C")]
		[Token(Token = "0x6000B6A")]
		 get { } //Length: 76
	}

	[Token(Token = "0x17000262")]
	public virtual long Position
	{
		[Address(RVA = "0x1748AF4", Offset = "0x1748AF4", Length = "0x4C")]
		[Token(Token = "0x6000B6B")]
		 get { } //Length: 76
		[Address(RVA = "0x1748B40", Offset = "0x1748B40", Length = "0x4C")]
		[Token(Token = "0x6000B6C")]
		 set { } //Length: 76
	}

	[Address(RVA = "0x17489A0", Offset = "0x17489A0", Length = "0x8")]
	[Token(Token = "0x6000B65")]
	public GZipStream(Stream stream, CompressionMode mode) { }

	[Address(RVA = "0x17489A8", Offset = "0x17489A8", Length = "0xB0")]
	[Token(Token = "0x6000B66")]
	public GZipStream(Stream stream, CompressionMode mode, bool leaveOpen) { }

	[Address(RVA = "0x1748C2C", Offset = "0x1748C2C", Length = "0xB4")]
	[Token(Token = "0x6000B70")]
	public virtual IAsyncResult BeginRead(Byte[] array, int offset, int count, AsyncCallback asyncCallback, object asyncState) { }

	[Address(RVA = "0x1748F58", Offset = "0x1748F58", Length = "0xB4")]
	[Token(Token = "0x6000B74")]
	public virtual IAsyncResult BeginWrite(Byte[] array, int offset, int count, AsyncCallback asyncCallback, object asyncState) { }

	[Address(RVA = "0x1748BAC", Offset = "0x1748BAC", Length = "0x14")]
	[Token(Token = "0x6000B7D")]
	private void CheckDeflateStream() { }

	[Address(RVA = "0x1749190", Offset = "0x1749190", Length = "0xAC")]
	[Token(Token = "0x6000B78")]
	protected virtual void Dispose(bool disposing) { }

	[Address(RVA = "0x1748CE0", Offset = "0x1748CE0", Length = "0x5C")]
	[Token(Token = "0x6000B71")]
	public virtual int EndRead(IAsyncResult asyncResult) { }

	[Address(RVA = "0x174900C", Offset = "0x174900C", Length = "0xC")]
	[Token(Token = "0x6000B75")]
	public virtual void EndWrite(IAsyncResult asyncResult) { }

	[Address(RVA = "0x1748B8C", Offset = "0x1748B8C", Length = "0x20")]
	[Token(Token = "0x6000B6D")]
	public virtual void Flush() { }

	[Address(RVA = "0x1748A60", Offset = "0x1748A60", Length = "0x18")]
	[Token(Token = "0x6000B67")]
	public virtual bool get_CanRead() { }

	[Address(RVA = "0x1748A90", Offset = "0x1748A90", Length = "0x18")]
	[Token(Token = "0x6000B69")]
	public virtual bool get_CanSeek() { }

	[Address(RVA = "0x1748A78", Offset = "0x1748A78", Length = "0x18")]
	[Token(Token = "0x6000B68")]
	public virtual bool get_CanWrite() { }

	[Address(RVA = "0x1748AA8", Offset = "0x1748AA8", Length = "0x4C")]
	[Token(Token = "0x6000B6A")]
	public virtual long get_Length() { }

	[Address(RVA = "0x1748AF4", Offset = "0x1748AF4", Length = "0x4C")]
	[Token(Token = "0x6000B6B")]
	public virtual long get_Position() { }

	[Address(RVA = "0x1748D3C", Offset = "0x1748D3C", Length = "0x20")]
	[Token(Token = "0x6000B72")]
	public virtual int Read(Byte[] array, int offset, int count) { }

	[Address(RVA = "0x1748D5C", Offset = "0x1748D5C", Length = "0xD4")]
	[Token(Token = "0x6000B73")]
	public virtual int Read(Span<Byte> buffer) { }

	[Address(RVA = "0x174925C", Offset = "0x174925C", Length = "0xD0")]
	[Token(Token = "0x6000B7A")]
	public virtual ValueTask<Int32> ReadAsync(Memory<Byte> buffer, CancellationToken cancellationToken = null) { }

	[Address(RVA = "0x174923C", Offset = "0x174923C", Length = "0x20")]
	[Token(Token = "0x6000B79")]
	public virtual Task<Int32> ReadAsync(Byte[] array, int offset, int count, CancellationToken cancellationToken) { }

	[Address(RVA = "0x1748C0C", Offset = "0x1748C0C", Length = "0x20")]
	[Token(Token = "0x6000B6F")]
	public virtual int ReadByte() { }

	[Address(RVA = "0x1748BC0", Offset = "0x1748BC0", Length = "0x4C")]
	[Token(Token = "0x6000B6E")]
	public virtual long Seek(long offset, SeekOrigin origin) { }

	[Address(RVA = "0x1748B40", Offset = "0x1748B40", Length = "0x4C")]
	[Token(Token = "0x6000B6C")]
	public virtual void set_Position(long value) { }

	[Address(RVA = "0x174942C", Offset = "0x174942C", Length = "0x50")]
	[Token(Token = "0x6000B7E")]
	private static void ThrowStreamClosedException() { }

	[Address(RVA = "0x1749018", Offset = "0x1749018", Length = "0x20")]
	[Token(Token = "0x6000B76")]
	public virtual void Write(Byte[] array, int offset, int count) { }

	[Address(RVA = "0x1749038", Offset = "0x1749038", Length = "0xD4")]
	[Token(Token = "0x6000B77")]
	public virtual void Write(ReadOnlySpan<Byte> buffer) { }

	[Address(RVA = "0x1749334", Offset = "0x1749334", Length = "0x20")]
	[Token(Token = "0x6000B7B")]
	public virtual Task WriteAsync(Byte[] array, int offset, int count, CancellationToken cancellationToken) { }

	[Address(RVA = "0x1749354", Offset = "0x1749354", Length = "0xD0")]
	[Token(Token = "0x6000B7C")]
	public virtual ValueTask WriteAsync(ReadOnlyMemory<Byte> buffer, CancellationToken cancellationToken = null) { }

}

