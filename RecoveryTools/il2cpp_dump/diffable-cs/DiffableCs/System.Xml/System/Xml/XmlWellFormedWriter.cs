namespace System.Xml;

[Token(Token = "0x2000073")]
internal class XmlWellFormedWriter : XmlWriter
{
	[Token(Token = "0x200007C")]
	private class AttributeValueCache
	{
		[Token(Token = "0x200007F")]
		private class BufferChunk
		{
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x400039E")]
			internal Char[] buffer; //Field offset: 0x10
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x400039F")]
			internal int index; //Field offset: 0x18
			[FieldOffset(Offset = "0x1C")]
			[Token(Token = "0x40003A0")]
			internal int count; //Field offset: 0x1C

			[Address(RVA = "0x1624EC8", Offset = "0x1624EC8", Length = "0x3C")]
			[Token(Token = "0x600067A")]
			internal BufferChunk(Char[] buffer, int index, int count) { }

		}

		[Token(Token = "0x200007E")]
		private class Item
		{
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x400039C")]
			internal ItemType type; //Field offset: 0x10
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x400039D")]
			internal object data; //Field offset: 0x18

			[Address(RVA = "0x16257EC", Offset = "0x16257EC", Length = "0x8")]
			[Token(Token = "0x6000678")]
			internal Item() { }

			[Address(RVA = "0x16257F4", Offset = "0x16257F4", Length = "0xC")]
			[Token(Token = "0x6000679")]
			internal void Set(ItemType type, object data) { }

		}

		[Token(Token = "0x200007D")]
		private enum ItemType
		{
			EntityRef = 0,
			CharEntity = 1,
			SurrogateCharEntity = 2,
			Whitespace = 3,
			String = 4,
			StringChars = 5,
			Raw = 6,
			RawChars = 7,
			ValueString = 8,
		}

		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400038D")]
		private StringBuilder stringValue; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400038E")]
		private string singleStringValue; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400038F")]
		private Item[] items; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000390")]
		private int firstItem; //Field offset: 0x28
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000391")]
		private int lastItem; //Field offset: 0x2C

		[Token(Token = "0x17000168")]
		internal string StringValue
		{
			[Address(RVA = "0x16248AC", Offset = "0x16248AC", Length = "0x2C")]
			[Token(Token = "0x6000668")]
			internal get { } //Length: 44
		}

		[Address(RVA = "0x1625800", Offset = "0x1625800", Length = "0x68")]
		[Token(Token = "0x6000677")]
		public AttributeValueCache() { }

		[Address(RVA = "0x1624AB8", Offset = "0x1624AB8", Length = "0x174")]
		[Token(Token = "0x6000676")]
		private void AddItem(ItemType type, object data) { }

		[Address(RVA = "0x16257C0", Offset = "0x16257C0", Length = "0x2C")]
		[Token(Token = "0x6000674")]
		internal void Clear() { }

		[Address(RVA = "0x16248AC", Offset = "0x16248AC", Length = "0x2C")]
		[Token(Token = "0x6000668")]
		internal string get_StringValue() { }

		[Address(RVA = "0x1625050", Offset = "0x1625050", Length = "0x338")]
		[Token(Token = "0x6000672")]
		internal void Replay(XmlWriter writer) { }

		[Address(RVA = "0x1624A7C", Offset = "0x1624A7C", Length = "0x3C")]
		[Token(Token = "0x6000675")]
		private void StartComplexValue() { }

		[Address(RVA = "0x1625388", Offset = "0x1625388", Length = "0x438")]
		[Token(Token = "0x6000673")]
		internal void Trim() { }

		[Address(RVA = "0x1624C2C", Offset = "0x1624C2C", Length = "0x6C")]
		[Token(Token = "0x600066A")]
		internal void WriteCharEntity(char ch) { }

		[Address(RVA = "0x1624E1C", Offset = "0x1624E1C", Length = "0xAC")]
		[Token(Token = "0x600066E")]
		internal void WriteChars(Char[] buffer, int index, int count) { }

		[Address(RVA = "0x16248D8", Offset = "0x16248D8", Length = "0x1A4")]
		[Token(Token = "0x6000669")]
		internal void WriteEntityRef(string name) { }

		[Address(RVA = "0x1624F04", Offset = "0x1624F04", Length = "0xAC")]
		[Token(Token = "0x600066F")]
		internal void WriteRaw(Char[] buffer, int index, int count) { }

		[Address(RVA = "0x1624FB0", Offset = "0x1624FB0", Length = "0x50")]
		[Token(Token = "0x6000670")]
		internal void WriteRaw(string data) { }

		[Address(RVA = "0x1624DAC", Offset = "0x1624DAC", Length = "0x70")]
		[Token(Token = "0x600066D")]
		internal void WriteString(string text) { }

		[Address(RVA = "0x1624C98", Offset = "0x1624C98", Length = "0xC4")]
		[Token(Token = "0x600066B")]
		internal void WriteSurrogateCharEntity(char lowChar, char highChar) { }

		[Address(RVA = "0x1625000", Offset = "0x1625000", Length = "0x50")]
		[Token(Token = "0x6000671")]
		internal void WriteValue(string value) { }

		[Address(RVA = "0x1624D5C", Offset = "0x1624D5C", Length = "0x50")]
		[Token(Token = "0x600066C")]
		internal void WriteWhitespace(string ws) { }

	}

	[Token(Token = "0x200007A")]
	private struct AttrName
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000383")]
		internal string prefix; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000384")]
		internal string namespaceUri; //Field offset: 0x8
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000385")]
		internal string localName; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000386")]
		internal int prev; //Field offset: 0x18

		[Address(RVA = "0x1624840", Offset = "0x1624840", Length = "0x6C")]
		[Token(Token = "0x6000667")]
		internal bool IsDuplicate(string prefix, string localName, string namespaceUri) { }

		[Address(RVA = "0x1624830", Offset = "0x1624830", Length = "0x10")]
		[Token(Token = "0x6000666")]
		internal void Set(string prefix, string localName, string namespaceUri) { }

	}

	[Token(Token = "0x2000077")]
	private struct ElementScope
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000374")]
		internal int prevNSTop; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000375")]
		internal string prefix; //Field offset: 0x8
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000376")]
		internal string localName; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000377")]
		internal string namespaceUri; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000378")]
		internal XmlSpace xmlSpace; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000379")]
		internal string xmlLang; //Field offset: 0x28

		[Address(RVA = "0x161E878", Offset = "0x161E878", Length = "0x1C")]
		[Token(Token = "0x6000661")]
		internal void Set(string prefix, string localName, string namespaceUri, int prevNSTop) { }

		[Address(RVA = "0x161FFBC", Offset = "0x161FFBC", Length = "0x2C")]
		[Token(Token = "0x6000662")]
		internal void WriteEndElement(XmlRawWriter rawWriter) { }

		[Address(RVA = "0x16202A8", Offset = "0x16202A8", Length = "0x2C")]
		[Token(Token = "0x6000663")]
		internal void WriteFullEndElement(XmlRawWriter rawWriter) { }

	}

	[Token(Token = "0x2000079")]
	private struct Namespace
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400037F")]
		internal string prefix; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000380")]
		internal string namespaceUri; //Field offset: 0x8
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000381")]
		internal NamespaceKind kind; //Field offset: 0x10
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000382")]
		internal int prevNsIndex; //Field offset: 0x14

		[Address(RVA = "0x161E868", Offset = "0x161E868", Length = "0x10")]
		[Token(Token = "0x6000664")]
		internal void Set(string prefix, string namespaceUri, NamespaceKind kind) { }

		[Address(RVA = "0x1623E4C", Offset = "0x1623E4C", Length = "0x130")]
		[Token(Token = "0x6000665")]
		internal void WriteDecl(XmlWriter writer, XmlRawWriter rawWriter) { }

	}

	[Token(Token = "0x2000078")]
	private enum NamespaceKind
	{
		Written = 0,
		NeedToWrite = 1,
		Implied = 2,
		Special = 3,
	}

	[Token(Token = "0x2000076")]
	private class NamespaceResolverProxy : IXmlNamespaceResolver
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000373")]
		private XmlWellFormedWriter wfWriter; //Field offset: 0x10

		[Address(RVA = "0x161E840", Offset = "0x161E840", Length = "0x28")]
		[Token(Token = "0x600065D")]
		internal NamespaceResolverProxy(XmlWellFormedWriter wfWriter) { }

		[Address(RVA = "0x16247C4", Offset = "0x16247C4", Length = "0x38")]
		[Token(Token = "0x600065E")]
		private override IDictionary<String, String> System.Xml.IXmlNamespaceResolver.GetNamespacesInScope(XmlNamespaceScope scope) { }

		[Address(RVA = "0x16247FC", Offset = "0x16247FC", Length = "0x14")]
		[Token(Token = "0x600065F")]
		private override string System.Xml.IXmlNamespaceResolver.LookupNamespace(string prefix) { }

		[Address(RVA = "0x1624810", Offset = "0x1624810", Length = "0x20")]
		[Token(Token = "0x6000660")]
		private override string System.Xml.IXmlNamespaceResolver.LookupPrefix(string namespaceName) { }

	}

	[Token(Token = "0x200007B")]
	private enum SpecialAttribute
	{
		No = 0,
		DefaultXmlns = 1,
		PrefixedXmlns = 2,
		XmlSpace = 3,
		XmlLang = 4,
	}

	[Token(Token = "0x2000074")]
	private enum State
	{
		Start = 0,
		TopLevel = 1,
		Document = 2,
		Element = 3,
		Content = 4,
		B64Content = 5,
		B64Attribute = 6,
		AfterRootEle = 7,
		Attribute = 8,
		SpecialAttr = 9,
		EndDocument = 10,
		RootLevelAttr = 11,
		RootLevelSpecAttr = 12,
		RootLevelB64Attr = 13,
		AfterRootLevelAttr = 14,
		Closed = 15,
		Error = 16,
		StartContent = 101,
		StartContentEle = 102,
		StartContentB64 = 103,
		StartDoc = 104,
		StartDocEle = 106,
		EndAttrSEle = 107,
		EndAttrEEle = 108,
		EndAttrSCont = 109,
		EndAttrSAttr = 111,
		PostB64Cont = 112,
		PostB64Attr = 113,
		PostB64RootAttr = 114,
		StartFragEle = 115,
		StartFragCont = 116,
		StartFragB64 = 117,
		StartRootLevelAttr = 118,
	}

	[Token(Token = "0x2000075")]
	private enum Token
	{
		StartDocument = 0,
		EndDocument = 1,
		PI = 2,
		Comment = 3,
		Dtd = 4,
		StartElement = 5,
		EndElement = 6,
		StartAttribute = 7,
		EndAttribute = 8,
		Text = 9,
		CData = 10,
		AtomicValue = 11,
		Base64 = 12,
		RawData = 13,
		Whitespace = 14,
	}

	[Token(Token = "0x400033C")]
	internal static readonly String[] stateName; //Field offset: 0x0
	[Token(Token = "0x400033D")]
	internal static readonly String[] tokenName; //Field offset: 0x8
	[Token(Token = "0x400033E")]
	private static WriteState[] state2WriteState; //Field offset: 0x10
	[Token(Token = "0x400033F")]
	private static readonly State[] StateTableDocument; //Field offset: 0x18
	[Token(Token = "0x4000340")]
	private static readonly State[] StateTableAuto; //Field offset: 0x20
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000323")]
	private XmlWriter writer; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000324")]
	private XmlRawWriter rawWriter; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000325")]
	private IXmlNamespaceResolver predefinedNamespaces; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000326")]
	private Namespace[] nsStack; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000327")]
	private int nsTop; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000328")]
	private Dictionary<String, Int32> nsHashtable; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000329")]
	private bool useNsHashtable; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x400032A")]
	private ElementScope[] elemScopeStack; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x400032B")]
	private int elemTop; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x400032C")]
	private AttrName[] attrStack; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x400032D")]
	private int attrCount; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x400032E")]
	private Dictionary<String, Int32> attrHashTable; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x400032F")]
	private SpecialAttribute specAttr; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4000330")]
	private AttributeValueCache attrValueCache; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x4000331")]
	private string curDeclPrefix; //Field offset: 0x88
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x4000332")]
	private State[] stateTable; //Field offset: 0x90
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x4000333")]
	private State currentState; //Field offset: 0x98
	[FieldOffset(Offset = "0x9C")]
	[Token(Token = "0x4000334")]
	private bool checkCharacters; //Field offset: 0x9C
	[FieldOffset(Offset = "0x9D")]
	[Token(Token = "0x4000335")]
	private bool omitDuplNamespaces; //Field offset: 0x9D
	[FieldOffset(Offset = "0x9E")]
	[Token(Token = "0x4000336")]
	private bool writeEndDocumentOnClose; //Field offset: 0x9E
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x4000337")]
	private ConformanceLevel conformanceLevel; //Field offset: 0xA0
	[FieldOffset(Offset = "0xA4")]
	[Token(Token = "0x4000338")]
	private bool dtdWritten; //Field offset: 0xA4
	[FieldOffset(Offset = "0xA5")]
	[Token(Token = "0x4000339")]
	private bool xmlDeclFollows; //Field offset: 0xA5
	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x400033A")]
	private XmlCharType xmlCharType; //Field offset: 0xA8
	[FieldOffset(Offset = "0xB0")]
	[Token(Token = "0x400033B")]
	private SecureStringHasher hasher; //Field offset: 0xB0

	[Token(Token = "0x17000166")]
	private bool InBase64
	{
		[Address(RVA = "0x1623128", Offset = "0x1623128", Length = "0x1C")]
		[Token(Token = "0x6000645")]
		private get { } //Length: 28
	}

	[Token(Token = "0x17000167")]
	private bool IsClosedOrErrorState
	{
		[Address(RVA = "0x16236A0", Offset = "0x16236A0", Length = "0x10")]
		[Token(Token = "0x6000659")]
		private get { } //Length: 16
	}

	[Token(Token = "0x17000164")]
	internal XmlRawWriter RawWriter
	{
		[Address(RVA = "0x16236B0", Offset = "0x16236B0", Length = "0x8")]
		[Token(Token = "0x6000643")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000165")]
	private bool SaveAttrValue
	{
		[Address(RVA = "0x16221B0", Offset = "0x16221B0", Length = "0x10")]
		[Token(Token = "0x6000644")]
		private get { } //Length: 16
	}

	[Token(Token = "0x17000163")]
	public virtual WriteState WriteState
	{
		[Address(RVA = "0x161E894", Offset = "0x161E894", Length = "0x94")]
		[Token(Token = "0x6000628")]
		 get { } //Length: 148
	}

	[Address(RVA = "0x16241F8", Offset = "0x16241F8", Length = "0x5CC")]
	[Token(Token = "0x600065C")]
	private static XmlWellFormedWriter() { }

	[Address(RVA = "0x161E440", Offset = "0x161E440", Length = "0x400")]
	[Token(Token = "0x6000627")]
	internal XmlWellFormedWriter(XmlWriter writer, XmlWriterSettings settings) { }

	[Address(RVA = "0x1620C34", Offset = "0x1620C34", Length = "0x27C")]
	[Token(Token = "0x600065A")]
	private void AddAttribute(string prefix, string localName, string namespaceName) { }

	[Address(RVA = "0x16237A0", Offset = "0x16237A0", Length = "0x180")]
	[Token(Token = "0x600064B")]
	private void AddNamespace(string prefix, string ns, NamespaceKind kind) { }

	[Address(RVA = "0x1624094", Offset = "0x1624094", Length = "0x164")]
	[Token(Token = "0x600065B")]
	private void AddToAttrHashTable(int attributeIndex) { }

	[Address(RVA = "0x1623A30", Offset = "0x1623A30", Length = "0xEC")]
	[Token(Token = "0x600064C")]
	private void AddToNamespaceHashtable(int namespaceIndex) { }

	[Address(RVA = "0x161EC44", Offset = "0x161EC44", Length = "0x2E4")]
	[Token(Token = "0x6000650")]
	private void AdvanceState(Token token) { }

	[Address(RVA = "0x161F79C", Offset = "0x161F79C", Length = "0x100")]
	[Token(Token = "0x6000656")]
	private void CheckNCName(string ncname) { }

	[Address(RVA = "0x1622F50", Offset = "0x1622F50", Length = "0x1D8")]
	[Token(Token = "0x600063E")]
	public virtual void Close() { }

	[Address(RVA = "0x1623920", Offset = "0x1623920", Length = "0x110")]
	[Token(Token = "0x600064F")]
	private static XmlException DupAttrException(string prefix, string localName) { }

	[Address(RVA = "0x1623144", Offset = "0x1623144", Length = "0xB4")]
	[Token(Token = "0x600063F")]
	public virtual void Flush() { }

	[Address(RVA = "0x1620A3C", Offset = "0x1620A3C", Length = "0x134")]
	[Token(Token = "0x6000655")]
	private string GeneratePrefix() { }

	[Address(RVA = "0x1623128", Offset = "0x1623128", Length = "0x1C")]
	[Token(Token = "0x6000645")]
	private bool get_InBase64() { }

	[Address(RVA = "0x16236A0", Offset = "0x16236A0", Length = "0x10")]
	[Token(Token = "0x6000659")]
	private bool get_IsClosedOrErrorState() { }

	[Address(RVA = "0x16236B0", Offset = "0x16236B0", Length = "0x8")]
	[Token(Token = "0x6000643")]
	internal XmlRawWriter get_RawWriter() { }

	[Address(RVA = "0x16221B0", Offset = "0x16221B0", Length = "0x10")]
	[Token(Token = "0x6000644")]
	private bool get_SaveAttrValue() { }

	[Address(RVA = "0x161E894", Offset = "0x161E894", Length = "0x94")]
	[Token(Token = "0x6000628")]
	public virtual WriteState get_WriteState() { }

	[Address(RVA = "0x1623B1C", Offset = "0x1623B1C", Length = "0xA0")]
	[Token(Token = "0x6000652")]
	private static string GetStateName(State state) { }

	[Address(RVA = "0x1623F7C", Offset = "0x1623F7C", Length = "0x118")]
	[Token(Token = "0x6000657")]
	private static Exception InvalidCharsException(string name, int badCharIndex) { }

	[Address(RVA = "0x1620B70", Offset = "0x1620B70", Length = "0xC4")]
	[Token(Token = "0x6000654")]
	private string LookupLocalNamespace(string prefix) { }

	[Address(RVA = "0x161F89C", Offset = "0x161F89C", Length = "0x138")]
	[Token(Token = "0x6000653")]
	internal string LookupNamespace(string prefix) { }

	[Address(RVA = "0x16236C4", Offset = "0x16236C4", Length = "0xDC")]
	[Token(Token = "0x600064D")]
	private int LookupNamespaceIndex(string prefix) { }

	[Address(RVA = "0x16231F8", Offset = "0x16231F8", Length = "0x278")]
	[Token(Token = "0x6000640")]
	public virtual string LookupPrefix(string ns) { }

	[Address(RVA = "0x161FFE8", Offset = "0x161FFE8", Length = "0xE0")]
	[Token(Token = "0x600064E")]
	private void PopNamespaces(int indexFrom, int indexTo) { }

	[Address(RVA = "0x162173C", Offset = "0x162173C", Length = "0x4B8")]
	[Token(Token = "0x600064A")]
	private bool PushNamespaceExplicit(string prefix, string ns) { }

	[Address(RVA = "0x161F9D4", Offset = "0x161F9D4", Length = "0x408")]
	[Token(Token = "0x6000649")]
	private void PushNamespaceImplicit(string prefix, string ns) { }

	[Address(RVA = "0x16209B0", Offset = "0x16209B0", Length = "0x8C")]
	[Token(Token = "0x6000646")]
	private void SetSpecialAttribute(SpecialAttribute special) { }

	[Address(RVA = "0x1623D80", Offset = "0x1623D80", Length = "0xCC")]
	[Token(Token = "0x6000651")]
	private void StartElementContent() { }

	[Address(RVA = "0x16236B8", Offset = "0x16236B8", Length = "0xC")]
	[Token(Token = "0x6000648")]
	private void StartFragment() { }

	[Address(RVA = "0x1623BBC", Offset = "0x1623BBC", Length = "0x1C4")]
	[Token(Token = "0x6000658")]
	private void ThrowInvalidStateTransition(Token token, State currentState) { }

	[Address(RVA = "0x1622D20", Offset = "0x1622D20", Length = "0x230")]
	[Token(Token = "0x600063D")]
	public virtual void WriteBase64(Byte[] buffer, int index, int count) { }

	[Address(RVA = "0x1623574", Offset = "0x1623574", Length = "0x12C")]
	[Token(Token = "0x6000642")]
	public virtual void WriteBinHex(Byte[] buffer, int index, int count) { }

	[Address(RVA = "0x1621BF4", Offset = "0x1621BF4", Length = "0xE4")]
	[Token(Token = "0x6000632")]
	public virtual void WriteCData(string text) { }

	[Address(RVA = "0x16221C0", Offset = "0x16221C0", Length = "0x180")]
	[Token(Token = "0x6000636")]
	public virtual void WriteCharEntity(char ch) { }

	[Address(RVA = "0x162276C", Offset = "0x162276C", Length = "0x260")]
	[Token(Token = "0x600063A")]
	public virtual void WriteChars(Char[] buffer, int index, int count) { }

	[Address(RVA = "0x1621CD8", Offset = "0x1621CD8", Length = "0xE4")]
	[Token(Token = "0x6000633")]
	public virtual void WriteComment(string text) { }

	[Address(RVA = "0x161EF28", Offset = "0x161EF28", Length = "0x4B0")]
	[Token(Token = "0x600062C")]
	public virtual void WriteDocType(string name, string pubid, string sysid, string subset) { }

	[Address(RVA = "0x1620EB0", Offset = "0x1620EB0", Length = "0x88C")]
	[Token(Token = "0x6000631")]
	public virtual void WriteEndAttribute() { }

	[Address(RVA = "0x161EAF4", Offset = "0x161EAF4", Length = "0x150")]
	[Token(Token = "0x600062B")]
	public virtual void WriteEndDocument() { }

	[Address(RVA = "0x161FDDC", Offset = "0x161FDDC", Length = "0x1E0")]
	[Token(Token = "0x600062E")]
	public virtual void WriteEndElement() { }

	[Address(RVA = "0x162204C", Offset = "0x162204C", Length = "0x164")]
	[Token(Token = "0x6000635")]
	public virtual void WriteEntityRef(string name) { }

	[Address(RVA = "0x16200C8", Offset = "0x16200C8", Length = "0x1E0")]
	[Token(Token = "0x600062F")]
	public virtual void WriteFullEndElement() { }

	[Address(RVA = "0x1621DBC", Offset = "0x1621DBC", Length = "0x290")]
	[Token(Token = "0x6000634")]
	public virtual void WriteProcessingInstruction(string name, string text) { }

	[Address(RVA = "0x1622C2C", Offset = "0x1622C2C", Length = "0xF4")]
	[Token(Token = "0x600063C")]
	public virtual void WriteRaw(string data) { }

	[Address(RVA = "0x16229CC", Offset = "0x16229CC", Length = "0x260")]
	[Token(Token = "0x600063B")]
	public virtual void WriteRaw(Char[] buffer, int index, int count) { }

	[Address(RVA = "0x16202D4", Offset = "0x16202D4", Length = "0x6DC")]
	[Token(Token = "0x6000630")]
	public virtual void WriteStartAttribute(string prefix, string localName, string namespaceName) { }

	[Address(RVA = "0x161E928", Offset = "0x161E928", Length = "0x8")]
	[Token(Token = "0x6000629")]
	public virtual void WriteStartDocument() { }

	[Address(RVA = "0x161EAD8", Offset = "0x161EAD8", Length = "0x1C")]
	[Token(Token = "0x600062A")]
	public virtual void WriteStartDocument(bool standalone) { }

	[Address(RVA = "0x161E930", Offset = "0x161E930", Length = "0x1A8")]
	[Token(Token = "0x6000647")]
	private void WriteStartDocumentImpl(XmlStandalone standalone) { }

	[Address(RVA = "0x161F3D8", Offset = "0x161F3D8", Length = "0x3C4")]
	[Token(Token = "0x600062D")]
	public virtual void WriteStartElement(string prefix, string localName, string ns) { }

	[Address(RVA = "0x1622678", Offset = "0x1622678", Length = "0xF4")]
	[Token(Token = "0x6000639")]
	public virtual void WriteString(string text) { }

	[Address(RVA = "0x1622340", Offset = "0x1622340", Length = "0x184")]
	[Token(Token = "0x6000637")]
	public virtual void WriteSurrogateCharEntity(char lowChar, char highChar) { }

	[Address(RVA = "0x1623470", Offset = "0x1623470", Length = "0x104")]
	[Token(Token = "0x6000641")]
	public virtual void WriteValue(string value) { }

	[Address(RVA = "0x16224C4", Offset = "0x16224C4", Length = "0x1B4")]
	[Token(Token = "0x6000638")]
	public virtual void WriteWhitespace(string ws) { }

}

