namespace Mono.Security.X509;

[Token(Token = "0x2000019")]
public sealed class X509StoreManager
{
	[Token(Token = "0x4000078")]
	private static string _userPath; //Field offset: 0x0
	[Token(Token = "0x4000079")]
	private static string _localMachinePath; //Field offset: 0x8
	[Token(Token = "0x400007A")]
	private static X509Stores _userStore; //Field offset: 0x10
	[Token(Token = "0x400007B")]
	private static X509Stores _machineStore; //Field offset: 0x18

	[Token(Token = "0x17000046")]
	public static X509Stores CurrentUser
	{
		[Address(RVA = "0x110419C", Offset = "0x110419C", Length = "0x98")]
		[Token(Token = "0x60000D4")]
		 get { } //Length: 152
	}

	[Token(Token = "0x17000044")]
	internal static string CurrentUserPath
	{
		[Address(RVA = "0x1103FC4", Offset = "0x1103FC4", Length = "0xF8")]
		[Token(Token = "0x60000D2")]
		internal get { } //Length: 248
	}

	[Token(Token = "0x17000047")]
	public static X509Stores LocalMachine
	{
		[Address(RVA = "0x1104264", Offset = "0x1104264", Length = "0x98")]
		[Token(Token = "0x60000D5")]
		 get { } //Length: 152
	}

	[Token(Token = "0x17000045")]
	internal static string LocalMachinePath
	{
		[Address(RVA = "0x11040BC", Offset = "0x11040BC", Length = "0xE0")]
		[Token(Token = "0x60000D3")]
		internal get { } //Length: 224
	}

	[Token(Token = "0x17000048")]
	public static X509CertificateCollection TrustedRootCertificates
	{
		[Address(RVA = "0x11022E4", Offset = "0x11022E4", Length = "0xCC")]
		[Token(Token = "0x60000D6")]
		 get { } //Length: 204
	}

	[Address(RVA = "0x110419C", Offset = "0x110419C", Length = "0x98")]
	[Token(Token = "0x60000D4")]
	public static X509Stores get_CurrentUser() { }

	[Address(RVA = "0x1103FC4", Offset = "0x1103FC4", Length = "0xF8")]
	[Token(Token = "0x60000D2")]
	internal static string get_CurrentUserPath() { }

	[Address(RVA = "0x1104264", Offset = "0x1104264", Length = "0x98")]
	[Token(Token = "0x60000D5")]
	public static X509Stores get_LocalMachine() { }

	[Address(RVA = "0x11040BC", Offset = "0x11040BC", Length = "0xE0")]
	[Token(Token = "0x60000D3")]
	internal static string get_LocalMachinePath() { }

	[Address(RVA = "0x11022E4", Offset = "0x11022E4", Length = "0xCC")]
	[Token(Token = "0x60000D6")]
	public static X509CertificateCollection get_TrustedRootCertificates() { }

}

