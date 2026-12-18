namespace System.Net;

[Token(Token = "0x20001E8")]
internal class NetworkStreamWrapper : Stream
{
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400076B")]
	private TcpClient _client; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400076C")]
	private NetworkStream _networkStream; //Field offset: 0x30

	[Token(Token = "0x170002A9")]
	public virtual bool CanRead
	{
		[Address(RVA = "0x175E0F8", Offset = "0x175E0F8", Length = "0x1C")]
		[Token(Token = "0x6000CCE")]
		 get { } //Length: 28
	}

	[Token(Token = "0x170002AA")]
	public virtual bool CanSeek
	{
		[Address(RVA = "0x175E114", Offset = "0x175E114", Length = "0x1C")]
		[Token(Token = "0x6000CCF")]
		 get { } //Length: 28
	}

	[Token(Token = "0x170002AC")]
	public virtual bool CanTimeout
	{
		[Address(RVA = "0x175E14C", Offset = "0x175E14C", Length = "0x1C")]
		[Token(Token = "0x6000CD1")]
		 get { } //Length: 28
	}

	[Token(Token = "0x170002AB")]
	public virtual bool CanWrite
	{
		[Address(RVA = "0x175E130", Offset = "0x175E130", Length = "0x1C")]
		[Token(Token = "0x6000CD0")]
		 get { } //Length: 28
	}

	[Token(Token = "0x170002AF")]
	public virtual long Length
	{
		[Address(RVA = "0x175E1E8", Offset = "0x175E1E8", Length = "0x1C")]
		[Token(Token = "0x6000CD6")]
		 get { } //Length: 28
	}

	[Token(Token = "0x170002A8")]
	internal NetworkStream NetworkStream
	{
		[Address(RVA = "0x175E0E8", Offset = "0x175E0E8", Length = "0x8")]
		[Token(Token = "0x6000CCC")]
		internal get { } //Length: 8
		[Address(RVA = "0x175E0F0", Offset = "0x175E0F0", Length = "0x8")]
		[Token(Token = "0x6000CCD")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x170002B0")]
	public virtual long Position
	{
		[Address(RVA = "0x175E204", Offset = "0x175E204", Length = "0x1C")]
		[Token(Token = "0x6000CD7")]
		 get { } //Length: 28
		[Address(RVA = "0x175E220", Offset = "0x175E220", Length = "0x20")]
		[Token(Token = "0x6000CD8")]
		 set { } //Length: 32
	}

	[Token(Token = "0x170002AD")]
	public virtual int ReadTimeout
	{
		[Address(RVA = "0x175E168", Offset = "0x175E168", Length = "0x20")]
		[Token(Token = "0x6000CD2")]
		 get { } //Length: 32
		[Address(RVA = "0x175E188", Offset = "0x175E188", Length = "0x20")]
		[Token(Token = "0x6000CD3")]
		 set { } //Length: 32
	}

	[Token(Token = "0x170002A6")]
	internal IPAddress ServerAddress
	{
		[Address(RVA = "0x1752DDC", Offset = "0x1752DDC", Length = "0x94")]
		[Token(Token = "0x6000CCA")]
		internal get { } //Length: 148
	}

	[Token(Token = "0x170002A7")]
	internal Socket Socket
	{
		[Address(RVA = "0x1754B34", Offset = "0x1754B34", Length = "0x18")]
		[Token(Token = "0x6000CCB")]
		internal get { } //Length: 24
	}

	[Token(Token = "0x170002A5")]
	protected bool UsingSecureStream
	{
		[Address(RVA = "0x1753600", Offset = "0x1753600", Length = "0x7C")]
		[Token(Token = "0x6000CC9")]
		 get { } //Length: 124
	}

	[Token(Token = "0x170002AE")]
	public virtual int WriteTimeout
	{
		[Address(RVA = "0x175E1A8", Offset = "0x175E1A8", Length = "0x20")]
		[Token(Token = "0x6000CD4")]
		 get { } //Length: 32
		[Address(RVA = "0x175E1C8", Offset = "0x175E1C8", Length = "0x20")]
		[Token(Token = "0x6000CD5")]
		 set { } //Length: 32
	}

	[Address(RVA = "0x17507B8", Offset = "0x17507B8", Length = "0x84")]
	[Token(Token = "0x6000CC8")]
	internal NetworkStreamWrapper(TcpClient client) { }

	[Address(RVA = "0x175E344", Offset = "0x175E344", Length = "0x20")]
	[Token(Token = "0x6000CDF")]
	public virtual IAsyncResult BeginRead(Byte[] buffer, int offset, int size, AsyncCallback callback, object state) { }

	[Address(RVA = "0x175E3A4", Offset = "0x175E3A4", Length = "0x20")]
	[Token(Token = "0x6000CE2")]
	public virtual IAsyncResult BeginWrite(Byte[] buffer, int offset, int size, AsyncCallback callback, object state) { }

	[Address(RVA = "0x1750A28", Offset = "0x1750A28", Length = "0x30")]
	[Token(Token = "0x6000CDE")]
	public void Close(int timeout) { }

	[Address(RVA = "0x1751D10", Offset = "0x1751D10", Length = "0x38")]
	[Token(Token = "0x6000CDD")]
	internal void CloseSocket() { }

	[Address(RVA = "0x175E2A0", Offset = "0x175E2A0", Length = "0xA4")]
	[Token(Token = "0x6000CDC")]
	protected virtual void Dispose(bool disposing) { }

	[Address(RVA = "0x175E364", Offset = "0x175E364", Length = "0x20")]
	[Token(Token = "0x6000CE0")]
	public virtual int EndRead(IAsyncResult asyncResult) { }

	[Address(RVA = "0x175E3C4", Offset = "0x175E3C4", Length = "0x20")]
	[Token(Token = "0x6000CE3")]
	public virtual void EndWrite(IAsyncResult asyncResult) { }

	[Address(RVA = "0x175E404", Offset = "0x175E404", Length = "0x20")]
	[Token(Token = "0x6000CE5")]
	public virtual void Flush() { }

	[Address(RVA = "0x175E0F8", Offset = "0x175E0F8", Length = "0x1C")]
	[Token(Token = "0x6000CCE")]
	public virtual bool get_CanRead() { }

	[Address(RVA = "0x175E114", Offset = "0x175E114", Length = "0x1C")]
	[Token(Token = "0x6000CCF")]
	public virtual bool get_CanSeek() { }

	[Address(RVA = "0x175E14C", Offset = "0x175E14C", Length = "0x1C")]
	[Token(Token = "0x6000CD1")]
	public virtual bool get_CanTimeout() { }

	[Address(RVA = "0x175E130", Offset = "0x175E130", Length = "0x1C")]
	[Token(Token = "0x6000CD0")]
	public virtual bool get_CanWrite() { }

	[Address(RVA = "0x175E1E8", Offset = "0x175E1E8", Length = "0x1C")]
	[Token(Token = "0x6000CD6")]
	public virtual long get_Length() { }

	[Address(RVA = "0x175E0E8", Offset = "0x175E0E8", Length = "0x8")]
	[Token(Token = "0x6000CCC")]
	internal NetworkStream get_NetworkStream() { }

	[Address(RVA = "0x175E204", Offset = "0x175E204", Length = "0x1C")]
	[Token(Token = "0x6000CD7")]
	public virtual long get_Position() { }

	[Address(RVA = "0x175E168", Offset = "0x175E168", Length = "0x20")]
	[Token(Token = "0x6000CD2")]
	public virtual int get_ReadTimeout() { }

	[Address(RVA = "0x1752DDC", Offset = "0x1752DDC", Length = "0x94")]
	[Token(Token = "0x6000CCA")]
	internal IPAddress get_ServerAddress() { }

	[Address(RVA = "0x1754B34", Offset = "0x1754B34", Length = "0x18")]
	[Token(Token = "0x6000CCB")]
	internal Socket get_Socket() { }

	[Address(RVA = "0x1753600", Offset = "0x1753600", Length = "0x7C")]
	[Token(Token = "0x6000CC9")]
	protected bool get_UsingSecureStream() { }

	[Address(RVA = "0x175E1A8", Offset = "0x175E1A8", Length = "0x20")]
	[Token(Token = "0x6000CD4")]
	public virtual int get_WriteTimeout() { }

	[Address(RVA = "0x175E260", Offset = "0x175E260", Length = "0x20")]
	[Token(Token = "0x6000CDA")]
	public virtual int Read(Byte[] buffer, int offset, int size) { }

	[Address(RVA = "0x175E384", Offset = "0x175E384", Length = "0x20")]
	[Token(Token = "0x6000CE1")]
	public virtual Task<Int32> ReadAsync(Byte[] buffer, int offset, int count, CancellationToken cancellationToken) { }

	[Address(RVA = "0x175E240", Offset = "0x175E240", Length = "0x20")]
	[Token(Token = "0x6000CD9")]
	public virtual long Seek(long offset, SeekOrigin origin) { }

	[Address(RVA = "0x175E0F0", Offset = "0x175E0F0", Length = "0x8")]
	[Token(Token = "0x6000CCD")]
	internal void set_NetworkStream(NetworkStream value) { }

	[Address(RVA = "0x175E220", Offset = "0x175E220", Length = "0x20")]
	[Token(Token = "0x6000CD8")]
	public virtual void set_Position(long value) { }

	[Address(RVA = "0x175E188", Offset = "0x175E188", Length = "0x20")]
	[Token(Token = "0x6000CD3")]
	public virtual void set_ReadTimeout(int value) { }

	[Address(RVA = "0x175E1C8", Offset = "0x175E1C8", Length = "0x20")]
	[Token(Token = "0x6000CD5")]
	public virtual void set_WriteTimeout(int value) { }

	[Address(RVA = "0x175B964", Offset = "0x175B964", Length = "0x50")]
	[Token(Token = "0x6000CE6")]
	internal void SetSocketTimeoutOption(int timeout) { }

	[Address(RVA = "0x175E280", Offset = "0x175E280", Length = "0x20")]
	[Token(Token = "0x6000CDB")]
	public virtual void Write(Byte[] buffer, int offset, int size) { }

	[Address(RVA = "0x175E3E4", Offset = "0x175E3E4", Length = "0x20")]
	[Token(Token = "0x6000CE4")]
	public virtual Task WriteAsync(Byte[] buffer, int offset, int count, CancellationToken cancellationToken) { }

}

