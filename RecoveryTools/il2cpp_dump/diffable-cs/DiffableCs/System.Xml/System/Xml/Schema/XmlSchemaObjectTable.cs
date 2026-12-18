namespace System.Xml.Schema;

[DefaultMember("Item")]
[Token(Token = "0x2000233")]
public class XmlSchemaObjectTable
{
	[Token(Token = "0x2000234")]
	public enum EnumeratorType
	{
		Keys = 0,
		Values = 1,
		DictionaryEntry = 2,
	}

	[Token(Token = "0x2000236")]
	public class ValuesCollection : ICollection, IEnumerable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000BAE")]
		private List<XmlSchemaObjectEntry> entries; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000BAF")]
		private int size; //Field offset: 0x18

		[Token(Token = "0x17000622")]
		public override int Count
		{
			[Address(RVA = "0x15BC200", Offset = "0x15BC200", Length = "0x8")]
			[Token(Token = "0x600161B")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000624")]
		public override bool IsSynchronized
		{
			[Address(RVA = "0x15BC2AC", Offset = "0x15BC2AC", Length = "0xA4")]
			[Token(Token = "0x600161D")]
			 get { } //Length: 164
		}

		[Token(Token = "0x17000623")]
		public override object SyncRoot
		{
			[Address(RVA = "0x15BC208", Offset = "0x15BC208", Length = "0xA4")]
			[Token(Token = "0x600161C")]
			 get { } //Length: 164
		}

		[Address(RVA = "0x15BC0EC", Offset = "0x15BC0EC", Length = "0x30")]
		[Token(Token = "0x600161A")]
		internal ValuesCollection(List<XmlSchemaObjectEntry> entries, int size) { }

		[Address(RVA = "0x15BC350", Offset = "0x15BC350", Length = "0x12C")]
		[Token(Token = "0x600161E")]
		public override void CopyTo(Array array, int arrayIndex) { }

		[Address(RVA = "0x15BC200", Offset = "0x15BC200", Length = "0x8")]
		[Token(Token = "0x600161B")]
		public override int get_Count() { }

		[Address(RVA = "0x15BC2AC", Offset = "0x15BC2AC", Length = "0xA4")]
		[Token(Token = "0x600161D")]
		public override bool get_IsSynchronized() { }

		[Address(RVA = "0x15BC208", Offset = "0x15BC208", Length = "0xA4")]
		[Token(Token = "0x600161C")]
		public override object get_SyncRoot() { }

		[Address(RVA = "0x15BC47C", Offset = "0x15BC47C", Length = "0x7C")]
		[Token(Token = "0x600161F")]
		public override IEnumerator GetEnumerator() { }

	}

	[Token(Token = "0x2000235")]
	public struct XmlSchemaObjectEntry
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000BAC")]
		internal XmlQualifiedName qname; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000BAD")]
		internal XmlSchemaObject xso; //Field offset: 0x8

		[Address(RVA = "0x15BBB10", Offset = "0x15BBB10", Length = "0x8")]
		[Token(Token = "0x6001619")]
		public XmlSchemaObjectEntry(XmlQualifiedName name, XmlSchemaObject value) { }

	}

	[Token(Token = "0x2000238")]
	public class XSODictionaryEnumerator : XSOEnumerator, IDictionaryEnumerator, IEnumerator
	{

		[Token(Token = "0x17000626")]
		public override DictionaryEntry Entry
		{
			[Address(RVA = "0x15BC7B4", Offset = "0x15BC7B4", Length = "0x144")]
			[Token(Token = "0x6001625")]
			 get { } //Length: 324
		}

		[Token(Token = "0x17000627")]
		public override object Key
		{
			[Address(RVA = "0x15BC8F8", Offset = "0x15BC8F8", Length = "0x128")]
			[Token(Token = "0x6001626")]
			 get { } //Length: 296
		}

		[Token(Token = "0x17000628")]
		public override object Value
		{
			[Address(RVA = "0x15BCA20", Offset = "0x15BCA20", Length = "0x128")]
			[Token(Token = "0x6001627")]
			 get { } //Length: 296
		}

		[Address(RVA = "0x15BC1BC", Offset = "0x15BC1BC", Length = "0x44")]
		[Token(Token = "0x6001624")]
		internal XSODictionaryEnumerator(List<XmlSchemaObjectEntry> entries, int size, EnumeratorType enumType) { }

		[Address(RVA = "0x15BC7B4", Offset = "0x15BC7B4", Length = "0x144")]
		[Token(Token = "0x6001625")]
		public override DictionaryEntry get_Entry() { }

		[Address(RVA = "0x15BC8F8", Offset = "0x15BC8F8", Length = "0x128")]
		[Token(Token = "0x6001626")]
		public override object get_Key() { }

		[Address(RVA = "0x15BCA20", Offset = "0x15BCA20", Length = "0x128")]
		[Token(Token = "0x6001627")]
		public override object get_Value() { }

	}

	[Token(Token = "0x2000237")]
	public class XSOEnumerator : IEnumerator
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000BB0")]
		private List<XmlSchemaObjectEntry> entries; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000BB1")]
		private EnumeratorType enumType; //Field offset: 0x18
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000BB2")]
		protected int currentIndex; //Field offset: 0x1C
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000BB3")]
		protected int size; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000BB4")]
		protected XmlQualifiedName currentKey; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000BB5")]
		protected XmlSchemaObject currentValue; //Field offset: 0x30

		[Token(Token = "0x17000625")]
		public override object Current
		{
			[Address(RVA = "0x15BC53C", Offset = "0x15BC53C", Length = "0x1B0")]
			[Token(Token = "0x6001621")]
			 get { } //Length: 432
		}

		[Address(RVA = "0x15BC4F8", Offset = "0x15BC4F8", Length = "0x44")]
		[Token(Token = "0x6001620")]
		internal XSOEnumerator(List<XmlSchemaObjectEntry> entries, int size, EnumeratorType enumType) { }

		[Address(RVA = "0x15BC53C", Offset = "0x15BC53C", Length = "0x1B0")]
		[Token(Token = "0x6001621")]
		public override object get_Current() { }

		[Address(RVA = "0x15BC6EC", Offset = "0x15BC6EC", Length = "0xB8")]
		[Token(Token = "0x6001622")]
		public override bool MoveNext() { }

		[Address(RVA = "0x15BC7A4", Offset = "0x15BC7A4", Length = "0x10")]
		[Token(Token = "0x6001623")]
		public override void Reset() { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000BA6")]
	private Dictionary<XmlQualifiedName, XmlSchemaObject> table; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000BA7")]
	private List<XmlSchemaObjectEntry> entries; //Field offset: 0x18

	[Token(Token = "0x1700061F")]
	public int Count
	{
		[Address(RVA = "0x15BBF38", Offset = "0x15BBF38", Length = "0x50")]
		[Token(Token = "0x6001614")]
		 get { } //Length: 80
	}

	[Token(Token = "0x17000620")]
	public XmlSchemaObject Item
	{
		[Address(RVA = "0x15BBFE0", Offset = "0x15BBFE0", Length = "0x78")]
		[Token(Token = "0x6001616")]
		 get { } //Length: 120
	}

	[Token(Token = "0x17000621")]
	public ICollection Values
	{
		[Address(RVA = "0x15BC058", Offset = "0x15BC058", Length = "0x94")]
		[Token(Token = "0x6001617")]
		 get { } //Length: 148
	}

	[Address(RVA = "0x15BB9AC", Offset = "0x15BB9AC", Length = "0xC4")]
	[Token(Token = "0x600160D")]
	internal XmlSchemaObjectTable() { }

	[Address(RVA = "0x15BBA70", Offset = "0x15BBA70", Length = "0xA0")]
	[Token(Token = "0x600160E")]
	internal void Add(XmlQualifiedName name, XmlSchemaObject value) { }

	[Address(RVA = "0x15BBDA8", Offset = "0x15BBDA8", Length = "0xC0")]
	[Token(Token = "0x6001611")]
	internal void Clear() { }

	[Address(RVA = "0x15BBF88", Offset = "0x15BBF88", Length = "0x58")]
	[Token(Token = "0x6001615")]
	public bool Contains(XmlQualifiedName name) { }

	[Address(RVA = "0x15BBC14", Offset = "0x15BBC14", Length = "0xAC")]
	[Token(Token = "0x6001613")]
	private int FindIndexByValue(XmlSchemaObject xso) { }

	[Address(RVA = "0x15BBF38", Offset = "0x15BBF38", Length = "0x50")]
	[Token(Token = "0x6001614")]
	public int get_Count() { }

	[Address(RVA = "0x15BBFE0", Offset = "0x15BBFE0", Length = "0x78")]
	[Token(Token = "0x6001616")]
	public XmlSchemaObject get_Item(XmlQualifiedName name) { }

	[Address(RVA = "0x15BC058", Offset = "0x15BC058", Length = "0x94")]
	[Token(Token = "0x6001617")]
	public ICollection get_Values() { }

	[Address(RVA = "0x15BC11C", Offset = "0x15BC11C", Length = "0xA0")]
	[Token(Token = "0x6001618")]
	public IDictionaryEnumerator GetEnumerator() { }

	[Address(RVA = "0x15BBB18", Offset = "0x15BBB18", Length = "0xFC")]
	[Token(Token = "0x600160F")]
	internal void Insert(XmlQualifiedName name, XmlSchemaObject value) { }

	[Address(RVA = "0x15BBE68", Offset = "0x15BBE68", Length = "0xD0")]
	[Token(Token = "0x6001612")]
	internal void Remove(XmlQualifiedName name) { }

	[Address(RVA = "0x15BBCC0", Offset = "0x15BBCC0", Length = "0xE8")]
	[Token(Token = "0x6001610")]
	internal void Replace(XmlQualifiedName name, XmlSchemaObject value) { }

}

