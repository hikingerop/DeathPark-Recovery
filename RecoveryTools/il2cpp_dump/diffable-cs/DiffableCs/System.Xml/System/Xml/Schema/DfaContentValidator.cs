namespace System.Xml.Schema;

[Token(Token = "0x200016E")]
internal sealed class DfaContentValidator : ContentValidator
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000776")]
	private Int32[][] transitionTable; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000777")]
	private SymbolsDictionary symbols; //Field offset: 0x20

	[Address(RVA = "0x1696234", Offset = "0x1696234", Length = "0xA0")]
	[Token(Token = "0x6000F52")]
	internal DfaContentValidator(Int32[][] transitionTable, SymbolsDictionary symbols, XmlSchemaContentType contentType, bool isOpen, bool isEmptiable) { }

	[Address(RVA = "0x16965F4", Offset = "0x16965F4", Length = "0x14")]
	[Token(Token = "0x6000F55")]
	public virtual bool CompleteValidation(ValidationState context) { }

	[Address(RVA = "0x1696608", Offset = "0x1696608", Length = "0x1CC")]
	[Token(Token = "0x6000F56")]
	public virtual ArrayList ExpectedElements(ValidationState context, bool isRequiredOnly) { }

	[Address(RVA = "0x16967D4", Offset = "0x16967D4", Length = "0x184")]
	[Token(Token = "0x6000F57")]
	public virtual ArrayList ExpectedParticles(ValidationState context, bool isRequiredOnly, XmlSchemaSet schemaSet) { }

	[Address(RVA = "0x1696480", Offset = "0x1696480", Length = "0x64")]
	[Token(Token = "0x6000F53")]
	public virtual void InitValidation(ValidationState context) { }

	[Address(RVA = "0x16964E4", Offset = "0x16964E4", Length = "0x110")]
	[Token(Token = "0x6000F54")]
	public virtual object ValidateElement(XmlQualifiedName name, ValidationState context, out int errorCode) { }

}

