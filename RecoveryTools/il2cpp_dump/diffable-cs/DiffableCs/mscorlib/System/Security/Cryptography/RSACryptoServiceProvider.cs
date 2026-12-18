namespace System.Security.Cryptography;

[ComVisible(True)]
[Token(Token = "0x20002EB")]
public sealed class RSACryptoServiceProvider : RSA
{
	[Token(Token = "0x4000C7E")]
	private static CspProviderFlags s_UseMachineKeyStore; //Field offset: 0x0
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000C7F")]
	private KeyPairPersistence store; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000C80")]
	private bool persistKey; //Field offset: 0x28
	[FieldOffset(Offset = "0x29")]
	[Token(Token = "0x4000C81")]
	private bool persisted; //Field offset: 0x29
	[FieldOffset(Offset = "0x2A")]
	[Token(Token = "0x4000C82")]
	private bool privateKeyExportable; //Field offset: 0x2A
	[FieldOffset(Offset = "0x2B")]
	[Token(Token = "0x4000C83")]
	private bool m_disposed; //Field offset: 0x2B
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000C84")]
	private RSAManaged rsa; //Field offset: 0x30

	[Token(Token = "0x17000283")]
	public virtual int KeySize
	{
		[Address(RVA = "0x1178748", Offset = "0x1178748", Length = "0x20")]
		[Token(Token = "0x6001866")]
		 get { } //Length: 32
	}

	[ComVisible(False)]
	[Token(Token = "0x17000284")]
	public bool PublicOnly
	{
		[Address(RVA = "0x1178768", Offset = "0x1178768", Length = "0x18")]
		[Token(Token = "0x6001867")]
		 get { } //Length: 24
	}

	[Token(Token = "0x17000282")]
	public static bool UseMachineKeyStore
	{
		[Address(RVA = "0x11782B0", Offset = "0x11782B0", Length = "0x54")]
		[Token(Token = "0x600185E")]
		 get { } //Length: 84
	}

	[Address(RVA = "0x11778C8", Offset = "0x11778C8", Length = "0x2C")]
	[Token(Token = "0x600185F")]
	public RSACryptoServiceProvider() { }

	[Address(RVA = "0x117833C", Offset = "0x117833C", Length = "0xC")]
	[Token(Token = "0x6001860")]
	public RSACryptoServiceProvider(CspParameters parameters) { }

	[Address(RVA = "0x1178304", Offset = "0x1178304", Length = "0x38")]
	[Token(Token = "0x6001861")]
	public RSACryptoServiceProvider(int dwKeySize) { }

	[Address(RVA = "0x1178348", Offset = "0x1178348", Length = "0x5C")]
	[Token(Token = "0x6001862")]
	public RSACryptoServiceProvider(int dwKeySize, CspParameters parameters) { }

	[Address(RVA = "0x11783A4", Offset = "0x11783A4", Length = "0x1F8")]
	[Token(Token = "0x6001863")]
	private void Common(int dwKeySize, bool parameters) { }

	[Address(RVA = "0x117859C", Offset = "0x117859C", Length = "0x11C")]
	[Token(Token = "0x6001864")]
	private void Common(CspParameters p) { }

	[Address(RVA = "0x1178BFC", Offset = "0x1178BFC", Length = "0x54")]
	[Token(Token = "0x600186D")]
	protected virtual void Dispose(bool disposing) { }

	[Address(RVA = "0x1178780", Offset = "0x1178780", Length = "0x1C")]
	[Token(Token = "0x6001868")]
	public virtual Byte[] EncryptValue(Byte[] rgb) { }

	[Address(RVA = "0x117879C", Offset = "0x117879C", Length = "0x138")]
	[Token(Token = "0x6001869")]
	public virtual RSAParameters ExportParameters(bool includePrivateParameters) { }

	[Address(RVA = "0x11786B8", Offset = "0x11786B8", Length = "0x90")]
	[Token(Token = "0x6001865")]
	protected virtual void Finalize() { }

	[Address(RVA = "0x1178748", Offset = "0x1178748", Length = "0x20")]
	[Token(Token = "0x6001866")]
	public virtual int get_KeySize() { }

	[Address(RVA = "0x1178768", Offset = "0x1178768", Length = "0x18")]
	[Token(Token = "0x6001867")]
	public bool get_PublicOnly() { }

	[Address(RVA = "0x11782B0", Offset = "0x11782B0", Length = "0x54")]
	[Token(Token = "0x600185E")]
	public static bool get_UseMachineKeyStore() { }

	[Address(RVA = "0x1178918", Offset = "0x1178918", Length = "0x1C4")]
	[Token(Token = "0x600186B")]
	private string GetHashNameFromOID(string oid) { }

	[Address(RVA = "0x11788D4", Offset = "0x11788D4", Length = "0x44")]
	[Token(Token = "0x600186A")]
	public virtual void ImportParameters(RSAParameters parameters) { }

	[Address(RVA = "0x1178C50", Offset = "0x1178C50", Length = "0x84")]
	[Token(Token = "0x600186E")]
	private void OnKeyGenerated(object sender, EventArgs e) { }

	[Address(RVA = "0x1178ADC", Offset = "0x1178ADC", Length = "0x120")]
	[Token(Token = "0x600186C")]
	public bool VerifyHash(Byte[] rgbHash, string str, Byte[] rgbSignature) { }

}

