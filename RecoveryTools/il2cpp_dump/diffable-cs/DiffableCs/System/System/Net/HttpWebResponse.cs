namespace System.Net;

[Token(Token = "0x2000253")]
public class HttpWebResponse : WebResponse, ISerializable, IDisposable
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000980")]
	private Uri uri; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000981")]
	private WebHeaderCollection webHeaders; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000982")]
	private CookieCollection cookieCollection; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000983")]
	private string method; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000984")]
	private Version version; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000985")]
	private HttpStatusCode statusCode; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000986")]
	private string statusDescription; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000987")]
	private long contentLength; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000988")]
	private string contentType; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000989")]
	private CookieContainer cookie_container; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x400098A")]
	private bool disposed; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x400098B")]
	private Stream stream; //Field offset: 0x78

	[Token(Token = "0x17000360")]
	public virtual WebHeaderCollection Headers
	{
		[Address(RVA = "0x1781C04", Offset = "0x1781C04", Length = "0x8")]
		[Token(Token = "0x6000F5A")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000361")]
	public virtual Uri ResponseUri
	{
		[Address(RVA = "0x1781C0C", Offset = "0x1781C0C", Length = "0x18")]
		[Token(Token = "0x6000F5B")]
		 get { } //Length: 24
	}

	[Token(Token = "0x17000362")]
	public override HttpStatusCode StatusCode
	{
		[Address(RVA = "0x1781C98", Offset = "0x1781C98", Length = "0x8")]
		[Token(Token = "0x6000F5C")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000363")]
	public override string StatusDescription
	{
		[Address(RVA = "0x1781CA0", Offset = "0x1781CA0", Length = "0x18")]
		[Token(Token = "0x6000F5D")]
		 get { } //Length: 24
	}

	[Address(RVA = "0x1781594", Offset = "0x1781594", Length = "0x8")]
	[Token(Token = "0x6000F56")]
	public HttpWebResponse() { }

	[Address(RVA = "0x178159C", Offset = "0x178159C", Length = "0xB8")]
	[Token(Token = "0x6000F57")]
	internal HttpWebResponse(Uri uri, string method, HttpStatusCode status, WebHeaderCollection headers) { }

	[Address(RVA = "0x1780D30", Offset = "0x1780D30", Length = "0x318")]
	[Token(Token = "0x6000F58")]
	internal HttpWebResponse(Uri uri, string method, WebResponseStream stream, CookieContainer container) { }

	[Address(RVA = "0x1781868", Offset = "0x1781868", Length = "0x39C")]
	[Obsolete("Serialization is obsoleted for this type", False)]
	[Token(Token = "0x6000F59")]
	protected HttpWebResponse(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	[Address(RVA = "0x1781C24", Offset = "0x1781C24", Length = "0x74")]
	[Token(Token = "0x6000F64")]
	private void CheckDisposed() { }

	[Address(RVA = "0x1781F28", Offset = "0x1781F28", Length = "0x30")]
	[Token(Token = "0x6000F61")]
	public virtual void Close() { }

	[Address(RVA = "0x1781F68", Offset = "0x1781F68", Length = "0x14")]
	[Token(Token = "0x6000F63")]
	protected virtual void Dispose(bool disposing) { }

	[Address(RVA = "0x1781654", Offset = "0x1781654", Length = "0x214")]
	[Token(Token = "0x6000F65")]
	private void FillCookies() { }

	[Address(RVA = "0x1781C04", Offset = "0x1781C04", Length = "0x8")]
	[Token(Token = "0x6000F5A")]
	public virtual WebHeaderCollection get_Headers() { }

	[Address(RVA = "0x1781C0C", Offset = "0x1781C0C", Length = "0x18")]
	[Token(Token = "0x6000F5B")]
	public virtual Uri get_ResponseUri() { }

	[Address(RVA = "0x1781C98", Offset = "0x1781C98", Length = "0x8")]
	[Token(Token = "0x6000F5C")]
	public override HttpStatusCode get_StatusCode() { }

	[Address(RVA = "0x1781CA0", Offset = "0x1781CA0", Length = "0x18")]
	[Token(Token = "0x6000F5D")]
	public override string get_StatusDescription() { }

	[Address(RVA = "0x1781D68", Offset = "0x1781D68", Length = "0x1C0")]
	[Token(Token = "0x6000F60")]
	protected virtual void GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	[Address(RVA = "0x1781CB8", Offset = "0x1781CB8", Length = "0xA4")]
	[Token(Token = "0x6000F5E")]
	public virtual Stream GetResponseStream() { }

	[Address(RVA = "0x1781F58", Offset = "0x1781F58", Length = "0x10")]
	[Token(Token = "0x6000F62")]
	private override void System.IDisposable.Dispose() { }

	[Address(RVA = "0x1781D5C", Offset = "0x1781D5C", Length = "0xC")]
	[Token(Token = "0x6000F5F")]
	private override void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

}

