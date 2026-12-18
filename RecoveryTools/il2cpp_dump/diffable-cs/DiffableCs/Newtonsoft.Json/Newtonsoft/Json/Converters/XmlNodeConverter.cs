namespace Newtonsoft.Json.Converters;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x200011D")]
public class XmlNodeConverter : JsonConverter
{
	[Token(Token = "0x40003B2")]
	internal static readonly List<IXmlNode> EmptyChildNodes; //Field offset: 0x0
	[Token(Token = "0x40003B3")]
	private const string TextName = "#text"; //Field offset: 0x0
	[Token(Token = "0x40003B4")]
	private const string CommentName = "#comment"; //Field offset: 0x0
	[Token(Token = "0x40003B5")]
	private const string CDataName = "#cdata-section"; //Field offset: 0x0
	[Token(Token = "0x40003B6")]
	private const string WhitespaceName = "#whitespace"; //Field offset: 0x0
	[Token(Token = "0x40003B7")]
	private const string SignificantWhitespaceName = "#significant-whitespace"; //Field offset: 0x0
	[Token(Token = "0x40003B8")]
	private const string DeclarationName = "?xml"; //Field offset: 0x0
	[Token(Token = "0x40003B9")]
	private const string JsonNamespaceUri = "http://james.newtonking.com/projects/json"; //Field offset: 0x0
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Nullable(2)]
	[Token(Token = "0x40003BA")]
	private string <DeserializeRootElementName>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40003BB")]
	private bool <WriteArrayAttribute>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[FieldOffset(Offset = "0x19")]
	[Token(Token = "0x40003BC")]
	private bool <OmitRootObject>k__BackingField; //Field offset: 0x19
	[CompilerGenerated]
	[FieldOffset(Offset = "0x1A")]
	[Token(Token = "0x40003BD")]
	private bool <EncodeSpecialCharacters>k__BackingField; //Field offset: 0x1A

	[Nullable(2)]
	[Token(Token = "0x170001AC")]
	public string DeserializeRootElementName
	{
		[Address(RVA = "0x1394B30", Offset = "0x1394B30", Length = "0x8")]
		[CompilerGenerated]
		[NullableContext(2)]
		[Token(Token = "0x60008E0")]
		 get { } //Length: 8
		[Address(RVA = "0x1394B38", Offset = "0x1394B38", Length = "0x8")]
		[CompilerGenerated]
		[NullableContext(2)]
		[Token(Token = "0x60008E1")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170001AF")]
	public bool EncodeSpecialCharacters
	{
		[Address(RVA = "0x1394B60", Offset = "0x1394B60", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60008E6")]
		 get { } //Length: 8
		[Address(RVA = "0x1394B68", Offset = "0x1394B68", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60008E7")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170001AE")]
	public bool OmitRootObject
	{
		[Address(RVA = "0x1394B50", Offset = "0x1394B50", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60008E4")]
		 get { } //Length: 8
		[Address(RVA = "0x1394B58", Offset = "0x1394B58", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60008E5")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170001AD")]
	public bool WriteArrayAttribute
	{
		[Address(RVA = "0x1394B40", Offset = "0x1394B40", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60008E2")]
		 get { } //Length: 8
		[Address(RVA = "0x1394B48", Offset = "0x1394B48", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60008E3")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x139D364", Offset = "0x139D364", Length = "0x8C")]
	[Token(Token = "0x6000907")]
	private static XmlNodeConverter() { }

	[Address(RVA = "0x139D35C", Offset = "0x139D35C", Length = "0x8")]
	[Token(Token = "0x6000906")]
	public XmlNodeConverter() { }

	[Address(RVA = "0x139BFA8", Offset = "0x139BFA8", Length = "0x37C")]
	[Token(Token = "0x60008F7")]
	private static void AddAttribute(JsonReader reader, IXmlDocument document, IXmlNode currentNode, string propertyName, string attributeName, XmlNamespaceManager manager, string attributePrefix) { }

	[Address(RVA = "0x139CDA0", Offset = "0x139CDA0", Length = "0x340")]
	[Token(Token = "0x60008FA")]
	private void AddJsonArrayAttribute(IXmlElement element, IXmlDocument document) { }

	[Address(RVA = "0x13985DC", Offset = "0x13985DC", Length = "0x318")]
	[Token(Token = "0x60008F2")]
	private static bool AllSameName(IXmlNode node) { }

	[Address(RVA = "0x139D1B4", Offset = "0x139D1B4", Length = "0xA8")]
	[Token(Token = "0x6000903")]
	public virtual bool CanConvert(Type valueType) { }

	[Address(RVA = "0x139A578", Offset = "0x139A578", Length = "0x708")]
	[Token(Token = "0x60008F8")]
	private static string ConvertTokenToXmlValue(JsonReader reader) { }

	[Address(RVA = "0x139B118", Offset = "0x139B118", Length = "0x3D8")]
	[Token(Token = "0x60008FE")]
	private void CreateDocumentType(JsonReader reader, IXmlDocument document, IXmlNode currentNode) { }

	[Address(RVA = "0x139CBB4", Offset = "0x139CBB4", Length = "0x1EC")]
	[Token(Token = "0x60008FF")]
	private IXmlElement CreateElement(string elementName, IXmlDocument document, string elementPrefix, XmlNamespaceManager manager) { }

	[Address(RVA = "0x139C324", Offset = "0x139C324", Length = "0x890")]
	[Token(Token = "0x60008F6")]
	private void CreateElement(JsonReader reader, IXmlDocument document, IXmlNode currentNode, string elementName, XmlNamespaceManager manager, string elementPrefix, Dictionary<String, String> attributeNameValues) { }

	[Address(RVA = "0x139AC80", Offset = "0x139AC80", Length = "0x498")]
	[Token(Token = "0x60008FD")]
	private void CreateInstruction(JsonReader reader, IXmlDocument document, IXmlNode currentNode, string propertyName) { }

	[Address(RVA = "0x13997E8", Offset = "0x13997E8", Length = "0x7E4")]
	[Token(Token = "0x6000900")]
	private void DeserializeNode(JsonReader reader, IXmlDocument document, XmlNamespaceManager manager, IXmlNode currentNode) { }

	[Address(RVA = "0x1399FCC", Offset = "0x1399FCC", Length = "0x5AC")]
	[Token(Token = "0x60008F4")]
	private void DeserializeValue(JsonReader reader, IXmlDocument document, XmlNamespaceManager manager, string propertyName, IXmlNode currentNode) { }

	[Address(RVA = "0x1394B30", Offset = "0x1394B30", Length = "0x8")]
	[CompilerGenerated]
	[NullableContext(2)]
	[Token(Token = "0x60008E0")]
	public string get_DeserializeRootElementName() { }

	[Address(RVA = "0x1394B60", Offset = "0x1394B60", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60008E6")]
	public bool get_EncodeSpecialCharacters() { }

	[Address(RVA = "0x1394B50", Offset = "0x1394B50", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60008E4")]
	public bool get_OmitRootObject() { }

	[Address(RVA = "0x1394B40", Offset = "0x1394B40", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60008E2")]
	public bool get_WriteArrayAttribute() { }

	[Address(RVA = "0x1396FC8", Offset = "0x1396FC8", Length = "0x484")]
	[Token(Token = "0x60008EC")]
	private string GetPropertyName(IXmlNode node, XmlNamespaceManager manager) { }

	[Address(RVA = "0x139744C", Offset = "0x139744C", Length = "0x3EC")]
	[Token(Token = "0x60008ED")]
	private bool IsArray(IXmlNode node) { }

	[Address(RVA = "0x139D0E0", Offset = "0x139D0E0", Length = "0xD4")]
	[Token(Token = "0x6000901")]
	private bool IsNamespaceAttribute(string attributeName, out string prefix) { }

	[Address(RVA = "0x139D2DC", Offset = "0x139D2DC", Length = "0x80")]
	[Token(Token = "0x6000905")]
	private bool IsXmlNode(Type valueType) { }

	[Address(RVA = "0x139D25C", Offset = "0x139D25C", Length = "0x80")]
	[Token(Token = "0x6000904")]
	private bool IsXObject(Type valueType) { }

	[Address(RVA = "0x1394DD4", Offset = "0x1394DD4", Length = "0x6F4")]
	[Token(Token = "0x60008EA")]
	private void PushParentNamespaces(IXmlNode node, XmlNamespaceManager manager) { }

	[Address(RVA = "0x139B4F0", Offset = "0x139B4F0", Length = "0x400")]
	[Token(Token = "0x60008F9")]
	private void ReadArrayElements(JsonReader reader, IXmlDocument document, string propertyName, IXmlNode currentNode, XmlNamespaceManager manager) { }

	[Address(RVA = "0x139B930", Offset = "0x139B930", Length = "0x678")]
	[Token(Token = "0x60008FC")]
	private Dictionary<String, String> ReadAttributeElements(JsonReader reader, XmlNamespaceManager manager) { }

	[Address(RVA = "0x13994A0", Offset = "0x13994A0", Length = "0x348")]
	[Token(Token = "0x60008F5")]
	private void ReadElement(JsonReader reader, IXmlDocument document, IXmlNode currentNode, string propertyName, XmlNamespaceManager manager) { }

	[Address(RVA = "0x1398C54", Offset = "0x1398C54", Length = "0x84C")]
	[Token(Token = "0x60008F3")]
	public virtual object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer) { }

	[Address(RVA = "0x1396C3C", Offset = "0x1396C3C", Length = "0x38C")]
	[Token(Token = "0x60008EB")]
	private string ResolveFullName(IXmlNode node, XmlNamespaceManager manager) { }

	[Address(RVA = "0x1397838", Offset = "0x1397838", Length = "0xB5C")]
	[Token(Token = "0x60008EE")]
	private void SerializeGroupedNodes(JsonWriter writer, IXmlNode node, XmlNamespaceManager manager, bool writePropertyName) { }

	[Address(RVA = "0x13954C8", Offset = "0x13954C8", Length = "0x1774")]
	[Token(Token = "0x60008F1")]
	private void SerializeNode(JsonWriter writer, IXmlNode node, XmlNamespaceManager manager, bool writePropertyName) { }

	[Address(RVA = "0x1394B38", Offset = "0x1394B38", Length = "0x8")]
	[CompilerGenerated]
	[NullableContext(2)]
	[Token(Token = "0x60008E1")]
	public void set_DeserializeRootElementName(string value) { }

	[Address(RVA = "0x1394B68", Offset = "0x1394B68", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60008E7")]
	public void set_EncodeSpecialCharacters(bool value) { }

	[Address(RVA = "0x1394B58", Offset = "0x1394B58", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60008E5")]
	public void set_OmitRootObject(bool value) { }

	[Address(RVA = "0x1394B48", Offset = "0x1394B48", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60008E3")]
	public void set_WriteArrayAttribute(bool value) { }

	[Address(RVA = "0x139B8F0", Offset = "0x139B8F0", Length = "0x40")]
	[Token(Token = "0x60008FB")]
	private bool ShouldReadInto(JsonReader reader) { }

	[Address(RVA = "0x13988F4", Offset = "0x13988F4", Length = "0x360")]
	[Token(Token = "0x6000902")]
	private bool ValueAttributes(List<IXmlNode> c) { }

	[Address(RVA = "0x1394CBC", Offset = "0x1394CBC", Length = "0x118")]
	[Token(Token = "0x60008E9")]
	private IXmlNode WrapXml(object value) { }

	[Address(RVA = "0x139850C", Offset = "0x139850C", Length = "0xD0")]
	[Token(Token = "0x60008F0")]
	private void WriteGroupedNodes(JsonWriter writer, XmlNamespaceManager manager, bool writePropertyName, IXmlNode node, string elementNames) { }

	[Address(RVA = "0x1398394", Offset = "0x1398394", Length = "0x178")]
	[Token(Token = "0x60008EF")]
	private void WriteGroupedNodes(JsonWriter writer, XmlNamespaceManager manager, bool writePropertyName, List<IXmlNode> groupedNodes, string elementNames) { }

	[Address(RVA = "0x1394B70", Offset = "0x1394B70", Length = "0x14C")]
	[Token(Token = "0x60008E8")]
	public virtual void WriteJson(JsonWriter writer, object value, JsonSerializer serializer) { }

}

