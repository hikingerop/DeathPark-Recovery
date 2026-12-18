namespace System.Xml.Schema;

[Token(Token = "0x200014F")]
internal class AutoValidator : BaseValidator
{

	[Token(Token = "0x170003BC")]
	public virtual bool PreserveWhitespace
	{
		[Address(RVA = "0x168CF30", Offset = "0x168CF30", Length = "0x8")]
		[Token(Token = "0x6000E6C")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x168CDF4", Offset = "0x168CDF4", Length = "0x88")]
	[Token(Token = "0x6000E6B")]
	public AutoValidator(XmlValidatingReaderImpl reader, XmlSchemaCollection schemaCollection, IValidationEventHandling eventHandling) { }

	[Address(RVA = "0x168D360", Offset = "0x168D360", Length = "0x4")]
	[Token(Token = "0x6000E6E")]
	public virtual void CompleteValidation() { }

	[Address(RVA = "0x168D014", Offset = "0x168D014", Length = "0x34C")]
	[Token(Token = "0x6000E70")]
	private ValidationType DetectValidationType() { }

	[Address(RVA = "0x168D364", Offset = "0x168D364", Length = "0x8")]
	[Token(Token = "0x6000E6F")]
	public virtual object FindId(string name) { }

	[Address(RVA = "0x168CF30", Offset = "0x168CF30", Length = "0x8")]
	[Token(Token = "0x6000E6C")]
	public virtual bool get_PreserveWhitespace() { }

	[Address(RVA = "0x168CF38", Offset = "0x168CF38", Length = "0xDC")]
	[Token(Token = "0x6000E6D")]
	public virtual void Validate() { }

}

