namespace System.Xml.Schema;

[Token(Token = "0x200016F")]
internal sealed class NfaContentValidator : ContentValidator
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000778")]
	private BitSet firstpos; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000779")]
	private BitSet[] followpos; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400077A")]
	private SymbolsDictionary symbols; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400077B")]
	private Positions positions; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400077C")]
	private int endMarkerPos; //Field offset: 0x38

	[Address(RVA = "0x1696958", Offset = "0x1696958", Length = "0xB4")]
	[Token(Token = "0x6000F58")]
	internal NfaContentValidator(BitSet firstpos, BitSet[] followpos, SymbolsDictionary symbols, Positions positions, int endMarkerPos, XmlSchemaContentType contentType, bool isOpen, bool isEmptiable) { }

	[Address(RVA = "0x1696C70", Offset = "0x1696C70", Length = "0x48")]
	[Token(Token = "0x6000F5B")]
	public virtual bool CompleteValidation(ValidationState context) { }

	[Address(RVA = "0x1696CB8", Offset = "0x1696CB8", Length = "0x1E4")]
	[Token(Token = "0x6000F5C")]
	public virtual ArrayList ExpectedElements(ValidationState context, bool isRequiredOnly) { }

	[Address(RVA = "0x1696E9C", Offset = "0x1696E9C", Length = "0x17C")]
	[Token(Token = "0x6000F5D")]
	public virtual ArrayList ExpectedParticles(ValidationState context, bool isRequiredOnly, XmlSchemaSet schemaSet) { }

	[Address(RVA = "0x1696A0C", Offset = "0x1696A0C", Length = "0xBC")]
	[Token(Token = "0x6000F59")]
	public virtual void InitValidation(ValidationState context) { }

	[Address(RVA = "0x1696AC8", Offset = "0x1696AC8", Length = "0x1A8")]
	[Token(Token = "0x6000F5A")]
	public virtual object ValidateElement(XmlQualifiedName name, ValidationState context, out int errorCode) { }

}

