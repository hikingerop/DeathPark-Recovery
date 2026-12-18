namespace UnityEngine.Purchasing.Security;

[Token(Token = "0x200000A")]
internal class X509Cert
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400001E")]
	private string <SerialNumber>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400001F")]
	private DateTime <ValidAfter>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000020")]
	private DateTime <ValidBefore>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000021")]
	private RSAKey <PubKey>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000022")]
	private bool <SelfSigned>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000023")]
	private DistinguishedName <Subject>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000024")]
	private DistinguishedName <Issuer>k__BackingField; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000025")]
	private Asn1Node TbsCertificate; //Field offset: 0x48
	[CompilerGenerated]
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000026")]
	private Asn1Node <Signature>k__BackingField; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000027")]
	public Byte[] rawTBSCertificate; //Field offset: 0x58

	[Token(Token = "0x17000019")]
	public private DistinguishedName Issuer
	{
		[Address(RVA = "0x18A3088", Offset = "0x18A3088", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000075")]
		 get { } //Length: 8
		[Address(RVA = "0x18A3090", Offset = "0x18A3090", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000076")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000016")]
	private RSAKey PubKey
	{
		[Address(RVA = "0x18A3068", Offset = "0x18A3068", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000071")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000017")]
	private bool SelfSigned
	{
		[Address(RVA = "0x18A3070", Offset = "0x18A3070", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000072")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000013")]
	private string SerialNumber
	{
		[Address(RVA = "0x18A3050", Offset = "0x18A3050", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600006E")]
		private set { } //Length: 8
	}

	[Token(Token = "0x1700001A")]
	private Asn1Node Signature
	{
		[Address(RVA = "0x18A3098", Offset = "0x18A3098", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000077")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000018")]
	public private DistinguishedName Subject
	{
		[Address(RVA = "0x18A3078", Offset = "0x18A3078", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000073")]
		 get { } //Length: 8
		[Address(RVA = "0x18A3080", Offset = "0x18A3080", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000074")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000014")]
	private DateTime ValidAfter
	{
		[Address(RVA = "0x18A3058", Offset = "0x18A3058", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600006F")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000015")]
	private DateTime ValidBefore
	{
		[Address(RVA = "0x18A3060", Offset = "0x18A3060", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000070")]
		private set { } //Length: 8
	}

	[Address(RVA = "0x18A30A0", Offset = "0x18A30A0", Length = "0x2C")]
	[Token(Token = "0x6000078")]
	public X509Cert(Asn1Node n) { }

	[Address(RVA = "0x18A3088", Offset = "0x18A3088", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000075")]
	public DistinguishedName get_Issuer() { }

	[Address(RVA = "0x18A3078", Offset = "0x18A3078", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000073")]
	public DistinguishedName get_Subject() { }

	[Address(RVA = "0x18A30CC", Offset = "0x18A30CC", Length = "0x308")]
	[Token(Token = "0x6000079")]
	private void ParseNode(Asn1Node root) { }

	[Address(RVA = "0x18A33D4", Offset = "0x18A33D4", Length = "0x22C")]
	[Token(Token = "0x600007A")]
	private DateTime ParseTime(Asn1Node n) { }

	[Address(RVA = "0x18A3090", Offset = "0x18A3090", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000076")]
	private void set_Issuer(DistinguishedName value) { }

	[Address(RVA = "0x18A3068", Offset = "0x18A3068", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000071")]
	private void set_PubKey(RSAKey value) { }

	[Address(RVA = "0x18A3070", Offset = "0x18A3070", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000072")]
	private void set_SelfSigned(bool value) { }

	[Address(RVA = "0x18A3050", Offset = "0x18A3050", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600006E")]
	private void set_SerialNumber(string value) { }

	[Address(RVA = "0x18A3098", Offset = "0x18A3098", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000077")]
	private void set_Signature(Asn1Node value) { }

	[Address(RVA = "0x18A3080", Offset = "0x18A3080", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000074")]
	private void set_Subject(DistinguishedName value) { }

	[Address(RVA = "0x18A3058", Offset = "0x18A3058", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600006F")]
	private void set_ValidAfter(DateTime value) { }

	[Address(RVA = "0x18A3060", Offset = "0x18A3060", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000070")]
	private void set_ValidBefore(DateTime value) { }

}

