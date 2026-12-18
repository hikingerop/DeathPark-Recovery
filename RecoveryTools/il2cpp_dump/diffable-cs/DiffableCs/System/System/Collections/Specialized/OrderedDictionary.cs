namespace System.Collections.Specialized;

[DefaultMember("Item")]
[Token(Token = "0x2000185")]
public class OrderedDictionary : IDictionary, ICollection, IEnumerable, ISerializable, IDeserializationCallback
{
	[Token(Token = "0x2000186")]
	private class OrderedDictionaryEnumerator : IDictionaryEnumerator, IEnumerator
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40005B9")]
		private int _objectReturnType; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40005BA")]
		private IEnumerator _arrayEnumerator; //Field offset: 0x18

		[Token(Token = "0x170001D9")]
		public override object Current
		{
			[Address(RVA = "0x1744EC4", Offset = "0x1744EC4", Length = "0x1C4")]
			[Token(Token = "0x600098A")]
			 get { } //Length: 452
		}

		[Token(Token = "0x170001DA")]
		public override DictionaryEntry Entry
		{
			[Address(RVA = "0x1745088", Offset = "0x1745088", Length = "0x194")]
			[Token(Token = "0x600098B")]
			 get { } //Length: 404
		}

		[Token(Token = "0x170001DB")]
		public override object Key
		{
			[Address(RVA = "0x174521C", Offset = "0x174521C", Length = "0xE4")]
			[Token(Token = "0x600098C")]
			 get { } //Length: 228
		}

		[Token(Token = "0x170001DC")]
		public override object Value
		{
			[Address(RVA = "0x1745300", Offset = "0x1745300", Length = "0xE4")]
			[Token(Token = "0x600098D")]
			 get { } //Length: 228
		}

		[Address(RVA = "0x1744860", Offset = "0x1744860", Length = "0x4C")]
		[Token(Token = "0x6000989")]
		internal OrderedDictionaryEnumerator(ArrayList array, int objectReturnType) { }

		[Address(RVA = "0x1744EC4", Offset = "0x1744EC4", Length = "0x1C4")]
		[Token(Token = "0x600098A")]
		public override object get_Current() { }

		[Address(RVA = "0x1745088", Offset = "0x1745088", Length = "0x194")]
		[Token(Token = "0x600098B")]
		public override DictionaryEntry get_Entry() { }

		[Address(RVA = "0x174521C", Offset = "0x174521C", Length = "0xE4")]
		[Token(Token = "0x600098C")]
		public override object get_Key() { }

		[Address(RVA = "0x1745300", Offset = "0x1745300", Length = "0xE4")]
		[Token(Token = "0x600098D")]
		public override object get_Value() { }

		[Address(RVA = "0x17453E4", Offset = "0x17453E4", Length = "0xA0")]
		[Token(Token = "0x600098E")]
		public override bool MoveNext() { }

		[Address(RVA = "0x1745484", Offset = "0x1745484", Length = "0xA4")]
		[Token(Token = "0x600098F")]
		public override void Reset() { }

	}

	[Token(Token = "0x2000187")]
	private class OrderedDictionaryKeyValueCollection : ICollection, IEnumerable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40005BB")]
		private ArrayList _objects; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40005BC")]
		private bool _isKeys; //Field offset: 0x18

		[Token(Token = "0x170001DD")]
		private override int System.Collections.ICollection.Count
		{
			[Address(RVA = "0x17458EC", Offset = "0x17458EC", Length = "0x20")]
			[Token(Token = "0x6000992")]
			private get { } //Length: 32
		}

		[Token(Token = "0x170001DE")]
		private override bool System.Collections.ICollection.IsSynchronized
		{
			[Address(RVA = "0x174590C", Offset = "0x174590C", Length = "0x8")]
			[Token(Token = "0x6000993")]
			private get { } //Length: 8
		}

		[Token(Token = "0x170001DF")]
		private override object System.Collections.ICollection.SyncRoot
		{
			[Address(RVA = "0x1745914", Offset = "0x1745914", Length = "0x20")]
			[Token(Token = "0x6000994")]
			private get { } //Length: 32
		}

		[Address(RVA = "0x1744360", Offset = "0x1744360", Length = "0x30")]
		[Token(Token = "0x6000990")]
		public OrderedDictionaryKeyValueCollection(ArrayList array, bool isKeys) { }

		[Address(RVA = "0x1745528", Offset = "0x1745528", Length = "0x3C4")]
		[Token(Token = "0x6000991")]
		private override void System.Collections.ICollection.CopyTo(Array array, int index) { }

		[Address(RVA = "0x17458EC", Offset = "0x17458EC", Length = "0x20")]
		[Token(Token = "0x6000992")]
		private override int System.Collections.ICollection.get_Count() { }

		[Address(RVA = "0x174590C", Offset = "0x174590C", Length = "0x8")]
		[Token(Token = "0x6000993")]
		private override bool System.Collections.ICollection.get_IsSynchronized() { }

		[Address(RVA = "0x1745914", Offset = "0x1745914", Length = "0x20")]
		[Token(Token = "0x6000994")]
		private override object System.Collections.ICollection.get_SyncRoot() { }

		[Address(RVA = "0x1745934", Offset = "0x1745934", Length = "0x70")]
		[Token(Token = "0x6000995")]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40005B2")]
	private ArrayList _objectsArray; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40005B3")]
	private Hashtable _objectsTable; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40005B4")]
	private int _initialCapacity; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40005B5")]
	private IEqualityComparer _comparer; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40005B6")]
	private bool _readOnly; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40005B7")]
	private object _syncRoot; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40005B8")]
	private SerializationInfo _siInfo; //Field offset: 0x40

	[Token(Token = "0x170001D0")]
	public override int Count
	{
		[Address(RVA = "0x1735760", Offset = "0x1735760", Length = "0x24")]
		[Token(Token = "0x6000974")]
		 get { } //Length: 36
	}

	[Token(Token = "0x170001D1")]
	public override bool IsReadOnly
	{
		[Address(RVA = "0x17442DC", Offset = "0x17442DC", Length = "0x8")]
		[Token(Token = "0x6000975")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170001D7")]
	public override object Item
	{
		[Address(RVA = "0x173DD8C", Offset = "0x173DD8C", Length = "0x2C")]
		[Token(Token = "0x600097B")]
		 get { } //Length: 44
		[Address(RVA = "0x17355E4", Offset = "0x17355E4", Length = "0x17C")]
		[Token(Token = "0x600097C")]
		 set { } //Length: 380
	}

	[Token(Token = "0x170001D3")]
	public override ICollection Keys
	{
		[Address(RVA = "0x17442EC", Offset = "0x17442EC", Length = "0x74")]
		[Token(Token = "0x6000977")]
		 get { } //Length: 116
	}

	[Token(Token = "0x170001D4")]
	private ArrayList objectsArray
	{
		[Address(RVA = "0x1744270", Offset = "0x1744270", Length = "0x6C")]
		[Token(Token = "0x6000978")]
		private get { } //Length: 108
	}

	[Token(Token = "0x170001D5")]
	private Hashtable objectsTable
	{
		[Address(RVA = "0x1744390", Offset = "0x1744390", Length = "0x7C")]
		[Token(Token = "0x6000979")]
		private get { } //Length: 124
	}

	[Token(Token = "0x170001D2")]
	private override bool System.Collections.ICollection.IsSynchronized
	{
		[Address(RVA = "0x17442E4", Offset = "0x17442E4", Length = "0x8")]
		[Token(Token = "0x6000976")]
		private get { } //Length: 8
	}

	[Token(Token = "0x170001D6")]
	private override object System.Collections.ICollection.SyncRoot
	{
		[Address(RVA = "0x174440C", Offset = "0x174440C", Length = "0x74")]
		[Token(Token = "0x600097A")]
		private get { } //Length: 116
	}

	[Token(Token = "0x170001D8")]
	public override ICollection Values
	{
		[Address(RVA = "0x1735784", Offset = "0x1735784", Length = "0x70")]
		[Token(Token = "0x600097D")]
		 get { } //Length: 112
	}

	[Address(RVA = "0x17441F8", Offset = "0x17441F8", Length = "0x20")]
	[Token(Token = "0x6000970")]
	public OrderedDictionary() { }

	[Address(RVA = "0x173558C", Offset = "0x173558C", Length = "0x2C")]
	[Token(Token = "0x6000971")]
	public OrderedDictionary(int capacity) { }

	[Address(RVA = "0x1744218", Offset = "0x1744218", Length = "0x30")]
	[Token(Token = "0x6000972")]
	public OrderedDictionary(int capacity, IEqualityComparer comparer) { }

	[Address(RVA = "0x1744248", Offset = "0x1744248", Length = "0x28")]
	[Token(Token = "0x6000973")]
	protected OrderedDictionary(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x1744600", Offset = "0x1744600", Length = "0x124")]
	[Token(Token = "0x600097E")]
	public override void Add(object key, object value) { }

	[Address(RVA = "0x1744724", Offset = "0x1744724", Length = "0x94")]
	[Token(Token = "0x600097F")]
	public override void Clear() { }

	[Address(RVA = "0x17355B8", Offset = "0x17355B8", Length = "0x2C")]
	[Token(Token = "0x6000980")]
	public override bool Contains(object key) { }

	[Address(RVA = "0x17447B8", Offset = "0x17447B8", Length = "0x3C")]
	[Token(Token = "0x6000981")]
	public override void CopyTo(Array array, int index) { }

	[Address(RVA = "0x1735760", Offset = "0x1735760", Length = "0x24")]
	[Token(Token = "0x6000974")]
	public override int get_Count() { }

	[Address(RVA = "0x17442DC", Offset = "0x17442DC", Length = "0x8")]
	[Token(Token = "0x6000975")]
	public override bool get_IsReadOnly() { }

	[Address(RVA = "0x173DD8C", Offset = "0x173DD8C", Length = "0x2C")]
	[Token(Token = "0x600097B")]
	public override object get_Item(object key) { }

	[Address(RVA = "0x17442EC", Offset = "0x17442EC", Length = "0x74")]
	[Token(Token = "0x6000977")]
	public override ICollection get_Keys() { }

	[Address(RVA = "0x1744270", Offset = "0x1744270", Length = "0x6C")]
	[Token(Token = "0x6000978")]
	private ArrayList get_objectsArray() { }

	[Address(RVA = "0x1744390", Offset = "0x1744390", Length = "0x7C")]
	[Token(Token = "0x6000979")]
	private Hashtable get_objectsTable() { }

	[Address(RVA = "0x1735784", Offset = "0x1735784", Length = "0x70")]
	[Token(Token = "0x600097D")]
	public override ICollection get_Values() { }

	[Address(RVA = "0x17447F4", Offset = "0x17447F4", Length = "0x6C")]
	[Token(Token = "0x6000984")]
	public override IDictionaryEnumerator GetEnumerator() { }

	[Address(RVA = "0x1744918", Offset = "0x1744918", Length = "0x1C8")]
	[Token(Token = "0x6000986")]
	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x1744480", Offset = "0x1744480", Length = "0x180")]
	[Token(Token = "0x6000982")]
	private int IndexOfKey(object key) { }

	[Address(RVA = "0x1744AF0", Offset = "0x1744AF0", Length = "0x3D4")]
	[Token(Token = "0x6000988")]
	protected override void OnDeserialization(object sender) { }

	[Address(RVA = "0x173DDB8", Offset = "0x173DDB8", Length = "0x100")]
	[Token(Token = "0x6000983")]
	public override void Remove(object key) { }

	[Address(RVA = "0x17355E4", Offset = "0x17355E4", Length = "0x17C")]
	[Token(Token = "0x600097C")]
	public override void set_Item(object key, object value) { }

	[Address(RVA = "0x17442E4", Offset = "0x17442E4", Length = "0x8")]
	[Token(Token = "0x6000976")]
	private override bool System.Collections.ICollection.get_IsSynchronized() { }

	[Address(RVA = "0x174440C", Offset = "0x174440C", Length = "0x74")]
	[Token(Token = "0x600097A")]
	private override object System.Collections.ICollection.get_SyncRoot() { }

	[Address(RVA = "0x17448AC", Offset = "0x17448AC", Length = "0x6C")]
	[Token(Token = "0x6000985")]
	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	[Address(RVA = "0x1744AE0", Offset = "0x1744AE0", Length = "0x10")]
	[Token(Token = "0x6000987")]
	private override void System.Runtime.Serialization.IDeserializationCallback.OnDeserialization(object sender) { }

}

