namespace System.Net;

[Token(Token = "0x20001F1")]
public interface ICertificatePolicy
{

	[Token(Token = "0x6000CF6")]
	public bool CheckValidationResult(ServicePoint srvPoint, X509Certificate certificate, WebRequest request, int certificateProblem) { }

}

