namespace System.Xml;

[Token(Token = "0x20000CC")]
internal class XmlRegisteredNonCachedStream : Stream
{
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400056B")]
	protected Stream stream; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400056C")]
	private XmlDownloadManager downloadManager; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400056D")]
	private string host; //Field offset: 0x38

	[Token(Token = "0x170002C9")]
	public virtual bool CanRead
	{
		[Address(RVA = "0x16585D8", Offset = "0x16585D8", Length = "0x1C")]
		[Token(Token = "0x6000B09")]
		 get { } //Length: 28
	}

	[Token(Token = "0x170002CA")]
	public virtual bool CanSeek
	{
		[Address(RVA = "0x16585F4", Offset = "0x16585F4", Length = "0x1C")]
		[Token(Token = "0x6000B0A")]
		 get { } //Length: 28
	}

	[Token(Token = "0x170002CB")]
	public virtual bool CanWrite
	{
		[Address(RVA = "0x1658610", Offset = "0x1658610", Length = "0x1C")]
		[Token(Token = "0x6000B0B")]
		 get { } //Length: 28
	}

	[Token(Token = "0x170002CC")]
	public virtual long Length
	{
		[Address(RVA = "0x165862C", Offset = "0x165862C", Length = "0x1C")]
		[Token(Token = "0x6000B0C")]
		 get { } //Length: 28
	}

	[Token(Token = "0x170002CD")]
	public virtual long Position
	{
		[Address(RVA = "0x1658648", Offset = "0x1658648", Length = "0x1C")]
		[Token(Token = "0x6000B0D")]
		 get { } //Length: 28
		[Address(RVA = "0x1658664", Offset = "0x1658664", Length = "0x20")]
		[Token(Token = "0x6000B0E")]
		 set { } //Length: 32
	}

	[Address(RVA = "0x1657434", Offset = "0x1657434", Length = "0x80")]
	[Token(Token = "0x6000AFC")]
	internal XmlRegisteredNonCachedStream(Stream stream, XmlDownloadManager downloadManager, string host) { }

	[Address(RVA = "0x1658498", Offset = "0x1658498", Length = "0x20")]
	[Token(Token = "0x6000AFF")]
	public virtual IAsyncResult BeginRead(Byte[] buffer, int offset, int count, AsyncCallback callback, object state) { }

	[Address(RVA = "0x16584B8", Offset = "0x16584B8", Length = "0x20")]
	[Token(Token = "0x6000B00")]
	public virtual IAsyncResult BeginWrite(Byte[] buffer, int offset, int count, AsyncCallback callback, object state) { }

	[Address(RVA = "0x1658364", Offset = "0x1658364", Length = "0x134")]
	[Token(Token = "0x6000AFE")]
	protected virtual void Dispose(bool disposing) { }

	[Address(RVA = "0x16584D8", Offset = "0x16584D8", Length = "0x20")]
	[Token(Token = "0x6000B01")]
	public virtual int EndRead(IAsyncResult asyncResult) { }

	[Address(RVA = "0x16584F8", Offset = "0x16584F8", Length = "0x20")]
	[Token(Token = "0x6000B02")]
	public virtual void EndWrite(IAsyncResult asyncResult) { }

	[Address(RVA = "0x16582CC", Offset = "0x16582CC", Length = "0x98")]
	[Token(Token = "0x6000AFD")]
	protected virtual void Finalize() { }

	[Address(RVA = "0x1658518", Offset = "0x1658518", Length = "0x20")]
	[Token(Token = "0x6000B03")]
	public virtual void Flush() { }

	[Address(RVA = "0x16585D8", Offset = "0x16585D8", Length = "0x1C")]
	[Token(Token = "0x6000B09")]
	public virtual bool get_CanRead() { }

	[Address(RVA = "0x16585F4", Offset = "0x16585F4", Length = "0x1C")]
	[Token(Token = "0x6000B0A")]
	public virtual bool get_CanSeek() { }

	[Address(RVA = "0x1658610", Offset = "0x1658610", Length = "0x1C")]
	[Token(Token = "0x6000B0B")]
	public virtual bool get_CanWrite() { }

	[Address(RVA = "0x165862C", Offset = "0x165862C", Length = "0x1C")]
	[Token(Token = "0x6000B0C")]
	public virtual long get_Length() { }

	[Address(RVA = "0x1658648", Offset = "0x1658648", Length = "0x1C")]
	[Token(Token = "0x6000B0D")]
	public virtual long get_Position() { }

	[Address(RVA = "0x1658538", Offset = "0x1658538", Length = "0x20")]
	[Token(Token = "0x6000B04")]
	public virtual int Read(Byte[] buffer, int offset, int count) { }

	[Address(RVA = "0x1658558", Offset = "0x1658558", Length = "0x20")]
	[Token(Token = "0x6000B05")]
	public virtual int ReadByte() { }

	[Address(RVA = "0x1658578", Offset = "0x1658578", Length = "0x20")]
	[Token(Token = "0x6000B06")]
	public virtual long Seek(long offset, SeekOrigin origin) { }

	[Address(RVA = "0x1658664", Offset = "0x1658664", Length = "0x20")]
	[Token(Token = "0x6000B0E")]
	public virtual void set_Position(long value) { }

	[Address(RVA = "0x1658598", Offset = "0x1658598", Length = "0x20")]
	[Token(Token = "0x6000B07")]
	public virtual void Write(Byte[] buffer, int offset, int count) { }

	[Address(RVA = "0x16585B8", Offset = "0x16585B8", Length = "0x20")]
	[Token(Token = "0x6000B08")]
	public virtual void WriteByte(byte value) { }

}

