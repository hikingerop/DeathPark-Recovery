namespace Mono.Security.Cryptography;

[Token(Token = "0x2000049")]
internal class RSAManaged : RSA
{
	[Token(Token = "0x200004A")]
	internal sealed class KeyGeneratedEventHandler : MulticastDelegate
	{

		[Address(RVA = "0x1139F70", Offset = "0x1139F70", Length = "0x104")]
		[Token(Token = "0x600015E")]
		public KeyGeneratedEventHandler(object object, IntPtr method) { }

		[Address(RVA = "0x113A074", Offset = "0x113A074", Length = "0x14")]
		[Token(Token = "0x600015F")]
		public override void Invoke(object sender, EventArgs e) { }

	}

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000157")]
	private bool isCRTpossible; //Field offset: 0x20
	[FieldOffset(Offset = "0x21")]
	[Token(Token = "0x4000158")]
	private bool keyBlinding; //Field offset: 0x21
	[FieldOffset(Offset = "0x22")]
	[Token(Token = "0x4000159")]
	private bool keypairGenerated; //Field offset: 0x22
	[FieldOffset(Offset = "0x23")]
	[Token(Token = "0x400015A")]
	private bool m_disposed; //Field offset: 0x23
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400015B")]
	private BigInteger d; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400015C")]
	private BigInteger p; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400015D")]
	private BigInteger q; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400015E")]
	private BigInteger dp; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x400015F")]
	private BigInteger dq; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000160")]
	private BigInteger qInv; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000161")]
	private BigInteger n; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000162")]
	private BigInteger e; //Field offset: 0x60
	[CompilerGenerated]
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000163")]
	private KeyGeneratedEventHandler KeyGenerated; //Field offset: 0x68

	[Token(Token = "0x14000001")]
	public event KeyGeneratedEventHandler KeyGenerated
	{
		[Address(RVA = "0x1139794", Offset = "0x1139794", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x600015A")]
		 add { } //Length: 156
		[Address(RVA = "0x1139830", Offset = "0x1139830", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x600015B")]
		 remove { } //Length: 156
	}

	[Token(Token = "0x17000022")]
	public virtual int KeySize
	{
		[Address(RVA = "0x1138670", Offset = "0x1138670", Length = "0x9C")]
		[Token(Token = "0x6000154")]
		 get { } //Length: 156
	}

	[Token(Token = "0x17000023")]
	public bool PublicOnly
	{
		[Address(RVA = "0x113870C", Offset = "0x113870C", Length = "0xA0")]
		[Token(Token = "0x6000155")]
		 get { } //Length: 160
	}

	[Address(RVA = "0x1137CD0", Offset = "0x1137CD0", Length = "0xCC")]
	[Token(Token = "0x6000151")]
	public RSAManaged(int keySize) { }

	[Address(RVA = "0x1139794", Offset = "0x1139794", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x600015A")]
	public void add_KeyGenerated(KeyGeneratedEventHandler value) { }

	[Address(RVA = "0x1139590", Offset = "0x1139590", Length = "0x204")]
	[Token(Token = "0x6000159")]
	protected virtual void Dispose(bool disposing) { }

	[Address(RVA = "0x113885C", Offset = "0x113885C", Length = "0x108")]
	[Token(Token = "0x6000156")]
	public virtual Byte[] EncryptValue(Byte[] rgb) { }

	[Address(RVA = "0x1138CEC", Offset = "0x1138CEC", Length = "0x328")]
	[Token(Token = "0x6000157")]
	public virtual RSAParameters ExportParameters(bool includePrivateParameters) { }

	[Address(RVA = "0x1137D9C", Offset = "0x1137D9C", Length = "0x90")]
	[Token(Token = "0x6000152")]
	protected virtual void Finalize() { }

	[Address(RVA = "0x1137E2C", Offset = "0x1137E2C", Length = "0x268")]
	[Token(Token = "0x6000153")]
	private void GenerateKeyPair() { }

	[Address(RVA = "0x1138670", Offset = "0x1138670", Length = "0x9C")]
	[Token(Token = "0x6000154")]
	public virtual int get_KeySize() { }

	[Address(RVA = "0x113870C", Offset = "0x113870C", Length = "0xA0")]
	[Token(Token = "0x6000155")]
	public bool get_PublicOnly() { }

	[Address(RVA = "0x1138BE8", Offset = "0x1138BE8", Length = "0xB0")]
	[Token(Token = "0x600015D")]
	private Byte[] GetPaddedValue(BigInteger value, int length) { }

	[Address(RVA = "0x1139150", Offset = "0x1139150", Length = "0x440")]
	[Token(Token = "0x6000158")]
	public virtual void ImportParameters(RSAParameters parameters) { }

	[Address(RVA = "0x1139830", Offset = "0x1139830", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x600015B")]
	public void remove_KeyGenerated(KeyGeneratedEventHandler value) { }

	[Address(RVA = "0x11398CC", Offset = "0x11398CC", Length = "0x6A4")]
	[Token(Token = "0x600015C")]
	public virtual string ToXmlString(bool includePrivateParameters) { }

}

