namespace System.Net;

[Token(Token = "0x20001DD")]
internal class FtpDataStream : Stream, ICloseEx
{
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400070D")]
	private FtpWebRequest _request; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400070E")]
	private NetworkStream _networkStream; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400070F")]
	private bool _writeable; //Field offset: 0x38
	[FieldOffset(Offset = "0x39")]
	[Token(Token = "0x4000710")]
	private bool _readable; //Field offset: 0x39
	[FieldOffset(Offset = "0x3A")]
	[Token(Token = "0x4000711")]
	private bool _isFullyRead; //Field offset: 0x3A
	[FieldOffset(Offset = "0x3B")]
	[Token(Token = "0x4000712")]
	private bool _closing; //Field offset: 0x3B

	[Token(Token = "0x17000281")]
	public virtual bool CanRead
	{
		[Address(RVA = "0x1757738", Offset = "0x1757738", Length = "0x8")]
		[Token(Token = "0x6000C6D")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000282")]
	public virtual bool CanSeek
	{
		[Address(RVA = "0x1757740", Offset = "0x1757740", Length = "0x1C")]
		[Token(Token = "0x6000C6E")]
		 get { } //Length: 28
	}

	[Token(Token = "0x17000286")]
	public virtual bool CanTimeout
	{
		[Address(RVA = "0x175820C", Offset = "0x175820C", Length = "0x1C")]
		[Token(Token = "0x6000C7C")]
		 get { } //Length: 28
	}

	[Token(Token = "0x17000283")]
	public virtual bool CanWrite
	{
		[Address(RVA = "0x175775C", Offset = "0x175775C", Length = "0x8")]
		[Token(Token = "0x6000C6F")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000284")]
	public virtual long Length
	{
		[Address(RVA = "0x1757764", Offset = "0x1757764", Length = "0x1C")]
		[Token(Token = "0x6000C70")]
		 get { } //Length: 28
	}

	[Token(Token = "0x17000285")]
	public virtual long Position
	{
		[Address(RVA = "0x1757780", Offset = "0x1757780", Length = "0x1C")]
		[Token(Token = "0x6000C71")]
		 get { } //Length: 28
		[Address(RVA = "0x175779C", Offset = "0x175779C", Length = "0x20")]
		[Token(Token = "0x6000C72")]
		 set { } //Length: 32
	}

	[Token(Token = "0x17000287")]
	public virtual int ReadTimeout
	{
		[Address(RVA = "0x1758228", Offset = "0x1758228", Length = "0x20")]
		[Token(Token = "0x6000C7D")]
		 get { } //Length: 32
		[Address(RVA = "0x1758248", Offset = "0x1758248", Length = "0x20")]
		[Token(Token = "0x6000C7E")]
		 set { } //Length: 32
	}

	[Token(Token = "0x17000288")]
	public virtual int WriteTimeout
	{
		[Address(RVA = "0x1758268", Offset = "0x1758268", Length = "0x20")]
		[Token(Token = "0x6000C7F")]
		 get { } //Length: 32
		[Address(RVA = "0x1758288", Offset = "0x1758288", Length = "0x20")]
		[Token(Token = "0x6000C80")]
		 set { } //Length: 32
	}

	[Address(RVA = "0x1753504", Offset = "0x1753504", Length = "0xFC")]
	[Token(Token = "0x6000C69")]
	internal FtpDataStream(NetworkStream networkStream, FtpWebRequest request, TriState writeOnly) { }

	[Address(RVA = "0x1757A64", Offset = "0x1757A64", Length = "0x2DC")]
	[Token(Token = "0x6000C76")]
	private void AsyncReadCallback(IAsyncResult ar) { }

	[Address(RVA = "0x1757D40", Offset = "0x1757D40", Length = "0x198")]
	[Token(Token = "0x6000C77")]
	public virtual IAsyncResult BeginRead(Byte[] buffer, int offset, int size, AsyncCallback callback, object state) { }

	[Address(RVA = "0x1758064", Offset = "0x1758064", Length = "0xF4")]
	[Token(Token = "0x6000C79")]
	public virtual IAsyncResult BeginWrite(Byte[] buffer, int offset, int size, AsyncCallback callback, object state) { }

	[Address(RVA = "0x17576F8", Offset = "0x17576F8", Length = "0x40")]
	[Token(Token = "0x6000C6C")]
	private void CheckError() { }

	[Address(RVA = "0x1757164", Offset = "0x1757164", Length = "0x174")]
	[Token(Token = "0x6000C6A")]
	protected virtual void Dispose(bool disposing) { }

	[Address(RVA = "0x1757ED8", Offset = "0x1757ED8", Length = "0x18C")]
	[Token(Token = "0x6000C78")]
	public virtual int EndRead(IAsyncResult ar) { }

	[Address(RVA = "0x1758158", Offset = "0x1758158", Length = "0x94")]
	[Token(Token = "0x6000C7A")]
	public virtual void EndWrite(IAsyncResult asyncResult) { }

	[Address(RVA = "0x17581EC", Offset = "0x17581EC", Length = "0x20")]
	[Token(Token = "0x6000C7B")]
	public virtual void Flush() { }

	[Address(RVA = "0x1757738", Offset = "0x1757738", Length = "0x8")]
	[Token(Token = "0x6000C6D")]
	public virtual bool get_CanRead() { }

	[Address(RVA = "0x1757740", Offset = "0x1757740", Length = "0x1C")]
	[Token(Token = "0x6000C6E")]
	public virtual bool get_CanSeek() { }

	[Address(RVA = "0x175820C", Offset = "0x175820C", Length = "0x1C")]
	[Token(Token = "0x6000C7C")]
	public virtual bool get_CanTimeout() { }

	[Address(RVA = "0x175775C", Offset = "0x175775C", Length = "0x8")]
	[Token(Token = "0x6000C6F")]
	public virtual bool get_CanWrite() { }

	[Address(RVA = "0x1757764", Offset = "0x1757764", Length = "0x1C")]
	[Token(Token = "0x6000C70")]
	public virtual long get_Length() { }

	[Address(RVA = "0x1757780", Offset = "0x1757780", Length = "0x1C")]
	[Token(Token = "0x6000C71")]
	public virtual long get_Position() { }

	[Address(RVA = "0x1758228", Offset = "0x1758228", Length = "0x20")]
	[Token(Token = "0x6000C7D")]
	public virtual int get_ReadTimeout() { }

	[Address(RVA = "0x1758268", Offset = "0x1758268", Length = "0x20")]
	[Token(Token = "0x6000C7F")]
	public virtual int get_WriteTimeout() { }

	[Address(RVA = "0x1757888", Offset = "0x1757888", Length = "0x104")]
	[Token(Token = "0x6000C74")]
	public virtual int Read(Byte[] buffer, int offset, int size) { }

	[Address(RVA = "0x17577BC", Offset = "0x17577BC", Length = "0xCC")]
	[Token(Token = "0x6000C73")]
	public virtual long Seek(long offset, SeekOrigin origin) { }

	[Address(RVA = "0x175779C", Offset = "0x175779C", Length = "0x20")]
	[Token(Token = "0x6000C72")]
	public virtual void set_Position(long value) { }

	[Address(RVA = "0x1758248", Offset = "0x1758248", Length = "0x20")]
	[Token(Token = "0x6000C7E")]
	public virtual void set_ReadTimeout(int value) { }

	[Address(RVA = "0x1758288", Offset = "0x1758288", Length = "0x20")]
	[Token(Token = "0x6000C80")]
	public virtual void set_WriteTimeout(int value) { }

	[Address(RVA = "0x17582A8", Offset = "0x17582A8", Length = "0x50")]
	[Token(Token = "0x6000C81")]
	internal void SetSocketTimeoutOption(int timeout) { }

	[Address(RVA = "0x17572D8", Offset = "0x17572D8", Length = "0x420")]
	[Token(Token = "0x6000C6B")]
	private override void System.Net.ICloseEx.CloseEx(CloseExState closeState) { }

	[Address(RVA = "0x175798C", Offset = "0x175798C", Length = "0xD8")]
	[Token(Token = "0x6000C75")]
	public virtual void Write(Byte[] buffer, int offset, int size) { }

}

