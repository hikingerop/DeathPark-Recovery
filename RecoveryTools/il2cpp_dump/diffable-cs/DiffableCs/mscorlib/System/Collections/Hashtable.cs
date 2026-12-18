namespace System.Collections;

[DebuggerDisplay("Count = {Count}")]
[DebuggerTypeProxy(typeof(HashtableDebugView))]
[DefaultMember("Item")]
[Token(Token = "0x200059C")]
public class Hashtable : IDictionary, ICollection, IEnumerable, ISerializable, IDeserializationCallback, ICloneable
{
	[Token(Token = "0x200059D")]
	private struct bucket
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001767")]
		public object key; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4001768")]
		public object val; //Field offset: 0x8
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4001769")]
		public int hash_coll; //Field offset: 0x10

	}

	[Token(Token = "0x20005A2")]
	public class HashtableDebugView
	{

	}

	[Token(Token = "0x20005A1")]
	private class HashtableEnumerator : IDictionaryEnumerator, IEnumerator, ICloneable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400176D")]
		private Hashtable _hashtable; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400176E")]
		private int _bucket; //Field offset: 0x18
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x400176F")]
		private int _version; //Field offset: 0x1C
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4001770")]
		private bool _current; //Field offset: 0x20
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4001771")]
		private int _getObjectRetType; //Field offset: 0x24
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4001772")]
		private object _currentKey; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4001773")]
		private object _currentValue; //Field offset: 0x30

		[Token(Token = "0x1700068D")]
		public override object Current
		{
			[Address(RVA = "0x12549A4", Offset = "0x12549A4", Length = "0xD0")]
			[Token(Token = "0x6002A20")]
			 get { } //Length: 208
		}

		[Token(Token = "0x1700068C")]
		public override DictionaryEntry Entry
		{
			[Address(RVA = "0x1254944", Offset = "0x1254944", Length = "0x60")]
			[Token(Token = "0x6002A1F")]
			 get { } //Length: 96
		}

		[Token(Token = "0x1700068B")]
		public override object Key
		{
			[Address(RVA = "0x12547E8", Offset = "0x12547E8", Length = "0x5C")]
			[Token(Token = "0x6002A1D")]
			 get { } //Length: 92
		}

		[Token(Token = "0x1700068E")]
		public override object Value
		{
			[Address(RVA = "0x1254A74", Offset = "0x1254A74", Length = "0x5C")]
			[Token(Token = "0x6002A21")]
			 get { } //Length: 92
		}

		[Address(RVA = "0x12524E8", Offset = "0x12524E8", Length = "0x58")]
		[Token(Token = "0x6002A1B")]
		internal HashtableEnumerator(Hashtable hashtable, int getObjRetType) { }

		[Address(RVA = "0x12547E0", Offset = "0x12547E0", Length = "0x8")]
		[Token(Token = "0x6002A1C")]
		public override object Clone() { }

		[Address(RVA = "0x12549A4", Offset = "0x12549A4", Length = "0xD0")]
		[Token(Token = "0x6002A20")]
		public override object get_Current() { }

		[Address(RVA = "0x1254944", Offset = "0x1254944", Length = "0x60")]
		[Token(Token = "0x6002A1F")]
		public override DictionaryEntry get_Entry() { }

		[Address(RVA = "0x12547E8", Offset = "0x12547E8", Length = "0x5C")]
		[Token(Token = "0x6002A1D")]
		public override object get_Key() { }

		[Address(RVA = "0x1254A74", Offset = "0x1254A74", Length = "0x5C")]
		[Token(Token = "0x6002A21")]
		public override object get_Value() { }

		[Address(RVA = "0x1254844", Offset = "0x1254844", Length = "0x100")]
		[Token(Token = "0x6002A1E")]
		public override bool MoveNext() { }

		[Address(RVA = "0x1254AD0", Offset = "0x1254AD0", Length = "0xA0")]
		[Token(Token = "0x6002A22")]
		public override void Reset() { }

	}

	[Token(Token = "0x200059E")]
	private class KeyCollection : ICollection, IEnumerable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400176A")]
		private Hashtable _hashtable; //Field offset: 0x10

		[Token(Token = "0x17000680")]
		public override int Count
		{
			[Address(RVA = "0x1253B50", Offset = "0x1253B50", Length = "0x18")]
			[Token(Token = "0x60029FF")]
			 get { } //Length: 24
		}

		[Token(Token = "0x1700067E")]
		public override bool IsSynchronized
		{
			[Address(RVA = "0x1253B10", Offset = "0x1253B10", Length = "0x20")]
			[Token(Token = "0x60029FD")]
			 get { } //Length: 32
		}

		[Token(Token = "0x1700067F")]
		public override object SyncRoot
		{
			[Address(RVA = "0x1253B30", Offset = "0x1253B30", Length = "0x20")]
			[Token(Token = "0x60029FE")]
			 get { } //Length: 32
		}

		[Address(RVA = "0x12527E4", Offset = "0x12527E4", Length = "0x28")]
		[Token(Token = "0x60029FA")]
		internal KeyCollection(Hashtable hashtable) { }

		[Address(RVA = "0x1253934", Offset = "0x1253934", Length = "0x17C")]
		[Token(Token = "0x60029FB")]
		public override void CopyTo(Array array, int arrayIndex) { }

		[Address(RVA = "0x1253B50", Offset = "0x1253B50", Length = "0x18")]
		[Token(Token = "0x60029FF")]
		public override int get_Count() { }

		[Address(RVA = "0x1253B10", Offset = "0x1253B10", Length = "0x20")]
		[Token(Token = "0x60029FD")]
		public override bool get_IsSynchronized() { }

		[Address(RVA = "0x1253B30", Offset = "0x1253B30", Length = "0x20")]
		[Token(Token = "0x60029FE")]
		public override object get_SyncRoot() { }

		[Address(RVA = "0x1253AB0", Offset = "0x1253AB0", Length = "0x60")]
		[Token(Token = "0x60029FC")]
		public override IEnumerator GetEnumerator() { }

	}

	[DefaultMember("Item")]
	[Token(Token = "0x20005A0")]
	private class SyncHashtable : Hashtable, IEnumerable
	{
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x400176C")]
		protected Hashtable _table; //Field offset: 0x50

		[Token(Token = "0x17000684")]
		public virtual int Count
		{
			[Address(RVA = "0x1253E10", Offset = "0x1253E10", Length = "0x20")]
			[Token(Token = "0x6002A09")]
			 get { } //Length: 32
		}

		[Token(Token = "0x17000685")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1253E30", Offset = "0x1253E30", Length = "0x20")]
			[Token(Token = "0x6002A0A")]
			 get { } //Length: 32
		}

		[Token(Token = "0x17000686")]
		public virtual bool IsSynchronized
		{
			[Address(RVA = "0x1253E50", Offset = "0x1253E50", Length = "0x8")]
			[Token(Token = "0x6002A0B")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000687")]
		public virtual object Item
		{
			[Address(RVA = "0x1253E58", Offset = "0x1253E58", Length = "0x20")]
			[Token(Token = "0x6002A0C")]
			 get { } //Length: 32
			[Address(RVA = "0x1253E78", Offset = "0x1253E78", Length = "0x104")]
			[Token(Token = "0x6002A0D")]
			 set { } //Length: 260
		}

		[Token(Token = "0x17000689")]
		public virtual ICollection Keys
		{
			[Address(RVA = "0x12544E4", Offset = "0x12544E4", Length = "0x100")]
			[Token(Token = "0x6002A17")]
			 get { } //Length: 256
		}

		[Token(Token = "0x17000688")]
		public virtual object SyncRoot
		{
			[Address(RVA = "0x1253F7C", Offset = "0x1253F7C", Length = "0x20")]
			[Token(Token = "0x6002A0E")]
			 get { } //Length: 32
		}

		[Token(Token = "0x1700068A")]
		public virtual ICollection Values
		{
			[Address(RVA = "0x12545E4", Offset = "0x12545E4", Length = "0x100")]
			[Token(Token = "0x6002A18")]
			 get { } //Length: 256
		}

		[Address(RVA = "0x1252B84", Offset = "0x1252B84", Length = "0x28")]
		[Token(Token = "0x6002A06")]
		internal SyncHashtable(Hashtable table) { }

		[Address(RVA = "0x1253D9C", Offset = "0x1253D9C", Length = "0x3C")]
		[Token(Token = "0x6002A07")]
		internal SyncHashtable(SerializationInfo info, StreamingContext context) { }

		[Address(RVA = "0x1253F9C", Offset = "0x1253F9C", Length = "0x104")]
		[Token(Token = "0x6002A0F")]
		public virtual void Add(object key, object value) { }

		[Address(RVA = "0x12540A0", Offset = "0x12540A0", Length = "0xEC")]
		[Token(Token = "0x6002A10")]
		public virtual void Clear() { }

		[Address(RVA = "0x125433C", Offset = "0x125433C", Length = "0x168")]
		[Token(Token = "0x6002A14")]
		public virtual object Clone() { }

		[Address(RVA = "0x125418C", Offset = "0x125418C", Length = "0x20")]
		[Token(Token = "0x6002A11")]
		public virtual bool Contains(object key) { }

		[Address(RVA = "0x12541AC", Offset = "0x12541AC", Length = "0x8C")]
		[Token(Token = "0x6002A12")]
		public virtual bool ContainsKey(object key) { }

		[Address(RVA = "0x1254238", Offset = "0x1254238", Length = "0x104")]
		[Token(Token = "0x6002A13")]
		public virtual void CopyTo(Array array, int arrayIndex) { }

		[Address(RVA = "0x1253E10", Offset = "0x1253E10", Length = "0x20")]
		[Token(Token = "0x6002A09")]
		public virtual int get_Count() { }

		[Address(RVA = "0x1253E30", Offset = "0x1253E30", Length = "0x20")]
		[Token(Token = "0x6002A0A")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1253E50", Offset = "0x1253E50", Length = "0x8")]
		[Token(Token = "0x6002A0B")]
		public virtual bool get_IsSynchronized() { }

		[Address(RVA = "0x1253E58", Offset = "0x1253E58", Length = "0x20")]
		[Token(Token = "0x6002A0C")]
		public virtual object get_Item(object key) { }

		[Address(RVA = "0x12544E4", Offset = "0x12544E4", Length = "0x100")]
		[Token(Token = "0x6002A17")]
		public virtual ICollection get_Keys() { }

		[Address(RVA = "0x1253F7C", Offset = "0x1253F7C", Length = "0x20")]
		[Token(Token = "0x6002A0E")]
		public virtual object get_SyncRoot() { }

		[Address(RVA = "0x12545E4", Offset = "0x12545E4", Length = "0x100")]
		[Token(Token = "0x6002A18")]
		public virtual ICollection get_Values() { }

		[Address(RVA = "0x12544C4", Offset = "0x12544C4", Length = "0x20")]
		[Token(Token = "0x6002A16")]
		public virtual IDictionaryEnumerator GetEnumerator() { }

		[Address(RVA = "0x1253DD8", Offset = "0x1253DD8", Length = "0x38")]
		[Token(Token = "0x6002A08")]
		public virtual void GetObjectData(SerializationInfo info, StreamingContext context) { }

		[Address(RVA = "0x12547DC", Offset = "0x12547DC", Length = "0x4")]
		[Token(Token = "0x6002A1A")]
		public virtual void OnDeserialization(object sender) { }

		[Address(RVA = "0x12546E4", Offset = "0x12546E4", Length = "0xF8")]
		[Token(Token = "0x6002A19")]
		public virtual void Remove(object key) { }

		[Address(RVA = "0x1253E78", Offset = "0x1253E78", Length = "0x104")]
		[Token(Token = "0x6002A0D")]
		public virtual void set_Item(object key, object value) { }

		[Address(RVA = "0x12544A4", Offset = "0x12544A4", Length = "0x20")]
		[Token(Token = "0x6002A15")]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	}

	[Token(Token = "0x200059F")]
	private class ValueCollection : ICollection, IEnumerable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400176B")]
		private Hashtable _hashtable; //Field offset: 0x10

		[Token(Token = "0x17000683")]
		public override int Count
		{
			[Address(RVA = "0x1253D84", Offset = "0x1253D84", Length = "0x18")]
			[Token(Token = "0x6002A05")]
			 get { } //Length: 24
		}

		[Token(Token = "0x17000681")]
		public override bool IsSynchronized
		{
			[Address(RVA = "0x1253D44", Offset = "0x1253D44", Length = "0x20")]
			[Token(Token = "0x6002A03")]
			 get { } //Length: 32
		}

		[Token(Token = "0x17000682")]
		public override object SyncRoot
		{
			[Address(RVA = "0x1253D64", Offset = "0x1253D64", Length = "0x20")]
			[Token(Token = "0x6002A04")]
			 get { } //Length: 32
		}

		[Address(RVA = "0x1252874", Offset = "0x1252874", Length = "0x28")]
		[Token(Token = "0x6002A00")]
		internal ValueCollection(Hashtable hashtable) { }

		[Address(RVA = "0x1253B68", Offset = "0x1253B68", Length = "0x17C")]
		[Token(Token = "0x6002A01")]
		public override void CopyTo(Array array, int arrayIndex) { }

		[Address(RVA = "0x1253D84", Offset = "0x1253D84", Length = "0x18")]
		[Token(Token = "0x6002A05")]
		public override int get_Count() { }

		[Address(RVA = "0x1253D44", Offset = "0x1253D44", Length = "0x20")]
		[Token(Token = "0x6002A03")]
		public override bool get_IsSynchronized() { }

		[Address(RVA = "0x1253D64", Offset = "0x1253D64", Length = "0x20")]
		[Token(Token = "0x6002A04")]
		public override object get_SyncRoot() { }

		[Address(RVA = "0x1253CE4", Offset = "0x1253CE4", Length = "0x60")]
		[Token(Token = "0x6002A02")]
		public override IEnumerator GetEnumerator() { }

	}

	[Token(Token = "0x4001766")]
	private static ConditionalWeakTable<Object, SerializationInfo> s_serializationInfoTable; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400175B")]
	private bucket[] _buckets; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400175C")]
	private int _count; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x400175D")]
	private int _occupancy; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400175E")]
	private int _loadsize; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x400175F")]
	private float _loadFactor; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4001760")]
	private int _version; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4001761")]
	private bool _isWriterInProgress; //Field offset: 0x2C
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4001762")]
	private ICollection _keys; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4001763")]
	private ICollection _values; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4001764")]
	private IEqualityComparer _keycomparer; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4001765")]
	private object _syncRoot; //Field offset: 0x48

	[Token(Token = "0x1700067D")]
	public override int Count
	{
		[Address(RVA = "0x1252AD4", Offset = "0x1252AD4", Length = "0x8")]
		[Token(Token = "0x60029F6")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000678")]
	public override bool IsReadOnly
	{
		[Address(RVA = "0x1252664", Offset = "0x1252664", Length = "0x8")]
		[Token(Token = "0x60029ED")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000679")]
	public override bool IsSynchronized
	{
		[Address(RVA = "0x125266C", Offset = "0x125266C", Length = "0x8")]
		[Token(Token = "0x60029EE")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000677")]
	public override object Item
	{
		[Address(RVA = "0x1252010", Offset = "0x1252010", Length = "0x218")]
		[Token(Token = "0x60029E4")]
		 get { } //Length: 536
		[Address(RVA = "0x1252228", Offset = "0x1252228", Length = "0x8")]
		[Token(Token = "0x60029E5")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700067A")]
	public override ICollection Keys
	{
		[Address(RVA = "0x125277C", Offset = "0x125277C", Length = "0x68")]
		[Token(Token = "0x60029F0")]
		 get { } //Length: 104
	}

	[Token(Token = "0x17000676")]
	private static ConditionalWeakTable<Object, SerializationInfo> SerializationInfoTable
	{
		[Address(RVA = "0x12510A4", Offset = "0x12510A4", Length = "0x5C")]
		[Token(Token = "0x60029D1")]
		private get { } //Length: 92
	}

	[Token(Token = "0x1700067C")]
	public override object SyncRoot
	{
		[Address(RVA = "0x1252A64", Offset = "0x1252A64", Length = "0x70")]
		[Token(Token = "0x60029F5")]
		 get { } //Length: 112
	}

	[Token(Token = "0x1700067B")]
	public override ICollection Values
	{
		[Address(RVA = "0x125280C", Offset = "0x125280C", Length = "0x68")]
		[Token(Token = "0x60029F1")]
		 get { } //Length: 104
	}

	[Address(RVA = "0x1251100", Offset = "0x1251100", Length = "0x8")]
	[Token(Token = "0x60029D2")]
	internal Hashtable(bool trash) { }

	[Address(RVA = "0x1251108", Offset = "0x1251108", Length = "0xC")]
	[Token(Token = "0x60029D3")]
	public Hashtable() { }

	[Address(RVA = "0x12513AC", Offset = "0x12513AC", Length = "0x8")]
	[Token(Token = "0x60029D4")]
	public Hashtable(int capacity) { }

	[Address(RVA = "0x1251114", Offset = "0x1251114", Length = "0x298")]
	[Token(Token = "0x60029D5")]
	public Hashtable(int capacity, float loadFactor) { }

	[Address(RVA = "0x12513B4", Offset = "0x12513B4", Length = "0x24")]
	[Token(Token = "0x60029D6")]
	public Hashtable(int capacity, float loadFactor, IEqualityComparer equalityComparer) { }

	[Address(RVA = "0x12513D8", Offset = "0x12513D8", Length = "0x2C")]
	[Token(Token = "0x60029D7")]
	public Hashtable(IEqualityComparer equalityComparer) { }

	[Address(RVA = "0x1251404", Offset = "0x1251404", Length = "0x28")]
	[Token(Token = "0x60029D8")]
	public Hashtable(int capacity, IEqualityComparer equalityComparer) { }

	[Address(RVA = "0x125142C", Offset = "0x125142C", Length = "0x68")]
	[Token(Token = "0x60029D9")]
	protected Hashtable(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x12514E8", Offset = "0x12514E8", Length = "0x8")]
	[Token(Token = "0x60029DB")]
	public override void Add(object key, object value) { }

	[Address(RVA = "0x12518C0", Offset = "0x12518C0", Length = "0x98")]
	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
	[Token(Token = "0x60029DC")]
	public override void Clear() { }

	[Address(RVA = "0x1251984", Offset = "0x1251984", Length = "0x104")]
	[Token(Token = "0x60029DD")]
	public override object Clone() { }

	[Address(RVA = "0x1251A88", Offset = "0x1251A88", Length = "0x10")]
	[Token(Token = "0x60029DE")]
	public override bool Contains(object key) { }

	[Address(RVA = "0x1251A98", Offset = "0x1251A98", Length = "0x178")]
	[Token(Token = "0x60029DF")]
	public override bool ContainsKey(object key) { }

	[Address(RVA = "0x1251CBC", Offset = "0x1251CBC", Length = "0x104")]
	[Token(Token = "0x60029E1")]
	private void CopyEntries(Array array, int arrayIndex) { }

	[Address(RVA = "0x1251C10", Offset = "0x1251C10", Length = "0xAC")]
	[Token(Token = "0x60029E0")]
	private void CopyKeys(Array array, int arrayIndex) { }

	[Address(RVA = "0x1251DC0", Offset = "0x1251DC0", Length = "0x1A0")]
	[Token(Token = "0x60029E2")]
	public override void CopyTo(Array array, int arrayIndex) { }

	[Address(RVA = "0x1251F60", Offset = "0x1251F60", Length = "0xB0")]
	[Token(Token = "0x60029E3")]
	private void CopyValues(Array array, int arrayIndex) { }

	[Address(RVA = "0x1252230", Offset = "0x1252230", Length = "0x6C")]
	[Token(Token = "0x60029E6")]
	private void expand() { }

	[Address(RVA = "0x1252AD4", Offset = "0x1252AD4", Length = "0x8")]
	[Token(Token = "0x60029F6")]
	public override int get_Count() { }

	[Address(RVA = "0x1252664", Offset = "0x1252664", Length = "0x8")]
	[Token(Token = "0x60029ED")]
	public override bool get_IsReadOnly() { }

	[Address(RVA = "0x125266C", Offset = "0x125266C", Length = "0x8")]
	[Token(Token = "0x60029EE")]
	public override bool get_IsSynchronized() { }

	[Address(RVA = "0x1252010", Offset = "0x1252010", Length = "0x218")]
	[Token(Token = "0x60029E4")]
	public override object get_Item(object key) { }

	[Address(RVA = "0x125277C", Offset = "0x125277C", Length = "0x68")]
	[Token(Token = "0x60029F0")]
	public override ICollection get_Keys() { }

	[Address(RVA = "0x12510A4", Offset = "0x12510A4", Length = "0x5C")]
	[Token(Token = "0x60029D1")]
	private static ConditionalWeakTable<Object, SerializationInfo> get_SerializationInfoTable() { }

	[Address(RVA = "0x1252A64", Offset = "0x1252A64", Length = "0x70")]
	[Token(Token = "0x60029F5")]
	public override object get_SyncRoot() { }

	[Address(RVA = "0x125280C", Offset = "0x125280C", Length = "0x68")]
	[Token(Token = "0x60029F1")]
	public override ICollection get_Values() { }

	[Address(RVA = "0x1252540", Offset = "0x1252540", Length = "0x5C")]
	[Token(Token = "0x60029EB")]
	public override IDictionaryEnumerator GetEnumerator() { }

	[Address(RVA = "0x125259C", Offset = "0x125259C", Length = "0xC8")]
	[Token(Token = "0x60029EC")]
	protected override int GetHash(object key) { }

	[Address(RVA = "0x1252BAC", Offset = "0x1252BAC", Length = "0x538")]
	[Token(Token = "0x60029F8")]
	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x1251494", Offset = "0x1251494", Length = "0x54")]
	[Token(Token = "0x60029DA")]
	private uint InitHash(object key, int hashsize, out uint seed, out uint incr) { }

	[Address(RVA = "0x12514F0", Offset = "0x12514F0", Length = "0x3D0")]
	[Token(Token = "0x60029F2")]
	private void Insert(object key, object nvalue, bool add) { }

	[Address(RVA = "0x1252674", Offset = "0x1252674", Length = "0x108")]
	[Token(Token = "0x60029EF")]
	protected override bool KeyEquals(object item, object key) { }

	[Address(RVA = "0x12530E4", Offset = "0x12530E4", Length = "0x850")]
	[Token(Token = "0x60029F9")]
	public override void OnDeserialization(object sender) { }

	[Address(RVA = "0x12523D4", Offset = "0x12523D4", Length = "0xB8")]
	[Token(Token = "0x60029F3")]
	private void putEntry(bucket[] newBuckets, object key, object nvalue, int hashcode) { }

	[Address(RVA = "0x125229C", Offset = "0x125229C", Length = "0x120")]
	[Token(Token = "0x60029E9")]
	private void rehash(int newsize) { }

	[Address(RVA = "0x12523BC", Offset = "0x12523BC", Length = "0x18")]
	[Token(Token = "0x60029E7")]
	private void rehash() { }

	[Address(RVA = "0x125289C", Offset = "0x125289C", Length = "0x1C8")]
	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::MayFail (1))]
	[Token(Token = "0x60029F4")]
	public override void Remove(object key) { }

	[Address(RVA = "0x1252228", Offset = "0x1252228", Length = "0x8")]
	[Token(Token = "0x60029E5")]
	public override void set_Item(object key, object value) { }

	[Address(RVA = "0x1252ADC", Offset = "0x1252ADC", Length = "0xA8")]
	[Token(Token = "0x60029F7")]
	public static Hashtable Synchronized(Hashtable table) { }

	[Address(RVA = "0x125248C", Offset = "0x125248C", Length = "0x5C")]
	[Token(Token = "0x60029EA")]
	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	[Address(RVA = "0x1251958", Offset = "0x1251958", Length = "0x2C")]
	[Token(Token = "0x60029E8")]
	private void UpdateVersion() { }

}

