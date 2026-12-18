namespace System.Xml.Serialization;

[MonoTODO]
[Token(Token = "0x2000123")]
public abstract class XmlSerializationReader : XmlSerializationGeneratedCode
{
	[Token(Token = "0x2000125")]
	internal class CollectionFixup
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000675")]
		private XmlSerializationCollectionFixupCallback callback; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000676")]
		private object collection; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000677")]
		private object collectionItems; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000678")]
		private string id; //Field offset: 0x28

		[Token(Token = "0x17000359")]
		public XmlSerializationCollectionFixupCallback Callback
		{
			[Address(RVA = "0x1676940", Offset = "0x1676940", Length = "0x8")]
			[Token(Token = "0x6000D00")]
			 get { } //Length: 8
		}

		[Token(Token = "0x1700035A")]
		public object Collection
		{
			[Address(RVA = "0x1676948", Offset = "0x1676948", Length = "0x8")]
			[Token(Token = "0x6000D01")]
			 get { } //Length: 8
		}

		[Token(Token = "0x1700035C")]
		public internal object CollectionItems
		{
			[Address(RVA = "0x1676958", Offset = "0x1676958", Length = "0x8")]
			[Token(Token = "0x6000D03")]
			 get { } //Length: 8
			[Address(RVA = "0x1676960", Offset = "0x1676960", Length = "0x8")]
			[Token(Token = "0x6000D04")]
			internal set { } //Length: 8
		}

		[Token(Token = "0x1700035B")]
		internal object Id
		{
			[Address(RVA = "0x1676950", Offset = "0x1676950", Length = "0x8")]
			[Token(Token = "0x6000D02")]
			internal get { } //Length: 8
		}

		[Address(RVA = "0x1676904", Offset = "0x1676904", Length = "0x3C")]
		[Token(Token = "0x6000CFF")]
		internal CollectionFixup(object collection, XmlSerializationCollectionFixupCallback callback, string id) { }

		[Address(RVA = "0x1676940", Offset = "0x1676940", Length = "0x8")]
		[Token(Token = "0x6000D00")]
		public XmlSerializationCollectionFixupCallback get_Callback() { }

		[Address(RVA = "0x1676948", Offset = "0x1676948", Length = "0x8")]
		[Token(Token = "0x6000D01")]
		public object get_Collection() { }

		[Address(RVA = "0x1676958", Offset = "0x1676958", Length = "0x8")]
		[Token(Token = "0x6000D03")]
		public object get_CollectionItems() { }

		[Address(RVA = "0x1676950", Offset = "0x1676950", Length = "0x8")]
		[Token(Token = "0x6000D02")]
		internal object get_Id() { }

		[Address(RVA = "0x1676960", Offset = "0x1676960", Length = "0x8")]
		[Token(Token = "0x6000D04")]
		internal void set_CollectionItems(object value) { }

	}

	[Token(Token = "0x2000127")]
	private class CollectionItemFixup
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400067C")]
		private Array list; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400067D")]
		private int index; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400067E")]
		private string id; //Field offset: 0x20

		[Token(Token = "0x17000360")]
		public Array Collection
		{
			[Address(RVA = "0x1676A00", Offset = "0x1676A00", Length = "0x8")]
			[Token(Token = "0x6000D0A")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000362")]
		public string Id
		{
			[Address(RVA = "0x1676A10", Offset = "0x1676A10", Length = "0x8")]
			[Token(Token = "0x6000D0C")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000361")]
		public int Index
		{
			[Address(RVA = "0x1676A08", Offset = "0x1676A08", Length = "0x8")]
			[Token(Token = "0x6000D0B")]
			 get { } //Length: 8
		}

		[Address(RVA = "0x1674E30", Offset = "0x1674E30", Length = "0x40")]
		[Token(Token = "0x6000D09")]
		public CollectionItemFixup(Array list, int index, string id) { }

		[Address(RVA = "0x1676A00", Offset = "0x1676A00", Length = "0x8")]
		[Token(Token = "0x6000D0A")]
		public Array get_Collection() { }

		[Address(RVA = "0x1676A10", Offset = "0x1676A10", Length = "0x8")]
		[Token(Token = "0x6000D0C")]
		public string get_Id() { }

		[Address(RVA = "0x1676A08", Offset = "0x1676A08", Length = "0x8")]
		[Token(Token = "0x6000D0B")]
		public int get_Index() { }

	}

	[Token(Token = "0x2000126")]
	internal class Fixup
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000679")]
		private object source; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400067A")]
		private String[] ids; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400067B")]
		private XmlSerializationFixupCallback callback; //Field offset: 0x20

		[Token(Token = "0x1700035D")]
		public XmlSerializationFixupCallback Callback
		{
			[Address(RVA = "0x16769E8", Offset = "0x16769E8", Length = "0x8")]
			[Token(Token = "0x6000D06")]
			 get { } //Length: 8
		}

		[Token(Token = "0x1700035E")]
		public String[] Ids
		{
			[Address(RVA = "0x16769F0", Offset = "0x16769F0", Length = "0x8")]
			[Token(Token = "0x6000D07")]
			 get { } //Length: 8
		}

		[Token(Token = "0x1700035F")]
		public object Source
		{
			[Address(RVA = "0x16769F8", Offset = "0x16769F8", Length = "0x8")]
			[Token(Token = "0x6000D08")]
			 get { } //Length: 8
		}

		[Address(RVA = "0x1676968", Offset = "0x1676968", Length = "0x80")]
		[Token(Token = "0x6000D05")]
		public Fixup(object o, XmlSerializationFixupCallback callback, int count) { }

		[Address(RVA = "0x16769E8", Offset = "0x16769E8", Length = "0x8")]
		[Token(Token = "0x6000D06")]
		public XmlSerializationFixupCallback get_Callback() { }

		[Address(RVA = "0x16769F0", Offset = "0x16769F0", Length = "0x8")]
		[Token(Token = "0x6000D07")]
		public String[] get_Ids() { }

		[Address(RVA = "0x16769F8", Offset = "0x16769F8", Length = "0x8")]
		[Token(Token = "0x6000D08")]
		public object get_Source() { }

	}

	[Token(Token = "0x2000124")]
	private class WriteCallbackInfo
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000671")]
		public Type Type; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000672")]
		public string TypeName; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000673")]
		public string TypeNs; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000674")]
		public XmlSerializationReadCallback Callback; //Field offset: 0x28

		[Address(RVA = "0x1672BD8", Offset = "0x1672BD8", Length = "0x8")]
		[Token(Token = "0x6000CFE")]
		public WriteCallbackInfo() { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000658")]
	private XmlDocument document; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000659")]
	private XmlReader reader; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400065A")]
	private ArrayList fixups; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400065B")]
	private Hashtable collFixups; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400065C")]
	private ArrayList collItemFixups; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400065D")]
	private Hashtable typesCallbacks; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400065E")]
	private ArrayList noIDTargets; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x400065F")]
	private Hashtable targets; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000660")]
	private Hashtable delayedListFixups; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000661")]
	private XmlSerializer eventSource; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000662")]
	private int delayedFixupId; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000663")]
	private Hashtable referencedObjects; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000664")]
	private int readCount; //Field offset: 0x70
	[FieldOffset(Offset = "0x74")]
	[Token(Token = "0x4000665")]
	private int whileIterationCount; //Field offset: 0x74
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000666")]
	private string w3SchemaNS; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4000667")]
	private string w3InstanceNS; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x4000668")]
	private string w3InstanceNS2000; //Field offset: 0x88
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x4000669")]
	private string w3InstanceNS1999; //Field offset: 0x90
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x400066A")]
	private string soapNS; //Field offset: 0x98
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x400066B")]
	private string wsdlNS; //Field offset: 0xA0
	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x400066C")]
	private string nullX; //Field offset: 0xA8
	[FieldOffset(Offset = "0xB0")]
	[Token(Token = "0x400066D")]
	private string nil; //Field offset: 0xB0
	[FieldOffset(Offset = "0xB8")]
	[Token(Token = "0x400066E")]
	private string typeX; //Field offset: 0xB8
	[FieldOffset(Offset = "0xC0")]
	[Token(Token = "0x400066F")]
	private string arrayType; //Field offset: 0xC0
	[FieldOffset(Offset = "0xC8")]
	[Token(Token = "0x4000670")]
	private XmlQualifiedName arrayQName; //Field offset: 0xC8

	[Token(Token = "0x17000357")]
	protected XmlDocument Document
	{
		[Address(RVA = "0x1672920", Offset = "0x1672920", Length = "0x8C")]
		[Token(Token = "0x6000CCF")]
		 get { } //Length: 140
	}

	[Token(Token = "0x17000358")]
	protected XmlReader Reader
	{
		[Address(RVA = "0x16729AC", Offset = "0x16729AC", Length = "0x8")]
		[Token(Token = "0x6000CD0")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1672918", Offset = "0x1672918", Length = "0x8")]
	[Token(Token = "0x6000CCE")]
	protected XmlSerializationReader() { }

	[Address(RVA = "0x1672AB0", Offset = "0x1672AB0", Length = "0x44")]
	[Token(Token = "0x6000CD3")]
	private void AddFixup(CollectionItemFixup fixup) { }

	[Address(RVA = "0x1672A6C", Offset = "0x1672A6C", Length = "0x44")]
	[Token(Token = "0x6000CD2")]
	protected void AddFixup(Fixup fixup) { }

	[Address(RVA = "0x16729B4", Offset = "0x16729B4", Length = "0xB8")]
	[Token(Token = "0x6000CD1")]
	protected void AddFixup(CollectionFixup fixup) { }

	[Address(RVA = "0x1672AF4", Offset = "0x1672AF4", Length = "0xE4")]
	[Token(Token = "0x6000CD4")]
	protected void AddReadCallback(string name, string ns, Type type, XmlSerializationReadCallback read) { }

	[Address(RVA = "0x1672BE0", Offset = "0x1672BE0", Length = "0xA8")]
	[Token(Token = "0x6000CD5")]
	protected void AddTarget(string id, object o) { }

	[Address(RVA = "0x1672DFC", Offset = "0x1672DFC", Length = "0x90")]
	[Token(Token = "0x6000CD7")]
	protected Exception CreateReadOnlyCollectionException(string name) { }

	[Address(RVA = "0x1672E8C", Offset = "0x1672E8C", Length = "0x98")]
	[Token(Token = "0x6000CD8")]
	protected Exception CreateUnknownConstantException(string value, Type enumType) { }

	[Address(RVA = "0x1672F24", Offset = "0x1672F24", Length = "0x94")]
	[Token(Token = "0x6000CD9")]
	protected Exception CreateUnknownNodeException() { }

	[Address(RVA = "0x1672FB8", Offset = "0x1672FB8", Length = "0x154")]
	[Token(Token = "0x6000CDA")]
	protected Exception CreateUnknownTypeException(XmlQualifiedName type) { }

	[Address(RVA = "0x1672C88", Offset = "0x1672C88", Length = "0x174")]
	[Token(Token = "0x6000CD6")]
	private string CurrentTag() { }

	[Address(RVA = "0x167310C", Offset = "0x167310C", Length = "0x8C")]
	[Token(Token = "0x6000CDB")]
	protected Array EnsureArrayIndex(Array a, int index, Type elementType) { }

	[Address(RVA = "0x1672860", Offset = "0x1672860", Length = "0x5C")]
	[Token(Token = "0x6000CCC")]
	private ArrayList EnsureArrayList(ArrayList list) { }

	[Address(RVA = "0x16728BC", Offset = "0x16728BC", Length = "0x5C")]
	[Token(Token = "0x6000CCD")]
	private Hashtable EnsureHashtable(Hashtable hash) { }

	[Address(RVA = "0x1672920", Offset = "0x1672920", Length = "0x8C")]
	[Token(Token = "0x6000CCF")]
	protected XmlDocument get_Document() { }

	[Address(RVA = "0x16729AC", Offset = "0x16729AC", Length = "0x8")]
	[Token(Token = "0x6000CD0")]
	protected XmlReader get_Reader() { }

	[Address(RVA = "0x1673F70", Offset = "0x1673F70", Length = "0xDC")]
	[Token(Token = "0x6000CEA")]
	private WriteCallbackInfo GetCallbackInfo(XmlQualifiedName qname) { }

	[Address(RVA = "0x1673198", Offset = "0x1673198", Length = "0xB0")]
	[Token(Token = "0x6000CDC")]
	protected bool GetNullAttr() { }

	[Address(RVA = "0x1673248", Offset = "0x1673248", Length = "0xB8")]
	[Token(Token = "0x6000CDD")]
	protected object GetTarget(string id) { }

	[Address(RVA = "0x167331C", Offset = "0x167331C", Length = "0x204")]
	[Token(Token = "0x6000CDF")]
	protected XmlQualifiedName GetXsiType() { }

	[Token(Token = "0x6000CE0")]
	protected abstract void InitCallbacks() { }

	[Address(RVA = "0x1672538", Offset = "0x1672538", Length = "0x328")]
	[Token(Token = "0x6000CCB")]
	internal void Initialize(XmlReader reader, XmlSerializer eventSource) { }

	[Token(Token = "0x6000CE1")]
	protected abstract void InitIDs() { }

	[Address(RVA = "0x1673520", Offset = "0x1673520", Length = "0xA0")]
	[Token(Token = "0x6000CE2")]
	protected bool IsXmlnsAttribute(string name) { }

	[Address(RVA = "0x1676188", Offset = "0x1676188", Length = "0x278")]
	[Token(Token = "0x6000CFC")]
	private void OnUnknownNode(XmlNode node, object o, string qnames) { }

	[Address(RVA = "0x16735C0", Offset = "0x16735C0", Length = "0x184")]
	[Token(Token = "0x6000CE3")]
	protected void ParseWsdlArrayType(XmlAttribute attr) { }

	[Address(RVA = "0x1673744", Offset = "0x1673744", Length = "0xD4")]
	[Token(Token = "0x6000CE4")]
	protected XmlQualifiedName ReadElementQualifiedName() { }

	[Address(RVA = "0x1673A38", Offset = "0x1673A38", Length = "0xA8")]
	[Token(Token = "0x6000CE5")]
	protected void ReadEndElement() { }

	[Address(RVA = "0x167404C", Offset = "0x167404C", Length = "0x4CC")]
	[Token(Token = "0x6000CEC")]
	private bool ReadList(out object resultList) { }

	[Address(RVA = "0x1673AE0", Offset = "0x1673AE0", Length = "0xD0")]
	[Token(Token = "0x6000CE6")]
	protected bool ReadNull() { }

	[Address(RVA = "0x1673BE4", Offset = "0x1673BE4", Length = "0x28")]
	[Token(Token = "0x6000CE7")]
	protected XmlQualifiedName ReadNullableQualifiedName() { }

	[Address(RVA = "0x1673C0C", Offset = "0x1673C0C", Length = "0x48")]
	[Token(Token = "0x6000CE8")]
	protected string ReadNullableString() { }

	[Address(RVA = "0x1673C54", Offset = "0x1673C54", Length = "0x58")]
	[Token(Token = "0x6000CE9")]
	protected object ReadReferencedElement() { }

	[Address(RVA = "0x1673CAC", Offset = "0x1673CAC", Length = "0x2C4")]
	[Token(Token = "0x6000CEB")]
	protected object ReadReferencedElement(string name, string ns) { }

	[Address(RVA = "0x1674E70", Offset = "0x1674E70", Length = "0xD58")]
	[Token(Token = "0x6000CED")]
	protected void ReadReferencedElements() { }

	[Address(RVA = "0x1675C5C", Offset = "0x1675C5C", Length = "0x64")]
	[Token(Token = "0x6000CEE")]
	protected object ReadReferencingElement(out string fixupReference) { }

	[Address(RVA = "0x1674E24", Offset = "0x1674E24", Length = "0xC")]
	[Token(Token = "0x6000CEF")]
	protected object ReadReferencingElement(string name, string ns, out string fixupReference) { }

	[Address(RVA = "0x1675CC0", Offset = "0x1675CC0", Length = "0x32C")]
	[Token(Token = "0x6000CF0")]
	protected object ReadReferencingElement(string name, string ns, bool elementCanBeType, out string fixupReference) { }

	[Address(RVA = "0x1675FEC", Offset = "0x1675FEC", Length = "0x194")]
	[Token(Token = "0x6000CF1")]
	protected IXmlSerializable ReadSerializable(IXmlSerializable serializable) { }

	[Address(RVA = "0x1676180", Offset = "0x1676180", Length = "0x8")]
	[Token(Token = "0x6000CF2")]
	protected object ReadTypedPrimitive(XmlQualifiedName type) { }

	[Address(RVA = "0x1674518", Offset = "0x1674518", Length = "0x90C")]
	[Token(Token = "0x6000CF3")]
	private object ReadTypedPrimitive(XmlQualifiedName qname, bool reportUnknown) { }

	[Address(RVA = "0x1676468", Offset = "0x1676468", Length = "0x11C")]
	[Token(Token = "0x6000CF5")]
	protected XmlDocument ReadXmlDocument(bool wrapped) { }

	[Address(RVA = "0x1676400", Offset = "0x1676400", Length = "0x68")]
	[Token(Token = "0x6000CF4")]
	protected XmlNode ReadXmlNode(bool wrapped) { }

	[Address(RVA = "0x1676584", Offset = "0x1676584", Length = "0x90")]
	[Token(Token = "0x6000CF6")]
	protected Array ShrinkArray(Array a, int length, Type elementType, bool isNullable) { }

	[Address(RVA = "0x1673300", Offset = "0x1673300", Length = "0x1C")]
	[Token(Token = "0x6000CDE")]
	private bool TargetReady(string id) { }

	[Address(RVA = "0x1673818", Offset = "0x1673818", Length = "0x220")]
	[Token(Token = "0x6000CF7")]
	protected XmlQualifiedName ToXmlQualifiedName(string value) { }

	[Address(RVA = "0x1676614", Offset = "0x1676614", Length = "0x15C")]
	[Token(Token = "0x6000CF8")]
	protected void UnknownAttribute(object o, XmlAttribute attr, string qnames) { }

	[Address(RVA = "0x1676770", Offset = "0x1676770", Length = "0x15C")]
	[Token(Token = "0x6000CF9")]
	protected void UnknownElement(object o, XmlElement elem, string qnames) { }

	[Address(RVA = "0x1673BB0", Offset = "0x1673BB0", Length = "0x34")]
	[Token(Token = "0x6000CFA")]
	protected void UnknownNode(object o) { }

	[Address(RVA = "0x16768CC", Offset = "0x16768CC", Length = "0x38")]
	[Token(Token = "0x6000CFB")]
	protected void UnknownNode(object o, string qnames) { }

	[Address(RVA = "0x1675BC8", Offset = "0x1675BC8", Length = "0x94")]
	[Token(Token = "0x6000CFD")]
	protected void UnreferencedObject(string id, object o) { }

}

