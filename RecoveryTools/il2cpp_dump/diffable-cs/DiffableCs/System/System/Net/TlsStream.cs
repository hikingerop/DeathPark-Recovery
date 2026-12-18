namespace System.Net;

[Token(Token = "0x20001CC")]
internal class TlsStream : NetworkStream
{
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x400066D")]
	private SslStream _sslStream; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x400066E")]
	private string _host; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x400066F")]
	private X509CertificateCollection _clientCertificates; //Field offset: 0x58

	[Address(RVA = "0x174DF90", Offset = "0x174DF90", Length = "0xCC")]
	[Token(Token = "0x6000BE2")]
	public TlsStream(NetworkStream stream, Socket socket, string host, X509CertificateCollection clientCertificates) { }

	[Address(RVA = "0x174E05C", Offset = "0x174E05C", Length = "0x100")]
	[Token(Token = "0x6000BE3")]
	public void AuthenticateAsClient() { }

	[Address(RVA = "0x174E15C", Offset = "0x174E15C", Length = "0x118")]
	[Token(Token = "0x6000BE4")]
	public IAsyncResult BeginAuthenticateAsClient(AsyncCallback asyncCallback, object state) { }

	[Address(RVA = "0x174E314", Offset = "0x174E314", Length = "0x20")]
	[Token(Token = "0x6000BEA")]
	public virtual IAsyncResult BeginRead(Byte[] buffer, int offset, int count, AsyncCallback callback, object state) { }

	[Address(RVA = "0x174E294", Offset = "0x174E294", Length = "0x20")]
	[Token(Token = "0x6000BE6")]
	public virtual IAsyncResult BeginWrite(Byte[] buffer, int offset, int size, AsyncCallback callback, object state) { }

	[Address(RVA = "0x174E354", Offset = "0x174E354", Length = "0x34")]
	[Token(Token = "0x6000BEC")]
	public virtual void Close() { }

	[Address(RVA = "0x174E274", Offset = "0x174E274", Length = "0x20")]
	[Token(Token = "0x6000BE5")]
	public void EndAuthenticateAsClient(IAsyncResult asyncResult) { }

	[Address(RVA = "0x174E334", Offset = "0x174E334", Length = "0x20")]
	[Token(Token = "0x6000BEB")]
	public virtual int EndRead(IAsyncResult asyncResult) { }

	[Address(RVA = "0x174E2B4", Offset = "0x174E2B4", Length = "0x20")]
	[Token(Token = "0x6000BE7")]
	public virtual void EndWrite(IAsyncResult result) { }

	[Address(RVA = "0x174E2F4", Offset = "0x174E2F4", Length = "0x20")]
	[Token(Token = "0x6000BE9")]
	public virtual int Read(Byte[] buffer, int offset, int size) { }

	[Address(RVA = "0x174E2D4", Offset = "0x174E2D4", Length = "0x20")]
	[Token(Token = "0x6000BE8")]
	public virtual void Write(Byte[] buffer, int offset, int size) { }

}

