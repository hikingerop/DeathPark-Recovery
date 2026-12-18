namespace System.Security.Cryptography;

[ComVisible(True)]
[Token(Token = "0x2000301")]
public sealed class DSACryptoServiceProvider : DSA
{
	[Token(Token = "0x4000CBE")]
	private static bool useMachineKeyStore; //Field offset: 0x0
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000CB8")]
	private KeyPairPersistence store; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000CB9")]
	private bool persistKey; //Field offset: 0x28
	[FieldOffset(Offset = "0x29")]
	[Token(Token = "0x4000CBA")]
	private bool persisted; //Field offset: 0x29
	[FieldOffset(Offset = "0x2A")]
	[Token(Token = "0x4000CBB")]
	private bool privateKeyExportable; //Field offset: 0x2A
	[FieldOffset(Offset = "0x2B")]
	[Token(Token = "0x4000CBC")]
	private bool m_disposed; //Field offset: 0x2B
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000CBD")]
	private DSAManaged dsa; //Field offset: 0x30

	[Token(Token = "0x17000294")]
	public virtual int KeySize
	{
		[Address(RVA = "0x118260C", Offset = "0x118260C", Length = "0x1C")]
		[Token(Token = "0x6001908")]
		 get { } //Length: 28
	}

	[ComVisible(False)]
	[Token(Token = "0x17000295")]
	public bool PublicOnly
	{
		[Address(RVA = "0x1182628", Offset = "0x1182628", Length = "0x18")]
		[Token(Token = "0x6001909")]
		 get { } //Length: 24
	}

	[Address(RVA = "0x1180250", Offset = "0x1180250", Length = "0x2C")]
	[Token(Token = "0x6001904")]
	public DSACryptoServiceProvider() { }

	[Address(RVA = "0x118234C", Offset = "0x118234C", Length = "0x38")]
	[Token(Token = "0x6001905")]
	public DSACryptoServiceProvider(int dwKeySize) { }

	[Address(RVA = "0x1182384", Offset = "0x1182384", Length = "0x1F8")]
	[Token(Token = "0x6001906")]
	private void Common(int dwKeySize, bool parameters) { }

	[Address(RVA = "0x118274C", Offset = "0x118274C", Length = "0x54")]
	[Token(Token = "0x600190D")]
	protected virtual void Dispose(bool disposing) { }

	[Address(RVA = "0x1182640", Offset = "0x1182640", Length = "0xAC")]
	[Token(Token = "0x600190A")]
	public virtual DSAParameters ExportParameters(bool includePrivateParameters) { }

	[Address(RVA = "0x118257C", Offset = "0x118257C", Length = "0x90")]
	[Token(Token = "0x6001907")]
	protected virtual void Finalize() { }

	[Address(RVA = "0x118260C", Offset = "0x118260C", Length = "0x1C")]
	[Token(Token = "0x6001908")]
	public virtual int get_KeySize() { }

	[Address(RVA = "0x1182628", Offset = "0x1182628", Length = "0x18")]
	[Token(Token = "0x6001909")]
	public bool get_PublicOnly() { }

	[Address(RVA = "0x11826EC", Offset = "0x11826EC", Length = "0x44")]
	[Token(Token = "0x600190B")]
	public virtual void ImportParameters(DSAParameters parameters) { }

	[Address(RVA = "0x11827A0", Offset = "0x11827A0", Length = "0x84")]
	[Token(Token = "0x600190E")]
	private void OnKeyGenerated(object sender, EventArgs e) { }

	[Address(RVA = "0x1182730", Offset = "0x1182730", Length = "0x1C")]
	[Token(Token = "0x600190C")]
	public virtual bool VerifySignature(Byte[] rgbHash, Byte[] rgbSignature) { }

}

