namespace System.Xml.Schema;

[Token(Token = "0x200016C")]
internal class ContentValidator
{
	[Token(Token = "0x400076B")]
	public static readonly ContentValidator Empty; //Field offset: 0x0
	[Token(Token = "0x400076C")]
	public static readonly ContentValidator TextOnly; //Field offset: 0x8
	[Token(Token = "0x400076D")]
	public static readonly ContentValidator Mixed; //Field offset: 0x10
	[Token(Token = "0x400076E")]
	public static readonly ContentValidator Any; //Field offset: 0x18
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000768")]
	private XmlSchemaContentType contentType; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000769")]
	private bool isOpen; //Field offset: 0x14
	[FieldOffset(Offset = "0x15")]
	[Token(Token = "0x400076A")]
	private bool isEmptiable; //Field offset: 0x15

	[Token(Token = "0x170003F8")]
	public XmlSchemaContentType ContentType
	{
		[Address(RVA = "0x1694278", Offset = "0x1694278", Length = "0x8")]
		[Token(Token = "0x6000F2B")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170003FA")]
	public override bool IsEmptiable
	{
		[Address(RVA = "0x1694294", Offset = "0x1694294", Length = "0x8")]
		[Token(Token = "0x6000F2D")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170003FB")]
	public bool IsOpen
	{
		[Address(RVA = "0x169429C", Offset = "0x169429C", Length = "0x24")]
		[Token(Token = "0x6000F2E")]
		 get { } //Length: 36
		[Address(RVA = "0x16942C0", Offset = "0x16942C0", Length = "0x8")]
		[Token(Token = "0x6000F2F")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170003F9")]
	public bool PreserveWhitespace
	{
		[Address(RVA = "0x1694280", Offset = "0x1694280", Length = "0x14")]
		[Token(Token = "0x6000F2C")]
		 get { } //Length: 20
	}

	[Address(RVA = "0x16945A8", Offset = "0x16945A8", Length = "0xE8")]
	[Token(Token = "0x6000F37")]
	private static ContentValidator() { }

	[Address(RVA = "0x1694208", Offset = "0x1694208", Length = "0x30")]
	[Token(Token = "0x6000F29")]
	public ContentValidator(XmlSchemaContentType contentType) { }

	[Address(RVA = "0x1694238", Offset = "0x1694238", Length = "0x40")]
	[Token(Token = "0x6000F2A")]
	protected ContentValidator(XmlSchemaContentType contentType, bool isOpen, bool isEmptiable) { }

	[Address(RVA = "0x1694310", Offset = "0x1694310", Length = "0x70")]
	[Token(Token = "0x6000F35")]
	public static void AddParticleToExpected(XmlSchemaParticle p, XmlSchemaSet schemaSet, ArrayList particles) { }

	[Address(RVA = "0x1694380", Offset = "0x1694380", Length = "0x228")]
	[Token(Token = "0x6000F36")]
	public static void AddParticleToExpected(XmlSchemaParticle p, XmlSchemaSet schemaSet, ArrayList particles, bool global) { }

	[Address(RVA = "0x16942F8", Offset = "0x16942F8", Length = "0x8")]
	[Token(Token = "0x6000F32")]
	public override bool CompleteValidation(ValidationState context) { }

	[Address(RVA = "0x1694300", Offset = "0x1694300", Length = "0x8")]
	[Token(Token = "0x6000F33")]
	public override ArrayList ExpectedElements(ValidationState context, bool isRequiredOnly) { }

	[Address(RVA = "0x1694308", Offset = "0x1694308", Length = "0x8")]
	[Token(Token = "0x6000F34")]
	public override ArrayList ExpectedParticles(ValidationState context, bool isRequiredOnly, XmlSchemaSet schemaSet) { }

	[Address(RVA = "0x1694278", Offset = "0x1694278", Length = "0x8")]
	[Token(Token = "0x6000F2B")]
	public XmlSchemaContentType get_ContentType() { }

	[Address(RVA = "0x1694294", Offset = "0x1694294", Length = "0x8")]
	[Token(Token = "0x6000F2D")]
	public override bool get_IsEmptiable() { }

	[Address(RVA = "0x169429C", Offset = "0x169429C", Length = "0x24")]
	[Token(Token = "0x6000F2E")]
	public bool get_IsOpen() { }

	[Address(RVA = "0x1694280", Offset = "0x1694280", Length = "0x14")]
	[Token(Token = "0x6000F2C")]
	public bool get_PreserveWhitespace() { }

	[Address(RVA = "0x16942C8", Offset = "0x16942C8", Length = "0x4")]
	[Token(Token = "0x6000F30")]
	public override void InitValidation(ValidationState context) { }

	[Address(RVA = "0x16942C0", Offset = "0x16942C0", Length = "0x8")]
	[Token(Token = "0x6000F2F")]
	public void set_IsOpen(bool value) { }

	[Address(RVA = "0x16942CC", Offset = "0x16942CC", Length = "0x2C")]
	[Token(Token = "0x6000F31")]
	public override object ValidateElement(XmlQualifiedName name, ValidationState context, out int errorCode) { }

}

