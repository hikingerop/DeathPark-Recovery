namespace System.Xml.Schema;

[DefaultMember("Item")]
[Obsolete("Use System.Xml.Schema.XmlSchemaSet for schema compilation and validation. https://go.microsoft.com/fwlink/?linkid=14202")]
[Token(Token = "0x2000202")]
public sealed class XmlSchemaCollection : ICollection, IEnumerable
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000B0B")]
	private Hashtable collection; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000B0C")]
	private XmlNameTable nameTable; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000B0D")]
	private SchemaNames schemaNames; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000B0E")]
	private ReaderWriterLock wLock; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000B0F")]
	private int timeout; //Field offset: 0x30
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x4000B10")]
	private bool isThreadSafe; //Field offset: 0x34
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000B11")]
	private ValidationEventHandler validationEventHandler; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000B12")]
	private XmlResolver xmlResolver; //Field offset: 0x40

	[Token(Token = "0x1700058E")]
	public int Count
	{
		[Address(RVA = "0x15B68EC", Offset = "0x15B68EC", Length = "0x20")]
		[Token(Token = "0x600149D")]
		 get { } //Length: 32
	}

	[Token(Token = "0x17000595")]
	internal ValidationEventHandler EventHandler
	{
		[Address(RVA = "0x15B7080", Offset = "0x15B7080", Length = "0x8")]
		[Token(Token = "0x60014AC")]
		internal get { } //Length: 8
		[Address(RVA = "0x15B7088", Offset = "0x15B7088", Length = "0x8")]
		[Token(Token = "0x60014AD")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000591")]
	public XmlSchema Item
	{
		[Address(RVA = "0x15B691C", Offset = "0x15B691C", Length = "0x98")]
		[Token(Token = "0x60014A0")]
		 get { } //Length: 152
	}

	[Token(Token = "0x1700058F")]
	public XmlNameTable NameTable
	{
		[Address(RVA = "0x15B690C", Offset = "0x15B690C", Length = "0x8")]
		[Token(Token = "0x600149E")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000594")]
	private override int System.Collections.ICollection.Count
	{
		[Address(RVA = "0x15B6D48", Offset = "0x15B6D48", Length = "0x20")]
		[Token(Token = "0x60014A6")]
		private get { } //Length: 32
	}

	[Token(Token = "0x17000592")]
	private override bool System.Collections.ICollection.IsSynchronized
	{
		[Address(RVA = "0x15B6D3C", Offset = "0x15B6D3C", Length = "0x8")]
		[Token(Token = "0x60014A4")]
		private get { } //Length: 8
	}

	[Token(Token = "0x17000593")]
	private override object System.Collections.ICollection.SyncRoot
	{
		[Address(RVA = "0x15B6D44", Offset = "0x15B6D44", Length = "0x4")]
		[Token(Token = "0x60014A5")]
		private get { } //Length: 4
	}

	[Token(Token = "0x17000590")]
	internal XmlResolver XmlResolver
	{
		[Address(RVA = "0x15B6914", Offset = "0x15B6914", Length = "0x8")]
		[Token(Token = "0x600149F")]
		internal set { } //Length: 8
	}

	[Address(RVA = "0x15B67D0", Offset = "0x15B67D0", Length = "0x11C")]
	[Token(Token = "0x600149C")]
	public XmlSchemaCollection(XmlNameTable nametable) { }

	[Address(RVA = "0x15B6F40", Offset = "0x15B6F40", Length = "0x140")]
	[Token(Token = "0x60014AB")]
	private void Add(string ns, XmlSchemaCollectionNode node) { }

	[Address(RVA = "0x15B6DFC", Offset = "0x15B6DFC", Length = "0x13C")]
	[Token(Token = "0x60014AA")]
	private XmlSchema Add(string ns, SchemaInfo schemaInfo, XmlSchema schema, bool compile, XmlResolver resolver) { }

	[Address(RVA = "0x15B04E4", Offset = "0x15B04E4", Length = "0x8")]
	[Token(Token = "0x60014A9")]
	internal XmlSchema Add(string ns, SchemaInfo schemaInfo, XmlSchema schema, bool compile) { }

	[Address(RVA = "0x15B68EC", Offset = "0x15B68EC", Length = "0x20")]
	[Token(Token = "0x600149D")]
	public int get_Count() { }

	[Address(RVA = "0x15B7080", Offset = "0x15B7080", Length = "0x8")]
	[Token(Token = "0x60014AC")]
	internal ValidationEventHandler get_EventHandler() { }

	[Address(RVA = "0x15B691C", Offset = "0x15B691C", Length = "0x98")]
	[Token(Token = "0x60014A0")]
	public XmlSchema get_Item(string ns) { }

	[Address(RVA = "0x15B690C", Offset = "0x15B690C", Length = "0x8")]
	[Token(Token = "0x600149E")]
	public XmlNameTable get_NameTable() { }

	[Address(RVA = "0x15B6A54", Offset = "0x15B6A54", Length = "0x5C")]
	[Token(Token = "0x60014A2")]
	public XmlSchemaCollectionEnumerator GetEnumerator() { }

	[Address(RVA = "0x15B1D40", Offset = "0x15B1D40", Length = "0x98")]
	[Token(Token = "0x60014A7")]
	internal SchemaInfo GetSchemaInfo(string ns) { }

	[Address(RVA = "0x15B6D68", Offset = "0x15B6D68", Length = "0x94")]
	[Token(Token = "0x60014A8")]
	internal SchemaNames GetSchemaNames(XmlNameTable nt) { }

	[Address(RVA = "0x15B7088", Offset = "0x15B7088", Length = "0x8")]
	[Token(Token = "0x60014AD")]
	internal void set_EventHandler(ValidationEventHandler value) { }

	[Address(RVA = "0x15B6914", Offset = "0x15B6914", Length = "0x8")]
	[Token(Token = "0x600149F")]
	internal void set_XmlResolver(XmlResolver value) { }

	[Address(RVA = "0x15B6AB0", Offset = "0x15B6AB0", Length = "0x114")]
	[Token(Token = "0x60014A3")]
	private override void System.Collections.ICollection.CopyTo(Array array, int index) { }

	[Address(RVA = "0x15B6D48", Offset = "0x15B6D48", Length = "0x20")]
	[Token(Token = "0x60014A6")]
	private override int System.Collections.ICollection.get_Count() { }

	[Address(RVA = "0x15B6D3C", Offset = "0x15B6D3C", Length = "0x8")]
	[Token(Token = "0x60014A4")]
	private override bool System.Collections.ICollection.get_IsSynchronized() { }

	[Address(RVA = "0x15B6D44", Offset = "0x15B6D44", Length = "0x4")]
	[Token(Token = "0x60014A5")]
	private override object System.Collections.ICollection.get_SyncRoot() { }

	[Address(RVA = "0x15B69B4", Offset = "0x15B69B4", Length = "0x5C")]
	[Token(Token = "0x60014A1")]
	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

