namespace System.Security.Cryptography.X509Certificates;

[Token(Token = "0x20000EC")]
internal class X509ChainImplMono : X509ChainImpl
{
	[Token(Token = "0x4000464")]
	private static X509ChainStatus[] Empty; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000460")]
	private StoreLocation location; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000461")]
	private X509ChainElementCollection elements; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000462")]
	private X509ChainPolicy policy; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000463")]
	private X509ChainStatus[] status; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000465")]
	private int max_path_length; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000466")]
	private X500DistinguishedName working_issuer_name; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000467")]
	private AsymmetricAlgorithm working_public_key; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000468")]
	private X509ChainElement bce_restriction; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000469")]
	private X509Certificate2Collection roots; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x400046A")]
	private X509Certificate2Collection cas; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x400046B")]
	private X509Store root_store; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x400046C")]
	private X509Store ca_store; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x400046D")]
	private X509Store user_root_store; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x400046E")]
	private X509Store user_ca_store; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x400046F")]
	private X509Certificate2Collection collection; //Field offset: 0x80

	[Token(Token = "0x17000117")]
	private X509Certificate2Collection CertificateAuthorities
	{
		[Address(RVA = "0x170CB3C", Offset = "0x170CB3C", Length = "0xC4")]
		[Token(Token = "0x600059D")]
		private get { } //Length: 196
	}

	[Token(Token = "0x1700011C")]
	private X509Certificate2Collection CertificateCollection
	{
		[Address(RVA = "0x170CDE8", Offset = "0x170CDE8", Length = "0xC8")]
		[Token(Token = "0x60005A2")]
		private get { } //Length: 200
	}

	[Token(Token = "0x17000114")]
	public virtual X509ChainElementCollection ChainElements
	{
		[Address(RVA = "0x170BFE8", Offset = "0x170BFE8", Length = "0x8")]
		[Token(Token = "0x6000597")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000115")]
	public virtual X509ChainPolicy ChainPolicy
	{
		[Address(RVA = "0x170BFF0", Offset = "0x170BFF0", Length = "0x8")]
		[Token(Token = "0x6000598")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000113")]
	public virtual bool IsValid
	{
		[Address(RVA = "0x170BFE0", Offset = "0x170BFE0", Length = "0x8")]
		[Token(Token = "0x6000596")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700011A")]
	private X509Store LMCAStore
	{
		[Address(RVA = "0x170CC00", Offset = "0x170CC00", Length = "0xF4")]
		[Token(Token = "0x60005A0")]
		private get { } //Length: 244
	}

	[Token(Token = "0x17000118")]
	private X509Store LMRootStore
	{
		[Address(RVA = "0x170C954", Offset = "0x170C954", Length = "0xF4")]
		[Token(Token = "0x600059E")]
		private get { } //Length: 244
	}

	[Token(Token = "0x17000116")]
	private X509Certificate2Collection Roots
	{
		[Address(RVA = "0x170C890", Offset = "0x170C890", Length = "0xC4")]
		[Token(Token = "0x600059C")]
		private get { } //Length: 196
	}

	[Token(Token = "0x1700011B")]
	private X509Store UserCAStore
	{
		[Address(RVA = "0x170CCF4", Offset = "0x170CCF4", Length = "0xF4")]
		[Token(Token = "0x60005A1")]
		private get { } //Length: 244
	}

	[Token(Token = "0x17000119")]
	private X509Store UserRootStore
	{
		[Address(RVA = "0x170CA48", Offset = "0x170CA48", Length = "0xF4")]
		[Token(Token = "0x600059F")]
		private get { } //Length: 244
	}

	[Address(RVA = "0x170EDCC", Offset = "0x170EDCC", Length = "0x68")]
	[Token(Token = "0x60005B9")]
	private static X509ChainImplMono() { }

	[Address(RVA = "0x170BF14", Offset = "0x170BF14", Length = "0xB0")]
	[Token(Token = "0x6000595")]
	public X509ChainImplMono(bool useMachineContext) { }

	[Address(RVA = "0x170BFF8", Offset = "0x170BFF8", Length = "0x4")]
	[Token(Token = "0x6000599")]
	public virtual void AddStatus(X509ChainStatusFlags error) { }

	[Address(RVA = "0x170BFFC", Offset = "0x170BFFC", Length = "0x5B0")]
	[MonoTODO("Not totally RFC3280 compliant, but neither is MS implementation...")]
	[Token(Token = "0x600059A")]
	public virtual bool Build(X509Certificate2 certificate) { }

	[Address(RVA = "0x170C5AC", Offset = "0x170C5AC", Length = "0xE4")]
	[Token(Token = "0x60005A3")]
	private X509ChainStatusFlags BuildChainFrom(X509Certificate2 certificate) { }

	[Address(RVA = "0x170EA80", Offset = "0x170EA80", Length = "0x34C")]
	[Token(Token = "0x60005B5")]
	private static X509Crl CheckCrls(string subject, string ski, X509Store store) { }

	[Address(RVA = "0x170E084", Offset = "0x170E084", Length = "0xC8")]
	[Token(Token = "0x60005B3")]
	private X509ChainStatusFlags CheckRevocation(X509Certificate2 certificate, int ca, bool online) { }

	[Address(RVA = "0x170E14C", Offset = "0x170E14C", Length = "0x1D4")]
	[Token(Token = "0x60005B4")]
	private X509ChainStatusFlags CheckRevocation(X509Certificate2 certificate, X509Certificate2 ca_cert, bool online) { }

	[Address(RVA = "0x170DA38", Offset = "0x170DA38", Length = "0x1EC")]
	[Token(Token = "0x60005B2")]
	private void CheckRevocationOnChain(X509ChainStatusFlags flag) { }

	[Address(RVA = "0x170E320", Offset = "0x170E320", Length = "0x174")]
	[Token(Token = "0x60005B6")]
	private X509Crl FindCrl(X509Certificate2 caCertificate) { }

	[Address(RVA = "0x170D0CC", Offset = "0x170D0CC", Length = "0x114")]
	[Token(Token = "0x60005A5")]
	private X509Certificate2 FindParent(X509Certificate2 certificate) { }

	[Address(RVA = "0x170CB3C", Offset = "0x170CB3C", Length = "0xC4")]
	[Token(Token = "0x600059D")]
	private X509Certificate2Collection get_CertificateAuthorities() { }

	[Address(RVA = "0x170CDE8", Offset = "0x170CDE8", Length = "0xC8")]
	[Token(Token = "0x60005A2")]
	private X509Certificate2Collection get_CertificateCollection() { }

	[Address(RVA = "0x170BFE8", Offset = "0x170BFE8", Length = "0x8")]
	[Token(Token = "0x6000597")]
	public virtual X509ChainElementCollection get_ChainElements() { }

	[Address(RVA = "0x170BFF0", Offset = "0x170BFF0", Length = "0x8")]
	[Token(Token = "0x6000598")]
	public virtual X509ChainPolicy get_ChainPolicy() { }

	[Address(RVA = "0x170BFE0", Offset = "0x170BFE0", Length = "0x8")]
	[Token(Token = "0x6000596")]
	public virtual bool get_IsValid() { }

	[Address(RVA = "0x170CC00", Offset = "0x170CC00", Length = "0xF4")]
	[Token(Token = "0x60005A0")]
	private X509Store get_LMCAStore() { }

	[Address(RVA = "0x170C954", Offset = "0x170C954", Length = "0xF4")]
	[Token(Token = "0x600059E")]
	private X509Store get_LMRootStore() { }

	[Address(RVA = "0x170C890", Offset = "0x170C890", Length = "0xC4")]
	[Token(Token = "0x600059C")]
	private X509Certificate2Collection get_Roots() { }

	[Address(RVA = "0x170CCF4", Offset = "0x170CCF4", Length = "0xF4")]
	[Token(Token = "0x60005A1")]
	private X509Store get_UserCAStore() { }

	[Address(RVA = "0x170CA48", Offset = "0x170CA48", Length = "0xF4")]
	[Token(Token = "0x600059F")]
	private X509Store get_UserRootStore() { }

	[Address(RVA = "0x170DEA0", Offset = "0x170DEA0", Length = "0x158")]
	[Token(Token = "0x60005B1")]
	private static string GetAuthorityKeyIdentifier(X509Extension ext) { }

	[Address(RVA = "0x170DFF8", Offset = "0x170DFF8", Length = "0x8C")]
	[Token(Token = "0x60005B0")]
	private static string GetAuthorityKeyIdentifier(X509Crl crl) { }

	[Address(RVA = "0x170D434", Offset = "0x170D434", Length = "0x94")]
	[Token(Token = "0x60005AF")]
	private static string GetAuthorityKeyIdentifier(X509Certificate2 certificate) { }

	[Address(RVA = "0x170D4C8", Offset = "0x170D4C8", Length = "0xA8")]
	[Token(Token = "0x60005AE")]
	private string GetSubjectKeyIdentifier(X509Certificate2 certificate) { }

	[Address(RVA = "0x170D1E0", Offset = "0x170D1E0", Length = "0xC8")]
	[Token(Token = "0x60005A6")]
	private bool IsChainComplete(X509Certificate2 certificate) { }

	[Address(RVA = "0x170D570", Offset = "0x170D570", Length = "0x48")]
	[Token(Token = "0x60005A7")]
	private bool IsSelfIssued(X509Certificate2 certificate) { }

	[Address(RVA = "0x170DD80", Offset = "0x170DD80", Length = "0x38")]
	[Token(Token = "0x60005AD")]
	private bool IsSignedWith(X509Certificate2 signed, AsymmetricAlgorithm pubkey) { }

	[Address(RVA = "0x170D860", Offset = "0x170D860", Length = "0x1D8")]
	[Token(Token = "0x60005AA")]
	private void PrepareForNextCertificate(int n) { }

	[Address(RVA = "0x170D5B8", Offset = "0x170D5B8", Length = "0x2A8")]
	[Token(Token = "0x60005A9")]
	private void Process(int n) { }

	[Address(RVA = "0x170DDB8", Offset = "0x170DDB8", Length = "0xE8")]
	[Token(Token = "0x60005AC")]
	private void ProcessCertificateExtensions(X509ChainElement element) { }

	[Address(RVA = "0x170E494", Offset = "0x170E494", Length = "0x2D8")]
	[Token(Token = "0x60005B8")]
	private bool ProcessCrlEntryExtensions(X509CrlEntry entry) { }

	[Address(RVA = "0x170E76C", Offset = "0x170E76C", Length = "0x314")]
	[Token(Token = "0x60005B7")]
	private bool ProcessCrlExtensions(X509Crl crl) { }

	[Address(RVA = "0x170C7C4", Offset = "0x170C7C4", Length = "0xCC")]
	[Token(Token = "0x600059B")]
	public virtual void Reset() { }

	[Address(RVA = "0x170D2A8", Offset = "0x170D2A8", Length = "0x18C")]
	[Token(Token = "0x60005A4")]
	private X509Certificate2 SelectBestFromCollection(X509Certificate2 child, X509Certificate2Collection c) { }

	[Address(RVA = "0x170C690", Offset = "0x170C690", Length = "0x114")]
	[Token(Token = "0x60005A8")]
	private void ValidateChain(X509ChainStatusFlags flag) { }

	[Address(RVA = "0x170DC24", Offset = "0x170DC24", Length = "0x94")]
	[Token(Token = "0x60005AB")]
	private void WrapUp() { }

}

