namespace Mono.Net.Security;

[Token(Token = "0x200005C")]
internal abstract class MobileTlsContext : IDisposable
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000106")]
	private ChainValidationHelper certificateValidator; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000107")]
	private readonly MonoSslAuthenticationOptions <Options>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000108")]
	private readonly MobileAuthenticatedStream <Parent>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000109")]
	private readonly bool <IsServer>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400010A")]
	private readonly string <TargetHost>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400010B")]
	private readonly string <ServerName>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400010C")]
	private readonly bool <AskForClientCertificate>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[FieldOffset(Offset = "0x44")]
	[Token(Token = "0x400010D")]
	private readonly SslProtocols <EnabledProtocols>k__BackingField; //Field offset: 0x44
	[CompilerGenerated]
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x400010E")]
	private readonly X509CertificateCollection <ClientCertificates>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x400010F")]
	private X509Certificate <LocalServerCertificate>k__BackingField; //Field offset: 0x50

	[Token(Token = "0x17000038")]
	protected bool AskForClientCertificate
	{
		[Address(RVA = "0x14312AC", Offset = "0x14312AC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000123")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000039")]
	protected X509CertificateCollection ClientCertificates
	{
		[Address(RVA = "0x14312B4", Offset = "0x14312B4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000124")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000034")]
	public abstract bool IsAuthenticated
	{
		[Token(Token = "0x600011F")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000035")]
	public bool IsServer
	{
		[Address(RVA = "0x1431294", Offset = "0x1431294", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000120")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700003B")]
	internal abstract X509Certificate LocalClientCertificate
	{
		[Token(Token = "0x600012A")]
		internal get { } //Length: 0
	}

	[Token(Token = "0x1700003A")]
	internal X509Certificate LocalServerCertificate
	{
		[Address(RVA = "0x14312BC", Offset = "0x14312BC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000128")]
		internal get { } //Length: 8
		[Address(RVA = "0x14312C4", Offset = "0x14312C4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000129")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000032")]
	internal MobileAuthenticatedStream Parent
	{
		[Address(RVA = "0x143128C", Offset = "0x143128C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600011D")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x1700003C")]
	public abstract X509Certificate2 RemoteCertificate
	{
		[Token(Token = "0x600012B")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000037")]
	protected string ServerName
	{
		[Address(RVA = "0x14312A4", Offset = "0x14312A4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000122")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000033")]
	public MonoTlsSettings Settings
	{
		[Address(RVA = "0x14281D4", Offset = "0x14281D4", Length = "0x18")]
		[Token(Token = "0x600011E")]
		 get { } //Length: 24
	}

	[Token(Token = "0x17000036")]
	internal string TargetHost
	{
		[Address(RVA = "0x143129C", Offset = "0x143129C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000121")]
		internal get { } //Length: 8
	}

	[Address(RVA = "0x142782C", Offset = "0x142782C", Length = "0x138")]
	[Token(Token = "0x600011C")]
	protected MobileTlsContext(MobileAuthenticatedStream parent, MonoSslAuthenticationOptions options) { }

	[Address(RVA = "0x142F2E8", Offset = "0x142F2E8", Length = "0x70")]
	[Token(Token = "0x6000133")]
	public override void Dispose() { }

	[Address(RVA = "0x14312CC", Offset = "0x14312CC", Length = "0x4")]
	[Token(Token = "0x6000134")]
	protected override void Dispose(bool disposing) { }

	[Address(RVA = "0x14312D0", Offset = "0x14312D0", Length = "0x94")]
	[Token(Token = "0x6000135")]
	protected virtual void Finalize() { }

	[Token(Token = "0x6000127")]
	public abstract void FinishHandshake() { }

	[Address(RVA = "0x14312AC", Offset = "0x14312AC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000123")]
	protected bool get_AskForClientCertificate() { }

	[Address(RVA = "0x14312B4", Offset = "0x14312B4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000124")]
	protected X509CertificateCollection get_ClientCertificates() { }

	[Token(Token = "0x600011F")]
	public abstract bool get_IsAuthenticated() { }

	[Address(RVA = "0x1431294", Offset = "0x1431294", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000120")]
	public bool get_IsServer() { }

	[Token(Token = "0x600012A")]
	internal abstract X509Certificate get_LocalClientCertificate() { }

	[Address(RVA = "0x14312BC", Offset = "0x14312BC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000128")]
	internal X509Certificate get_LocalServerCertificate() { }

	[Address(RVA = "0x143128C", Offset = "0x143128C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600011D")]
	internal MobileAuthenticatedStream get_Parent() { }

	[Token(Token = "0x600012B")]
	public abstract X509Certificate2 get_RemoteCertificate() { }

	[Address(RVA = "0x14312A4", Offset = "0x14312A4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000122")]
	protected string get_ServerName() { }

	[Address(RVA = "0x14281D4", Offset = "0x14281D4", Length = "0x18")]
	[Token(Token = "0x600011E")]
	public MonoTlsSettings get_Settings() { }

	[Address(RVA = "0x143129C", Offset = "0x143129C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000121")]
	internal string get_TargetHost() { }

	[Token(Token = "0x600012F")]
	public abstract bool PendingRenegotiation() { }

	[Token(Token = "0x6000126")]
	public abstract bool ProcessHandshake() { }

	[Token(Token = "0x600012C")]
	public abstract ValueTuple<Int32, Boolean> Read(Byte[] buffer, int offset, int count) { }

	[Token(Token = "0x6000132")]
	public abstract void Renegotiate() { }

	[Address(RVA = "0x14295B0", Offset = "0x14295B0", Length = "0x568")]
	[Token(Token = "0x6000131")]
	protected X509Certificate SelectClientCertificate(String[] acceptableIssuers) { }

	[Address(RVA = "0x14312C4", Offset = "0x14312C4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000129")]
	private void set_LocalServerCertificate(X509Certificate value) { }

	[Token(Token = "0x600012E")]
	public abstract void Shutdown() { }

	[Token(Token = "0x6000125")]
	public abstract void StartHandshake() { }

	[Address(RVA = "0x1428548", Offset = "0x1428548", Length = "0x50")]
	[Token(Token = "0x6000130")]
	protected bool ValidateCertificate(X509Certificate2 leaf, X509Chain chain) { }

	[Token(Token = "0x600012D")]
	public abstract ValueTuple<Int32, Boolean> Write(Byte[] buffer, int offset, int count) { }

}

