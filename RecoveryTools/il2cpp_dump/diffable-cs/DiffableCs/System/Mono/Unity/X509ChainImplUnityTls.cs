namespace Mono.Unity;

[Token(Token = "0x2000045")]
internal class X509ChainImplUnityTls : X509ChainImpl
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000092")]
	private X509ChainElementCollection elements; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000093")]
	private unitytls_x509list* ownedList; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000094")]
	private unitytls_x509list_ref nativeCertificateChain; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000095")]
	private X509ChainPolicy policy; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000096")]
	private List<X509ChainStatus> chainStatusList; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000097")]
	private bool reverseOrder; //Field offset: 0x38

	[Token(Token = "0x17000016")]
	public virtual X509ChainElementCollection ChainElements
	{
		[Address(RVA = "0x142A8F4", Offset = "0x142A8F4", Length = "0x2DC")]
		[Token(Token = "0x60000A4")]
		 get { } //Length: 732
	}

	[Token(Token = "0x17000017")]
	public virtual X509ChainPolicy ChainPolicy
	{
		[Address(RVA = "0x142AC98", Offset = "0x142AC98", Length = "0x8")]
		[Token(Token = "0x60000A6")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000014")]
	public virtual bool IsValid
	{
		[Address(RVA = "0x142A8C4", Offset = "0x142A8C4", Length = "0x28")]
		[Token(Token = "0x60000A2")]
		 get { } //Length: 40
	}

	[Token(Token = "0x17000015")]
	internal unitytls_x509list_ref NativeCertificateChain
	{
		[Address(RVA = "0x142A8EC", Offset = "0x142A8EC", Length = "0x8")]
		[Token(Token = "0x60000A3")]
		internal get { } //Length: 8
	}

	[Address(RVA = "0x1429278", Offset = "0x1429278", Length = "0x84")]
	[Token(Token = "0x60000A0")]
	internal X509ChainImplUnityTls(unitytls_x509list_ref nativeCertificateChain, bool reverseOrder = false) { }

	[Address(RVA = "0x142A66C", Offset = "0x142A66C", Length = "0xBC")]
	[Token(Token = "0x60000A1")]
	internal X509ChainImplUnityTls(unitytls_x509list* ownedList, unitytls_errorstate* errorState, bool reverseOrder = false) { }

	[Address(RVA = "0x142ABD0", Offset = "0x142ABD0", Length = "0xC8")]
	[Token(Token = "0x60000A5")]
	public virtual void AddStatus(X509ChainStatusFlags error) { }

	[Address(RVA = "0x142ACA0", Offset = "0x142ACA0", Length = "0x8")]
	[Token(Token = "0x60000A7")]
	public virtual bool Build(X509Certificate2 certificate) { }

	[Address(RVA = "0x142AD18", Offset = "0x142AD18", Length = "0x38")]
	[Token(Token = "0x60000A9")]
	protected virtual void Dispose(bool disposing) { }

	[Address(RVA = "0x142A8F4", Offset = "0x142A8F4", Length = "0x2DC")]
	[Token(Token = "0x60000A4")]
	public virtual X509ChainElementCollection get_ChainElements() { }

	[Address(RVA = "0x142AC98", Offset = "0x142AC98", Length = "0x8")]
	[Token(Token = "0x60000A6")]
	public virtual X509ChainPolicy get_ChainPolicy() { }

	[Address(RVA = "0x142A8C4", Offset = "0x142A8C4", Length = "0x28")]
	[Token(Token = "0x60000A2")]
	public virtual bool get_IsValid() { }

	[Address(RVA = "0x142A8EC", Offset = "0x142A8EC", Length = "0x8")]
	[Token(Token = "0x60000A3")]
	internal unitytls_x509list_ref get_NativeCertificateChain() { }

	[Address(RVA = "0x142ACA8", Offset = "0x142ACA8", Length = "0x70")]
	[Token(Token = "0x60000A8")]
	public virtual void Reset() { }

}

