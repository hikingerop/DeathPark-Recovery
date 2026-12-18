namespace System.Xml.Serialization;

[Token(Token = "0x200012C")]
public abstract class XmlSerializationWriter : XmlSerializationGeneratedCode
{
	[Token(Token = "0x200012D")]
	private class WriteCallbackInfo
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000690")]
		public Type Type; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000691")]
		public string TypeName; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000692")]
		public string TypeNs; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000693")]
		public XmlSerializationWriteCallback Callback; //Field offset: 0x28

		[Address(RVA = "0x167F108", Offset = "0x167F108", Length = "0x8")]
		[Token(Token = "0x6000D6C")]
		public WriteCallbackInfo() { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000688")]
	private ObjectIDGenerator idGenerator; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000689")]
	private int qnameCount; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x400068A")]
	private bool topLevelElement; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400068B")]
	private ArrayList namespaces; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400068C")]
	private XmlWriter writer; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400068D")]
	private Queue referencedElements; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400068E")]
	private Hashtable callbacks; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400068F")]
	private Hashtable serializedObjects; //Field offset: 0x40

	[Token(Token = "0x17000363")]
	protected XmlWriter Writer
	{
		[Address(RVA = "0x167C18C", Offset = "0x167C18C", Length = "0x8")]
		[Token(Token = "0x6000D3C")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x167C00C", Offset = "0x167C00C", Length = "0x68")]
	[Token(Token = "0x6000D3A")]
	protected XmlSerializationWriter() { }

	[Address(RVA = "0x167C194", Offset = "0x167C194", Length = "0xD4")]
	[Token(Token = "0x6000D3D")]
	protected void AddWriteCallback(Type type, string typeName, string typeNs, XmlSerializationWriteCallback callback) { }

	[Address(RVA = "0x167C644", Offset = "0x167C644", Length = "0x34")]
	[Token(Token = "0x6000D43")]
	private bool AlreadyQueued(object ob) { }

	[Address(RVA = "0x167D96C", Offset = "0x167D96C", Length = "0x78")]
	[Token(Token = "0x6000D5F")]
	private void CheckReferenceQueue() { }

	[Address(RVA = "0x167C268", Offset = "0x167C268", Length = "0x98")]
	[Token(Token = "0x6000D3E")]
	protected Exception CreateUnknownAnyElementException(string name, string ns) { }

	[Address(RVA = "0x167C300", Offset = "0x167C300", Length = "0x24")]
	[Token(Token = "0x6000D3F")]
	protected Exception CreateUnknownTypeException(object o) { }

	[Address(RVA = "0x167C324", Offset = "0x167C324", Length = "0x90")]
	[Token(Token = "0x6000D40")]
	protected Exception CreateUnknownTypeException(Type type) { }

	[Address(RVA = "0x167C3B4", Offset = "0x167C3B4", Length = "0xC0")]
	[Token(Token = "0x6000D41")]
	protected string FromXmlQualifiedName(XmlQualifiedName xmlQualifiedName) { }

	[Address(RVA = "0x167C18C", Offset = "0x167C18C", Length = "0x8")]
	[Token(Token = "0x6000D3C")]
	protected XmlWriter get_Writer() { }

	[Address(RVA = "0x167C534", Offset = "0x167C534", Length = "0x110")]
	[Token(Token = "0x6000D42")]
	private string GetId(object o, bool addToReferencesList) { }

	[Address(RVA = "0x167C678", Offset = "0x167C678", Length = "0x110")]
	[Token(Token = "0x6000D44")]
	private string GetNamespacePrefix(string ns) { }

	[Address(RVA = "0x167C474", Offset = "0x167C474", Length = "0xC0")]
	[Token(Token = "0x6000D45")]
	private string GetQualifiedName(string name, string ns) { }

	[Token(Token = "0x6000D46")]
	protected abstract void InitCallbacks() { }

	[Address(RVA = "0x167C074", Offset = "0x167C074", Length = "0x118")]
	[Token(Token = "0x6000D3B")]
	internal void Initialize(XmlWriter writer, XmlSerializerNamespaces nss) { }

	[Address(RVA = "0x167D9E4", Offset = "0x167D9E4", Length = "0xBC")]
	[Token(Token = "0x6000D5C")]
	private bool IsPrimitiveArray(TypeData td) { }

	[Address(RVA = "0x167C7A8", Offset = "0x167C7A8", Length = "0xC")]
	[Token(Token = "0x6000D47")]
	protected void TopLevelElement() { }

	[Address(RVA = "0x167DCB8", Offset = "0x167DCB8", Length = "0x2F4")]
	[Token(Token = "0x6000D5D")]
	private void WriteArray(object o, TypeData td) { }

	[Address(RVA = "0x167C7B4", Offset = "0x167C7B4", Length = "0x14")]
	[Token(Token = "0x6000D48")]
	protected void WriteAttribute(string localName, string ns, string value) { }

	[Address(RVA = "0x167C788", Offset = "0x167C788", Length = "0x20")]
	[Token(Token = "0x6000D49")]
	protected void WriteAttribute(string prefix, string localName, string ns, string value) { }

	[Address(RVA = "0x167C868", Offset = "0x167C868", Length = "0xF4")]
	[Token(Token = "0x6000D4B")]
	protected void WriteElementEncoded(XmlNode node, string name, string ns, bool isNullable, bool any) { }

	[Address(RVA = "0x167CA1C", Offset = "0x167CA1C", Length = "0xF4")]
	[Token(Token = "0x6000D4C")]
	protected void WriteElementLiteral(XmlNode node, string name, string ns, bool isNullable, bool any) { }

	[Address(RVA = "0x167CBD4", Offset = "0x167CBD4", Length = "0x8")]
	[Token(Token = "0x6000D4D")]
	protected void WriteElementQualifiedName(string localName, string ns, XmlQualifiedName value) { }

	[Address(RVA = "0x167CBDC", Offset = "0x167CBDC", Length = "0x11C")]
	[Token(Token = "0x6000D4E")]
	protected void WriteElementQualifiedName(string localName, string ns, XmlQualifiedName value, XmlQualifiedName xsiType) { }

	[Address(RVA = "0x167CDD8", Offset = "0x167CDD8", Length = "0x8")]
	[Token(Token = "0x6000D4F")]
	protected void WriteElementString(string localName, string ns, string value) { }

	[Address(RVA = "0x167CDE0", Offset = "0x167CDE0", Length = "0x150")]
	[Token(Token = "0x6000D50")]
	protected void WriteElementString(string localName, string ns, string value, XmlQualifiedName xsiType) { }

	[Address(RVA = "0x167CF30", Offset = "0x167CF30", Length = "0x40")]
	[Token(Token = "0x6000D52")]
	protected void WriteEndElement(object o) { }

	[Address(RVA = "0x167CDBC", Offset = "0x167CDBC", Length = "0x1C")]
	[Token(Token = "0x6000D51")]
	protected void WriteEndElement() { }

	[Address(RVA = "0x167CF70", Offset = "0x167CF70", Length = "0x3EC")]
	[Token(Token = "0x6000D53")]
	protected void WriteNamespaceDeclarations(XmlSerializerNamespaces xmlns) { }

	[Address(RVA = "0x167D35C", Offset = "0x167D35C", Length = "0xB8")]
	[Token(Token = "0x6000D54")]
	protected void WriteNullableQualifiedNameEncoded(string name, string ns, XmlQualifiedName value, XmlQualifiedName xsiType) { }

	[Address(RVA = "0x167D414", Offset = "0x167D414", Length = "0xB4")]
	[Token(Token = "0x6000D55")]
	protected void WriteNullableQualifiedNameLiteral(string name, string ns, XmlQualifiedName value) { }

	[Address(RVA = "0x167D4C8", Offset = "0x167D4C8", Length = "0xC")]
	[Token(Token = "0x6000D56")]
	protected void WriteNullableStringEncoded(string name, string ns, string value, XmlQualifiedName xsiType) { }

	[Address(RVA = "0x167D4D4", Offset = "0x167D4D4", Length = "0x10")]
	[Token(Token = "0x6000D57")]
	protected void WriteNullableStringLiteral(string name, string ns, string value) { }

	[Address(RVA = "0x167C95C", Offset = "0x167C95C", Length = "0xC0")]
	[Token(Token = "0x6000D58")]
	protected void WriteNullTagEncoded(string name, string ns) { }

	[Address(RVA = "0x167CB10", Offset = "0x167CB10", Length = "0xC4")]
	[Token(Token = "0x6000D59")]
	protected void WriteNullTagLiteral(string name, string ns) { }

	[Address(RVA = "0x167D4E4", Offset = "0x167D4E4", Length = "0x478")]
	[Token(Token = "0x6000D5A")]
	protected void WritePotentiallyReferencingElement(string n, string ns, object o, Type ambientType, bool suppressReference, bool isNullable) { }

	[Address(RVA = "0x167DAA0", Offset = "0x167DAA0", Length = "0x218")]
	[Token(Token = "0x6000D5B")]
	protected void WriteReferencedElements() { }

	[Address(RVA = "0x167DFAC", Offset = "0x167DFAC", Length = "0x15C")]
	[Token(Token = "0x6000D5E")]
	protected void WriteReferencingElement(string n, string ns, object o, bool isNullable) { }

	[Address(RVA = "0x167E108", Offset = "0x167E108", Length = "0x8")]
	[Token(Token = "0x6000D60")]
	protected void WriteSerializable(IXmlSerializable serializable, string name, string ns, bool isNullable) { }

	[Address(RVA = "0x167E110", Offset = "0x167E110", Length = "0x1B4")]
	[Token(Token = "0x6000D61")]
	protected void WriteSerializable(IXmlSerializable serializable, string name, string ns, bool isNullable, bool wrapped) { }

	[Address(RVA = "0x167E2C4", Offset = "0x167E2C4", Length = "0x48")]
	[Token(Token = "0x6000D62")]
	protected void WriteStartDocument() { }

	[Address(RVA = "0x167CCF8", Offset = "0x167CCF8", Length = "0x10")]
	[Token(Token = "0x6000D63")]
	protected void WriteStartElement(string name, string ns) { }

	[Address(RVA = "0x167D95C", Offset = "0x167D95C", Length = "0x10")]
	[Token(Token = "0x6000D64")]
	protected void WriteStartElement(string name, string ns, bool writePrefixed) { }

	[Address(RVA = "0x167E314", Offset = "0x167E314", Length = "0xC")]
	[Token(Token = "0x6000D65")]
	protected void WriteStartElement(string name, string ns, object o) { }

	[Address(RVA = "0x167E30C", Offset = "0x167E30C", Length = "0x8")]
	[Token(Token = "0x6000D66")]
	protected void WriteStartElement(string name, string ns, object o, bool writePrefixed) { }

	[Address(RVA = "0x167E320", Offset = "0x167E320", Length = "0x864")]
	[Token(Token = "0x6000D67")]
	private void WriteStartElement(string name, string ns, object o, bool writePrefixed, ICollection namespaces) { }

	[Address(RVA = "0x167EB84", Offset = "0x167EB84", Length = "0x2CC")]
	[Token(Token = "0x6000D68")]
	protected void WriteTypedPrimitive(string name, string ns, object o, bool xsiType) { }

	[Address(RVA = "0x167EE50", Offset = "0x167EE50", Length = "0x28")]
	[Token(Token = "0x6000D69")]
	protected void WriteValue(string value) { }

	[Address(RVA = "0x167EE78", Offset = "0x167EE78", Length = "0x290")]
	[Token(Token = "0x6000D6A")]
	protected void WriteXmlAttribute(XmlNode node, object container) { }

	[Address(RVA = "0x167C7C8", Offset = "0x167C7C8", Length = "0xA0")]
	[Token(Token = "0x6000D4A")]
	private void WriteXmlNode(XmlNode node) { }

	[Address(RVA = "0x167CD08", Offset = "0x167CD08", Length = "0xB4")]
	[Token(Token = "0x6000D6B")]
	protected void WriteXsiType(string name, string ns) { }

}

