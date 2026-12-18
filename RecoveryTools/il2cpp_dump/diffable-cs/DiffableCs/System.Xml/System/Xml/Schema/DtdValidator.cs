namespace System.Xml.Schema;

[Token(Token = "0x20001B8")]
internal sealed class DtdValidator : BaseValidator
{
	[Token(Token = "0x20001B9")]
	private class NamespaceManager : XmlNamespaceManager
	{

		[Address(RVA = "0x16AB044", Offset = "0x16AB044", Length = "0x8")]
		[Token(Token = "0x6001119")]
		public NamespaceManager() { }

		[Address(RVA = "0x16AB04C", Offset = "0x16AB04C", Length = "0x8")]
		[Token(Token = "0x6001118")]
		public virtual string LookupNamespace(string prefix) { }

	}

	[Token(Token = "0x400084E")]
	private static NamespaceManager namespaceManager; //Field offset: 0x0
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x400084F")]
	private HWStack validationStack; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x4000850")]
	private Hashtable attPresence; //Field offset: 0x88
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x4000851")]
	private XmlQualifiedName name; //Field offset: 0x90
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x4000852")]
	private Hashtable IDs; //Field offset: 0x98
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x4000853")]
	private IdRefNode idRefListHead; //Field offset: 0xA0
	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x4000854")]
	private bool processIdentityConstraints; //Field offset: 0xA8

	[Token(Token = "0x170004C3")]
	public virtual bool PreserveWhitespace
	{
		[Address(RVA = "0x16AA5DC", Offset = "0x16AA5DC", Length = "0x38")]
		[Token(Token = "0x600110B")]
		 get { } //Length: 56
	}

	[Address(RVA = "0x16AAFD4", Offset = "0x16AAFD4", Length = "0x70")]
	[Token(Token = "0x6001117")]
	private static DtdValidator() { }

	[Address(RVA = "0x16A8C20", Offset = "0x16A8C20", Length = "0xA0")]
	[Token(Token = "0x60010FF")]
	internal DtdValidator(XmlValidatingReaderImpl reader, IValidationEventHandling eventHandling, bool processIdentityConstraints) { }

	[Address(RVA = "0x16AA828", Offset = "0x16AA828", Length = "0x90")]
	[Token(Token = "0x600110E")]
	internal void AddID(string name, object node) { }

	[Address(RVA = "0x16AAC64", Offset = "0x16AAC64", Length = "0x370")]
	[Token(Token = "0x6001116")]
	public static void CheckDefaultValue(SchemaAttDef attdef, SchemaInfo sinfo, IValidationEventHandling eventHandling, string baseUriStr) { }

	[Address(RVA = "0x16AA4D8", Offset = "0x16AA4D8", Length = "0x104")]
	[Token(Token = "0x6001112")]
	private void CheckForwardRefs() { }

	[Address(RVA = "0x16A9CE0", Offset = "0x16A9CE0", Length = "0x558")]
	[Token(Token = "0x600110D")]
	private void CheckValue(string value, SchemaAttDef attdef) { }

	[Address(RVA = "0x16AA3EC", Offset = "0x16AA3EC", Length = "0x48")]
	[Token(Token = "0x6001109")]
	public virtual void CompleteValidation() { }

	[Address(RVA = "0x16AA8B8", Offset = "0x16AA8B8", Length = "0x1C")]
	[Token(Token = "0x600110F")]
	public virtual object FindId(string name) { }

	[Address(RVA = "0x16A9340", Offset = "0x16A9340", Length = "0x154")]
	[Token(Token = "0x6001110")]
	private bool GenEntity(XmlQualifiedName qname) { }

	[Address(RVA = "0x16AA5DC", Offset = "0x16AA5DC", Length = "0x38")]
	[Token(Token = "0x600110B")]
	public virtual bool get_PreserveWhitespace() { }

	[Address(RVA = "0x16AA8D4", Offset = "0x16AA8D4", Length = "0xA0")]
	[Token(Token = "0x6001111")]
	private SchemaEntity GetEntity(XmlQualifiedName qname, bool fParameterEntity) { }

	[Address(RVA = "0x16A8CC0", Offset = "0x16A8CC0", Length = "0x130")]
	[Token(Token = "0x6001100")]
	private void Init() { }

	[Address(RVA = "0x16A91F0", Offset = "0x16A91F0", Length = "0xA0")]
	[Token(Token = "0x6001102")]
	private bool MeetsStandAloneConstraint() { }

	[Address(RVA = "0x16AA434", Offset = "0x16AA434", Length = "0xA4")]
	[Token(Token = "0x6001114")]
	private bool Pop() { }

	[Address(RVA = "0x16A9774", Offset = "0x16A9774", Length = "0x110")]
	[Token(Token = "0x6001108")]
	private void ProcessElement() { }

	[Address(RVA = "0x16AA614", Offset = "0x16AA614", Length = "0x214")]
	[Token(Token = "0x600110C")]
	private void ProcessTokenizedType(XmlTokenizedType ttype, string name) { }

	[Address(RVA = "0x16A8DF0", Offset = "0x16A8DF0", Length = "0xD8")]
	[Token(Token = "0x6001113")]
	private void Push(XmlQualifiedName elementName) { }

	[Address(RVA = "0x16AA974", Offset = "0x16AA974", Length = "0x2F0")]
	[Token(Token = "0x6001115")]
	public static void SetDefaultTypedValue(SchemaAttDef attdef, IDtdParserAdapter readerAdapter) { }

	[Address(RVA = "0x16A8EC8", Offset = "0x16A8EC8", Length = "0x220")]
	[Token(Token = "0x6001101")]
	public virtual void Validate() { }

	[Address(RVA = "0x16A962C", Offset = "0x16A962C", Length = "0x148")]
	[Token(Token = "0x6001105")]
	private void ValidateChildElement() { }

	[Address(RVA = "0x16A90E8", Offset = "0x16A90E8", Length = "0x108")]
	[Token(Token = "0x6001104")]
	private void ValidateElement() { }

	[Address(RVA = "0x16A9494", Offset = "0x16A9494", Length = "0x198")]
	[Token(Token = "0x600110A")]
	private void ValidateEndElement() { }

	[Address(RVA = "0x16AA238", Offset = "0x16AA238", Length = "0x1B4")]
	[Token(Token = "0x6001107")]
	private void ValidateEndStartElement() { }

	[Address(RVA = "0x16A9290", Offset = "0x16A9290", Length = "0xB0")]
	[Token(Token = "0x6001103")]
	private void ValidatePIComment() { }

	[Address(RVA = "0x16A9884", Offset = "0x16A9884", Length = "0x45C")]
	[Token(Token = "0x6001106")]
	private void ValidateStartElement() { }

}

