namespace System.Xml.Schema;

[Token(Token = "0x2000172")]
internal sealed class AllElementsContentValidator : ContentValidator
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000786")]
	private Hashtable elements; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000787")]
	private Object[] particles; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000788")]
	private BitSet isRequired; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000789")]
	private int countRequired; //Field offset: 0x30

	[Token(Token = "0x170003FC")]
	public virtual bool IsEmptiable
	{
		[Address(RVA = "0x1698160", Offset = "0x1698160", Length = "0x20")]
		[Token(Token = "0x6000F66")]
		 get { } //Length: 32
	}

	[Address(RVA = "0x1697F2C", Offset = "0x1697F2C", Length = "0x10C")]
	[Token(Token = "0x6000F64")]
	public AllElementsContentValidator(XmlSchemaContentType contentType, int size, bool isEmptiable) { }

	[Address(RVA = "0x1698038", Offset = "0x1698038", Length = "0x128")]
	[Token(Token = "0x6000F65")]
	public bool AddElement(XmlQualifiedName name, object particle, bool isEmptiable) { }

	[Address(RVA = "0x1698330", Offset = "0x1698330", Length = "0x50")]
	[Token(Token = "0x6000F69")]
	public virtual bool CompleteValidation(ValidationState context) { }

	[Address(RVA = "0x1698380", Offset = "0x1698380", Length = "0x3CC")]
	[Token(Token = "0x6000F6A")]
	public virtual ArrayList ExpectedElements(ValidationState context, bool isRequiredOnly) { }

	[Address(RVA = "0x169874C", Offset = "0x169874C", Length = "0x484")]
	[Token(Token = "0x6000F6B")]
	public virtual ArrayList ExpectedParticles(ValidationState context, bool isRequiredOnly, XmlSchemaSet schemaSet) { }

	[Address(RVA = "0x1698160", Offset = "0x1698160", Length = "0x20")]
	[Token(Token = "0x6000F66")]
	public virtual bool get_IsEmptiable() { }

	[Address(RVA = "0x1698180", Offset = "0x1698180", Length = "0x90")]
	[Token(Token = "0x6000F67")]
	public virtual void InitValidation(ValidationState context) { }

	[Address(RVA = "0x1698210", Offset = "0x1698210", Length = "0x120")]
	[Token(Token = "0x6000F68")]
	public virtual object ValidateElement(XmlQualifiedName name, ValidationState context, out int errorCode) { }

}

