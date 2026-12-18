namespace System.Net;

[Token(Token = "0x2000238")]
internal class ServerCertValidationCallback
{
	[Token(Token = "0x2000239")]
	private class CallbackContext
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40008E5")]
		internal readonly object request; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40008E6")]
		internal readonly X509Certificate certificate; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40008E7")]
		internal readonly X509Chain chain; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40008E8")]
		internal readonly SslPolicyErrors sslPolicyErrors; //Field offset: 0x28
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x40008E9")]
		internal bool result; //Field offset: 0x2C

		[Address(RVA = "0x1776668", Offset = "0x1776668", Length = "0x44")]
		[Token(Token = "0x6000EA6")]
		internal CallbackContext(object request, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors) { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40008E3")]
	private readonly RemoteCertificateValidationCallback m_ValidationCallback; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40008E4")]
	private readonly ExecutionContext m_Context; //Field offset: 0x18

	[Token(Token = "0x17000328")]
	internal RemoteCertificateValidationCallback ValidationCallback
	{
		[Address(RVA = "0x1776448", Offset = "0x1776448", Length = "0x8")]
		[Token(Token = "0x6000EA3")]
		internal get { } //Length: 8
	}

	[Address(RVA = "0x17763D0", Offset = "0x17763D0", Length = "0x78")]
	[Token(Token = "0x6000EA2")]
	internal ServerCertValidationCallback(RemoteCertificateValidationCallback validationCallback) { }

	[Address(RVA = "0x1776450", Offset = "0x1776450", Length = "0xAC")]
	[Token(Token = "0x6000EA4")]
	internal void Callback(object state) { }

	[Address(RVA = "0x1776448", Offset = "0x1776448", Length = "0x8")]
	[Token(Token = "0x6000EA3")]
	internal RemoteCertificateValidationCallback get_ValidationCallback() { }

	[Address(RVA = "0x17764FC", Offset = "0x17764FC", Length = "0x16C")]
	[Token(Token = "0x6000EA5")]
	internal bool Invoke(object request, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors) { }

}

