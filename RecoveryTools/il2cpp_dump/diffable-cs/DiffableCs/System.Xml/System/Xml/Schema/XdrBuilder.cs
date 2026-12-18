namespace System.Xml.Schema;

[Token(Token = "0x20001E8")]
internal sealed class XdrBuilder : SchemaBuilder
{
	[Token(Token = "0x20001EC")]
	private sealed class AttributeContent
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000A9E")]
		internal SchemaAttDef _AttDef; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000A9F")]
		internal XmlQualifiedName _Name; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000AA0")]
		internal string _Prefix; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000AA1")]
		internal bool _Required; //Field offset: 0x28
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000AA2")]
		internal uint _MinVal; //Field offset: 0x2C
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000AA3")]
		internal uint _MaxVal; //Field offset: 0x30
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000AA4")]
		internal uint _MaxLength; //Field offset: 0x34
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000AA5")]
		internal uint _MinLength; //Field offset: 0x38
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x4000AA6")]
		internal bool _EnumerationRequired; //Field offset: 0x3C
		[FieldOffset(Offset = "0x3D")]
		[Token(Token = "0x4000AA7")]
		internal bool _HasDataType; //Field offset: 0x3D
		[FieldOffset(Offset = "0x3E")]
		[Token(Token = "0x4000AA8")]
		internal bool _Global; //Field offset: 0x3E
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000AA9")]
		internal object _Default; //Field offset: 0x40

		[Address(RVA = "0x15A87DC", Offset = "0x15A87DC", Length = "0x8")]
		[Token(Token = "0x60013C0")]
		public AttributeContent() { }

	}

	[Token(Token = "0x20001E9")]
	private sealed class DeclBaseInfo
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000A7F")]
		internal XmlQualifiedName _Name; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000A80")]
		internal string _Prefix; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000A81")]
		internal XmlQualifiedName _TypeName; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000A82")]
		internal string _TypePrefix; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000A83")]
		internal object _Default; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000A84")]
		internal object _Revises; //Field offset: 0x38
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000A85")]
		internal uint _MaxOccurs; //Field offset: 0x40
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x4000A86")]
		internal uint _MinOccurs; //Field offset: 0x44
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000A87")]
		internal bool _Checking; //Field offset: 0x48
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x4000A88")]
		internal SchemaElementDecl _ElementDecl; //Field offset: 0x50
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x4000A89")]
		internal SchemaAttDef _Attdef; //Field offset: 0x58
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x4000A8A")]
		internal DeclBaseInfo _Next; //Field offset: 0x60

		[Address(RVA = "0x15ACB6C", Offset = "0x15ACB6C", Length = "0x1C")]
		[Token(Token = "0x60013BA")]
		internal DeclBaseInfo() { }

		[Address(RVA = "0x15ACFD8", Offset = "0x15ACFD8", Length = "0x7C")]
		[Token(Token = "0x60013BB")]
		internal void Reset() { }

	}

	[Token(Token = "0x20001EB")]
	private sealed class ElementContent
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000A90")]
		internal SchemaElementDecl _ElementDecl; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000A91")]
		internal int _ContentAttr; //Field offset: 0x18
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000A92")]
		internal int _OrderAttr; //Field offset: 0x1C
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000A93")]
		internal bool _MasterGroupRequired; //Field offset: 0x20
		[FieldOffset(Offset = "0x21")]
		[Token(Token = "0x4000A94")]
		internal bool _ExistTerminal; //Field offset: 0x21
		[FieldOffset(Offset = "0x22")]
		[Token(Token = "0x4000A95")]
		internal bool _AllowDataType; //Field offset: 0x22
		[FieldOffset(Offset = "0x23")]
		[Token(Token = "0x4000A96")]
		internal bool _HasDataType; //Field offset: 0x23
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000A97")]
		internal bool _HasType; //Field offset: 0x24
		[FieldOffset(Offset = "0x25")]
		[Token(Token = "0x4000A98")]
		internal bool _EnumerationRequired; //Field offset: 0x25
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000A99")]
		internal uint _MinVal; //Field offset: 0x28
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000A9A")]
		internal uint _MaxVal; //Field offset: 0x2C
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000A9B")]
		internal uint _MaxLength; //Field offset: 0x30
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000A9C")]
		internal uint _MinLength; //Field offset: 0x34
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000A9D")]
		internal Hashtable _AttDefList; //Field offset: 0x38

		[Address(RVA = "0x15A87D4", Offset = "0x15A87D4", Length = "0x8")]
		[Token(Token = "0x60013BF")]
		public ElementContent() { }

	}

	[Token(Token = "0x20001EA")]
	private sealed class GroupContent
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000A8B")]
		internal uint _MinVal; //Field offset: 0x10
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000A8C")]
		internal uint _MaxVal; //Field offset: 0x14
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000A8D")]
		internal bool _HasMaxAttr; //Field offset: 0x18
		[FieldOffset(Offset = "0x19")]
		[Token(Token = "0x4000A8E")]
		internal bool _HasMinAttr; //Field offset: 0x19
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000A8F")]
		internal int _Order; //Field offset: 0x1C

		[Address(RVA = "0x15A87E4", Offset = "0x15A87E4", Length = "0x8")]
		[Token(Token = "0x60013BE")]
		public GroupContent() { }

		[Address(RVA = "0x15A9BC0", Offset = "0x15A9BC0", Length = "0x64")]
		[Token(Token = "0x60013BD")]
		internal static GroupContent Copy(GroupContent other) { }

		[Address(RVA = "0x15AF86C", Offset = "0x15AF86C", Length = "0x28")]
		[Token(Token = "0x60013BC")]
		internal static void Copy(GroupContent from, GroupContent to) { }

	}

	[Token(Token = "0x20001F1")]
	private sealed class XdrAttributeEntry
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000AAA")]
		internal Token _Attribute; //Field offset: 0x10
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000AAB")]
		internal int _SchemaFlags; //Field offset: 0x14
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000AAC")]
		internal XmlSchemaDatatype _Datatype; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000AAD")]
		internal XdrBuildFunction _BuildFunc; //Field offset: 0x20

		[Address(RVA = "0x15AF598", Offset = "0x15AF598", Length = "0x48")]
		[Token(Token = "0x60013C9")]
		internal XdrAttributeEntry(Token a, XmlTokenizedType ttype, XdrBuildFunction build) { }

		[Address(RVA = "0x15AF5E0", Offset = "0x15AF5E0", Length = "0x4C")]
		[Token(Token = "0x60013CA")]
		internal XdrAttributeEntry(Token a, XmlTokenizedType ttype, int schemaFlags, XdrBuildFunction build) { }

	}

	[Token(Token = "0x20001EF")]
	private sealed class XdrBeginChildFunction : MulticastDelegate
	{

		[Address(RVA = "0x15AF734", Offset = "0x15AF734", Length = "0x9C")]
		[Token(Token = "0x60013C5")]
		public XdrBeginChildFunction(object object, IntPtr method) { }

		[Address(RVA = "0x15AF8BC", Offset = "0x15AF8BC", Length = "0x14")]
		[Token(Token = "0x60013C6")]
		public override void Invoke(XdrBuilder builder) { }

	}

	[Token(Token = "0x20001ED")]
	private sealed class XdrBuildFunction : MulticastDelegate
	{

		[Address(RVA = "0x15AF4F8", Offset = "0x15AF4F8", Length = "0xA0")]
		[Token(Token = "0x60013C1")]
		public XdrBuildFunction(object object, IntPtr method) { }

		[Address(RVA = "0x15AF894", Offset = "0x15AF894", Length = "0x14")]
		[Token(Token = "0x60013C2")]
		public override void Invoke(XdrBuilder builder, object obj, string prefix) { }

	}

	[Token(Token = "0x20001F0")]
	private sealed class XdrEndChildFunction : MulticastDelegate
	{

		[Address(RVA = "0x15AF7D0", Offset = "0x15AF7D0", Length = "0x9C")]
		[Token(Token = "0x60013C7")]
		public XdrEndChildFunction(object object, IntPtr method) { }

		[Address(RVA = "0x15AF8D0", Offset = "0x15AF8D0", Length = "0x14")]
		[Token(Token = "0x60013C8")]
		public override void Invoke(XdrBuilder builder) { }

	}

	[Token(Token = "0x20001F2")]
	private sealed class XdrEntry
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000AAE")]
		internal Token _Name; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000AAF")]
		internal Int32[] _NextStates; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000AB0")]
		internal XdrAttributeEntry[] _Attributes; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000AB1")]
		internal XdrInitFunction _InitFunc; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000AB2")]
		internal XdrBeginChildFunction _BeginChildFunc; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000AB3")]
		internal XdrEndChildFunction _EndChildFunc; //Field offset: 0x38
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000AB4")]
		internal bool _AllowText; //Field offset: 0x40

		[Address(RVA = "0x15AF62C", Offset = "0x15AF62C", Length = "0x68")]
		[Token(Token = "0x60013CB")]
		internal XdrEntry(Token n, Int32[] states, XdrAttributeEntry[] attributes, XdrInitFunction init, XdrBeginChildFunction begin, XdrEndChildFunction end, bool fText) { }

	}

	[Token(Token = "0x20001EE")]
	private sealed class XdrInitFunction : MulticastDelegate
	{

		[Address(RVA = "0x15AF694", Offset = "0x15AF694", Length = "0xA0")]
		[Token(Token = "0x60013C3")]
		public XdrInitFunction(object object, IntPtr method) { }

		[Address(RVA = "0x15AF8A8", Offset = "0x15AF8A8", Length = "0x14")]
		[Token(Token = "0x60013C4")]
		public override void Invoke(XdrBuilder builder, object obj) { }

	}

	[Token(Token = "0x4000A5A")]
	private static readonly Int32[] S_XDR_Root_Element; //Field offset: 0x0
	[Token(Token = "0x4000A5B")]
	private static readonly Int32[] S_XDR_Root_SubElements; //Field offset: 0x8
	[Token(Token = "0x4000A5C")]
	private static readonly Int32[] S_XDR_ElementType_SubElements; //Field offset: 0x10
	[Token(Token = "0x4000A5D")]
	private static readonly Int32[] S_XDR_AttributeType_SubElements; //Field offset: 0x18
	[Token(Token = "0x4000A5E")]
	private static readonly Int32[] S_XDR_Group_SubElements; //Field offset: 0x20
	[Token(Token = "0x4000A5F")]
	private static readonly XdrAttributeEntry[] S_XDR_Root_Attributes; //Field offset: 0x28
	[Token(Token = "0x4000A60")]
	private static readonly XdrAttributeEntry[] S_XDR_ElementType_Attributes; //Field offset: 0x30
	[Token(Token = "0x4000A61")]
	private static readonly XdrAttributeEntry[] S_XDR_AttributeType_Attributes; //Field offset: 0x38
	[Token(Token = "0x4000A62")]
	private static readonly XdrAttributeEntry[] S_XDR_Element_Attributes; //Field offset: 0x40
	[Token(Token = "0x4000A63")]
	private static readonly XdrAttributeEntry[] S_XDR_Attribute_Attributes; //Field offset: 0x48
	[Token(Token = "0x4000A64")]
	private static readonly XdrAttributeEntry[] S_XDR_Group_Attributes; //Field offset: 0x50
	[Token(Token = "0x4000A65")]
	private static readonly XdrAttributeEntry[] S_XDR_ElementDataType_Attributes; //Field offset: 0x58
	[Token(Token = "0x4000A66")]
	private static readonly XdrAttributeEntry[] S_XDR_AttributeDataType_Attributes; //Field offset: 0x60
	[Token(Token = "0x4000A67")]
	private static readonly XdrEntry[] S_SchemaEntries; //Field offset: 0x68
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000A68")]
	private SchemaInfo _SchemaInfo; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000A69")]
	private string _TargetNamespace; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000A6A")]
	private XmlReader _reader; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000A6B")]
	private PositionInfo positionInfo; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000A6C")]
	private ParticleContentValidator _contentValidator; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000A6D")]
	private XdrEntry _CurState; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000A6E")]
	private XdrEntry _NextState; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000A6F")]
	private HWStack _StateHistory; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000A70")]
	private HWStack _GroupStack; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000A71")]
	private string _XdrName; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000A72")]
	private string _XdrPrefix; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000A73")]
	private ElementContent _ElementDef; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000A74")]
	private GroupContent _GroupDef; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000A75")]
	private AttributeContent _AttributeDef; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4000A76")]
	private DeclBaseInfo _UndefinedAttributeTypes; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x4000A77")]
	private DeclBaseInfo _BaseDecl; //Field offset: 0x88
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x4000A78")]
	private XmlNameTable _NameTable; //Field offset: 0x90
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x4000A79")]
	private SchemaNames _SchemaNames; //Field offset: 0x98
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x4000A7A")]
	private XmlNamespaceManager _CurNsMgr; //Field offset: 0xA0
	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x4000A7B")]
	private string _Text; //Field offset: 0xA8
	[FieldOffset(Offset = "0xB0")]
	[Token(Token = "0x4000A7C")]
	private ValidationEventHandler validationEventHandler; //Field offset: 0xB0
	[FieldOffset(Offset = "0xB8")]
	[Token(Token = "0x4000A7D")]
	private Hashtable _UndeclaredElements; //Field offset: 0xB8
	[FieldOffset(Offset = "0xC0")]
	[Token(Token = "0x4000A7E")]
	private XmlResolver xmlResolver; //Field offset: 0xC0

	[Token(Token = "0x17000536")]
	internal XmlResolver XmlResolver
	{
		[Address(RVA = "0x15A9894", Offset = "0x15A9894", Length = "0x8")]
		[Token(Token = "0x6001367")]
		internal set { } //Length: 8
	}

	[Address(RVA = "0x15ADE24", Offset = "0x15ADE24", Length = "0x16D4")]
	[Token(Token = "0x60013B9")]
	private static XdrBuilder() { }

	[Address(RVA = "0x15A85E8", Offset = "0x15A85E8", Length = "0x1EC")]
	[Token(Token = "0x6001364")]
	internal XdrBuilder(XmlReader reader, XmlNamespaceManager curmgr, SchemaInfo sinfo, string targetNamspace, XmlNameTable nameTable, SchemaNames schemaNames, ValidationEventHandler eventhandler) { }

	[Address(RVA = "0x15AC650", Offset = "0x15AC650", Length = "0xBC")]
	[Token(Token = "0x60013A5")]
	private void AddOrder() { }

	[Address(RVA = "0x15ABD14", Offset = "0x15ABD14", Length = "0x144")]
	[Token(Token = "0x60013B2")]
	private XmlSchemaDatatype CheckDatatype(string str) { }

	[Address(RVA = "0x15AC2F0", Offset = "0x15AC2F0", Length = "0xF0")]
	[Token(Token = "0x60013B3")]
	private void CheckDefaultAttValue(SchemaAttDef attDef) { }

	[Address(RVA = "0x15AB720", Offset = "0x15AB720", Length = "0x94")]
	[Token(Token = "0x60013AC")]
	private static void CompareMinMaxLength(uint cMin, uint cMax, XdrBuilder builder) { }

	[Address(RVA = "0x15A9AB4", Offset = "0x15A9AB4", Length = "0x3C")]
	[Token(Token = "0x600136E")]
	internal virtual void EndChildren() { }

	[Address(RVA = "0x15AA65C", Offset = "0x15AA65C", Length = "0x188")]
	[Token(Token = "0x60013B0")]
	private int GetContent(XmlQualifiedName qname) { }

	[Address(RVA = "0x15AA884", Offset = "0x15AA884", Length = "0xD8")]
	[Token(Token = "0x60013B1")]
	private bool GetModel(XmlQualifiedName qname) { }

	[Address(RVA = "0x15A8AD8", Offset = "0x15A8AD8", Length = "0x198")]
	[Token(Token = "0x60013A1")]
	private bool GetNextState(XmlQualifiedName qname) { }

	[Address(RVA = "0x15AAA08", Offset = "0x15AAA08", Length = "0x124")]
	[Token(Token = "0x60013A4")]
	private int GetOrder(XmlQualifiedName qname) { }

	[Address(RVA = "0x15ACAC4", Offset = "0x15ACAC4", Length = "0x30")]
	[Token(Token = "0x60013A9")]
	private static void HandleMinMax(ParticleContentValidator pContent, uint cMin, uint cMax) { }

	[Address(RVA = "0x15A99B0", Offset = "0x15A99B0", Length = "0x8")]
	[Token(Token = "0x600136A")]
	internal virtual bool IsContentParsed() { }

	[Address(RVA = "0x15A91F8", Offset = "0x15A91F8", Length = "0xC")]
	[Token(Token = "0x60013B4")]
	private bool IsGlobal(int flags) { }

	[Address(RVA = "0x15A975C", Offset = "0x15A975C", Length = "0x138")]
	[Token(Token = "0x60013A3")]
	private bool IsSkipableAttribute(XmlQualifiedName qname) { }

	[Address(RVA = "0x15A8CB8", Offset = "0x15A8CB8", Length = "0xC0")]
	[Token(Token = "0x60013A2")]
	private bool IsSkipableElement(XmlQualifiedName qname) { }

	[Address(RVA = "0x15A9204", Offset = "0x15A9204", Length = "0xB8")]
	[Token(Token = "0x6001369")]
	internal static bool IsXdrSchema(string uri) { }

	[Address(RVA = "0x15ABB34", Offset = "0x15ABB34", Length = "0x110")]
	[Token(Token = "0x60013A6")]
	private static bool IsYes(object obj, XdrBuilder builder) { }

	[Address(RVA = "0x15A92BC", Offset = "0x15A92BC", Length = "0x4A0")]
	[Token(Token = "0x6001368")]
	private bool LoadSchema(string uri) { }

	[Address(RVA = "0x15AADF4", Offset = "0x15AADF4", Length = "0x138")]
	[Token(Token = "0x60013AA")]
	private static void ParseDtMaxLength(ref uint cVal, object obj, XdrBuilder builder) { }

	[Address(RVA = "0x15AAF9C", Offset = "0x15AAF9C", Length = "0x138")]
	[Token(Token = "0x60013AB")]
	private static void ParseDtMinLength(ref uint cVal, object obj, XdrBuilder builder) { }

	[Address(RVA = "0x15AD78C", Offset = "0x15AD78C", Length = "0x38")]
	[Token(Token = "0x60013AD")]
	private static bool ParseInteger(string str, ref uint n) { }

	[Address(RVA = "0x15AC8E4", Offset = "0x15AC8E4", Length = "0x128")]
	[Token(Token = "0x60013A8")]
	private static uint ParseMaxOccurs(object obj, XdrBuilder builder) { }

	[Address(RVA = "0x15AC780", Offset = "0x15AC780", Length = "0xF0")]
	[Token(Token = "0x60013A7")]
	private static uint ParseMinOccurs(object obj, XdrBuilder builder) { }

	[Address(RVA = "0x15A9AF0", Offset = "0x15A9AF0", Length = "0x80")]
	[Token(Token = "0x6001370")]
	private void Pop() { }

	[Address(RVA = "0x15A9C24", Offset = "0x15A9C24", Length = "0x80")]
	[Token(Token = "0x6001372")]
	private void PopGroupInfo() { }

	[Address(RVA = "0x15A8E5C", Offset = "0x15A8E5C", Length = "0x39C")]
	[Token(Token = "0x6001366")]
	internal virtual void ProcessAttribute(string prefix, string name, string ns, string value) { }

	[Address(RVA = "0x15A9A10", Offset = "0x15A9A10", Length = "0x74")]
	[Token(Token = "0x600136C")]
	internal virtual void ProcessCData(string value) { }

	[Address(RVA = "0x15A87EC", Offset = "0x15A87EC", Length = "0x130")]
	[Token(Token = "0x6001365")]
	internal virtual bool ProcessElement(string prefix, string name, string ns) { }

	[Address(RVA = "0x15A99B8", Offset = "0x15A99B8", Length = "0x58")]
	[Token(Token = "0x600136B")]
	internal virtual void ProcessMarkup(XmlNode[] markup) { }

	[Address(RVA = "0x15A8C70", Offset = "0x15A8C70", Length = "0x48")]
	[Token(Token = "0x600136F")]
	private void Push() { }

	[Address(RVA = "0x15A9B70", Offset = "0x15A9B70", Length = "0x50")]
	[Token(Token = "0x6001371")]
	private void PushGroupInfo() { }

	[Address(RVA = "0x15ADC8C", Offset = "0x15ADC8C", Length = "0xC8")]
	[Token(Token = "0x60013B8")]
	private void SendValidationEvent(XmlSchemaException e, XmlSeverityType severity) { }

	[Address(RVA = "0x15A989C", Offset = "0x15A989C", Length = "0x114")]
	[Token(Token = "0x60013B5")]
	private void SendValidationEvent(string code, String[] args, XmlSeverityType severity) { }

	[Address(RVA = "0x15AAC38", Offset = "0x15AAC38", Length = "0x18")]
	[Token(Token = "0x60013B6")]
	private void SendValidationEvent(string code) { }

	[Address(RVA = "0x15A8D78", Offset = "0x15A8D78", Length = "0xE4")]
	[Token(Token = "0x60013B7")]
	private void SendValidationEvent(string code, string msg) { }

	[Address(RVA = "0x15A9894", Offset = "0x15A9894", Length = "0x8")]
	[Token(Token = "0x6001367")]
	internal void set_XmlResolver(XmlResolver value) { }

	[Address(RVA = "0x15AC3E0", Offset = "0x15AC3E0", Length = "0x4C")]
	[Token(Token = "0x60013AF")]
	private void SetAttributePresence(SchemaAttDef pAttdef, bool fRequired) { }

	[Address(RVA = "0x15A9A84", Offset = "0x15A9A84", Length = "0x30")]
	[Token(Token = "0x600136D")]
	internal virtual void StartChildren() { }

	[Address(RVA = "0x15ACCF4", Offset = "0x15ACCF4", Length = "0x2C8")]
	[Token(Token = "0x6001396")]
	private static void XDR_BeginAttribute(XdrBuilder builder) { }

	[Address(RVA = "0x15AC014", Offset = "0x15AC014", Length = "0x8C")]
	[Token(Token = "0x600138B")]
	private static void XDR_BeginAttributeType(XdrBuilder builder) { }

	[Address(RVA = "0x15AB0D4", Offset = "0x15AB0D4", Length = "0x2F4")]
	[Token(Token = "0x6001381")]
	private static void XDR_BeginElementType(XdrBuilder builder) { }

	[Address(RVA = "0x15A9D3C", Offset = "0x15A9D3C", Length = "0xD8")]
	[Token(Token = "0x6001376")]
	private static void XDR_BeginRoot(XdrBuilder builder) { }

	[Address(RVA = "0x15ACCD4", Offset = "0x15ACCD4", Length = "0x20")]
	[Token(Token = "0x6001395")]
	private static void XDR_BuildAttribute_Default(XdrBuilder builder, object obj, string prefix) { }

	[Address(RVA = "0x15ACC50", Offset = "0x15ACC50", Length = "0x84")]
	[Token(Token = "0x6001394")]
	private static void XDR_BuildAttribute_Required(XdrBuilder builder, object obj, string prefix) { }

	[Address(RVA = "0x15ACB88", Offset = "0x15ACB88", Length = "0xC8")]
	[Token(Token = "0x6001393")]
	private static void XDR_BuildAttribute_Type(XdrBuilder builder, object obj, string prefix) { }

	[Address(RVA = "0x15ABC44", Offset = "0x15ABC44", Length = "0x20")]
	[Token(Token = "0x6001386")]
	private static void XDR_BuildAttributeType_Default(XdrBuilder builder, object obj, string prefix) { }

	[Address(RVA = "0x15ABF34", Offset = "0x15ABF34", Length = "0x70")]
	[Token(Token = "0x6001389")]
	private static void XDR_BuildAttributeType_DtMaxLength(XdrBuilder builder, object obj, string prefix) { }

	[Address(RVA = "0x15ABFA4", Offset = "0x15ABFA4", Length = "0x70")]
	[Token(Token = "0x600138A")]
	private static void XDR_BuildAttributeType_DtMinLength(XdrBuilder builder, object obj, string prefix) { }

	[Address(RVA = "0x15ABC64", Offset = "0x15ABC64", Length = "0xB0")]
	[Token(Token = "0x6001387")]
	private static void XDR_BuildAttributeType_DtType(XdrBuilder builder, object obj, string prefix) { }

	[Address(RVA = "0x15ABE58", Offset = "0x15ABE58", Length = "0xDC")]
	[Token(Token = "0x6001388")]
	private static void XDR_BuildAttributeType_DtValues(XdrBuilder builder, object obj, string prefix) { }

	[Address(RVA = "0x15AB898", Offset = "0x15AB898", Length = "0x224")]
	[Token(Token = "0x6001384")]
	private static void XDR_BuildAttributeType_Name(XdrBuilder builder, object obj, string prefix) { }

	[Address(RVA = "0x15ABABC", Offset = "0x15ABABC", Length = "0x78")]
	[Token(Token = "0x6001385")]
	private static void XDR_BuildAttributeType_Required(XdrBuilder builder, object obj, string prefix) { }

	[Address(RVA = "0x15AC870", Offset = "0x15AC870", Length = "0x74")]
	[Token(Token = "0x6001390")]
	private static void XDR_BuildElement_MaxOccurs(XdrBuilder builder, object obj, string prefix) { }

	[Address(RVA = "0x15AC70C", Offset = "0x15AC70C", Length = "0x74")]
	[Token(Token = "0x600138F")]
	private static void XDR_BuildElement_MinOccurs(XdrBuilder builder, object obj, string prefix) { }

	[Address(RVA = "0x15AC4CC", Offset = "0x15AC4CC", Length = "0x184")]
	[Token(Token = "0x600138E")]
	private static void XDR_BuildElement_Type(XdrBuilder builder, object obj, string prefix) { }

	[Address(RVA = "0x15AA5C0", Offset = "0x15AA5C0", Length = "0x9C")]
	[Token(Token = "0x600137A")]
	private static void XDR_BuildElementType_Content(XdrBuilder builder, object obj, string prefix) { }

	[Address(RVA = "0x15AAD84", Offset = "0x15AAD84", Length = "0x70")]
	[Token(Token = "0x600137F")]
	private static void XDR_BuildElementType_DtMaxLength(XdrBuilder builder, object obj, string prefix) { }

	[Address(RVA = "0x15AAF2C", Offset = "0x15AAF2C", Length = "0x70")]
	[Token(Token = "0x6001380")]
	private static void XDR_BuildElementType_DtMinLength(XdrBuilder builder, object obj, string prefix) { }

	[Address(RVA = "0x15AAB2C", Offset = "0x15AAB2C", Length = "0x10C")]
	[Token(Token = "0x600137D")]
	private static void XDR_BuildElementType_DtType(XdrBuilder builder, object obj, string prefix) { }

	[Address(RVA = "0x15AACA8", Offset = "0x15AACA8", Length = "0xDC")]
	[Token(Token = "0x600137E")]
	private static void XDR_BuildElementType_DtValues(XdrBuilder builder, object obj, string prefix) { }

	[Address(RVA = "0x15AA7E4", Offset = "0x15AA7E4", Length = "0xA0")]
	[Token(Token = "0x600137B")]
	private static void XDR_BuildElementType_Model(XdrBuilder builder, object obj, string prefix) { }

	[Address(RVA = "0x15AA424", Offset = "0x15AA424", Length = "0x19C")]
	[Token(Token = "0x6001379")]
	private static void XDR_BuildElementType_Name(XdrBuilder builder, object obj, string prefix) { }

	[Address(RVA = "0x15AA95C", Offset = "0x15AA95C", Length = "0xAC")]
	[Token(Token = "0x600137C")]
	private static void XDR_BuildElementType_Order(XdrBuilder builder, object obj, string prefix) { }

	[Address(RVA = "0x15AD2A4", Offset = "0x15AD2A4", Length = "0x84")]
	[Token(Token = "0x600139B")]
	private static void XDR_BuildGroup_MaxOccurs(XdrBuilder builder, object obj, string prefix) { }

	[Address(RVA = "0x15AD220", Offset = "0x15AD220", Length = "0x84")]
	[Token(Token = "0x600139A")]
	private static void XDR_BuildGroup_MinOccurs(XdrBuilder builder, object obj, string prefix) { }

	[Address(RVA = "0x15AD120", Offset = "0x15AD120", Length = "0x100")]
	[Token(Token = "0x6001399")]
	private static void XDR_BuildGroup_Order(XdrBuilder builder, object obj, string prefix) { }

	[Address(RVA = "0x15A9D38", Offset = "0x15A9D38", Length = "0x4")]
	[Token(Token = "0x6001375")]
	private static void XDR_BuildRoot_ID(XdrBuilder builder, object obj, string prefix) { }

	[Address(RVA = "0x15A9CE4", Offset = "0x15A9CE4", Length = "0x54")]
	[Token(Token = "0x6001374")]
	private static void XDR_BuildRoot_Name(XdrBuilder builder, object obj, string prefix) { }

	[Address(RVA = "0x15AA28C", Offset = "0x15AA28C", Length = "0xA0")]
	[Token(Token = "0x60013AE")]
	private void XDR_CheckAttributeDefault(DeclBaseInfo decl, SchemaAttDef pAttdef) { }

	[Address(RVA = "0x15ACFBC", Offset = "0x15ACFBC", Length = "0x1C")]
	[Token(Token = "0x6001397")]
	private static void XDR_EndAttribute(XdrBuilder builder) { }

	[Address(RVA = "0x15AD698", Offset = "0x15AD698", Length = "0xF4")]
	[Token(Token = "0x60013A0")]
	private static void XDR_EndAttributeDtType(XdrBuilder builder) { }

	[Address(RVA = "0x15AC0A0", Offset = "0x15AC0A0", Length = "0x1F8")]
	[Token(Token = "0x600138C")]
	private static void XDR_EndAttributeType(XdrBuilder builder) { }

	[Address(RVA = "0x15ACA0C", Offset = "0x15ACA0C", Length = "0xB8")]
	[Token(Token = "0x6001391")]
	private static void XDR_EndElement(XdrBuilder builder) { }

	[Address(RVA = "0x15AD544", Offset = "0x15AD544", Length = "0xD4")]
	[Token(Token = "0x600139E")]
	private static void XDR_EndElementDtType(XdrBuilder builder) { }

	[Address(RVA = "0x15AB3C8", Offset = "0x15AB3C8", Length = "0x358")]
	[Token(Token = "0x6001382")]
	private static void XDR_EndElementType(XdrBuilder builder) { }

	[Address(RVA = "0x15AD328", Offset = "0x15AD328", Length = "0x158")]
	[Token(Token = "0x600139C")]
	private static void XDR_EndGroup(XdrBuilder builder) { }

	[Address(RVA = "0x15A9E14", Offset = "0x15A9E14", Length = "0x478")]
	[Token(Token = "0x6001377")]
	private static void XDR_EndRoot(XdrBuilder builder) { }

	[Address(RVA = "0x15ACAF4", Offset = "0x15ACAF4", Length = "0x78")]
	[Token(Token = "0x6001392")]
	private static void XDR_InitAttribute(XdrBuilder builder, object obj) { }

	[Address(RVA = "0x15AD618", Offset = "0x15AD618", Length = "0x80")]
	[Token(Token = "0x600139F")]
	private static void XDR_InitAttributeDtType(XdrBuilder builder, object obj) { }

	[Address(RVA = "0x15AB7B4", Offset = "0x15AB7B4", Length = "0xE4")]
	[Token(Token = "0x6001383")]
	private static void XDR_InitAttributeType(XdrBuilder builder, object obj) { }

	[Address(RVA = "0x15AC42C", Offset = "0x15AC42C", Length = "0xA0")]
	[Token(Token = "0x600138D")]
	private static void XDR_InitElement(XdrBuilder builder, object obj) { }

	[Address(RVA = "0x15AD480", Offset = "0x15AD480", Length = "0xC4")]
	[Token(Token = "0x600139D")]
	private static void XDR_InitElementDtType(XdrBuilder builder, object obj) { }

	[Address(RVA = "0x15AA32C", Offset = "0x15AA32C", Length = "0xF8")]
	[Token(Token = "0x6001378")]
	private static void XDR_InitElementType(XdrBuilder builder, object obj) { }

	[Address(RVA = "0x15AD054", Offset = "0x15AD054", Length = "0xCC")]
	[Token(Token = "0x6001398")]
	private static void XDR_InitGroup(XdrBuilder builder, object obj) { }

	[Address(RVA = "0x15A9CA4", Offset = "0x15A9CA4", Length = "0x40")]
	[Token(Token = "0x6001373")]
	private static void XDR_InitRoot(XdrBuilder builder, object obj) { }

}

