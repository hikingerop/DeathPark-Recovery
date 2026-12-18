namespace Mono.Security.Cryptography;

[Token(Token = "0x200003E")]
public class RSAManaged : RSA
{
	[Token(Token = "0x200003F")]
	internal sealed class KeyGeneratedEventHandler : MulticastDelegate
	{

		[Address(RVA = "0x110EC28", Offset = "0x110EC28", Length = "0x104")]
		[Token(Token = "0x600019D")]
		public KeyGeneratedEventHandler(object object, IntPtr method) { }

		[Address(RVA = "0x110ED2C", Offset = "0x110ED2C", Length = "0x14")]
		[Token(Token = "0x600019E")]
		public override void Invoke(object sender, EventArgs e) { }

	}

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400021A")]
	private bool isCRTpossible; //Field offset: 0x20
	[FieldOffset(Offset = "0x21")]
	[Token(Token = "0x400021B")]
	private bool keyBlinding; //Field offset: 0x21
	[FieldOffset(Offset = "0x22")]
	[Token(Token = "0x400021C")]
	private bool keypairGenerated; //Field offset: 0x22
	[FieldOffset(Offset = "0x23")]
	[Token(Token = "0x400021D")]
	private bool m_disposed; //Field offset: 0x23
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400021E")]
	private BigInteger d; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400021F")]
	private BigInteger p; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000220")]
	private BigInteger q; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000221")]
	private BigInteger dp; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000222")]
	private BigInteger dq; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000223")]
	private BigInteger qInv; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000224")]
	private BigInteger n; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000225")]
	private BigInteger e; //Field offset: 0x60
	[CompilerGenerated]
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000226")]
	private KeyGeneratedEventHandler KeyGenerated; //Field offset: 0x68

	[Token(Token = "0x1700007E")]
	public virtual int KeySize
	{
		[Address(RVA = "0x110D460", Offset = "0x110D460", Length = "0x9C")]
		[Token(Token = "0x6000195")]
		 get { } //Length: 156
	}

	[Token(Token = "0x1700007F")]
	public bool PublicOnly
	{
		[Address(RVA = "0x110D4FC", Offset = "0x110D4FC", Length = "0xA0")]
		[Token(Token = "0x6000196")]
		 get { } //Length: 160
	}

	[Address(RVA = "0x110CAB8", Offset = "0x110CAB8", Length = "0x8")]
	[Token(Token = "0x6000191")]
	public RSAManaged() { }

	[Address(RVA = "0x110CAC0", Offset = "0x110CAC0", Length = "0xCC")]
	[Token(Token = "0x6000192")]
	public RSAManaged(int keySize) { }

	[Address(RVA = "0x110E380", Offset = "0x110E380", Length = "0x204")]
	[Token(Token = "0x600019A")]
	protected virtual void Dispose(bool disposing) { }

	[Address(RVA = "0x110D64C", Offset = "0x110D64C", Length = "0x108")]
	[Token(Token = "0x6000197")]
	public virtual Byte[] EncryptValue(Byte[] rgb) { }

	[Address(RVA = "0x110DADC", Offset = "0x110DADC", Length = "0x328")]
	[Token(Token = "0x6000198")]
	public virtual RSAParameters ExportParameters(bool includePrivateParameters) { }

	[Address(RVA = "0x110CB8C", Offset = "0x110CB8C", Length = "0x90")]
	[Token(Token = "0x6000193")]
	protected virtual void Finalize() { }

	[Address(RVA = "0x110CC1C", Offset = "0x110CC1C", Length = "0x268")]
	[Token(Token = "0x6000194")]
	private void GenerateKeyPair() { }

	[Address(RVA = "0x110D460", Offset = "0x110D460", Length = "0x9C")]
	[Token(Token = "0x6000195")]
	public virtual int get_KeySize() { }

	[Address(RVA = "0x110D4FC", Offset = "0x110D4FC", Length = "0xA0")]
	[Token(Token = "0x6000196")]
	public bool get_PublicOnly() { }

	[Address(RVA = "0x110D9D8", Offset = "0x110D9D8", Length = "0xB0")]
	[Token(Token = "0x600019C")]
	private Byte[] GetPaddedValue(BigInteger value, int length) { }

	[Address(RVA = "0x110DF40", Offset = "0x110DF40", Length = "0x440")]
	[Token(Token = "0x6000199")]
	public virtual void ImportParameters(RSAParameters parameters) { }

	[Address(RVA = "0x110E584", Offset = "0x110E584", Length = "0x6A4")]
	[Token(Token = "0x600019B")]
	public virtual string ToXmlString(bool includePrivateParameters) { }

}

