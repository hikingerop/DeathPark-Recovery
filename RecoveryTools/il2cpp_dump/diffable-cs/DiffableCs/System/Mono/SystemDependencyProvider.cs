namespace Mono;

[Token(Token = "0x2000003")]
internal class SystemDependencyProvider : ISystemDependencyProvider
{
	[Token(Token = "0x4000004")]
	private static SystemDependencyProvider instance; //Field offset: 0x0
	[Token(Token = "0x4000005")]
	private static object syncRoot; //Field offset: 0x8
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000006")]
	private readonly SystemCertificateProvider <CertificateProvider>k__BackingField; //Field offset: 0x10

	[Token(Token = "0x17000004")]
	public SystemCertificateProvider CertificateProvider
	{
		[Address(RVA = "0x1424534", Offset = "0x1424534", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600000E")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000002")]
	public static SystemDependencyProvider Instance
	{
		[Address(RVA = "0x14242EC", Offset = "0x14242EC", Length = "0x5C")]
		[Token(Token = "0x600000B")]
		 get { } //Length: 92
	}

	[Token(Token = "0x17000003")]
	private override ISystemCertificateProvider Mono.ISystemDependencyProvider.CertificateProvider
	{
		[Address(RVA = "0x142452C", Offset = "0x142452C", Length = "0x8")]
		[Token(Token = "0x600000D")]
		private get { } //Length: 8
	}

	[Token(Token = "0x17000005")]
	public X509PalImpl X509Pal
	{
		[Address(RVA = "0x142453C", Offset = "0x142453C", Length = "0x14")]
		[Token(Token = "0x600000F")]
		 get { } //Length: 20
	}

	[Address(RVA = "0x1424550", Offset = "0x1424550", Length = "0x70")]
	[Token(Token = "0x6000011")]
	private static SystemDependencyProvider() { }

	[Address(RVA = "0x1424494", Offset = "0x1424494", Length = "0x98")]
	[Token(Token = "0x6000010")]
	private SystemDependencyProvider() { }

	[Address(RVA = "0x1424534", Offset = "0x1424534", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600000E")]
	public SystemCertificateProvider get_CertificateProvider() { }

	[Address(RVA = "0x14242EC", Offset = "0x14242EC", Length = "0x5C")]
	[Token(Token = "0x600000B")]
	public static SystemDependencyProvider get_Instance() { }

	[Address(RVA = "0x142453C", Offset = "0x142453C", Length = "0x14")]
	[Token(Token = "0x600000F")]
	public X509PalImpl get_X509Pal() { }

	[Address(RVA = "0x1424348", Offset = "0x1424348", Length = "0x14C")]
	[Token(Token = "0x600000C")]
	internal static void Initialize() { }

	[Address(RVA = "0x142452C", Offset = "0x142452C", Length = "0x8")]
	[Token(Token = "0x600000D")]
	private override ISystemCertificateProvider Mono.ISystemDependencyProvider.get_CertificateProvider() { }

}

