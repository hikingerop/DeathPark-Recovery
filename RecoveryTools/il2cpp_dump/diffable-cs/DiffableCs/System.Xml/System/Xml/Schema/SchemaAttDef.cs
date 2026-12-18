namespace System.Xml.Schema;

[Token(Token = "0x20001D2")]
internal sealed class SchemaAttDef : SchemaDeclBase, IDtdDefaultAttributeInfo, IDtdAttributeInfo
{
	[Token(Token = "0x20001D3")]
	public enum Reserve
	{
		None = 0,
		XmlSpace = 1,
		XmlLang = 2,
	}

	[Token(Token = "0x40008C5")]
	public static readonly SchemaAttDef Empty; //Field offset: 0x0
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x40008BD")]
	private string defExpanded; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x40008BE")]
	private int lineNum; //Field offset: 0x68
	[FieldOffset(Offset = "0x6C")]
	[Token(Token = "0x40008BF")]
	private int linePos; //Field offset: 0x6C
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x40008C0")]
	private int valueLineNum; //Field offset: 0x70
	[FieldOffset(Offset = "0x74")]
	[Token(Token = "0x40008C1")]
	private int valueLinePos; //Field offset: 0x74
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x40008C2")]
	private Reserve reserved; //Field offset: 0x78
	[FieldOffset(Offset = "0x7C")]
	[Token(Token = "0x40008C3")]
	private bool defaultValueChecked; //Field offset: 0x7C
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x40008C4")]
	private XmlSchemaAttribute schemaAttribute; //Field offset: 0x80

	[Token(Token = "0x170004EB")]
	internal bool DefaultValueChecked
	{
		[Address(RVA = "0x1574BF8", Offset = "0x1574BF8", Length = "0x8")]
		[Token(Token = "0x600120E")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x170004E8")]
	internal string DefaultValueExpanded
	{
		[Address(RVA = "0x1574B44", Offset = "0x1574B44", Length = "0x24")]
		[Token(Token = "0x6001208")]
		internal get { } //Length: 36
		[Address(RVA = "0x1574BC0", Offset = "0x1574BC0", Length = "0x8")]
		[Token(Token = "0x6001209")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x170004E5")]
	internal int LineNumber
	{
		[Address(RVA = "0x1574B90", Offset = "0x1574B90", Length = "0x8")]
		[Token(Token = "0x6001202")]
		internal get { } //Length: 8
		[Address(RVA = "0x1574B98", Offset = "0x1574B98", Length = "0x8")]
		[Token(Token = "0x6001203")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x170004E4")]
	internal int LinePosition
	{
		[Address(RVA = "0x1574B80", Offset = "0x1574B80", Length = "0x8")]
		[Token(Token = "0x6001200")]
		internal get { } //Length: 8
		[Address(RVA = "0x1574B88", Offset = "0x1574B88", Length = "0x8")]
		[Token(Token = "0x6001201")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x170004EA")]
	internal Reserve Reserved
	{
		[Address(RVA = "0x1574BE8", Offset = "0x1574BE8", Length = "0x8")]
		[Token(Token = "0x600120C")]
		internal get { } //Length: 8
		[Address(RVA = "0x1574BF0", Offset = "0x1574BF0", Length = "0x8")]
		[Token(Token = "0x600120D")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x170004EC")]
	internal XmlSchemaAttribute SchemaAttribute
	{
		[Address(RVA = "0x1574C00", Offset = "0x1574C00", Length = "0x8")]
		[Token(Token = "0x600120F")]
		internal get { } //Length: 8
		[Address(RVA = "0x1574C08", Offset = "0x1574C08", Length = "0x8")]
		[Token(Token = "0x6001210")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x170004DE")]
	private override bool System.Xml.IDtdAttributeInfo.IsDeclaredInExternal
	{
		[Address(RVA = "0x1574B08", Offset = "0x1574B08", Length = "0x8")]
		[Token(Token = "0x60011FA")]
		private get { } //Length: 8
	}

	[Token(Token = "0x170004DD")]
	private override bool System.Xml.IDtdAttributeInfo.IsNonCDataType
	{
		[Address(RVA = "0x1574AC0", Offset = "0x1574AC0", Length = "0x2C")]
		[Token(Token = "0x60011F9")]
		private get { } //Length: 44
	}

	[Token(Token = "0x170004DF")]
	private override bool System.Xml.IDtdAttributeInfo.IsXmlAttribute
	{
		[Address(RVA = "0x1574B10", Offset = "0x1574B10", Length = "0x10")]
		[Token(Token = "0x60011FB")]
		private get { } //Length: 16
	}

	[Token(Token = "0x170004DB")]
	private override int System.Xml.IDtdAttributeInfo.LineNumber
	{
		[Address(RVA = "0x1574AB0", Offset = "0x1574AB0", Length = "0x8")]
		[Token(Token = "0x60011F7")]
		private get { } //Length: 8
	}

	[Token(Token = "0x170004DC")]
	private override int System.Xml.IDtdAttributeInfo.LinePosition
	{
		[Address(RVA = "0x1574AB8", Offset = "0x1574AB8", Length = "0x8")]
		[Token(Token = "0x60011F8")]
		private get { } //Length: 8
	}

	[Token(Token = "0x170004DA")]
	private override string System.Xml.IDtdAttributeInfo.LocalName
	{
		[Address(RVA = "0x1574A98", Offset = "0x1574A98", Length = "0x18")]
		[Token(Token = "0x60011F6")]
		private get { } //Length: 24
	}

	[Token(Token = "0x170004D9")]
	private override string System.Xml.IDtdAttributeInfo.Prefix
	{
		[Address(RVA = "0x1574A90", Offset = "0x1574A90", Length = "0x8")]
		[Token(Token = "0x60011F5")]
		private get { } //Length: 8
	}

	[Token(Token = "0x170004E0")]
	private override string System.Xml.IDtdDefaultAttributeInfo.DefaultValueExpanded
	{
		[Address(RVA = "0x1574B20", Offset = "0x1574B20", Length = "0x24")]
		[Token(Token = "0x60011FC")]
		private get { } //Length: 36
	}

	[Token(Token = "0x170004E1")]
	private override object System.Xml.IDtdDefaultAttributeInfo.DefaultValueTyped
	{
		[Address(RVA = "0x1574B68", Offset = "0x1574B68", Length = "0x8")]
		[Token(Token = "0x60011FD")]
		private get { } //Length: 8
	}

	[Token(Token = "0x170004E2")]
	private override int System.Xml.IDtdDefaultAttributeInfo.ValueLineNumber
	{
		[Address(RVA = "0x1574B70", Offset = "0x1574B70", Length = "0x8")]
		[Token(Token = "0x60011FE")]
		private get { } //Length: 8
	}

	[Token(Token = "0x170004E3")]
	private override int System.Xml.IDtdDefaultAttributeInfo.ValueLinePosition
	{
		[Address(RVA = "0x1574B78", Offset = "0x1574B78", Length = "0x8")]
		[Token(Token = "0x60011FF")]
		private get { } //Length: 8
	}

	[Token(Token = "0x170004E9")]
	internal XmlTokenizedType TokenizedType
	{
		[Address(RVA = "0x1574AEC", Offset = "0x1574AEC", Length = "0x1C")]
		[Token(Token = "0x600120A")]
		internal get { } //Length: 28
		[Address(RVA = "0x1574BC8", Offset = "0x1574BC8", Length = "0x20")]
		[Token(Token = "0x600120B")]
		internal set { } //Length: 32
	}

	[Token(Token = "0x170004E7")]
	internal int ValueLineNumber
	{
		[Address(RVA = "0x1574BB0", Offset = "0x1574BB0", Length = "0x8")]
		[Token(Token = "0x6001206")]
		internal get { } //Length: 8
		[Address(RVA = "0x1574BB8", Offset = "0x1574BB8", Length = "0x8")]
		[Token(Token = "0x6001207")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x170004E6")]
	internal int ValueLinePosition
	{
		[Address(RVA = "0x1574BA0", Offset = "0x1574BA0", Length = "0x8")]
		[Token(Token = "0x6001204")]
		internal get { } //Length: 8
		[Address(RVA = "0x1574BA8", Offset = "0x1574BA8", Length = "0x8")]
		[Token(Token = "0x6001205")]
		internal set { } //Length: 8
	}

	[Address(RVA = "0x1574EE8", Offset = "0x1574EE8", Length = "0x5C")]
	[Token(Token = "0x6001213")]
	private static SchemaAttDef() { }

	[Address(RVA = "0x1574A88", Offset = "0x1574A88", Length = "0x8")]
	[Token(Token = "0x60011F4")]
	private SchemaAttDef() { }

	[Address(RVA = "0x1574A74", Offset = "0x1574A74", Length = "0x8")]
	[Token(Token = "0x60011F2")]
	public SchemaAttDef(XmlQualifiedName name, string prefix) { }

	[Address(RVA = "0x1574A7C", Offset = "0x1574A7C", Length = "0xC")]
	[Token(Token = "0x60011F3")]
	public SchemaAttDef(XmlQualifiedName name) { }

	[Address(RVA = "0x1574C10", Offset = "0x1574C10", Length = "0x274")]
	[Token(Token = "0x6001211")]
	internal void CheckXmlSpace(IValidationEventHandling validationEventHandling) { }

	[Address(RVA = "0x1574E84", Offset = "0x1574E84", Length = "0x64")]
	[Token(Token = "0x6001212")]
	internal SchemaAttDef Clone() { }

	[Address(RVA = "0x1574BF8", Offset = "0x1574BF8", Length = "0x8")]
	[Token(Token = "0x600120E")]
	internal bool get_DefaultValueChecked() { }

	[Address(RVA = "0x1574B44", Offset = "0x1574B44", Length = "0x24")]
	[Token(Token = "0x6001208")]
	internal string get_DefaultValueExpanded() { }

	[Address(RVA = "0x1574B90", Offset = "0x1574B90", Length = "0x8")]
	[Token(Token = "0x6001202")]
	internal int get_LineNumber() { }

	[Address(RVA = "0x1574B80", Offset = "0x1574B80", Length = "0x8")]
	[Token(Token = "0x6001200")]
	internal int get_LinePosition() { }

	[Address(RVA = "0x1574BE8", Offset = "0x1574BE8", Length = "0x8")]
	[Token(Token = "0x600120C")]
	internal Reserve get_Reserved() { }

	[Address(RVA = "0x1574C00", Offset = "0x1574C00", Length = "0x8")]
	[Token(Token = "0x600120F")]
	internal XmlSchemaAttribute get_SchemaAttribute() { }

	[Address(RVA = "0x1574AEC", Offset = "0x1574AEC", Length = "0x1C")]
	[Token(Token = "0x600120A")]
	internal XmlTokenizedType get_TokenizedType() { }

	[Address(RVA = "0x1574BB0", Offset = "0x1574BB0", Length = "0x8")]
	[Token(Token = "0x6001206")]
	internal int get_ValueLineNumber() { }

	[Address(RVA = "0x1574BA0", Offset = "0x1574BA0", Length = "0x8")]
	[Token(Token = "0x6001204")]
	internal int get_ValueLinePosition() { }

	[Address(RVA = "0x1574BC0", Offset = "0x1574BC0", Length = "0x8")]
	[Token(Token = "0x6001209")]
	internal void set_DefaultValueExpanded(string value) { }

	[Address(RVA = "0x1574B98", Offset = "0x1574B98", Length = "0x8")]
	[Token(Token = "0x6001203")]
	internal void set_LineNumber(int value) { }

	[Address(RVA = "0x1574B88", Offset = "0x1574B88", Length = "0x8")]
	[Token(Token = "0x6001201")]
	internal void set_LinePosition(int value) { }

	[Address(RVA = "0x1574BF0", Offset = "0x1574BF0", Length = "0x8")]
	[Token(Token = "0x600120D")]
	internal void set_Reserved(Reserve value) { }

	[Address(RVA = "0x1574C08", Offset = "0x1574C08", Length = "0x8")]
	[Token(Token = "0x6001210")]
	internal void set_SchemaAttribute(XmlSchemaAttribute value) { }

	[Address(RVA = "0x1574BC8", Offset = "0x1574BC8", Length = "0x20")]
	[Token(Token = "0x600120B")]
	internal void set_TokenizedType(XmlTokenizedType value) { }

	[Address(RVA = "0x1574BB8", Offset = "0x1574BB8", Length = "0x8")]
	[Token(Token = "0x6001207")]
	internal void set_ValueLineNumber(int value) { }

	[Address(RVA = "0x1574BA8", Offset = "0x1574BA8", Length = "0x8")]
	[Token(Token = "0x6001205")]
	internal void set_ValueLinePosition(int value) { }

	[Address(RVA = "0x1574B08", Offset = "0x1574B08", Length = "0x8")]
	[Token(Token = "0x60011FA")]
	private override bool System.Xml.IDtdAttributeInfo.get_IsDeclaredInExternal() { }

	[Address(RVA = "0x1574AC0", Offset = "0x1574AC0", Length = "0x2C")]
	[Token(Token = "0x60011F9")]
	private override bool System.Xml.IDtdAttributeInfo.get_IsNonCDataType() { }

	[Address(RVA = "0x1574B10", Offset = "0x1574B10", Length = "0x10")]
	[Token(Token = "0x60011FB")]
	private override bool System.Xml.IDtdAttributeInfo.get_IsXmlAttribute() { }

	[Address(RVA = "0x1574AB0", Offset = "0x1574AB0", Length = "0x8")]
	[Token(Token = "0x60011F7")]
	private override int System.Xml.IDtdAttributeInfo.get_LineNumber() { }

	[Address(RVA = "0x1574AB8", Offset = "0x1574AB8", Length = "0x8")]
	[Token(Token = "0x60011F8")]
	private override int System.Xml.IDtdAttributeInfo.get_LinePosition() { }

	[Address(RVA = "0x1574A98", Offset = "0x1574A98", Length = "0x18")]
	[Token(Token = "0x60011F6")]
	private override string System.Xml.IDtdAttributeInfo.get_LocalName() { }

	[Address(RVA = "0x1574A90", Offset = "0x1574A90", Length = "0x8")]
	[Token(Token = "0x60011F5")]
	private override string System.Xml.IDtdAttributeInfo.get_Prefix() { }

	[Address(RVA = "0x1574B20", Offset = "0x1574B20", Length = "0x24")]
	[Token(Token = "0x60011FC")]
	private override string System.Xml.IDtdDefaultAttributeInfo.get_DefaultValueExpanded() { }

	[Address(RVA = "0x1574B68", Offset = "0x1574B68", Length = "0x8")]
	[Token(Token = "0x60011FD")]
	private override object System.Xml.IDtdDefaultAttributeInfo.get_DefaultValueTyped() { }

	[Address(RVA = "0x1574B70", Offset = "0x1574B70", Length = "0x8")]
	[Token(Token = "0x60011FE")]
	private override int System.Xml.IDtdDefaultAttributeInfo.get_ValueLineNumber() { }

	[Address(RVA = "0x1574B78", Offset = "0x1574B78", Length = "0x8")]
	[Token(Token = "0x60011FF")]
	private override int System.Xml.IDtdDefaultAttributeInfo.get_ValueLinePosition() { }

}

