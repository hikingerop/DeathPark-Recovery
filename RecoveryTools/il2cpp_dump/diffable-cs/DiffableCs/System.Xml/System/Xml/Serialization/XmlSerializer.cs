namespace System.Xml.Serialization;

[Token(Token = "0x2000130")]
public class XmlSerializer
{
	[Token(Token = "0x2000131")]
	public class SerializerData
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40006A4")]
		public MethodInfo ReaderMethod; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40006A5")]
		public Type WriterType; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40006A6")]
		public MethodInfo WriterMethod; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40006A7")]
		public XmlSerializerImplementation Implementation; //Field offset: 0x28

		[Address(RVA = "0x1686514", Offset = "0x1686514", Length = "0xCC")]
		[Token(Token = "0x6000D9B")]
		public XmlSerializationWriter CreateWriter() { }

	}

	[Token(Token = "0x4000698")]
	private static int generationThreshold; //Field offset: 0x0
	[Token(Token = "0x4000699")]
	private static bool backgroundGeneration; //Field offset: 0x4
	[Token(Token = "0x400069A")]
	private static bool deleteTempFiles; //Field offset: 0x5
	[Token(Token = "0x400069B")]
	private static bool generatorFallback; //Field offset: 0x6
	[Token(Token = "0x400069F")]
	private static Hashtable serializerTypes; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400069C")]
	private bool customSerializer; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400069D")]
	private XmlMapping typeMapping; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400069E")]
	private SerializerData serializerData; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40006A0")]
	private UnreferencedObjectEventHandler onUnreferencedObject; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40006A1")]
	private XmlAttributeEventHandler onUnknownAttribute; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40006A2")]
	private XmlElementEventHandler onUnknownElement; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40006A3")]
	private XmlNodeEventHandler onUnknownNode; //Field offset: 0x40

	[Token(Token = "0x17000364")]
	internal XmlMapping Mapping
	{
		[Address(RVA = "0x1685830", Offset = "0x1685830", Length = "0x8")]
		[Token(Token = "0x6000D8B")]
		internal get { } //Length: 8
	}

	[Address(RVA = "0x1685610", Offset = "0x1685610", Length = "0xA4")]
	[Token(Token = "0x6000D89")]
	private static XmlSerializer() { }

	[Address(RVA = "0x16856B4", Offset = "0x16856B4", Length = "0x17C")]
	[Token(Token = "0x6000D8A")]
	public XmlSerializer(Type type, XmlAttributeOverrides overrides, Type[] extraTypes, XmlRootAttribute root, string defaultNamespace) { }

	[Address(RVA = "0x16858D8", Offset = "0x16858D8", Length = "0x38")]
	[Token(Token = "0x6000D90")]
	protected override XmlSerializationReader CreateReader() { }

	[Address(RVA = "0x1685A4C", Offset = "0x1685A4C", Length = "0x5C")]
	[Token(Token = "0x6000D9A")]
	private XmlSerializationReader CreateReader(XmlMapping typeMapping) { }

	[Address(RVA = "0x1686314", Offset = "0x1686314", Length = "0x200")]
	[Token(Token = "0x6000D99")]
	private XmlSerializationWriter CreateWriter(XmlMapping typeMapping) { }

	[Address(RVA = "0x1685910", Offset = "0x1685910", Length = "0x38")]
	[Token(Token = "0x6000D91")]
	protected override XmlSerializationWriter CreateWriter() { }

	[Address(RVA = "0x1685948", Offset = "0x1685948", Length = "0x94")]
	[Token(Token = "0x6000D92")]
	public object Deserialize(TextReader textReader) { }

	[Address(RVA = "0x16859DC", Offset = "0x16859DC", Length = "0x70")]
	[Token(Token = "0x6000D93")]
	public object Deserialize(XmlReader xmlReader) { }

	[Address(RVA = "0x1685AA8", Offset = "0x1685AA8", Length = "0x2D8")]
	[Token(Token = "0x6000D94")]
	protected override object Deserialize(XmlSerializationReader reader) { }

	[Address(RVA = "0x1685830", Offset = "0x1685830", Length = "0x8")]
	[Token(Token = "0x6000D8B")]
	internal XmlMapping get_Mapping() { }

	[Address(RVA = "0x1685838", Offset = "0x1685838", Length = "0x28")]
	[Token(Token = "0x6000D8C")]
	internal override void OnUnknownAttribute(XmlAttributeEventArgs e) { }

	[Address(RVA = "0x1685860", Offset = "0x1685860", Length = "0x28")]
	[Token(Token = "0x6000D8D")]
	internal override void OnUnknownElement(XmlElementEventArgs e) { }

	[Address(RVA = "0x1685888", Offset = "0x1685888", Length = "0x28")]
	[Token(Token = "0x6000D8E")]
	internal override void OnUnknownNode(XmlNodeEventArgs e) { }

	[Address(RVA = "0x16858B0", Offset = "0x16858B0", Length = "0x28")]
	[Token(Token = "0x6000D8F")]
	internal override void OnUnreferencedObject(UnreferencedObjectEventArgs e) { }

	[Address(RVA = "0x1685D80", Offset = "0x1685D80", Length = "0x1E8")]
	[Token(Token = "0x6000D95")]
	protected override void Serialize(object o, XmlSerializationWriter writer) { }

	[Address(RVA = "0x1685F68", Offset = "0x1685F68", Length = "0x90")]
	[Token(Token = "0x6000D96")]
	public void Serialize(TextWriter textWriter, object o) { }

	[Address(RVA = "0x168630C", Offset = "0x168630C", Length = "0x8")]
	[Token(Token = "0x6000D97")]
	public void Serialize(XmlWriter xmlWriter, object o) { }

	[Address(RVA = "0x1685FF8", Offset = "0x1685FF8", Length = "0x314")]
	[Token(Token = "0x6000D98")]
	public void Serialize(XmlWriter xmlWriter, object o, XmlSerializerNamespaces namespaces) { }

}

