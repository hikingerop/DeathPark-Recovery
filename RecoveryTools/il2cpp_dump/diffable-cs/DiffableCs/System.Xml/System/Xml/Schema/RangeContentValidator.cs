namespace System.Xml.Schema;

[Token(Token = "0x2000171")]
internal sealed class RangeContentValidator : ContentValidator
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400077F")]
	private BitSet firstpos; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000780")]
	private BitSet[] followpos; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000781")]
	private BitSet positionsWithRangeTerminals; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000782")]
	private SymbolsDictionary symbols; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000783")]
	private Positions positions; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000784")]
	private int minMaxNodesCount; //Field offset: 0x40
	[FieldOffset(Offset = "0x44")]
	[Token(Token = "0x4000785")]
	private int endMarkerPos; //Field offset: 0x44

	[Address(RVA = "0x1697018", Offset = "0x1697018", Length = "0xBC")]
	[Token(Token = "0x6000F5E")]
	internal RangeContentValidator(BitSet firstpos, BitSet[] followpos, SymbolsDictionary symbols, Positions positions, int endMarkerPos, XmlSchemaContentType contentType, bool isEmptiable, BitSet positionsWithRangeTerminals, int minmaxNodesCount) { }

	[Address(RVA = "0x1697A8C", Offset = "0x1697A8C", Length = "0x14")]
	[Token(Token = "0x6000F61")]
	public virtual bool CompleteValidation(ValidationState context) { }

	[Address(RVA = "0x1697AA0", Offset = "0x1697AA0", Length = "0x278")]
	[Token(Token = "0x6000F62")]
	public virtual ArrayList ExpectedElements(ValidationState context, bool isRequiredOnly) { }

	[Address(RVA = "0x1697D18", Offset = "0x1697D18", Length = "0x214")]
	[Token(Token = "0x6000F63")]
	public virtual ArrayList ExpectedParticles(ValidationState context, bool isRequiredOnly, XmlSchemaSet schemaSet) { }

	[Address(RVA = "0x16970D4", Offset = "0x16970D4", Length = "0x18C")]
	[Token(Token = "0x6000F5F")]
	public virtual void InitValidation(ValidationState context) { }

	[Address(RVA = "0x1697260", Offset = "0x1697260", Length = "0x82C")]
	[Token(Token = "0x6000F60")]
	public virtual object ValidateElement(XmlQualifiedName name, ValidationState context, out int errorCode) { }

}

