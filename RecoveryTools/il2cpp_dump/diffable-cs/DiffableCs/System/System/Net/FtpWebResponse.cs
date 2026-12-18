namespace System.Net;

[Token(Token = "0x20001E6")]
public class FtpWebResponse : WebResponse, IDisposable
{
	[Token(Token = "0x20001E7")]
	public sealed class EmptyStream : MemoryStream
	{

		[Address(RVA = "0x175DE38", Offset = "0x175DE38", Length = "0xA4")]
		[Token(Token = "0x6000CC7")]
		internal EmptyStream() { }

	}

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000761")]
	internal Stream _responseStream; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000762")]
	private long _contentLength; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000763")]
	private Uri _responseUri; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000764")]
	private FtpStatusCode _statusCode; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000765")]
	private string _statusLine; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000766")]
	private WebHeaderCollection _ftpRequestHeaders; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000767")]
	private DateTime _lastModified; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000768")]
	private string _bannerMessage; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000769")]
	private string _welcomeMessage; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x400076A")]
	private string _exitMessage; //Field offset: 0x68

	[Token(Token = "0x170002A2")]
	public virtual WebHeaderCollection Headers
	{
		[Address(RVA = "0x175DFC0", Offset = "0x175DFC0", Length = "0x118")]
		[Token(Token = "0x6000CC4")]
		 get { } //Length: 280
	}

	[Token(Token = "0x170002A3")]
	public virtual Uri ResponseUri
	{
		[Address(RVA = "0x175E0D8", Offset = "0x175E0D8", Length = "0x8")]
		[Token(Token = "0x6000CC5")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170002A4")]
	public FtpStatusCode StatusCode
	{
		[Address(RVA = "0x175E0E0", Offset = "0x175E0E0", Length = "0x8")]
		[Token(Token = "0x6000CC6")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x175D674", Offset = "0x175D674", Length = "0x110")]
	[Token(Token = "0x6000CBF")]
	internal FtpWebResponse(Stream responseStream, long contentLength, Uri responseUri, FtpStatusCode statusCode, string statusLine, DateTime lastModified, string bannerMessage, string welcomeMessage, string exitMessage) { }

	[Address(RVA = "0x175DEDC", Offset = "0x175DEDC", Length = "0xE4")]
	[Token(Token = "0x6000CC3")]
	public virtual void Close() { }

	[Address(RVA = "0x175DFC0", Offset = "0x175DFC0", Length = "0x118")]
	[Token(Token = "0x6000CC4")]
	public virtual WebHeaderCollection get_Headers() { }

	[Address(RVA = "0x175E0D8", Offset = "0x175E0D8", Length = "0x8")]
	[Token(Token = "0x6000CC5")]
	public virtual Uri get_ResponseUri() { }

	[Address(RVA = "0x175E0E0", Offset = "0x175E0E0", Length = "0x8")]
	[Token(Token = "0x6000CC6")]
	public FtpStatusCode get_StatusCode() { }

	[Address(RVA = "0x175DDD8", Offset = "0x175DDD8", Length = "0x60")]
	[Token(Token = "0x6000CC1")]
	public virtual Stream GetResponseStream() { }

	[Address(RVA = "0x175D5E0", Offset = "0x175D5E0", Length = "0x94")]
	[Token(Token = "0x6000CC2")]
	internal void SetResponseStream(Stream stream) { }

	[Address(RVA = "0x175C20C", Offset = "0x175C20C", Length = "0x10")]
	[Token(Token = "0x6000CC0")]
	internal void UpdateStatus(FtpStatusCode statusCode, string statusLine, string exitMessage) { }

}

