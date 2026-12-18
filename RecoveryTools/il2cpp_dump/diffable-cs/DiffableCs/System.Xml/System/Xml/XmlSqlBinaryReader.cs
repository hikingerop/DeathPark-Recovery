namespace System.Xml;

[Token(Token = "0x2000011")]
internal sealed class XmlSqlBinaryReader : XmlReader, IXmlNamespaceResolver
{
	[Token(Token = "0x2000015")]
	private struct AttrInfo
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000B8")]
		public QName name; //Field offset: 0x0
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40000B9")]
		public string val; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40000BA")]
		public int contentPos; //Field offset: 0x20
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x40000BB")]
		public int hashCode; //Field offset: 0x24
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40000BC")]
		public int prevHash; //Field offset: 0x28

		[Address(RVA = "0x153B7D8", Offset = "0x153B7D8", Length = "0x14")]
		[Token(Token = "0x60000D4")]
		public void AdjustPosition(int adj) { }

		[Address(RVA = "0x153D018", Offset = "0x153D018", Length = "0x14")]
		[Token(Token = "0x60000D0")]
		public void GetLocalnameAndNamespaceUri(out string localname, out string namespaceUri) { }

		[Address(RVA = "0x153D0A0", Offset = "0x153D0A0", Length = "0x28")]
		[Token(Token = "0x60000D1")]
		public int GetLocalnameAndNamespaceUriAndHash(SecureStringHasher hasher, out string localname, out string namespaceUri) { }

		[Address(RVA = "0x153D0C8", Offset = "0x153D0C8", Length = "0x20")]
		[Token(Token = "0x60000D3")]
		public bool MatchHashNS(int hash, string localname, string namespaceUri) { }

		[Address(RVA = "0x153D02C", Offset = "0x153D02C", Length = "0x4")]
		[Token(Token = "0x60000D2")]
		public bool MatchNS(string localname, string namespaceUri) { }

		[Address(RVA = "0x153C528", Offset = "0x153C528", Length = "0x1C")]
		[Token(Token = "0x60000CE")]
		public void Set(QName n, string v) { }

		[Address(RVA = "0x153C9E8", Offset = "0x153C9E8", Length = "0x1C")]
		[Token(Token = "0x60000CF")]
		public void Set(QName n, int pos) { }

	}

	[Token(Token = "0x2000014")]
	private struct ElemInfo
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000B3")]
		public QName name; //Field offset: 0x0
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40000B4")]
		public string xmlLang; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40000B5")]
		public XmlSpace xmlSpace; //Field offset: 0x20
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x40000B6")]
		public bool xmlspacePreserve; //Field offset: 0x24
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40000B7")]
		public NamespaceDecl nsdecls; //Field offset: 0x28

		[Address(RVA = "0x153D1E0", Offset = "0x153D1E0", Length = "0x10")]
		[Token(Token = "0x60000CD")]
		public NamespaceDecl Clear() { }

		[Address(RVA = "0x153DE90", Offset = "0x153DE90", Length = "0x1C")]
		[Token(Token = "0x60000CC")]
		public void Set(QName name, bool xmlspacePreserve) { }

	}

	[Token(Token = "0x2000016")]
	private class NamespaceDecl
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40000BD")]
		public string prefix; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40000BE")]
		public string uri; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40000BF")]
		public NamespaceDecl scopeLink; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40000C0")]
		public NamespaceDecl prevLink; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40000C1")]
		public int scope; //Field offset: 0x30
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x40000C2")]
		public bool implied; //Field offset: 0x34

		[Address(RVA = "0x153AEE8", Offset = "0x153AEE8", Length = "0x58")]
		[Token(Token = "0x60000D5")]
		public NamespaceDecl(string prefix, string nsuri, NamespaceDecl nextInScope, NamespaceDecl prevDecl, int scope, bool implied) { }

	}

	[Token(Token = "0x2000018")]
	private class NestedBinXml
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40000C7")]
		public SymbolTables symbolTables; //Field offset: 0x10
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40000C8")]
		public int docState; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x40000C9")]
		public NestedBinXml next; //Field offset: 0x38

		[Address(RVA = "0x153DEAC", Offset = "0x153DEAC", Length = "0x44")]
		[Token(Token = "0x60000D7")]
		public NestedBinXml(SymbolTables symbolTables, int docState, NestedBinXml next) { }

	}

	[Token(Token = "0x2000013")]
	public struct QName
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000B0")]
		public string prefix; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40000B1")]
		public string localname; //Field offset: 0x8
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40000B2")]
		public string namespaceUri; //Field offset: 0x10

		[Address(RVA = "0x153C51C", Offset = "0x153C51C", Length = "0xC")]
		[Token(Token = "0x60000C1")]
		public QName(string prefix, string lname, string nsUri) { }

		[Address(RVA = "0x153C284", Offset = "0x153C284", Length = "0xE4")]
		[Token(Token = "0x60000C6")]
		public void CheckPrefixNS(string prefix, string namespaceUri) { }

		[Address(RVA = "0x1537824", Offset = "0x1537824", Length = "0x20")]
		[Token(Token = "0x60000C3")]
		public void Clear() { }

		[Address(RVA = "0x153F764", Offset = "0x153F764", Length = "0xA0")]
		[Token(Token = "0x60000C9")]
		public virtual bool Equals(object other) { }

		[Address(RVA = "0x153F6D0", Offset = "0x153F6D0", Length = "0x48")]
		[Token(Token = "0x60000C7")]
		public virtual int GetHashCode() { }

		[Address(RVA = "0x153F718", Offset = "0x153F718", Length = "0x4C")]
		[Token(Token = "0x60000C8")]
		public int GetNSHashCode(SecureStringHasher hasher) { }

		[Address(RVA = "0x153BE9C", Offset = "0x153BE9C", Length = "0x50")]
		[Token(Token = "0x60000C4")]
		public bool MatchNs(string lname, string nsUri) { }

		[Address(RVA = "0x153BEEC", Offset = "0x153BEEC", Length = "0x50")]
		[Token(Token = "0x60000C5")]
		public bool MatchPrefix(string prefix, string lname) { }

		[Address(RVA = "0x153F804", Offset = "0x153F804", Length = "0x60")]
		[Token(Token = "0x60000CB")]
		public static bool op_Equality(QName a, QName b) { }

		[Address(RVA = "0x153B40C", Offset = "0x153B40C", Length = "0xC")]
		[Token(Token = "0x60000C2")]
		public void Set(string prefix, string lname, string nsUri) { }

		[Address(RVA = "0x153D030", Offset = "0x153D030", Length = "0x70")]
		[Token(Token = "0x60000CA")]
		public virtual string ToString() { }

	}

	[Token(Token = "0x2000012")]
	private enum ScanState
	{
		Doc = 0,
		XmlText = 1,
		Attr = 2,
		AttrVal = 3,
		AttrValPseudoValue = 4,
		Init = 5,
		Error = 6,
		EOF = 7,
		Closed = 8,
	}

	[Token(Token = "0x2000017")]
	private struct SymbolTables
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000C3")]
		public String[] symtable; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40000C4")]
		public int symCount; //Field offset: 0x8
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40000C5")]
		public QName[] qnametable; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40000C6")]
		public int qnameCount; //Field offset: 0x18

		[Address(RVA = "0x153776C", Offset = "0x153776C", Length = "0xB8")]
		[Token(Token = "0x60000D6")]
		public void Init() { }

	}

	[Token(Token = "0x4000070")]
	internal static readonly Type TypeOfObject; //Field offset: 0x0
	[Token(Token = "0x4000071")]
	internal static readonly Type TypeOfString; //Field offset: 0x8
	[Token(Token = "0x4000072")]
	private static Type[] TokenTypeMap; //Field offset: 0x10
	[Token(Token = "0x4000073")]
	private static Byte[] XsdKatmaiTimeScaleToValueLengthMap; //Field offset: 0x18
	[Token(Token = "0x4000074")]
	private static ReadState[] ScanState2ReadState; //Field offset: 0x20
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000075")]
	private Stream inStrm; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000076")]
	private Byte[] data; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000077")]
	private int pos; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000078")]
	private int mark; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000079")]
	private int end; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400007A")]
	private long offset; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400007B")]
	private bool eof; //Field offset: 0x38
	[FieldOffset(Offset = "0x39")]
	[Token(Token = "0x400007C")]
	private bool sniffed; //Field offset: 0x39
	[FieldOffset(Offset = "0x3A")]
	[Token(Token = "0x400007D")]
	private bool isEmpty; //Field offset: 0x3A
	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x400007E")]
	private int docState; //Field offset: 0x3C
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400007F")]
	private SymbolTables symbolTables; //Field offset: 0x40
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000080")]
	private XmlNameTable xnt; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000081")]
	private bool xntFromSettings; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000082")]
	private string xml; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000083")]
	private string xmlns; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4000084")]
	private string nsxmlns; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x4000085")]
	private string baseUri; //Field offset: 0x88
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x4000086")]
	private ScanState state; //Field offset: 0x90
	[FieldOffset(Offset = "0x94")]
	[Token(Token = "0x4000087")]
	private XmlNodeType nodetype; //Field offset: 0x94
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x4000088")]
	private BinXmlToken token; //Field offset: 0x98
	[FieldOffset(Offset = "0x9C")]
	[Token(Token = "0x4000089")]
	private int attrIndex; //Field offset: 0x9C
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x400008A")]
	private QName qnameOther; //Field offset: 0xA0
	[FieldOffset(Offset = "0xB8")]
	[Token(Token = "0x400008B")]
	private QName qnameElement; //Field offset: 0xB8
	[FieldOffset(Offset = "0xD0")]
	[Token(Token = "0x400008C")]
	private XmlNodeType parentNodeType; //Field offset: 0xD0
	[FieldOffset(Offset = "0xD8")]
	[Token(Token = "0x400008D")]
	private ElemInfo[] elementStack; //Field offset: 0xD8
	[FieldOffset(Offset = "0xE0")]
	[Token(Token = "0x400008E")]
	private int elemDepth; //Field offset: 0xE0
	[FieldOffset(Offset = "0xE8")]
	[Token(Token = "0x400008F")]
	private AttrInfo[] attributes; //Field offset: 0xE8
	[FieldOffset(Offset = "0xF0")]
	[Token(Token = "0x4000090")]
	private Int32[] attrHashTbl; //Field offset: 0xF0
	[FieldOffset(Offset = "0xF8")]
	[Token(Token = "0x4000091")]
	private int attrCount; //Field offset: 0xF8
	[FieldOffset(Offset = "0xFC")]
	[Token(Token = "0x4000092")]
	private int posAfterAttrs; //Field offset: 0xFC
	[FieldOffset(Offset = "0x100")]
	[Token(Token = "0x4000093")]
	private bool xmlspacePreserve; //Field offset: 0x100
	[FieldOffset(Offset = "0x104")]
	[Token(Token = "0x4000094")]
	private int tokLen; //Field offset: 0x104
	[FieldOffset(Offset = "0x108")]
	[Token(Token = "0x4000095")]
	private int tokDataPos; //Field offset: 0x108
	[FieldOffset(Offset = "0x10C")]
	[Token(Token = "0x4000096")]
	private bool hasTypedValue; //Field offset: 0x10C
	[FieldOffset(Offset = "0x110")]
	[Token(Token = "0x4000097")]
	private Type valueType; //Field offset: 0x110
	[FieldOffset(Offset = "0x118")]
	[Token(Token = "0x4000098")]
	private string stringValue; //Field offset: 0x118
	[FieldOffset(Offset = "0x120")]
	[Token(Token = "0x4000099")]
	private Dictionary<String, NamespaceDecl> namespaces; //Field offset: 0x120
	[FieldOffset(Offset = "0x128")]
	[Token(Token = "0x400009A")]
	private NestedBinXml prevNameInfo; //Field offset: 0x128
	[FieldOffset(Offset = "0x130")]
	[Token(Token = "0x400009B")]
	private XmlReader textXmlReader; //Field offset: 0x130
	[FieldOffset(Offset = "0x138")]
	[Token(Token = "0x400009C")]
	private bool closeInput; //Field offset: 0x138
	[FieldOffset(Offset = "0x139")]
	[Token(Token = "0x400009D")]
	private bool checkCharacters; //Field offset: 0x139
	[FieldOffset(Offset = "0x13A")]
	[Token(Token = "0x400009E")]
	private bool ignoreWhitespace; //Field offset: 0x13A
	[FieldOffset(Offset = "0x13B")]
	[Token(Token = "0x400009F")]
	private bool ignorePIs; //Field offset: 0x13B
	[FieldOffset(Offset = "0x13C")]
	[Token(Token = "0x40000A0")]
	private bool ignoreComments; //Field offset: 0x13C
	[FieldOffset(Offset = "0x140")]
	[Token(Token = "0x40000A1")]
	private DtdProcessing dtdProcessing; //Field offset: 0x140
	[FieldOffset(Offset = "0x148")]
	[Token(Token = "0x40000A2")]
	private SecureStringHasher hasher; //Field offset: 0x148
	[FieldOffset(Offset = "0x150")]
	[Token(Token = "0x40000A3")]
	private XmlCharType xmlCharType; //Field offset: 0x150
	[FieldOffset(Offset = "0x158")]
	[Token(Token = "0x40000A4")]
	private Encoding unicode; //Field offset: 0x158
	[FieldOffset(Offset = "0x160")]
	[Token(Token = "0x40000A5")]
	private byte version; //Field offset: 0x160

	[Token(Token = "0x1700000F")]
	public virtual int AttributeCount
	{
		[Address(RVA = "0x1539338", Offset = "0x1539338", Length = "0x4C")]
		[Token(Token = "0x6000055")]
		 get { } //Length: 76
	}

	[Token(Token = "0x1700000A")]
	public virtual string BaseURI
	{
		[Address(RVA = "0x15391F4", Offset = "0x15391F4", Length = "0x8")]
		[Token(Token = "0x6000050")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000009")]
	public virtual int Depth
	{
		[Address(RVA = "0x1539158", Offset = "0x1539158", Length = "0x9C")]
		[Token(Token = "0x600004F")]
		 get { } //Length: 156
	}

	[Token(Token = "0x17000010")]
	public virtual bool EOF
	{
		[Address(RVA = "0x1539A64", Offset = "0x1539A64", Length = "0x10")]
		[Token(Token = "0x600005E")]
		 get { } //Length: 16
	}

	[Token(Token = "0x1700000B")]
	public virtual bool IsEmptyElement
	{
		[Address(RVA = "0x15391FC", Offset = "0x15391FC", Length = "0x24")]
		[Token(Token = "0x6000051")]
		 get { } //Length: 36
	}

	[Token(Token = "0x17000005")]
	public virtual string LocalName
	{
		[Address(RVA = "0x1538414", Offset = "0x1538414", Length = "0x8")]
		[Token(Token = "0x600004B")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000006")]
	public virtual string NamespaceURI
	{
		[Address(RVA = "0x153841C", Offset = "0x153841C", Length = "0x8")]
		[Token(Token = "0x600004C")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000011")]
	public virtual XmlNameTable NameTable
	{
		[Address(RVA = "0x1539E24", Offset = "0x1539E24", Length = "0x8")]
		[Token(Token = "0x6000061")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000004")]
	public virtual XmlNodeType NodeType
	{
		[Address(RVA = "0x153840C", Offset = "0x153840C", Length = "0x8")]
		[Token(Token = "0x600004A")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000007")]
	public virtual string Prefix
	{
		[Address(RVA = "0x1538424", Offset = "0x1538424", Length = "0x8")]
		[Token(Token = "0x600004D")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000012")]
	public virtual ReadState ReadState
	{
		[Address(RVA = "0x1539F20", Offset = "0x1539F20", Length = "0x80")]
		[Token(Token = "0x6000064")]
		 get { } //Length: 128
	}

	[Token(Token = "0x17000003")]
	public virtual XmlReaderSettings Settings
	{
		[Address(RVA = "0x15382F0", Offset = "0x15382F0", Length = "0x11C")]
		[Token(Token = "0x6000049")]
		 get { } //Length: 284
	}

	[Token(Token = "0x17000008")]
	public virtual string Value
	{
		[Address(RVA = "0x153842C", Offset = "0x153842C", Length = "0x10C")]
		[Token(Token = "0x600004E")]
		 get { } //Length: 268
	}

	[Token(Token = "0x1700000E")]
	public virtual Type ValueType
	{
		[Address(RVA = "0x1539330", Offset = "0x1539330", Length = "0x8")]
		[Token(Token = "0x6000054")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700000D")]
	public virtual string XmlLang
	{
		[Address(RVA = "0x15392A0", Offset = "0x15392A0", Length = "0x90")]
		[Token(Token = "0x6000053")]
		 get { } //Length: 144
	}

	[Token(Token = "0x1700000C")]
	public virtual XmlSpace XmlSpace
	{
		[Address(RVA = "0x1539220", Offset = "0x1539220", Length = "0x80")]
		[Token(Token = "0x6000052")]
		 get { } //Length: 128
	}

	[Address(RVA = "0x153F584", Offset = "0x153F584", Length = "0x14C")]
	[Token(Token = "0x60000C0")]
	private static XmlSqlBinaryReader() { }

	[Address(RVA = "0x15372F4", Offset = "0x15372F4", Length = "0x478")]
	[Token(Token = "0x6000048")]
	public XmlSqlBinaryReader(Stream stream, Byte[] data, int len, string baseUri, bool closeInput, XmlReaderSettings settings) { }

	[Address(RVA = "0x1537844", Offset = "0x1537844", Length = "0xD4")]
	[Token(Token = "0x6000069")]
	private void AddInitNamespace(string prefix, string uri) { }

	[Address(RVA = "0x153AF40", Offset = "0x153AF40", Length = "0x10C")]
	[Token(Token = "0x600006A")]
	private void AddName() { }

	[Address(RVA = "0x153B110", Offset = "0x153B110", Length = "0x270")]
	[Token(Token = "0x600006B")]
	private void AddQName() { }

	[Address(RVA = "0x153869C", Offset = "0x153869C", Length = "0x104")]
	[Token(Token = "0x6000093")]
	private string CDATAValue() { }

	[Address(RVA = "0x153DE2C", Offset = "0x153DE2C", Length = "0x64")]
	[Token(Token = "0x60000A3")]
	private void CheckAllowContent() { }

	[Address(RVA = "0x153DF98", Offset = "0x153DF98", Length = "0x1C4")]
	[Token(Token = "0x60000A9")]
	private XmlNodeType CheckText(bool attr) { }

	[Address(RVA = "0x153E15C", Offset = "0x153E15C", Length = "0x9C")]
	[Token(Token = "0x60000AA")]
	private XmlNodeType CheckTextIsWS() { }

	[Address(RVA = "0x153E660", Offset = "0x153E660", Length = "0x5C")]
	[Token(Token = "0x60000AB")]
	private void CheckValueTokenBounds() { }

	[Address(RVA = "0x153C048", Offset = "0x153C048", Length = "0x10")]
	[Token(Token = "0x600008A")]
	private void ClearAttributes() { }

	[Address(RVA = "0x1539DB8", Offset = "0x1539DB8", Length = "0x6C")]
	[Token(Token = "0x6000060")]
	public virtual void Close() { }

	[Address(RVA = "0x153B524", Offset = "0x153B524", Length = "0x1C")]
	[Token(Token = "0x6000072")]
	private void Fill(int require) { }

	[Address(RVA = "0x153B7EC", Offset = "0x153B7EC", Length = "0x78")]
	[Token(Token = "0x6000071")]
	private void Fill_(int require) { }

	[Address(RVA = "0x153B5CC", Offset = "0x153B5CC", Length = "0x20C")]
	[Token(Token = "0x6000070")]
	private bool FillAllowEOF() { }

	[Address(RVA = "0x153D0E8", Offset = "0x153D0E8", Length = "0xA4")]
	[Token(Token = "0x6000094")]
	private void FinishCDATA() { }

	[Address(RVA = "0x153D18C", Offset = "0x153D18C", Length = "0x54")]
	[Token(Token = "0x6000095")]
	private void FinishEndElement() { }

	[Address(RVA = "0x153C410", Offset = "0x153C410", Length = "0x10C")]
	[Token(Token = "0x600008D")]
	private void GenerateImpliedXmlnsAttrs() { }

	[Address(RVA = "0x1537918", Offset = "0x1537918", Length = "0x9D8")]
	[Token(Token = "0x60000A4")]
	private void GenerateTokenTypeMap() { }

	[Address(RVA = "0x1539338", Offset = "0x1539338", Length = "0x4C")]
	[Token(Token = "0x6000055")]
	public virtual int get_AttributeCount() { }

	[Address(RVA = "0x15391F4", Offset = "0x15391F4", Length = "0x8")]
	[Token(Token = "0x6000050")]
	public virtual string get_BaseURI() { }

	[Address(RVA = "0x1539158", Offset = "0x1539158", Length = "0x9C")]
	[Token(Token = "0x600004F")]
	public virtual int get_Depth() { }

	[Address(RVA = "0x1539A64", Offset = "0x1539A64", Length = "0x10")]
	[Token(Token = "0x600005E")]
	public virtual bool get_EOF() { }

	[Address(RVA = "0x15391FC", Offset = "0x15391FC", Length = "0x24")]
	[Token(Token = "0x6000051")]
	public virtual bool get_IsEmptyElement() { }

	[Address(RVA = "0x1538414", Offset = "0x1538414", Length = "0x8")]
	[Token(Token = "0x600004B")]
	public virtual string get_LocalName() { }

	[Address(RVA = "0x153841C", Offset = "0x153841C", Length = "0x8")]
	[Token(Token = "0x600004C")]
	public virtual string get_NamespaceURI() { }

	[Address(RVA = "0x1539E24", Offset = "0x1539E24", Length = "0x8")]
	[Token(Token = "0x6000061")]
	public virtual XmlNameTable get_NameTable() { }

	[Address(RVA = "0x153840C", Offset = "0x153840C", Length = "0x8")]
	[Token(Token = "0x600004A")]
	public virtual XmlNodeType get_NodeType() { }

	[Address(RVA = "0x1538424", Offset = "0x1538424", Length = "0x8")]
	[Token(Token = "0x600004D")]
	public virtual string get_Prefix() { }

	[Address(RVA = "0x1539F20", Offset = "0x1539F20", Length = "0x80")]
	[Token(Token = "0x6000064")]
	public virtual ReadState get_ReadState() { }

	[Address(RVA = "0x15382F0", Offset = "0x15382F0", Length = "0x11C")]
	[Token(Token = "0x6000049")]
	public virtual XmlReaderSettings get_Settings() { }

	[Address(RVA = "0x153842C", Offset = "0x153842C", Length = "0x10C")]
	[Token(Token = "0x600004E")]
	public virtual string get_Value() { }

	[Address(RVA = "0x1539330", Offset = "0x1539330", Length = "0x8")]
	[Token(Token = "0x6000054")]
	public virtual Type get_ValueType() { }

	[Address(RVA = "0x15392A0", Offset = "0x15392A0", Length = "0x90")]
	[Token(Token = "0x6000053")]
	public virtual string get_XmlLang() { }

	[Address(RVA = "0x1539220", Offset = "0x1539220", Length = "0x80")]
	[Token(Token = "0x6000052")]
	public virtual XmlSpace get_XmlSpace() { }

	[Address(RVA = "0x1539628", Offset = "0x1539628", Length = "0x90")]
	[Token(Token = "0x6000058")]
	public virtual string GetAttribute(int i) { }

	[Address(RVA = "0x1539384", Offset = "0x1539384", Length = "0xD0")]
	[Token(Token = "0x6000056")]
	public virtual string GetAttribute(string name, string ns) { }

	[Address(RVA = "0x15394DC", Offset = "0x15394DC", Length = "0x6C")]
	[Token(Token = "0x6000057")]
	public virtual string GetAttribute(string name) { }

	[Address(RVA = "0x153902C", Offset = "0x153902C", Length = "0x12C")]
	[Token(Token = "0x6000084")]
	private string GetAttributeText(int i) { }

	[Address(RVA = "0x153F150", Offset = "0x153F150", Length = "0xD4")]
	[Token(Token = "0x60000BB")]
	private double GetDouble(int offset) { }

	[Address(RVA = "0x153E9C8", Offset = "0x153E9C8", Length = "0x44")]
	[Token(Token = "0x60000B4")]
	private short GetInt16(int pos) { }

	[Address(RVA = "0x153EA0C", Offset = "0x153EA0C", Length = "0x74")]
	[Token(Token = "0x60000B6")]
	private int GetInt32(int pos) { }

	[Address(RVA = "0x153EA80", Offset = "0x153EA80", Length = "0xD0")]
	[Token(Token = "0x60000B8")]
	private long GetInt64(int pos) { }

	[Address(RVA = "0x153F0D8", Offset = "0x153F0D8", Length = "0x78")]
	[Token(Token = "0x60000BA")]
	private float GetSingle(int offset) { }

	[Address(RVA = "0x1538538", Offset = "0x1538538", Length = "0x164")]
	[Token(Token = "0x6000082")]
	private string GetString(int pos, int cch) { }

	[Address(RVA = "0x153BE6C", Offset = "0x153BE6C", Length = "0x30")]
	[Token(Token = "0x6000083")]
	private string GetStringAligned(Byte[] data, int offset, int cch) { }

	[Address(RVA = "0x153EB50", Offset = "0x153EB50", Length = "0x44")]
	[Token(Token = "0x60000B5")]
	private ushort GetUInt16(int pos) { }

	[Address(RVA = "0x153EB94", Offset = "0x153EB94", Length = "0x74")]
	[Token(Token = "0x60000B7")]
	private uint GetUInt32(int pos) { }

	[Address(RVA = "0x153EC08", Offset = "0x153EC08", Length = "0xD0")]
	[Token(Token = "0x60000B9")]
	private ulong GetUInt64(int pos) { }

	[Address(RVA = "0x1539CD8", Offset = "0x1539CD8", Length = "0xE0")]
	[Token(Token = "0x60000A5")]
	private Type GetValueType(BinXmlToken token) { }

	[Address(RVA = "0x153E578", Offset = "0x153E578", Length = "0xE8")]
	[Token(Token = "0x60000AC")]
	private int GetXsdKatmaiTokenLength(BinXmlToken token) { }

	[Address(RVA = "0x153BFC4", Offset = "0x153BFC4", Length = "0x84")]
	[Token(Token = "0x6000089")]
	private void GrowAttributes() { }

	[Address(RVA = "0x153BF3C", Offset = "0x153BF3C", Length = "0x88")]
	[Token(Token = "0x6000088")]
	private void GrowElements() { }

	[Address(RVA = "0x153CDD4", Offset = "0x153CDD4", Length = "0x244")]
	[Token(Token = "0x6000091")]
	private void HashCheckForDuplicateAttributes() { }

	[Address(RVA = "0x153D7F4", Offset = "0x153D7F4", Length = "0x34")]
	[Token(Token = "0x600009D")]
	private void ImplReadCDATA() { }

	[Address(RVA = "0x153D7C8", Offset = "0x153D7C8", Length = "0x2C")]
	[Token(Token = "0x600009C")]
	private void ImplReadComment() { }

	[Address(RVA = "0x153DCC0", Offset = "0x153DCC0", Length = "0x16C")]
	[Token(Token = "0x6000097")]
	private void ImplReadData(BinXmlToken tokenType) { }

	[Address(RVA = "0x153D504", Offset = "0x153D504", Length = "0x260")]
	[Token(Token = "0x600009A")]
	private void ImplReadDoctype() { }

	[Address(RVA = "0x153D1F0", Offset = "0x153D1F0", Length = "0x248")]
	[Token(Token = "0x6000098")]
	private void ImplReadElement() { }

	[Address(RVA = "0x153D438", Offset = "0x153D438", Length = "0xCC")]
	[Token(Token = "0x6000099")]
	private void ImplReadEndElement() { }

	[Address(RVA = "0x153D8C4", Offset = "0x153D8C4", Length = "0x2C")]
	[Token(Token = "0x600009F")]
	private void ImplReadEndNest() { }

	[Address(RVA = "0x153D828", Offset = "0x153D828", Length = "0x9C")]
	[Token(Token = "0x600009E")]
	private void ImplReadNest() { }

	[Address(RVA = "0x153D764", Offset = "0x153D764", Length = "0x64")]
	[Token(Token = "0x600009B")]
	private void ImplReadPI() { }

	[Address(RVA = "0x153D8F0", Offset = "0x153D8F0", Length = "0x3D0")]
	[Token(Token = "0x60000A0")]
	private void ImplReadXmlText() { }

	[Address(RVA = "0x1539454", Offset = "0x1539454", Length = "0x88")]
	[Token(Token = "0x6000085")]
	private int LocateAttribute(string name, string ns) { }

	[Address(RVA = "0x1539548", Offset = "0x1539548", Length = "0xE0")]
	[Token(Token = "0x6000086")]
	private int LocateAttribute(string name) { }

	[Address(RVA = "0x1539E2C", Offset = "0x1539E2C", Length = "0xBC")]
	[Token(Token = "0x6000062")]
	public virtual string LookupNamespace(string prefix) { }

	[Address(RVA = "0x15396B8", Offset = "0x15396B8", Length = "0x7C")]
	[Token(Token = "0x6000059")]
	public virtual bool MoveToAttribute(string name) { }

	[Address(RVA = "0x1539810", Offset = "0x1539810", Length = "0xA4")]
	[Token(Token = "0x600005A")]
	public virtual void MoveToAttribute(int i) { }

	[Address(RVA = "0x15399A8", Offset = "0x15399A8", Length = "0xBC")]
	[Token(Token = "0x600005D")]
	public virtual bool MoveToElement() { }

	[Address(RVA = "0x15398B4", Offset = "0x15398B4", Length = "0x70")]
	[Token(Token = "0x600005B")]
	public virtual bool MoveToFirstAttribute() { }

	[Address(RVA = "0x1539924", Offset = "0x1539924", Length = "0x84")]
	[Token(Token = "0x600005C")]
	public virtual bool MoveToNextAttribute() { }

	[Address(RVA = "0x153B418", Offset = "0x153B418", Length = "0x50")]
	[Token(Token = "0x600006C")]
	private void NameFlush() { }

	[Address(RVA = "0x153BD20", Offset = "0x153BD20", Length = "0x68")]
	[Token(Token = "0x600007D")]
	private BinXmlToken NextToken() { }

	[Address(RVA = "0x153BCA8", Offset = "0x153BCA8", Length = "0x78")]
	[Token(Token = "0x600007C")]
	private BinXmlToken NextToken1() { }

	[Address(RVA = "0x153BC30", Offset = "0x153BC30", Length = "0x78")]
	[Token(Token = "0x600007B")]
	private BinXmlToken NextToken2(BinXmlToken token) { }

	[Address(RVA = "0x153BA40", Offset = "0x153BA40", Length = "0xEC")]
	[Token(Token = "0x6000077")]
	private int ParseMB32(int pos) { }

	[Address(RVA = "0x153B4F8", Offset = "0x153B4F8", Length = "0x2C")]
	[Token(Token = "0x6000075")]
	private int ParseMB32() { }

	[Address(RVA = "0x153B9A8", Offset = "0x153B9A8", Length = "0x98")]
	[Token(Token = "0x6000076")]
	private int ParseMB32_(byte b) { }

	[Address(RVA = "0x153BB2C", Offset = "0x153BB2C", Length = "0x2C")]
	[Token(Token = "0x6000078")]
	private int ParseMB64() { }

	[Address(RVA = "0x153B04C", Offset = "0x153B04C", Length = "0xC4")]
	[Token(Token = "0x6000080")]
	private string ParseText() { }

	[Address(RVA = "0x153BD88", Offset = "0x153BD88", Length = "0x28")]
	[Token(Token = "0x600007E")]
	private BinXmlToken PeekNextToken() { }

	[Address(RVA = "0x153BB58", Offset = "0x153BB58", Length = "0x68")]
	[Token(Token = "0x6000079")]
	private BinXmlToken PeekToken() { }

	[Address(RVA = "0x153C368", Offset = "0x153C368", Length = "0xA8")]
	[Token(Token = "0x600008C")]
	private void PopNamespaces(NamespaceDecl firstInScopeChain) { }

	[Address(RVA = "0x1539750", Offset = "0x1539750", Length = "0xC0")]
	[Token(Token = "0x6000087")]
	private void PositionOnAttribute(int i) { }

	[Address(RVA = "0x153C058", Offset = "0x153C058", Length = "0x22C")]
	[Token(Token = "0x600008B")]
	private void PushNamespace(string prefix, string ns, bool implied) { }

	[Address(RVA = "0x1539FA0", Offset = "0x1539FA0", Length = "0x1CC")]
	[Token(Token = "0x6000065")]
	public virtual bool Read() { }

	[Address(RVA = "0x1539A74", Offset = "0x1539A74", Length = "0x168")]
	[Token(Token = "0x600005F")]
	public virtual bool ReadAttributeValue() { }

	[Address(RVA = "0x153B8D8", Offset = "0x153B8D8", Length = "0x5C")]
	[Token(Token = "0x6000073")]
	private byte ReadByte() { }

	[Address(RVA = "0x153A524", Offset = "0x153A524", Length = "0x390")]
	[Token(Token = "0x6000096")]
	private bool ReadDoc() { }

	[Address(RVA = "0x153A16C", Offset = "0x153A16C", Length = "0x3B8")]
	[Token(Token = "0x600008E")]
	private bool ReadInit(bool skipXmlDecl) { }

	[Address(RVA = "0x153B380", Offset = "0x153B380", Length = "0x8C")]
	[Token(Token = "0x600006F")]
	private int ReadNameRef() { }

	[Address(RVA = "0x153B540", Offset = "0x153B540", Length = "0x8C")]
	[Token(Token = "0x600006E")]
	private int ReadQNameRef() { }

	[Address(RVA = "0x153BBC0", Offset = "0x153BBC0", Length = "0x70")]
	[Token(Token = "0x600007A")]
	private BinXmlToken ReadToken() { }

	[Address(RVA = "0x153B934", Offset = "0x153B934", Length = "0x74")]
	[Token(Token = "0x6000074")]
	private ushort ReadUShort() { }

	[Address(RVA = "0x1539BDC", Offset = "0x1539BDC", Length = "0xF0")]
	[Token(Token = "0x600007F")]
	private BinXmlToken RescanNextToken() { }

	[Address(RVA = "0x1539CCC", Offset = "0x1539CCC", Length = "0xC")]
	[Token(Token = "0x60000A6")]
	private void ReScanOverValue(BinXmlToken token) { }

	[Address(RVA = "0x1539EE8", Offset = "0x1539EE8", Length = "0x38")]
	[Token(Token = "0x6000063")]
	public virtual void ResolveEntity() { }

	[Address(RVA = "0x153C544", Offset = "0x153C544", Length = "0x4A4")]
	[Token(Token = "0x600008F")]
	private void ScanAttributes() { }

	[Address(RVA = "0x153E1F8", Offset = "0x153E1F8", Length = "0x380")]
	[Token(Token = "0x60000A8")]
	private XmlNodeType ScanOverAnyValue(BinXmlToken token, bool attr, bool checkChars) { }

	[Address(RVA = "0x153CAD0", Offset = "0x153CAD0", Length = "0x12C")]
	[Token(Token = "0x60000A7")]
	private XmlNodeType ScanOverValue(BinXmlToken token, bool attr, bool checkChars) { }

	[Address(RVA = "0x153BDB0", Offset = "0x153BDB0", Length = "0xBC")]
	[Token(Token = "0x6000081")]
	private int ScanText(out int start) { }

	[Address(RVA = "0x153CC80", Offset = "0x153CC80", Length = "0x154")]
	[Token(Token = "0x6000090")]
	private void SimpleCheckForDuplicateAttributes() { }

	[Address(RVA = "0x153B468", Offset = "0x153B468", Length = "0x90")]
	[Token(Token = "0x600006D")]
	private void SkipExtn() { }

	[Address(RVA = "0x153A8B4", Offset = "0x153A8B4", Length = "0x414")]
	[Token(Token = "0x6000066")]
	private override IDictionary<String, String> System.Xml.IXmlNamespaceResolver.GetNamespacesInScope(XmlNamespaceScope scope) { }

	[Address(RVA = "0x153ACC8", Offset = "0x153ACC8", Length = "0x1A4")]
	[Token(Token = "0x6000067")]
	private override string System.Xml.IXmlNamespaceResolver.LookupPrefix(string namespaceName) { }

	[Address(RVA = "0x153CBFC", Offset = "0x153CBFC", Length = "0x84")]
	[Token(Token = "0x60000BF")]
	private Exception ThrowNotSupported(string res) { }

	[Address(RVA = "0x153AEA0", Offset = "0x153AEA0", Length = "0x48")]
	[Token(Token = "0x60000BC")]
	private Exception ThrowUnexpectedToken(BinXmlToken token) { }

	[Address(RVA = "0x153B864", Offset = "0x153B864", Length = "0x74")]
	[Token(Token = "0x60000BD")]
	private Exception ThrowXmlException(string res) { }

	[Address(RVA = "0x153CA04", Offset = "0x153CA04", Length = "0xCC")]
	[Token(Token = "0x60000BE")]
	private Exception ThrowXmlException(string res, string arg1, string arg2) { }

	[Address(RVA = "0x1539734", Offset = "0x1539734", Length = "0x1C")]
	[Token(Token = "0x60000A2")]
	private bool UpdateFromTextReader(bool needUpdate) { }

	[Address(RVA = "0x153DEF0", Offset = "0x153DEF0", Length = "0xA8")]
	[Token(Token = "0x60000A1")]
	private void UpdateFromTextReader() { }

	[Address(RVA = "0x153F224", Offset = "0x153F224", Length = "0x360")]
	[Token(Token = "0x60000B2")]
	private string ValueAsDateTimeString() { }

	[Address(RVA = "0x153EE2C", Offset = "0x153EE2C", Length = "0x25C")]
	[Token(Token = "0x60000B0")]
	private decimal ValueAsDecimal() { }

	[Address(RVA = "0x153ECD8", Offset = "0x153ECD8", Length = "0x154")]
	[Token(Token = "0x60000B1")]
	private double ValueAsDouble() { }

	[Address(RVA = "0x153E790", Offset = "0x153E790", Length = "0x238")]
	[Token(Token = "0x60000AE")]
	private long ValueAsLong() { }

	[Address(RVA = "0x15388E0", Offset = "0x15388E0", Length = "0x74C")]
	[Token(Token = "0x60000B3")]
	private string ValueAsString(BinXmlToken token) { }

	[Address(RVA = "0x153F088", Offset = "0x153F088", Length = "0x50")]
	[Token(Token = "0x60000AF")]
	private ulong ValueAsULong() { }

	[Address(RVA = "0x153AE6C", Offset = "0x153AE6C", Length = "0x34")]
	[Token(Token = "0x6000068")]
	private void VerifyVersion(int requiredVersion, BinXmlToken token) { }

	[Address(RVA = "0x15387A0", Offset = "0x15387A0", Length = "0x140")]
	[Token(Token = "0x6000092")]
	private string XmlDeclValue() { }

	[Address(RVA = "0x153E6BC", Offset = "0x153E6BC", Length = "0xD4")]
	[Token(Token = "0x60000AD")]
	private int XsdKatmaiTimeScaleToValueLength(byte scale) { }

}

