namespace System.Xml;

[Token(Token = "0x2000070")]
internal sealed class XmlValidatingReaderImpl : XmlReader, IXmlLineInfo, IXmlNamespaceResolver
{
	[Token(Token = "0x2000071")]
	private enum ParsingFunction
	{
		Read = 0,
		Init = 1,
		ParseDtdFromContext = 2,
		ResolveEntityInternally = 3,
		InReadBinaryContent = 4,
		ReaderClosed = 5,
		Error = 6,
		None = 7,
	}

	[Token(Token = "0x2000072")]
	public class ValidationEventHandling : IValidationEventHandling
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000321")]
		private XmlValidatingReaderImpl reader; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000322")]
		private ValidationEventHandler eventHandler; //Field offset: 0x18

		[Token(Token = "0x17000162")]
		private override object System.Xml.IValidationEventHandling.EventHandler
		{
			[Address(RVA = "0x161E324", Offset = "0x161E324", Length = "0x8")]
			[Token(Token = "0x6000624")]
			private get { } //Length: 8
		}

		[Address(RVA = "0x161D180", Offset = "0x161D180", Length = "0x28")]
		[Token(Token = "0x6000623")]
		internal ValidationEventHandling(XmlValidatingReaderImpl reader) { }

		[Address(RVA = "0x161D1A8", Offset = "0x161D1A8", Length = "0x80")]
		[Token(Token = "0x6000626")]
		internal void AddHandler(ValidationEventHandler handler) { }

		[Address(RVA = "0x161E324", Offset = "0x161E324", Length = "0x8")]
		[Token(Token = "0x6000624")]
		private override object System.Xml.IValidationEventHandling.get_EventHandler() { }

		[Address(RVA = "0x161E32C", Offset = "0x161E32C", Length = "0x114")]
		[Token(Token = "0x6000625")]
		private override void System.Xml.IValidationEventHandling.SendEvent(Exception exception, XmlSeverityType severity) { }

	}

	[Token(Token = "0x4000317")]
	private static XmlResolver s_tempResolver; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400030B")]
	private XmlReader coreReader; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400030C")]
	private XmlTextReaderImpl coreReaderImpl; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400030D")]
	private IXmlNamespaceResolver coreReaderNSResolver; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400030E")]
	private ValidationType validationType; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400030F")]
	private BaseValidator validator; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000310")]
	private XmlSchemaCollection schemaCollection; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000311")]
	private bool processIdentityConstraints; //Field offset: 0x40
	[FieldOffset(Offset = "0x44")]
	[Token(Token = "0x4000312")]
	private ParsingFunction parsingFunction; //Field offset: 0x44
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000313")]
	private ValidationEventHandling eventHandling; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000314")]
	private XmlParserContext parserContext; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000315")]
	private ReadContentAsBinaryHelper readBinaryHelper; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000316")]
	private XmlReader outerReader; //Field offset: 0x60

	[Token(Token = "0x17000155")]
	public virtual int AttributeCount
	{
		[Address(RVA = "0x161D644", Offset = "0x161D644", Length = "0x20")]
		[Token(Token = "0x60005F7")]
		 get { } //Length: 32
	}

	[Token(Token = "0x1700014C")]
	public virtual string BaseURI
	{
		[Address(RVA = "0x161D510", Offset = "0x161D510", Length = "0x20")]
		[Token(Token = "0x60005EE")]
		 get { } //Length: 32
	}

	[Token(Token = "0x17000156")]
	public virtual bool CanResolveEntity
	{
		[Address(RVA = "0x161DC50", Offset = "0x161DC50", Length = "0x8")]
		[Token(Token = "0x6000604")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700014B")]
	public virtual int Depth
	{
		[Address(RVA = "0x161D4F4", Offset = "0x161D4F4", Length = "0x1C")]
		[Token(Token = "0x60005ED")]
		 get { } //Length: 28
	}

	[Token(Token = "0x17000161")]
	internal virtual IDtdInfo DtdInfo
	{
		[Address(RVA = "0x161E1CC", Offset = "0x161E1CC", Length = "0x20")]
		[Token(Token = "0x6000621")]
		internal get { } //Length: 32
	}

	[Token(Token = "0x17000153")]
	public virtual bool EOF
	{
		[Address(RVA = "0x161D604", Offset = "0x161D604", Length = "0x20")]
		[Token(Token = "0x60005F5")]
		 get { } //Length: 32
	}

	[Token(Token = "0x1700014E")]
	public virtual bool IsDefault
	{
		[Address(RVA = "0x161D550", Offset = "0x161D550", Length = "0x20")]
		[Token(Token = "0x60005F0")]
		 get { } //Length: 32
	}

	[Token(Token = "0x1700014D")]
	public virtual bool IsEmptyElement
	{
		[Address(RVA = "0x161D530", Offset = "0x161D530", Length = "0x20")]
		[Token(Token = "0x60005EF")]
		 get { } //Length: 32
	}

	[Token(Token = "0x17000157")]
	public override int LineNumber
	{
		[Address(RVA = "0x161DD5C", Offset = "0x161DD5C", Length = "0xE8")]
		[Token(Token = "0x6000609")]
		 get { } //Length: 232
	}

	[Token(Token = "0x17000158")]
	public override int LinePosition
	{
		[Address(RVA = "0x161DE44", Offset = "0x161DE44", Length = "0xE8")]
		[Token(Token = "0x600060A")]
		 get { } //Length: 232
	}

	[Token(Token = "0x17000147")]
	public virtual string LocalName
	{
		[Address(RVA = "0x161D484", Offset = "0x161D484", Length = "0x1C")]
		[Token(Token = "0x60005E9")]
		 get { } //Length: 28
	}

	[Token(Token = "0x17000146")]
	public virtual string Name
	{
		[Address(RVA = "0x161D468", Offset = "0x161D468", Length = "0x1C")]
		[Token(Token = "0x60005E8")]
		 get { } //Length: 28
	}

	[Token(Token = "0x1700015D")]
	internal virtual XmlNamespaceManager NamespaceManager
	{
		[Address(RVA = "0x161E134", Offset = "0x161E134", Length = "0x20")]
		[Token(Token = "0x600061B")]
		internal get { } //Length: 32
	}

	[Token(Token = "0x1700015B")]
	internal bool Namespaces
	{
		[Address(RVA = "0x161CD3C", Offset = "0x161CD3C", Length = "0x18")]
		[Token(Token = "0x6000612")]
		internal get { } //Length: 24
	}

	[Token(Token = "0x17000148")]
	public virtual string NamespaceURI
	{
		[Address(RVA = "0x161D4A0", Offset = "0x161D4A0", Length = "0x1C")]
		[Token(Token = "0x60005EA")]
		 get { } //Length: 28
	}

	[Token(Token = "0x17000154")]
	public virtual XmlNameTable NameTable
	{
		[Address(RVA = "0x161D624", Offset = "0x161D624", Length = "0x20")]
		[Token(Token = "0x60005F6")]
		 get { } //Length: 32
	}

	[Token(Token = "0x17000145")]
	public virtual XmlNodeType NodeType
	{
		[Address(RVA = "0x161D44C", Offset = "0x161D44C", Length = "0x1C")]
		[Token(Token = "0x60005E7")]
		 get { } //Length: 28
	}

	[Token(Token = "0x17000149")]
	public virtual string Prefix
	{
		[Address(RVA = "0x161D4BC", Offset = "0x161D4BC", Length = "0x1C")]
		[Token(Token = "0x60005EB")]
		 get { } //Length: 28
	}

	[Token(Token = "0x1700014F")]
	public virtual char QuoteChar
	{
		[Address(RVA = "0x161D570", Offset = "0x161D570", Length = "0x20")]
		[Token(Token = "0x60005F1")]
		 get { } //Length: 32
	}

	[Token(Token = "0x17000152")]
	public virtual ReadState ReadState
	{
		[Address(RVA = "0x161D5D0", Offset = "0x161D5D0", Length = "0x34")]
		[Token(Token = "0x60005F4")]
		 get { } //Length: 52
	}

	[Token(Token = "0x1700015A")]
	internal XmlSchemaCollection Schemas
	{
		[Address(RVA = "0x161E0A0", Offset = "0x161E0A0", Length = "0x8")]
		[Token(Token = "0x6000611")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x1700015F")]
	internal object SchemaTypeObject
	{
		[Address(RVA = "0x161E16C", Offset = "0x161E16C", Length = "0x18")]
		[Token(Token = "0x600061D")]
		internal set { } //Length: 24
	}

	[Token(Token = "0x17000144")]
	public virtual XmlReaderSettings Settings
	{
		[Address(RVA = "0x161D37C", Offset = "0x161D37C", Length = "0xD0")]
		[Token(Token = "0x60005E6")]
		 get { } //Length: 208
	}

	[Token(Token = "0x1700015E")]
	internal bool StandAlone
	{
		[Address(RVA = "0x161E154", Offset = "0x161E154", Length = "0x18")]
		[Token(Token = "0x600061C")]
		internal get { } //Length: 24
	}

	[Token(Token = "0x17000160")]
	internal object TypedValueObject
	{
		[Address(RVA = "0x161E184", Offset = "0x161E184", Length = "0x18")]
		[Token(Token = "0x600061E")]
		internal get { } //Length: 24
		[Address(RVA = "0x161E19C", Offset = "0x161E19C", Length = "0x18")]
		[Token(Token = "0x600061F")]
		internal set { } //Length: 24
	}

	[Token(Token = "0x17000159")]
	internal ValidationType ValidationType
	{
		[Address(RVA = "0x161E098", Offset = "0x161E098", Length = "0x8")]
		[Token(Token = "0x6000610")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x1700015C")]
	internal BaseValidator Validator
	{
		[Address(RVA = "0x161E124", Offset = "0x161E124", Length = "0x8")]
		[Token(Token = "0x6000619")]
		internal get { } //Length: 8
		[Address(RVA = "0x161E12C", Offset = "0x161E12C", Length = "0x8")]
		[Token(Token = "0x600061A")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x1700014A")]
	public virtual string Value
	{
		[Address(RVA = "0x161D4D8", Offset = "0x161D4D8", Length = "0x1C")]
		[Token(Token = "0x60005EC")]
		 get { } //Length: 28
	}

	[Token(Token = "0x17000151")]
	public virtual string XmlLang
	{
		[Address(RVA = "0x161D5B0", Offset = "0x161D5B0", Length = "0x20")]
		[Token(Token = "0x60005F3")]
		 get { } //Length: 32
	}

	[Token(Token = "0x17000150")]
	public virtual XmlSpace XmlSpace
	{
		[Address(RVA = "0x161D590", Offset = "0x161D590", Length = "0x20")]
		[Token(Token = "0x60005F2")]
		 get { } //Length: 32
	}

	[Address(RVA = "0x161CD54", Offset = "0x161CD54", Length = "0x358")]
	[Token(Token = "0x60005E5")]
	internal XmlValidatingReaderImpl(XmlReader reader, ValidationEventHandler settingsEventHandler, bool processIdentityConstraints) { }

	[Address(RVA = "0x161E1B4", Offset = "0x161E1B4", Length = "0x18")]
	[Token(Token = "0x6000620")]
	internal bool AddDefaultAttribute(SchemaAttDef attdef) { }

	[Address(RVA = "0x161DBA4", Offset = "0x161DBA4", Length = "0x34")]
	[Token(Token = "0x6000601")]
	public virtual void Close() { }

	[Address(RVA = "0x161D644", Offset = "0x161D644", Length = "0x20")]
	[Token(Token = "0x60005F7")]
	public virtual int get_AttributeCount() { }

	[Address(RVA = "0x161D510", Offset = "0x161D510", Length = "0x20")]
	[Token(Token = "0x60005EE")]
	public virtual string get_BaseURI() { }

	[Address(RVA = "0x161DC50", Offset = "0x161DC50", Length = "0x8")]
	[Token(Token = "0x6000604")]
	public virtual bool get_CanResolveEntity() { }

	[Address(RVA = "0x161D4F4", Offset = "0x161D4F4", Length = "0x1C")]
	[Token(Token = "0x60005ED")]
	public virtual int get_Depth() { }

	[Address(RVA = "0x161E1CC", Offset = "0x161E1CC", Length = "0x20")]
	[Token(Token = "0x6000621")]
	internal virtual IDtdInfo get_DtdInfo() { }

	[Address(RVA = "0x161D604", Offset = "0x161D604", Length = "0x20")]
	[Token(Token = "0x60005F5")]
	public virtual bool get_EOF() { }

	[Address(RVA = "0x161D550", Offset = "0x161D550", Length = "0x20")]
	[Token(Token = "0x60005F0")]
	public virtual bool get_IsDefault() { }

	[Address(RVA = "0x161D530", Offset = "0x161D530", Length = "0x20")]
	[Token(Token = "0x60005EF")]
	public virtual bool get_IsEmptyElement() { }

	[Address(RVA = "0x161DD5C", Offset = "0x161DD5C", Length = "0xE8")]
	[Token(Token = "0x6000609")]
	public override int get_LineNumber() { }

	[Address(RVA = "0x161DE44", Offset = "0x161DE44", Length = "0xE8")]
	[Token(Token = "0x600060A")]
	public override int get_LinePosition() { }

	[Address(RVA = "0x161D484", Offset = "0x161D484", Length = "0x1C")]
	[Token(Token = "0x60005E9")]
	public virtual string get_LocalName() { }

	[Address(RVA = "0x161D468", Offset = "0x161D468", Length = "0x1C")]
	[Token(Token = "0x60005E8")]
	public virtual string get_Name() { }

	[Address(RVA = "0x161E134", Offset = "0x161E134", Length = "0x20")]
	[Token(Token = "0x600061B")]
	internal virtual XmlNamespaceManager get_NamespaceManager() { }

	[Address(RVA = "0x161CD3C", Offset = "0x161CD3C", Length = "0x18")]
	[Token(Token = "0x6000612")]
	internal bool get_Namespaces() { }

	[Address(RVA = "0x161D4A0", Offset = "0x161D4A0", Length = "0x1C")]
	[Token(Token = "0x60005EA")]
	public virtual string get_NamespaceURI() { }

	[Address(RVA = "0x161D624", Offset = "0x161D624", Length = "0x20")]
	[Token(Token = "0x60005F6")]
	public virtual XmlNameTable get_NameTable() { }

	[Address(RVA = "0x161D44C", Offset = "0x161D44C", Length = "0x1C")]
	[Token(Token = "0x60005E7")]
	public virtual XmlNodeType get_NodeType() { }

	[Address(RVA = "0x161D4BC", Offset = "0x161D4BC", Length = "0x1C")]
	[Token(Token = "0x60005EB")]
	public virtual string get_Prefix() { }

	[Address(RVA = "0x161D570", Offset = "0x161D570", Length = "0x20")]
	[Token(Token = "0x60005F1")]
	public virtual char get_QuoteChar() { }

	[Address(RVA = "0x161D5D0", Offset = "0x161D5D0", Length = "0x34")]
	[Token(Token = "0x60005F4")]
	public virtual ReadState get_ReadState() { }

	[Address(RVA = "0x161E0A0", Offset = "0x161E0A0", Length = "0x8")]
	[Token(Token = "0x6000611")]
	internal XmlSchemaCollection get_Schemas() { }

	[Address(RVA = "0x161D37C", Offset = "0x161D37C", Length = "0xD0")]
	[Token(Token = "0x60005E6")]
	public virtual XmlReaderSettings get_Settings() { }

	[Address(RVA = "0x161E154", Offset = "0x161E154", Length = "0x18")]
	[Token(Token = "0x600061C")]
	internal bool get_StandAlone() { }

	[Address(RVA = "0x161E184", Offset = "0x161E184", Length = "0x18")]
	[Token(Token = "0x600061E")]
	internal object get_TypedValueObject() { }

	[Address(RVA = "0x161E098", Offset = "0x161E098", Length = "0x8")]
	[Token(Token = "0x6000610")]
	internal ValidationType get_ValidationType() { }

	[Address(RVA = "0x161E124", Offset = "0x161E124", Length = "0x8")]
	[Token(Token = "0x6000619")]
	internal BaseValidator get_Validator() { }

	[Address(RVA = "0x161D4D8", Offset = "0x161D4D8", Length = "0x1C")]
	[Token(Token = "0x60005EC")]
	public virtual string get_Value() { }

	[Address(RVA = "0x161D5B0", Offset = "0x161D5B0", Length = "0x20")]
	[Token(Token = "0x60005F3")]
	public virtual string get_XmlLang() { }

	[Address(RVA = "0x161D590", Offset = "0x161D590", Length = "0x20")]
	[Token(Token = "0x60005F2")]
	public virtual XmlSpace get_XmlSpace() { }

	[Address(RVA = "0x161D684", Offset = "0x161D684", Length = "0x20")]
	[Token(Token = "0x60005F9")]
	public virtual string GetAttribute(string localName, string namespaceURI) { }

	[Address(RVA = "0x161D664", Offset = "0x161D664", Length = "0x20")]
	[Token(Token = "0x60005F8")]
	public virtual string GetAttribute(string name) { }

	[Address(RVA = "0x161D6A4", Offset = "0x161D6A4", Length = "0x20")]
	[Token(Token = "0x60005FA")]
	public virtual string GetAttribute(int i) { }

	[Address(RVA = "0x161DF30", Offset = "0x161DF30", Length = "0xA8")]
	[Token(Token = "0x600060E")]
	internal IDictionary<String, String> GetNamespacesInScope(XmlNamespaceScope scope) { }

	[Address(RVA = "0x161D0AC", Offset = "0x161D0AC", Length = "0xD4")]
	[Token(Token = "0x6000617")]
	private XmlResolver GetResolver() { }

	[Address(RVA = "0x161DD54", Offset = "0x161DD54", Length = "0x8")]
	[Token(Token = "0x6000608")]
	public override bool HasLineInfo() { }

	[Address(RVA = "0x161DBD8", Offset = "0x161DBD8", Length = "0x20")]
	[Token(Token = "0x6000602")]
	public virtual string LookupNamespace(string prefix) { }

	[Address(RVA = "0x161DFEC", Offset = "0x161DFEC", Length = "0xAC")]
	[Token(Token = "0x600060F")]
	internal string LookupPrefix(string namespaceName) { }

	[Address(RVA = "0x161DC88", Offset = "0x161DC88", Length = "0xB0")]
	[Token(Token = "0x6000606")]
	internal void MoveOffEntityReference() { }

	[Address(RVA = "0x161D6FC", Offset = "0x161D6FC", Length = "0x30")]
	[Token(Token = "0x60005FC")]
	public virtual void MoveToAttribute(int i) { }

	[Address(RVA = "0x161D6C4", Offset = "0x161D6C4", Length = "0x38")]
	[Token(Token = "0x60005FB")]
	public virtual bool MoveToAttribute(string name) { }

	[Address(RVA = "0x161D79C", Offset = "0x161D79C", Length = "0x38")]
	[Token(Token = "0x60005FF")]
	public virtual bool MoveToElement() { }

	[Address(RVA = "0x161D72C", Offset = "0x161D72C", Length = "0x38")]
	[Token(Token = "0x60005FD")]
	public virtual bool MoveToFirstAttribute() { }

	[Address(RVA = "0x161D764", Offset = "0x161D764", Length = "0x38")]
	[Token(Token = "0x60005FE")]
	public virtual bool MoveToNextAttribute() { }

	[Address(RVA = "0x161D9A8", Offset = "0x161D9A8", Length = "0x174")]
	[Token(Token = "0x6000613")]
	private void ParseDtdFromParserContext() { }

	[Address(RVA = "0x161D8BC", Offset = "0x161D8BC", Length = "0xEC")]
	[Token(Token = "0x6000618")]
	private void ProcessCoreReaderEvent() { }

	[Address(RVA = "0x161D7D4", Offset = "0x161D7D4", Length = "0xE8")]
	[Token(Token = "0x6000600")]
	public virtual bool Read() { }

	[Address(RVA = "0x161DBF8", Offset = "0x161DBF8", Length = "0x58")]
	[Token(Token = "0x6000603")]
	public virtual bool ReadAttributeValue() { }

	[Address(RVA = "0x161DD38", Offset = "0x161DD38", Length = "0x1C")]
	[Token(Token = "0x6000607")]
	public virtual string ReadString() { }

	[Address(RVA = "0x161DC58", Offset = "0x161DC58", Length = "0x30")]
	[Token(Token = "0x6000605")]
	public virtual void ResolveEntity() { }

	[Address(RVA = "0x161DB1C", Offset = "0x161DB1C", Length = "0x88")]
	[Token(Token = "0x6000615")]
	private void ResolveEntityInternally() { }

	[Address(RVA = "0x161E16C", Offset = "0x161E16C", Length = "0x18")]
	[Token(Token = "0x600061D")]
	internal void set_SchemaTypeObject(object value) { }

	[Address(RVA = "0x161E19C", Offset = "0x161E19C", Length = "0x18")]
	[Token(Token = "0x600061F")]
	internal void set_TypedValueObject(object value) { }

	[Address(RVA = "0x161E12C", Offset = "0x161E12C", Length = "0x8")]
	[Token(Token = "0x600061A")]
	internal void set_Validator(BaseValidator value) { }

	[Address(RVA = "0x161D228", Offset = "0x161D228", Length = "0x154")]
	[Token(Token = "0x6000616")]
	private void SetupValidation(ValidationType valType) { }

	[Address(RVA = "0x161DF2C", Offset = "0x161DF2C", Length = "0x4")]
	[Token(Token = "0x600060B")]
	private override IDictionary<String, String> System.Xml.IXmlNamespaceResolver.GetNamespacesInScope(XmlNamespaceScope scope) { }

	[Address(RVA = "0x161DFD8", Offset = "0x161DFD8", Length = "0x10")]
	[Token(Token = "0x600060C")]
	private override string System.Xml.IXmlNamespaceResolver.LookupNamespace(string prefix) { }

	[Address(RVA = "0x161DFE8", Offset = "0x161DFE8", Length = "0x4")]
	[Token(Token = "0x600060D")]
	private override string System.Xml.IXmlNamespaceResolver.LookupPrefix(string namespaceName) { }

	[Address(RVA = "0x161E1EC", Offset = "0x161E1EC", Length = "0x138")]
	[Token(Token = "0x6000622")]
	internal void ValidateDefaultAttributeOnUse(IDtdDefaultAttributeInfo defaultAttribute, XmlTextReaderImpl coreReader) { }

	[Address(RVA = "0x161E0A8", Offset = "0x161E0A8", Length = "0x7C")]
	[Token(Token = "0x6000614")]
	private void ValidateDtd() { }

}

