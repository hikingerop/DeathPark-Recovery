namespace Mono.Security.X509;

[Token(Token = "0x2000011")]
public class X509Certificate : ISerializable
{
	[Token(Token = "0x4000060")]
	private static string encoding_error; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400004A")]
	private ASN1 decoder; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400004B")]
	private Byte[] m_encodedcert; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400004C")]
	private DateTime m_from; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400004D")]
	private DateTime m_until; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400004E")]
	private ASN1 issuer; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400004F")]
	private string m_issuername; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000050")]
	private string m_keyalgo; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000051")]
	private Byte[] m_keyalgoparams; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000052")]
	private ASN1 subject; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000053")]
	private string m_subject; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000054")]
	private Byte[] m_publickey; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000055")]
	private Byte[] signature; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000056")]
	private string m_signaturealgo; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000057")]
	private Byte[] m_signaturealgoparams; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4000058")]
	private Byte[] certhash; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x4000059")]
	private RSA _rsa; //Field offset: 0x88
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x400005A")]
	private DSA _dsa; //Field offset: 0x90
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x400005B")]
	private int version; //Field offset: 0x98
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x400005C")]
	private Byte[] serialnumber; //Field offset: 0xA0
	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x400005D")]
	private Byte[] issuerUniqueID; //Field offset: 0xA8
	[FieldOffset(Offset = "0xB0")]
	[Token(Token = "0x400005E")]
	private Byte[] subjectUniqueID; //Field offset: 0xB0
	[FieldOffset(Offset = "0xB8")]
	[Token(Token = "0x400005F")]
	private X509ExtensionCollection extensions; //Field offset: 0xB8

	[Token(Token = "0x17000029")]
	public DSA DSA
	{
		[Address(RVA = "0x10F9EB0", Offset = "0x10F9EB0", Length = "0x288")]
		[Token(Token = "0x6000084")]
		 get { } //Length: 648
		[Address(RVA = "0x1100B80", Offset = "0x1100B80", Length = "0x10")]
		[Token(Token = "0x6000085")]
		 set { } //Length: 16
	}

	[Token(Token = "0x1700002A")]
	public X509ExtensionCollection Extensions
	{
		[Address(RVA = "0x1100B90", Offset = "0x1100B90", Length = "0x8")]
		[Token(Token = "0x6000086")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700002B")]
	public Byte[] Hash
	{
		[Address(RVA = "0x1100B98", Offset = "0x1100B98", Length = "0x238")]
		[Token(Token = "0x6000087")]
		 get { } //Length: 568
	}

	[Token(Token = "0x17000038")]
	public bool IsCurrent
	{
		[Address(RVA = "0x1101590", Offset = "0x1101590", Length = "0x60")]
		[Token(Token = "0x6000096")]
		 get { } //Length: 96
	}

	[Token(Token = "0x17000039")]
	public bool IsSelfSigned
	{
		[Address(RVA = "0x1101A38", Offset = "0x1101A38", Length = "0x108")]
		[Token(Token = "0x600009B")]
		 get { } //Length: 264
	}

	[Token(Token = "0x1700002C")]
	public override string IssuerName
	{
		[Address(RVA = "0x1100DD0", Offset = "0x1100DD0", Length = "0x8")]
		[Token(Token = "0x6000088")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700002D")]
	public override string KeyAlgorithm
	{
		[Address(RVA = "0x1100DD8", Offset = "0x1100DD8", Length = "0x8")]
		[Token(Token = "0x6000089")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700002E")]
	public override Byte[] KeyAlgorithmParameters
	{
		[Address(RVA = "0x1100DE0", Offset = "0x1100DE0", Length = "0x74")]
		[Token(Token = "0x600008A")]
		 get { } //Length: 116
		[Address(RVA = "0x1100E54", Offset = "0x1100E54", Length = "0x8")]
		[Token(Token = "0x600008B")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700002F")]
	public override Byte[] PublicKey
	{
		[Address(RVA = "0x1100E5C", Offset = "0x1100E5C", Length = "0x74")]
		[Token(Token = "0x600008C")]
		 get { } //Length: 116
	}

	[Token(Token = "0x17000031")]
	public override Byte[] RawData
	{
		[Address(RVA = "0x1101054", Offset = "0x1101054", Length = "0x74")]
		[Token(Token = "0x600008F")]
		 get { } //Length: 116
	}

	[Token(Token = "0x17000030")]
	public override RSA RSA
	{
		[Address(RVA = "0x1100ED0", Offset = "0x1100ED0", Length = "0x174")]
		[Token(Token = "0x600008D")]
		 get { } //Length: 372
		[Address(RVA = "0x1101044", Offset = "0x1101044", Length = "0x10")]
		[Token(Token = "0x600008E")]
		 set { } //Length: 16
	}

	[Token(Token = "0x17000032")]
	public override Byte[] SerialNumber
	{
		[Address(RVA = "0x11010C8", Offset = "0x11010C8", Length = "0x74")]
		[Token(Token = "0x6000090")]
		 get { } //Length: 116
	}

	[Token(Token = "0x17000033")]
	public override Byte[] Signature
	{
		[Address(RVA = "0x110113C", Offset = "0x110113C", Length = "0x434")]
		[Token(Token = "0x6000091")]
		 get { } //Length: 1076
	}

	[Token(Token = "0x17000034")]
	public override string SubjectName
	{
		[Address(RVA = "0x1101570", Offset = "0x1101570", Length = "0x8")]
		[Token(Token = "0x6000092")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000035")]
	public override DateTime ValidFrom
	{
		[Address(RVA = "0x1101578", Offset = "0x1101578", Length = "0x8")]
		[Token(Token = "0x6000093")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000036")]
	public override DateTime ValidUntil
	{
		[Address(RVA = "0x1101580", Offset = "0x1101580", Length = "0x8")]
		[Token(Token = "0x6000094")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000037")]
	public int Version
	{
		[Address(RVA = "0x1101588", Offset = "0x1101588", Length = "0x8")]
		[Token(Token = "0x6000095")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1101B9C", Offset = "0x1101B9C", Length = "0x60")]
	[Token(Token = "0x600009E")]
	private static X509Certificate() { }

	[Address(RVA = "0x10F675C", Offset = "0x10F675C", Length = "0x18C")]
	[Token(Token = "0x6000082")]
	public X509Certificate(Byte[] data) { }

	[Address(RVA = "0x10F9EB0", Offset = "0x10F9EB0", Length = "0x288")]
	[Token(Token = "0x6000084")]
	public DSA get_DSA() { }

	[Address(RVA = "0x1100B90", Offset = "0x1100B90", Length = "0x8")]
	[Token(Token = "0x6000086")]
	public X509ExtensionCollection get_Extensions() { }

	[Address(RVA = "0x1100B98", Offset = "0x1100B98", Length = "0x238")]
	[Token(Token = "0x6000087")]
	public Byte[] get_Hash() { }

	[Address(RVA = "0x1101590", Offset = "0x1101590", Length = "0x60")]
	[Token(Token = "0x6000096")]
	public bool get_IsCurrent() { }

	[Address(RVA = "0x1101A38", Offset = "0x1101A38", Length = "0x108")]
	[Token(Token = "0x600009B")]
	public bool get_IsSelfSigned() { }

	[Address(RVA = "0x1100DD0", Offset = "0x1100DD0", Length = "0x8")]
	[Token(Token = "0x6000088")]
	public override string get_IssuerName() { }

	[Address(RVA = "0x1100DD8", Offset = "0x1100DD8", Length = "0x8")]
	[Token(Token = "0x6000089")]
	public override string get_KeyAlgorithm() { }

	[Address(RVA = "0x1100DE0", Offset = "0x1100DE0", Length = "0x74")]
	[Token(Token = "0x600008A")]
	public override Byte[] get_KeyAlgorithmParameters() { }

	[Address(RVA = "0x1100E5C", Offset = "0x1100E5C", Length = "0x74")]
	[Token(Token = "0x600008C")]
	public override Byte[] get_PublicKey() { }

	[Address(RVA = "0x1101054", Offset = "0x1101054", Length = "0x74")]
	[Token(Token = "0x600008F")]
	public override Byte[] get_RawData() { }

	[Address(RVA = "0x1100ED0", Offset = "0x1100ED0", Length = "0x174")]
	[Token(Token = "0x600008D")]
	public override RSA get_RSA() { }

	[Address(RVA = "0x11010C8", Offset = "0x11010C8", Length = "0x74")]
	[Token(Token = "0x6000090")]
	public override Byte[] get_SerialNumber() { }

	[Address(RVA = "0x110113C", Offset = "0x110113C", Length = "0x434")]
	[Token(Token = "0x6000091")]
	public override Byte[] get_Signature() { }

	[Address(RVA = "0x1101570", Offset = "0x1101570", Length = "0x8")]
	[Token(Token = "0x6000092")]
	public override string get_SubjectName() { }

	[Address(RVA = "0x1101578", Offset = "0x1101578", Length = "0x8")]
	[Token(Token = "0x6000093")]
	public override DateTime get_ValidFrom() { }

	[Address(RVA = "0x1101580", Offset = "0x1101580", Length = "0x8")]
	[Token(Token = "0x6000094")]
	public override DateTime get_ValidUntil() { }

	[Address(RVA = "0x1101588", Offset = "0x1101588", Length = "0x8")]
	[Token(Token = "0x6000095")]
	public int get_Version() { }

	[Address(RVA = "0x1101B40", Offset = "0x1101B40", Length = "0x5C")]
	[Token(Token = "0x600009C")]
	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x1100AEC", Offset = "0x1100AEC", Length = "0x94")]
	[Token(Token = "0x6000083")]
	private Byte[] GetUnsignedBigInteger(Byte[] integer) { }

	[Address(RVA = "0x11000E8", Offset = "0x11000E8", Length = "0x8D0")]
	[Token(Token = "0x6000081")]
	private void Parse(Byte[] data) { }

	[Address(RVA = "0x11009B8", Offset = "0x11009B8", Length = "0x134")]
	[Token(Token = "0x600009D")]
	private static Byte[] PEM(string type, Byte[] data) { }

	[Address(RVA = "0x1100B80", Offset = "0x1100B80", Length = "0x10")]
	[Token(Token = "0x6000085")]
	public void set_DSA(DSA value) { }

	[Address(RVA = "0x1100E54", Offset = "0x1100E54", Length = "0x8")]
	[Token(Token = "0x600008B")]
	public override void set_KeyAlgorithmParameters(Byte[] value) { }

	[Address(RVA = "0x1101044", Offset = "0x1101044", Length = "0x10")]
	[Token(Token = "0x600008E")]
	public override void set_RSA(RSA value) { }

	[Address(RVA = "0x11016C8", Offset = "0x11016C8", Length = "0xC8")]
	[Token(Token = "0x6000098")]
	internal bool VerifySignature(DSA dsa) { }

	[Address(RVA = "0x1101790", Offset = "0x1101790", Length = "0x128")]
	[Token(Token = "0x6000099")]
	internal bool VerifySignature(RSA rsa) { }

	[Address(RVA = "0x11018B8", Offset = "0x11018B8", Length = "0x180")]
	[Token(Token = "0x600009A")]
	public bool VerifySignature(AsymmetricAlgorithm aa) { }

	[Address(RVA = "0x11015F0", Offset = "0x11015F0", Length = "0xD8")]
	[Token(Token = "0x6000097")]
	public bool WasCurrent(DateTime instant) { }

}

