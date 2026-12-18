namespace Mono;

[Token(Token = "0x2000011")]
internal interface ISystemDependencyProvider
{

	[Token(Token = "0x17000004")]
	public ISystemCertificateProvider CertificateProvider
	{
		[Token(Token = "0x6000034")]
		 get { } //Length: 0
	}

	[Token(Token = "0x6000034")]
	public ISystemCertificateProvider get_CertificateProvider() { }

}

