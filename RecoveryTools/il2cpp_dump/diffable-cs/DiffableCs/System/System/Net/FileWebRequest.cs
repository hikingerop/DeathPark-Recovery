namespace System.Net;

[Token(Token = "0x200022C")]
public class FileWebRequest : WebRequest, ISerializable
{
	[Token(Token = "0x40008BC")]
	private static WaitCallback s_GetRequestStreamCallback; //Field offset: 0x0
	[Token(Token = "0x40008BD")]
	private static WaitCallback s_GetResponseCallback; //Field offset: 0x8
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40008BE")]
	private string m_connectionGroupName; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40008BF")]
	private long m_contentLength; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40008C0")]
	private ICredentials m_credentials; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40008C1")]
	private FileAccess m_fileAccess; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40008C2")]
	private WebHeaderCollection m_headers; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x40008C3")]
	private string m_method; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x40008C4")]
	private IWebProxy m_proxy; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x40008C5")]
	private ManualResetEvent m_readerEvent; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x40008C6")]
	private bool m_readPending; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x40008C7")]
	private WebResponse m_response; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x40008C8")]
	private Stream m_stream; //Field offset: 0x88
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x40008C9")]
	private bool m_syncHint; //Field offset: 0x90
	[FieldOffset(Offset = "0x94")]
	[Token(Token = "0x40008CA")]
	private int m_timeout; //Field offset: 0x94
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x40008CB")]
	private Uri m_uri; //Field offset: 0x98
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x40008CC")]
	private bool m_writePending; //Field offset: 0xA0
	[FieldOffset(Offset = "0xA1")]
	[Token(Token = "0x40008CD")]
	private bool m_writing; //Field offset: 0xA1
	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x40008CE")]
	private LazyAsyncResult m_WriteAResult; //Field offset: 0xA8
	[FieldOffset(Offset = "0xB0")]
	[Token(Token = "0x40008CF")]
	private LazyAsyncResult m_ReadAResult; //Field offset: 0xB0
	[FieldOffset(Offset = "0xB8")]
	[Token(Token = "0x40008D0")]
	private int m_Aborted; //Field offset: 0xB8

	[Token(Token = "0x17000318")]
	internal bool Aborted
	{
		[Address(RVA = "0x1771BFC", Offset = "0x1771BFC", Length = "0x10")]
		[Token(Token = "0x6000E54")]
		internal get { } //Length: 16
	}

	[Token(Token = "0x17000319")]
	public virtual long ContentLength
	{
		[Address(RVA = "0x1771C0C", Offset = "0x1771C0C", Length = "0x8")]
		[Token(Token = "0x6000E55")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700031A")]
	public virtual ICredentials Credentials
	{
		[Address(RVA = "0x1771C14", Offset = "0x1771C14", Length = "0x8")]
		[Token(Token = "0x6000E56")]
		 get { } //Length: 8
		[Address(RVA = "0x1771C1C", Offset = "0x1771C1C", Length = "0x8")]
		[Token(Token = "0x6000E57")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700031B")]
	public virtual WebHeaderCollection Headers
	{
		[Address(RVA = "0x1771C24", Offset = "0x1771C24", Length = "0x8")]
		[Token(Token = "0x6000E58")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700031C")]
	public virtual string Method
	{
		[Address(RVA = "0x1771C2C", Offset = "0x1771C2C", Length = "0x8")]
		[Token(Token = "0x6000E59")]
		 get { } //Length: 8
		[Address(RVA = "0x1771C34", Offset = "0x1771C34", Length = "0xD4")]
		[Token(Token = "0x6000E5A")]
		 set { } //Length: 212
	}

	[Token(Token = "0x1700031D")]
	public virtual IWebProxy Proxy
	{
		[Address(RVA = "0x1771D08", Offset = "0x1771D08", Length = "0x8")]
		[Token(Token = "0x6000E5B")]
		 get { } //Length: 8
		[Address(RVA = "0x1771D10", Offset = "0x1771D10", Length = "0x8")]
		[Token(Token = "0x6000E5C")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700031F")]
	public virtual Uri RequestUri
	{
		[Address(RVA = "0x1771D9C", Offset = "0x1771D9C", Length = "0x8")]
		[Token(Token = "0x6000E5F")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700031E")]
	public virtual int Timeout
	{
		[Address(RVA = "0x1771D18", Offset = "0x1771D18", Length = "0x8")]
		[Token(Token = "0x6000E5D")]
		 get { } //Length: 8
		[Address(RVA = "0x1771D20", Offset = "0x1771D20", Length = "0x7C")]
		[Token(Token = "0x6000E5E")]
		 set { } //Length: 124
	}

	[Token(Token = "0x17000320")]
	public virtual bool UseDefaultCredentials
	{
		[Address(RVA = "0x1773030", Offset = "0x1773030", Length = "0x28")]
		[Token(Token = "0x6000E66")]
		 get { } //Length: 40
	}

	[Address(RVA = "0x17733E0", Offset = "0x17733E0", Length = "0xD0")]
	[Token(Token = "0x6000E68")]
	private static FileWebRequest() { }

	[Address(RVA = "0x1771440", Offset = "0x1771440", Length = "0x168")]
	[Token(Token = "0x6000E50")]
	internal FileWebRequest(Uri uri) { }

	[Address(RVA = "0x17715A8", Offset = "0x17715A8", Length = "0x3AC")]
	[Obsolete("Serialization is obsoleted for this type. http://go.microsoft.com/fwlink/?linkid=14202")]
	[Token(Token = "0x6000E51")]
	protected FileWebRequest(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	[Address(RVA = "0x1773058", Offset = "0x1773058", Length = "0x388")]
	[Token(Token = "0x6000E67")]
	public virtual void Abort() { }

	[Address(RVA = "0x1771DA4", Offset = "0x1771DA4", Length = "0x2EC")]
	[Token(Token = "0x6000E60")]
	public virtual IAsyncResult BeginGetResponse(AsyncCallback callback, object state) { }

	[Address(RVA = "0x1772090", Offset = "0x1772090", Length = "0x2C0")]
	[Token(Token = "0x6000E61")]
	public virtual WebResponse EndGetResponse(IAsyncResult asyncResult) { }

	[Address(RVA = "0x1771BFC", Offset = "0x1771BFC", Length = "0x10")]
	[Token(Token = "0x6000E54")]
	internal bool get_Aborted() { }

	[Address(RVA = "0x1771C0C", Offset = "0x1771C0C", Length = "0x8")]
	[Token(Token = "0x6000E55")]
	public virtual long get_ContentLength() { }

	[Address(RVA = "0x1771C14", Offset = "0x1771C14", Length = "0x8")]
	[Token(Token = "0x6000E56")]
	public virtual ICredentials get_Credentials() { }

	[Address(RVA = "0x1771C24", Offset = "0x1771C24", Length = "0x8")]
	[Token(Token = "0x6000E58")]
	public virtual WebHeaderCollection get_Headers() { }

	[Address(RVA = "0x1771C2C", Offset = "0x1771C2C", Length = "0x8")]
	[Token(Token = "0x6000E59")]
	public virtual string get_Method() { }

	[Address(RVA = "0x1771D08", Offset = "0x1771D08", Length = "0x8")]
	[Token(Token = "0x6000E5B")]
	public virtual IWebProxy get_Proxy() { }

	[Address(RVA = "0x1771D9C", Offset = "0x1771D9C", Length = "0x8")]
	[Token(Token = "0x6000E5F")]
	public virtual Uri get_RequestUri() { }

	[Address(RVA = "0x1771D18", Offset = "0x1771D18", Length = "0x8")]
	[Token(Token = "0x6000E5D")]
	public virtual int get_Timeout() { }

	[Address(RVA = "0x1773030", Offset = "0x1773030", Length = "0x28")]
	[Token(Token = "0x6000E66")]
	public virtual bool get_UseDefaultCredentials() { }

	[Address(RVA = "0x1771960", Offset = "0x1771960", Length = "0x29C")]
	[Token(Token = "0x6000E53")]
	protected virtual void GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	[Address(RVA = "0x17726A0", Offset = "0x17726A0", Length = "0x20C")]
	[Token(Token = "0x6000E63")]
	private static void GetRequestStreamCallback(object state) { }

	[Address(RVA = "0x1772350", Offset = "0x1772350", Length = "0x350")]
	[Token(Token = "0x6000E62")]
	public virtual WebResponse GetResponse() { }

	[Address(RVA = "0x1772948", Offset = "0x1772948", Length = "0x338")]
	[Token(Token = "0x6000E64")]
	private static void GetResponseCallback(object state) { }

	[Address(RVA = "0x1771C1C", Offset = "0x1771C1C", Length = "0x8")]
	[Token(Token = "0x6000E57")]
	public virtual void set_Credentials(ICredentials value) { }

	[Address(RVA = "0x1771C34", Offset = "0x1771C34", Length = "0xD4")]
	[Token(Token = "0x6000E5A")]
	public virtual void set_Method(string value) { }

	[Address(RVA = "0x1771D10", Offset = "0x1771D10", Length = "0x8")]
	[Token(Token = "0x6000E5C")]
	public virtual void set_Proxy(IWebProxy value) { }

	[Address(RVA = "0x1771D20", Offset = "0x1771D20", Length = "0x7C")]
	[Token(Token = "0x6000E5E")]
	public virtual void set_Timeout(int value) { }

	[Address(RVA = "0x1771954", Offset = "0x1771954", Length = "0xC")]
	[Token(Token = "0x6000E52")]
	private override void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	[Address(RVA = "0x1772F50", Offset = "0x1772F50", Length = "0xE0")]
	[Token(Token = "0x6000E65")]
	internal void UnblockReader() { }

}

