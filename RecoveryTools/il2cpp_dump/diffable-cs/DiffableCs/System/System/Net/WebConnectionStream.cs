namespace System.Net;

[Token(Token = "0x2000270")]
internal abstract class WebConnectionStream : Stream
{
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000A3A")]
	protected bool closed; //Field offset: 0x28
	[FieldOffset(Offset = "0x29")]
	[Token(Token = "0x4000A3B")]
	private bool disposed; //Field offset: 0x29
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000A3C")]
	private object locker; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000A3D")]
	private int read_timeout; //Field offset: 0x38
	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x4000A3E")]
	private int write_timeout; //Field offset: 0x3C
	[CompilerGenerated]
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000A3F")]
	private readonly HttpWebRequest <Request>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000A40")]
	private readonly WebConnection <Connection>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000A41")]
	private readonly WebOperation <Operation>k__BackingField; //Field offset: 0x50

	[Token(Token = "0x17000391")]
	public virtual bool CanSeek
	{
		[Address(RVA = "0x178CC88", Offset = "0x178CC88", Length = "0x8")]
		[Token(Token = "0x6001023")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700038E")]
	public virtual bool CanTimeout
	{
		[Address(RVA = "0x178BF20", Offset = "0x178BF20", Length = "0x8")]
		[Token(Token = "0x6001011")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700038B")]
	internal WebConnection Connection
	{
		[Address(RVA = "0x178BEF8", Offset = "0x178BEF8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600100E")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000392")]
	public virtual long Length
	{
		[Address(RVA = "0x178CC90", Offset = "0x178CC90", Length = "0x4C")]
		[Token(Token = "0x6001024")]
		 get { } //Length: 76
	}

	[Token(Token = "0x1700038C")]
	internal WebOperation Operation
	{
		[Address(RVA = "0x178BF00", Offset = "0x178BF00", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600100F")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000393")]
	public virtual long Position
	{
		[Address(RVA = "0x178CCDC", Offset = "0x178CCDC", Length = "0x4C")]
		[Token(Token = "0x6001025")]
		 get { } //Length: 76
		[Address(RVA = "0x178CD28", Offset = "0x178CD28", Length = "0x4C")]
		[Token(Token = "0x6001026")]
		 set { } //Length: 76
	}

	[Token(Token = "0x1700038F")]
	public virtual int ReadTimeout
	{
		[Address(RVA = "0x178BF28", Offset = "0x178BF28", Length = "0x8")]
		[Token(Token = "0x6001012")]
		 get { } //Length: 8
		[Address(RVA = "0x178BF30", Offset = "0x178BF30", Length = "0x5C")]
		[Token(Token = "0x6001013")]
		 set { } //Length: 92
	}

	[Token(Token = "0x1700038A")]
	internal HttpWebRequest Request
	{
		[Address(RVA = "0x178BEF0", Offset = "0x178BEF0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600100D")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x1700038D")]
	internal ServicePoint ServicePoint
	{
		[Address(RVA = "0x178BF08", Offset = "0x178BF08", Length = "0x18")]
		[Token(Token = "0x6001010")]
		internal get { } //Length: 24
	}

	[Token(Token = "0x17000390")]
	public virtual int WriteTimeout
	{
		[Address(RVA = "0x178BF8C", Offset = "0x178BF8C", Length = "0x8")]
		[Token(Token = "0x6001014")]
		 get { } //Length: 8
		[Address(RVA = "0x178BF94", Offset = "0x178BF94", Length = "0x5C")]
		[Token(Token = "0x6001015")]
		 set { } //Length: 92
	}

	[Address(RVA = "0x178BE30", Offset = "0x178BE30", Length = "0xC0")]
	[Token(Token = "0x600100C")]
	protected WebConnectionStream(WebConnection cnc, WebOperation operation) { }

	[Address(RVA = "0x178C470", Offset = "0x178C470", Length = "0x1C0")]
	[Token(Token = "0x6001019")]
	public virtual IAsyncResult BeginRead(Byte[] buffer, int offset, int count, AsyncCallback cb, object state) { }

	[Address(RVA = "0x178C77C", Offset = "0x178C77C", Length = "0x1C0")]
	[Token(Token = "0x600101B")]
	public virtual IAsyncResult BeginWrite(Byte[] buffer, int offset, int count, AsyncCallback cb, object state) { }

	[Address(RVA = "0x178CC28", Offset = "0x178CC28", Length = "0x14")]
	[Token(Token = "0x6001021")]
	public virtual void Close() { }

	[Token(Token = "0x6001020")]
	protected abstract void Close_internal(ref bool disposed) { }

	[Address(RVA = "0x178C630", Offset = "0x178C630", Length = "0x14C")]
	[Token(Token = "0x600101A")]
	public virtual int EndRead(IAsyncResult r) { }

	[Address(RVA = "0x178C93C", Offset = "0x178C93C", Length = "0xF4")]
	[Token(Token = "0x600101C")]
	public virtual void EndWrite(IAsyncResult r) { }

	[Address(RVA = "0x178CC18", Offset = "0x178CC18", Length = "0x4")]
	[Token(Token = "0x600101E")]
	public virtual void Flush() { }

	[Address(RVA = "0x178CC88", Offset = "0x178CC88", Length = "0x8")]
	[Token(Token = "0x6001023")]
	public virtual bool get_CanSeek() { }

	[Address(RVA = "0x178BF20", Offset = "0x178BF20", Length = "0x8")]
	[Token(Token = "0x6001011")]
	public virtual bool get_CanTimeout() { }

	[Address(RVA = "0x178BEF8", Offset = "0x178BEF8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600100E")]
	internal WebConnection get_Connection() { }

	[Address(RVA = "0x178CC90", Offset = "0x178CC90", Length = "0x4C")]
	[Token(Token = "0x6001024")]
	public virtual long get_Length() { }

	[Address(RVA = "0x178BF00", Offset = "0x178BF00", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600100F")]
	internal WebOperation get_Operation() { }

	[Address(RVA = "0x178CCDC", Offset = "0x178CCDC", Length = "0x4C")]
	[Token(Token = "0x6001025")]
	public virtual long get_Position() { }

	[Address(RVA = "0x178BF28", Offset = "0x178BF28", Length = "0x8")]
	[Token(Token = "0x6001012")]
	public virtual int get_ReadTimeout() { }

	[Address(RVA = "0x178BEF0", Offset = "0x178BEF0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600100D")]
	internal HttpWebRequest get_Request() { }

	[Address(RVA = "0x178BF08", Offset = "0x178BF08", Length = "0x18")]
	[Token(Token = "0x6001010")]
	internal ServicePoint get_ServicePoint() { }

	[Address(RVA = "0x178BF8C", Offset = "0x178BF8C", Length = "0x8")]
	[Token(Token = "0x6001014")]
	public virtual int get_WriteTimeout() { }

	[Address(RVA = "0x178BFF0", Offset = "0x178BFF0", Length = "0x168")]
	[Token(Token = "0x6001016")]
	protected Exception GetException(Exception e) { }

	[Address(RVA = "0x178CC1C", Offset = "0x178CC1C", Length = "0xC")]
	[Token(Token = "0x600101F")]
	internal void InternalClose() { }

	[Address(RVA = "0x178C158", Offset = "0x178C158", Length = "0x2B8")]
	[Token(Token = "0x6001018")]
	public virtual int Read(Byte[] buffer, int offset, int count) { }

	[Address(RVA = "0x178CC3C", Offset = "0x178CC3C", Length = "0x4C")]
	[Token(Token = "0x6001022")]
	public virtual long Seek(long a, SeekOrigin b) { }

	[Address(RVA = "0x178CD28", Offset = "0x178CD28", Length = "0x4C")]
	[Token(Token = "0x6001026")]
	public virtual void set_Position(long value) { }

	[Address(RVA = "0x178BF30", Offset = "0x178BF30", Length = "0x5C")]
	[Token(Token = "0x6001013")]
	public virtual void set_ReadTimeout(int value) { }

	[Address(RVA = "0x178BF94", Offset = "0x178BF94", Length = "0x5C")]
	[Token(Token = "0x6001015")]
	public virtual void set_WriteTimeout(int value) { }

	[Token(Token = "0x6001017")]
	protected abstract bool TryReadFromBufferedContent(Byte[] buffer, int offset, int count, out int result) { }

	[Address(RVA = "0x178CA30", Offset = "0x178CA30", Length = "0x1E8")]
	[Token(Token = "0x600101D")]
	public virtual void Write(Byte[] buffer, int offset, int count) { }

}

