namespace System.Collections.Specialized;

[Token(Token = "0x200018F")]
public abstract class NameObjectCollectionBase : ICollection, IEnumerable, ISerializable, IDeserializationCallback
{
	[Token(Token = "0x2000190")]
	public class NameObjectEntry
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40005D4")]
		internal string Key; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40005D5")]
		internal object Value; //Field offset: 0x18

		[Address(RVA = "0x1747F74", Offset = "0x1747F74", Length = "0x2C")]
		[Token(Token = "0x60009E7")]
		internal NameObjectEntry(string name, object value) { }

	}

	[Token(Token = "0x2000191")]
	public class NameObjectKeysEnumerator : IEnumerator
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40005D6")]
		private int _pos; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40005D7")]
		private NameObjectCollectionBase _coll; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40005D8")]
		private int _version; //Field offset: 0x20

		[Token(Token = "0x170001F2")]
		public override object Current
		{
			[Address(RVA = "0x17485E8", Offset = "0x17485E8", Length = "0xA0")]
			[Token(Token = "0x60009EB")]
			 get { } //Length: 160
		}

		[Address(RVA = "0x1747FF8", Offset = "0x1747FF8", Length = "0x40")]
		[Token(Token = "0x60009E8")]
		internal NameObjectKeysEnumerator(NameObjectCollectionBase coll) { }

		[Address(RVA = "0x17485E8", Offset = "0x17485E8", Length = "0xA0")]
		[Token(Token = "0x60009EB")]
		public override object get_Current() { }

		[Address(RVA = "0x1748488", Offset = "0x1748488", Length = "0xD8")]
		[Token(Token = "0x60009E9")]
		public override bool MoveNext() { }

		[Address(RVA = "0x1748560", Offset = "0x1748560", Length = "0x88")]
		[Token(Token = "0x60009EA")]
		public override void Reset() { }

	}

	[Token(Token = "0x40005D3")]
	private static StringComparer defaultComparer; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40005CB")]
	private bool _readOnly; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40005CC")]
	private ArrayList _entriesArray; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40005CD")]
	private IEqualityComparer _keyComparer; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40005CE")]
	private Hashtable _entriesTable; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40005CF")]
	private NameObjectEntry _nullKeyEntry; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40005D0")]
	private SerializationInfo _serializationInfo; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40005D1")]
	private int _version; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40005D2")]
	private object _syncRoot; //Field offset: 0x48

	[Token(Token = "0x170001EF")]
	public override int Count
	{
		[Address(RVA = "0x1748038", Offset = "0x1748038", Length = "0x20")]
		[Token(Token = "0x60009E1")]
		 get { } //Length: 32
	}

	[Token(Token = "0x170001EE")]
	protected bool IsReadOnly
	{
		[Address(RVA = "0x1747F6C", Offset = "0x1747F6C", Length = "0x8")]
		[Token(Token = "0x60009D9")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170001F1")]
	private override bool System.Collections.ICollection.IsSynchronized
	{
		[Address(RVA = "0x17483D8", Offset = "0x17483D8", Length = "0x8")]
		[Token(Token = "0x60009E4")]
		private get { } //Length: 8
	}

	[Token(Token = "0x170001F0")]
	private override object System.Collections.ICollection.SyncRoot
	{
		[Address(RVA = "0x1748364", Offset = "0x1748364", Length = "0x74")]
		[Token(Token = "0x60009E3")]
		private get { } //Length: 116
	}

	[Address(RVA = "0x17483E0", Offset = "0x17483E0", Length = "0xA8")]
	[Token(Token = "0x60009E6")]
	private static NameObjectCollectionBase() { }

	[Address(RVA = "0x17434CC", Offset = "0x17434CC", Length = "0x28")]
	[Token(Token = "0x60009D3")]
	protected NameObjectCollectionBase(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x17441F0", Offset = "0x17441F0", Length = "0x8")]
	[Token(Token = "0x60009D2")]
	internal NameObjectCollectionBase(DBNull dummy) { }

	[Address(RVA = "0x1743360", Offset = "0x1743360", Length = "0x60")]
	[Token(Token = "0x60009CF")]
	protected NameObjectCollectionBase() { }

	[Address(RVA = "0x1746E30", Offset = "0x1746E30", Length = "0x80")]
	[Token(Token = "0x60009D0")]
	protected NameObjectCollectionBase(IEqualityComparer equalityComparer) { }

	[Address(RVA = "0x1743434", Offset = "0x1743434", Length = "0x2C")]
	[Token(Token = "0x60009D1")]
	protected NameObjectCollectionBase(int capacity, IEqualityComparer equalityComparer) { }

	[Address(RVA = "0x17438B8", Offset = "0x17438B8", Length = "0x158")]
	[Token(Token = "0x60009DA")]
	protected void BaseAdd(string name, object value) { }

	[Address(RVA = "0x1743F74", Offset = "0x1743F74", Length = "0x9C")]
	[Token(Token = "0x60009DE")]
	protected object BaseGet(int index) { }

	[Address(RVA = "0x17438A0", Offset = "0x17438A0", Length = "0x18")]
	[Token(Token = "0x60009DC")]
	protected object BaseGet(string name) { }

	[Address(RVA = "0x17440D4", Offset = "0x17440D4", Length = "0xC4")]
	[Token(Token = "0x60009E5")]
	protected String[] BaseGetAllKeys() { }

	[Address(RVA = "0x1744014", Offset = "0x1744014", Length = "0x9C")]
	[Token(Token = "0x60009DF")]
	protected string BaseGetKey(int index) { }

	[Address(RVA = "0x1743CC0", Offset = "0x1743CC0", Length = "0x210")]
	[Token(Token = "0x60009DB")]
	protected void BaseRemove(string name) { }

	[Address(RVA = "0x1743C10", Offset = "0x1743C10", Length = "0xA8")]
	[Token(Token = "0x60009DD")]
	protected void BaseSet(string name, object value) { }

	[Address(RVA = "0x1747EB4", Offset = "0x1747EB4", Length = "0xB8")]
	[Token(Token = "0x60009D8")]
	private NameObjectEntry FindEntry(string key) { }

	[Address(RVA = "0x1748038", Offset = "0x1748038", Length = "0x20")]
	[Token(Token = "0x60009E1")]
	public override int get_Count() { }

	[Address(RVA = "0x1747F6C", Offset = "0x1747F6C", Length = "0x8")]
	[Token(Token = "0x60009D9")]
	protected bool get_IsReadOnly() { }

	[Address(RVA = "0x1747FA0", Offset = "0x1747FA0", Length = "0x58")]
	[Token(Token = "0x60009E0")]
	public override IEnumerator GetEnumerator() { }

	[Address(RVA = "0x1747014", Offset = "0x1747014", Length = "0x57C")]
	[Token(Token = "0x60009D4")]
	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x174773C", Offset = "0x174773C", Length = "0x74C")]
	[Token(Token = "0x60009D5")]
	public override void OnDeserialization(object sender) { }

	[Address(RVA = "0x1746F5C", Offset = "0x1746F5C", Length = "0xB8")]
	[Token(Token = "0x60009D7")]
	private void Reset(int capacity) { }

	[Address(RVA = "0x1746EB0", Offset = "0x1746EB0", Length = "0xAC")]
	[Token(Token = "0x60009D6")]
	private void Reset() { }

	[Address(RVA = "0x1748058", Offset = "0x1748058", Length = "0x30C")]
	[Token(Token = "0x60009E2")]
	private override void System.Collections.ICollection.CopyTo(Array array, int index) { }

	[Address(RVA = "0x17483D8", Offset = "0x17483D8", Length = "0x8")]
	[Token(Token = "0x60009E4")]
	private override bool System.Collections.ICollection.get_IsSynchronized() { }

	[Address(RVA = "0x1748364", Offset = "0x1748364", Length = "0x74")]
	[Token(Token = "0x60009E3")]
	private override object System.Collections.ICollection.get_SyncRoot() { }

}

