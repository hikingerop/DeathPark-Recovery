namespace System.Net.Sockets;

[Token(Token = "0x2000299")]
public class NetworkStream : Stream
{
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000B1F")]
	private readonly Socket _streamSocket; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000B20")]
	private readonly bool _ownsSocket; //Field offset: 0x30
	[FieldOffset(Offset = "0x31")]
	[Token(Token = "0x4000B21")]
	private bool _readable; //Field offset: 0x31
	[FieldOffset(Offset = "0x32")]
	[Token(Token = "0x4000B22")]
	private bool _writeable; //Field offset: 0x32
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x4000B23")]
	private int _closeTimeout; //Field offset: 0x34
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000B24")]
	private bool _cleanedUp; //Field offset: 0x38
	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x4000B25")]
	private int _currentReadTimeout; //Field offset: 0x3C
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000B26")]
	private int _currentWriteTimeout; //Field offset: 0x40

	[Token(Token = "0x170003C9")]
	public virtual bool CanRead
	{
		[Address(RVA = "0x16C29F0", Offset = "0x16C29F0", Length = "0x8")]
		[Token(Token = "0x60010EC")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170003CA")]
	public virtual bool CanSeek
	{
		[Address(RVA = "0x16C29F8", Offset = "0x16C29F8", Length = "0x8")]
		[Token(Token = "0x60010ED")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170003CC")]
	public virtual bool CanTimeout
	{
		[Address(RVA = "0x16C2A08", Offset = "0x16C2A08", Length = "0x8")]
		[Token(Token = "0x60010EF")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170003CB")]
	public virtual bool CanWrite
	{
		[Address(RVA = "0x16C2A00", Offset = "0x16C2A00", Length = "0x8")]
		[Token(Token = "0x60010EE")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170003D1")]
	internal Socket InternalSocket
	{
		[Address(RVA = "0x16C621C", Offset = "0x16C621C", Length = "0x94")]
		[Token(Token = "0x600110B")]
		internal get { } //Length: 148
	}

	[Token(Token = "0x170003CF")]
	public virtual long Length
	{
		[Address(RVA = "0x16C2F08", Offset = "0x16C2F08", Length = "0x4C")]
		[Token(Token = "0x60010F4")]
		 get { } //Length: 76
	}

	[Token(Token = "0x170003D0")]
	public virtual long Position
	{
		[Address(RVA = "0x16C2F54", Offset = "0x16C2F54", Length = "0x4C")]
		[Token(Token = "0x60010F5")]
		 get { } //Length: 76
		[Address(RVA = "0x16C2FA0", Offset = "0x16C2FA0", Length = "0x4C")]
		[Token(Token = "0x60010F6")]
		 set { } //Length: 76
	}

	[Token(Token = "0x170003CD")]
	public virtual int ReadTimeout
	{
		[Address(RVA = "0x16C2A10", Offset = "0x16C2A10", Length = "0x5C")]
		[Token(Token = "0x60010F0")]
		 get { } //Length: 92
		[Address(RVA = "0x16C2BF8", Offset = "0x16C2BF8", Length = "0x84")]
		[Token(Token = "0x60010F1")]
		 set { } //Length: 132
	}

	[Token(Token = "0x170003CE")]
	public virtual int WriteTimeout
	{
		[Address(RVA = "0x16C2E28", Offset = "0x16C2E28", Length = "0x5C")]
		[Token(Token = "0x60010F2")]
		 get { } //Length: 92
		[Address(RVA = "0x16C2E84", Offset = "0x16C2E84", Length = "0x84")]
		[Token(Token = "0x60010F3")]
		 set { } //Length: 132
	}

	[Address(RVA = "0x16C2838", Offset = "0x16C2838", Length = "0xC")]
	[Token(Token = "0x60010E9")]
	public NetworkStream(Socket socket) { }

	[Address(RVA = "0x16C29E4", Offset = "0x16C29E4", Length = "0xC")]
	[Token(Token = "0x60010EA")]
	public NetworkStream(Socket socket, bool ownsSocket) { }

	[Address(RVA = "0x16C2844", Offset = "0x16C2844", Length = "0x1A0")]
	[Token(Token = "0x60010EB")]
	public NetworkStream(Socket socket, FileAccess access, bool ownsSocket) { }

	[Address(RVA = "0x16C4160", Offset = "0x16C4160", Length = "0x350")]
	[Token(Token = "0x6001101")]
	public virtual IAsyncResult BeginRead(Byte[] buffer, int offset, int size, AsyncCallback callback, object state) { }

	[Address(RVA = "0x16C47D4", Offset = "0x16C47D4", Length = "0x350")]
	[Token(Token = "0x6001103")]
	public virtual IAsyncResult BeginWrite(Byte[] buffer, int offset, int size, AsyncCallback callback, object state) { }

	[Address(RVA = "0x16C3F60", Offset = "0x16C3F60", Length = "0x64")]
	[Token(Token = "0x60010FE")]
	public void Close(int timeout) { }

	[Address(RVA = "0x16C3FC4", Offset = "0x16C3FC4", Length = "0x78")]
	[Token(Token = "0x60010FF")]
	protected virtual void Dispose(bool disposing) { }

	[Address(RVA = "0x16C4524", Offset = "0x16C4524", Length = "0x254")]
	[Token(Token = "0x6001102")]
	public virtual int EndRead(IAsyncResult asyncResult) { }

	[Address(RVA = "0x16C4B98", Offset = "0x16C4B98", Length = "0x254")]
	[Token(Token = "0x6001104")]
	public virtual void EndWrite(IAsyncResult asyncResult) { }

	[Address(RVA = "0x16C40CC", Offset = "0x16C40CC", Length = "0x94")]
	[Token(Token = "0x6001100")]
	protected virtual void Finalize() { }

	[Address(RVA = "0x16C60DC", Offset = "0x16C60DC", Length = "0x4")]
	[Token(Token = "0x6001109")]
	public virtual void Flush() { }

	[Address(RVA = "0x16C29F0", Offset = "0x16C29F0", Length = "0x8")]
	[Token(Token = "0x60010EC")]
	public virtual bool get_CanRead() { }

	[Address(RVA = "0x16C29F8", Offset = "0x16C29F8", Length = "0x8")]
	[Token(Token = "0x60010ED")]
	public virtual bool get_CanSeek() { }

	[Address(RVA = "0x16C2A08", Offset = "0x16C2A08", Length = "0x8")]
	[Token(Token = "0x60010EF")]
	public virtual bool get_CanTimeout() { }

	[Address(RVA = "0x16C2A00", Offset = "0x16C2A00", Length = "0x8")]
	[Token(Token = "0x60010EE")]
	public virtual bool get_CanWrite() { }

	[Address(RVA = "0x16C621C", Offset = "0x16C621C", Length = "0x94")]
	[Token(Token = "0x600110B")]
	internal Socket get_InternalSocket() { }

	[Address(RVA = "0x16C2F08", Offset = "0x16C2F08", Length = "0x4C")]
	[Token(Token = "0x60010F4")]
	public virtual long get_Length() { }

	[Address(RVA = "0x16C2F54", Offset = "0x16C2F54", Length = "0x4C")]
	[Token(Token = "0x60010F5")]
	public virtual long get_Position() { }

	[Address(RVA = "0x16C2A10", Offset = "0x16C2A10", Length = "0x5C")]
	[Token(Token = "0x60010F0")]
	public virtual int get_ReadTimeout() { }

	[Address(RVA = "0x16C2E28", Offset = "0x16C2E28", Length = "0x5C")]
	[Token(Token = "0x60010F2")]
	public virtual int get_WriteTimeout() { }

	[Address(RVA = "0x16C33CC", Offset = "0x16C33CC", Length = "0x254")]
	[Token(Token = "0x60010F9")]
	public virtual int Read(Span<Byte> destination) { }

	[Address(RVA = "0x16C3038", Offset = "0x16C3038", Length = "0x338")]
	[Token(Token = "0x60010F8")]
	public virtual int Read(Byte[] buffer, int offset, int size) { }

	[Address(RVA = "0x16C5508", Offset = "0x16C5508", Length = "0x290")]
	[Token(Token = "0x6001106")]
	public virtual ValueTask<Int32> ReadAsync(Memory<Byte> buffer, CancellationToken cancellationToken) { }

	[Address(RVA = "0x16C4E48", Offset = "0x16C4E48", Length = "0x3E0")]
	[Token(Token = "0x6001105")]
	public virtual Task<Int32> ReadAsync(Byte[] buffer, int offset, int size, CancellationToken cancellationToken) { }

	[Address(RVA = "0x16C3728", Offset = "0x16C3728", Length = "0xE8")]
	[Token(Token = "0x60010FA")]
	public virtual int ReadByte() { }

	[Address(RVA = "0x16C2FEC", Offset = "0x16C2FEC", Length = "0x4C")]
	[Token(Token = "0x60010F7")]
	public virtual long Seek(long offset, SeekOrigin origin) { }

	[Address(RVA = "0x16C2FA0", Offset = "0x16C2FA0", Length = "0x4C")]
	[Token(Token = "0x60010F6")]
	public virtual void set_Position(long value) { }

	[Address(RVA = "0x16C2BF8", Offset = "0x16C2BF8", Length = "0x84")]
	[Token(Token = "0x60010F1")]
	public virtual void set_ReadTimeout(int value) { }

	[Address(RVA = "0x16C2E84", Offset = "0x16C2E84", Length = "0x84")]
	[Token(Token = "0x60010F3")]
	public virtual void set_WriteTimeout(int value) { }

	[Address(RVA = "0x16C2C7C", Offset = "0x16C2C7C", Length = "0x1AC")]
	[Token(Token = "0x600110A")]
	internal void SetSocketTimeoutOption(SocketShutdown mode, int timeout, bool silent) { }

	[Address(RVA = "0x16C3BA4", Offset = "0x16C3BA4", Length = "0x254")]
	[Token(Token = "0x60010FC")]
	public virtual void Write(ReadOnlySpan<Byte> source) { }

	[Address(RVA = "0x16C3810", Offset = "0x16C3810", Length = "0x338")]
	[Token(Token = "0x60010FB")]
	public virtual void Write(Byte[] buffer, int offset, int size) { }

	[Address(RVA = "0x16C5798", Offset = "0x16C5798", Length = "0x3E8")]
	[Token(Token = "0x6001107")]
	public virtual Task WriteAsync(Byte[] buffer, int offset, int size, CancellationToken cancellationToken) { }

	[Address(RVA = "0x16C5E50", Offset = "0x16C5E50", Length = "0x28C")]
	[Token(Token = "0x6001108")]
	public virtual ValueTask WriteAsync(ReadOnlyMemory<Byte> buffer, CancellationToken cancellationToken) { }

	[Address(RVA = "0x16C3E84", Offset = "0x16C3E84", Length = "0xDC")]
	[Token(Token = "0x60010FD")]
	public virtual void WriteByte(byte value) { }

}

