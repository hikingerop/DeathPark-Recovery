namespace Mono.Security.Cryptography;

[Token(Token = "0x200004C")]
internal class DSAManaged : DSA
{
	[Token(Token = "0x200004D")]
	internal sealed class KeyGeneratedEventHandler : MulticastDelegate
	{

		[Address(RVA = "0x113D2D0", Offset = "0x113D2D0", Length = "0x104")]
		[Token(Token = "0x6000186")]
		public KeyGeneratedEventHandler(object object, IntPtr method) { }

		[Address(RVA = "0x113D3D4", Offset = "0x113D3D4", Length = "0x14")]
		[Token(Token = "0x6000187")]
		public override void Invoke(object sender, EventArgs e) { }

	}

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000170")]
	private bool keypairGenerated; //Field offset: 0x20
	[FieldOffset(Offset = "0x21")]
	[Token(Token = "0x4000171")]
	private bool m_disposed; //Field offset: 0x21
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000172")]
	private BigInteger p; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000173")]
	private BigInteger q; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000174")]
	private BigInteger g; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000175")]
	private BigInteger x; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000176")]
	private BigInteger y; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000177")]
	private BigInteger j; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000178")]
	private BigInteger seed; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000179")]
	private int counter; //Field offset: 0x60
	[FieldOffset(Offset = "0x64")]
	[Token(Token = "0x400017A")]
	private bool j_missing; //Field offset: 0x64
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x400017B")]
	private RandomNumberGenerator rng; //Field offset: 0x68
	[CompilerGenerated]
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x400017C")]
	private KeyGeneratedEventHandler KeyGenerated; //Field offset: 0x70

	[Token(Token = "0x14000002")]
	public event KeyGeneratedEventHandler KeyGenerated
	{
		[Address(RVA = "0x113D198", Offset = "0x113D198", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x6000184")]
		 add { } //Length: 156
		[Address(RVA = "0x113D234", Offset = "0x113D234", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x6000185")]
		 remove { } //Length: 156
	}

	[Token(Token = "0x17000029")]
	public virtual int KeySize
	{
		[Address(RVA = "0x113C4B0", Offset = "0x113C4B0", Length = "0x24")]
		[Token(Token = "0x600017D")]
		 get { } //Length: 36
	}

	[Token(Token = "0x1700002A")]
	public bool PublicOnly
	{
		[Address(RVA = "0x113C4D4", Offset = "0x113C4D4", Length = "0x74")]
		[Token(Token = "0x600017E")]
		 get { } //Length: 116
	}

	[Token(Token = "0x17000028")]
	private RandomNumberGenerator Random
	{
		[Address(RVA = "0x113C17C", Offset = "0x113C17C", Length = "0x20")]
		[Token(Token = "0x600017C")]
		private get { } //Length: 32
	}

	[Address(RVA = "0x113B80C", Offset = "0x113B80C", Length = "0xBC")]
	[Token(Token = "0x6000176")]
	public DSAManaged(int dwKeySize) { }

	[Address(RVA = "0x113C0E4", Offset = "0x113C0E4", Length = "0x98")]
	[Token(Token = "0x600017A")]
	private void add(Byte[] a, Byte[] b, int value) { }

	[Address(RVA = "0x113D198", Offset = "0x113D198", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x6000184")]
	public void add_KeyGenerated(KeyGeneratedEventHandler value) { }

	[Address(RVA = "0x113CFC8", Offset = "0x113CFC8", Length = "0x1D0")]
	[Token(Token = "0x6000183")]
	protected virtual void Dispose(bool disposing) { }

	[Address(RVA = "0x113C5E8", Offset = "0x113C5E8", Length = "0x26C")]
	[Token(Token = "0x6000180")]
	public virtual DSAParameters ExportParameters(bool includePrivateParameters) { }

	[Address(RVA = "0x113B8C8", Offset = "0x113B8C8", Length = "0x90")]
	[Token(Token = "0x6000177")]
	protected virtual void Finalize() { }

	[Address(RVA = "0x113B958", Offset = "0x113B958", Length = "0x4C")]
	[Token(Token = "0x6000178")]
	private void Generate() { }

	[Address(RVA = "0x113BEC8", Offset = "0x113BEC8", Length = "0xE0")]
	[Token(Token = "0x6000179")]
	private void GenerateKeyPair() { }

	[Address(RVA = "0x113B9A4", Offset = "0x113B9A4", Length = "0x524")]
	[Token(Token = "0x600017B")]
	private void GenerateParams(int keyLength) { }

	[Address(RVA = "0x113C4B0", Offset = "0x113C4B0", Length = "0x24")]
	[Token(Token = "0x600017D")]
	public virtual int get_KeySize() { }

	[Address(RVA = "0x113C4D4", Offset = "0x113C4D4", Length = "0x74")]
	[Token(Token = "0x600017E")]
	public bool get_PublicOnly() { }

	[Address(RVA = "0x113C17C", Offset = "0x113C17C", Length = "0x20")]
	[Token(Token = "0x600017C")]
	private RandomNumberGenerator get_Random() { }

	[Address(RVA = "0x113C8C0", Offset = "0x113C8C0", Length = "0x27C")]
	[Token(Token = "0x6000181")]
	public virtual void ImportParameters(DSAParameters parameters) { }

	[Address(RVA = "0x113C548", Offset = "0x113C548", Length = "0xA0")]
	[Token(Token = "0x600017F")]
	private Byte[] NormalizeArray(Byte[] array) { }

	[Address(RVA = "0x113D234", Offset = "0x113D234", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x6000185")]
	public void remove_KeyGenerated(KeyGeneratedEventHandler value) { }

	[Address(RVA = "0x113CB3C", Offset = "0x113CB3C", Length = "0x48C")]
	[Token(Token = "0x6000182")]
	public virtual bool VerifySignature(Byte[] rgbHash, Byte[] rgbSignature) { }

}

