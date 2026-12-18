namespace System.Collections.Generic;

[DebuggerDisplay("Count = {Count}")]
[DebuggerTypeProxy(typeof(IDictionaryDebugView`2))]
[DefaultMember("Item")]
[Token(Token = "0x20005BA")]
public class Dictionary : IDictionary<TKey, TValue>, ICollection<KeyValuePair`2<TKey, TValue>>, IEnumerable<KeyValuePair`2<TKey, TValue>>, IEnumerable, IDictionary, ICollection, IReadOnlyDictionary<TKey, TValue>, IReadOnlyCollection<KeyValuePair`2<TKey, TValue>>, ISerializable, IDeserializationCallback
{
	[Token(Token = "0x20005BB")]
	private struct Entry
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40017C2")]
		public int hashCode; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40017C3")]
		public int next; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40017C4")]
		public TKey key; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40017C5")]
		public TValue value; //Field offset: 0x0

	}

	[Token(Token = "0x20005BC")]
	internal struct Enumerator : IEnumerator<KeyValuePair`2<TKey, TValue>>, IDisposable, IEnumerator, IDictionaryEnumerator
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40017C6")]
		private Dictionary<TKey, TValue> _dictionary; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40017C7")]
		private int _version; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40017C8")]
		private int _index; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40017C9")]
		private KeyValuePair<TKey, TValue> _current; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40017CA")]
		private int _getEnumeratorRetType; //Field offset: 0x0

		[Token(Token = "0x170006EB")]
		public override KeyValuePair<TKey, TValue> Current
		{
			[Address(RVA = "0xFDE76C", Offset = "0xFDE76C", Length = "0x8C")]
			[Token(Token = "0x6002B65")]
			 get { } //Length: 140
		}

		[Token(Token = "0x170006ED")]
		private override DictionaryEntry System.Collections.IDictionaryEnumerator.Entry
		{
			[Address(RVA = "0xFDF028", Offset = "0xFDF028", Length = "0x3A0")]
			[Token(Token = "0x6002B69")]
			private get { } //Length: 928
		}

		[Token(Token = "0x170006EE")]
		private override object System.Collections.IDictionaryEnumerator.Key
		{
			[Address(RVA = "0xFDF3C8", Offset = "0xFDF3C8", Length = "0x248")]
			[Token(Token = "0x6002B6A")]
			private get { } //Length: 584
		}

		[Token(Token = "0x170006EF")]
		private override object System.Collections.IDictionaryEnumerator.Value
		{
			[Address(RVA = "0xFDF610", Offset = "0xFDF610", Length = "0xA0C")]
			[Token(Token = "0x6002B6B")]
			private get { } //Length: 2572
		}

		[Token(Token = "0x170006EC")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xFDE7FC", Offset = "0xFDE7FC", Length = "0x6E4")]
			[Token(Token = "0x6002B67")]
			private get { } //Length: 1764
		}

		[Address(RVA = "0xFDE03C", Offset = "0xFDE03C", Length = "0x1A4")]
		[Token(Token = "0x6002B63")]
		internal Enumerator(Dictionary<TKey, TValue> dictionary, int getEnumeratorRetType) { }

		[Address(RVA = "0xFDE7F8", Offset = "0xFDE7F8", Length = "0x4")]
		[Token(Token = "0x6002B66")]
		public override void Dispose() { }

		[Address(RVA = "0xFDE76C", Offset = "0xFDE76C", Length = "0x8C")]
		[Token(Token = "0x6002B65")]
		public override KeyValuePair<TKey, TValue> get_Current() { }

		[Address(RVA = "0xFDE1E0", Offset = "0xFDE1E0", Length = "0x58C")]
		[Token(Token = "0x6002B64")]
		public override bool MoveNext() { }

		[Address(RVA = "0xFDF028", Offset = "0xFDF028", Length = "0x3A0")]
		[Token(Token = "0x6002B69")]
		private override DictionaryEntry System.Collections.IDictionaryEnumerator.get_Entry() { }

		[Address(RVA = "0xFDF3C8", Offset = "0xFDF3C8", Length = "0x248")]
		[Token(Token = "0x6002B6A")]
		private override object System.Collections.IDictionaryEnumerator.get_Key() { }

		[Address(RVA = "0xFDF610", Offset = "0xFDF610", Length = "0xA0C")]
		[Token(Token = "0x6002B6B")]
		private override object System.Collections.IDictionaryEnumerator.get_Value() { }

		[Address(RVA = "0xFDE7FC", Offset = "0xFDE7FC", Length = "0x6E4")]
		[Token(Token = "0x6002B67")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xFDEEE0", Offset = "0xFDEEE0", Length = "0x148")]
		[Token(Token = "0x6002B68")]
		private override void System.Collections.IEnumerator.Reset() { }

	}

	[DebuggerDisplay("Count = {Count}")]
	[DebuggerTypeProxy(typeof(DictionaryKeyCollectionDebugView`2))]
	[Token(Token = "0x20005BD")]
	internal sealed class KeyCollection : ICollection<TKey>, IEnumerable<TKey>, IEnumerable, ICollection, IReadOnlyCollection<TKey>
	{
		[Token(Token = "0x20005BE")]
		internal struct Enumerator : IEnumerator<TKey>, IDisposable, IEnumerator
		{
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40017CC")]
			private Dictionary<TKey, TValue> _dictionary; //Field offset: 0x0
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40017CD")]
			private int _index; //Field offset: 0x0
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40017CE")]
			private int _version; //Field offset: 0x0
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40017CF")]
			private TKey _currentKey; //Field offset: 0x0

			[Token(Token = "0x170006F4")]
			public override TKey Current
			{
				[Address(RVA = "0xFE31F8", Offset = "0xFE31F8", Length = "0x8C")]
				[Token(Token = "0x6002B7D")]
				 get { } //Length: 140
			}

			[Token(Token = "0x170006F5")]
			private override object System.Collections.IEnumerator.Current
			{
				[Address(RVA = "0xFE3284", Offset = "0xFE3284", Length = "0x1C4")]
				[Token(Token = "0x6002B7E")]
				private get { } //Length: 452
			}

			[Address(RVA = "0xFE2CB4", Offset = "0xFE2CB4", Length = "0x158")]
			[Token(Token = "0x6002B7A")]
			internal Enumerator(Dictionary<TKey, TValue> dictionary) { }

			[Address(RVA = "0xFE2E0C", Offset = "0xFE2E0C", Length = "0x4")]
			[Token(Token = "0x6002B7B")]
			public override void Dispose() { }

			[Address(RVA = "0xFE31F8", Offset = "0xFE31F8", Length = "0x8C")]
			[Token(Token = "0x6002B7D")]
			public override TKey get_Current() { }

			[Address(RVA = "0xFE2E10", Offset = "0xFE2E10", Length = "0x3E8")]
			[Token(Token = "0x6002B7C")]
			public override bool MoveNext() { }

			[Address(RVA = "0xFE3284", Offset = "0xFE3284", Length = "0x1C4")]
			[Token(Token = "0x6002B7E")]
			private override object System.Collections.IEnumerator.get_Current() { }

			[Address(RVA = "0xFE3448", Offset = "0xFE3448", Length = "0x148")]
			[Token(Token = "0x6002B7F")]
			private override void System.Collections.IEnumerator.Reset() { }

		}

		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40017CB")]
		private Dictionary<TKey, TValue> _dictionary; //Field offset: 0x0

		[Token(Token = "0x170006F0")]
		public override int Count
		{
			[Address(RVA = "0x1004CE4", Offset = "0x1004CE4", Length = "0x20")]
			[Token(Token = "0x6002B6F")]
			 get { } //Length: 32
		}

		[Token(Token = "0x170006F1")]
		private override bool System.Collections.Generic.ICollection<TKey>.IsReadOnly
		{
			[Address(RVA = "0x1004D04", Offset = "0x1004D04", Length = "0x8")]
			[Token(Token = "0x6002B70")]
			private get { } //Length: 8
		}

		[Token(Token = "0x170006F2")]
		private override bool System.Collections.ICollection.IsSynchronized
		{
			[Address(RVA = "0x1005400", Offset = "0x1005400", Length = "0x8")]
			[Token(Token = "0x6002B78")]
			private get { } //Length: 8
		}

		[Token(Token = "0x170006F3")]
		private override object System.Collections.ICollection.SyncRoot
		{
			[Address(RVA = "0x1005408", Offset = "0x1005408", Length = "0xA4")]
			[Token(Token = "0x6002B79")]
			private get { } //Length: 164
		}

		[Address(RVA = "0x1004A50", Offset = "0x1004A50", Length = "0x38")]
		[Token(Token = "0x6002B6C")]
		public KeyCollection(Dictionary<TKey, TValue> dictionary) { }

		[Address(RVA = "0x1004B34", Offset = "0x1004B34", Length = "0x1B0")]
		[Token(Token = "0x6002B6E")]
		public override void CopyTo(TKey[] array, int index) { }

		[Address(RVA = "0x1004CE4", Offset = "0x1004CE4", Length = "0x20")]
		[Token(Token = "0x6002B6F")]
		public override int get_Count() { }

		[Address(RVA = "0x1004A88", Offset = "0x1004A88", Length = "0xAC")]
		[Token(Token = "0x6002B6D")]
		public Enumerator<TKey, TValue> GetEnumerator() { }

		[Address(RVA = "0x1004D0C", Offset = "0x1004D0C", Length = "0xC")]
		[Token(Token = "0x6002B71")]
		private override void System.Collections.Generic.ICollection<TKey>.Add(TKey item) { }

		[Address(RVA = "0x1004D18", Offset = "0x1004D18", Length = "0xC")]
		[Token(Token = "0x6002B72")]
		private override void System.Collections.Generic.ICollection<TKey>.Clear() { }

		[Address(RVA = "0x1004D24", Offset = "0x1004D24", Length = "0xC8")]
		[Token(Token = "0x6002B73")]
		private override bool System.Collections.Generic.ICollection<TKey>.Contains(TKey item) { }

		[Address(RVA = "0x1004D04", Offset = "0x1004D04", Length = "0x8")]
		[Token(Token = "0x6002B70")]
		private override bool System.Collections.Generic.ICollection<TKey>.get_IsReadOnly() { }

		[Address(RVA = "0x1004DEC", Offset = "0x1004DEC", Length = "0x1C")]
		[Token(Token = "0x6002B74")]
		private override bool System.Collections.Generic.ICollection<TKey>.Remove(TKey item) { }

		[Address(RVA = "0x1004E08", Offset = "0x1004E08", Length = "0xAC")]
		[Token(Token = "0x6002B75")]
		private override IEnumerator<TKey> System.Collections.Generic.IEnumerable<TKey>.GetEnumerator() { }

		[Address(RVA = "0x1004F60", Offset = "0x1004F60", Length = "0x4A0")]
		[Token(Token = "0x6002B77")]
		private override void System.Collections.ICollection.CopyTo(Array array, int index) { }

		[Address(RVA = "0x1005400", Offset = "0x1005400", Length = "0x8")]
		[Token(Token = "0x6002B78")]
		private override bool System.Collections.ICollection.get_IsSynchronized() { }

		[Address(RVA = "0x1005408", Offset = "0x1005408", Length = "0xA4")]
		[Token(Token = "0x6002B79")]
		private override object System.Collections.ICollection.get_SyncRoot() { }

		[Address(RVA = "0x1004EB4", Offset = "0x1004EB4", Length = "0xAC")]
		[Token(Token = "0x6002B76")]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	}

	[DebuggerDisplay("Count = {Count}")]
	[DebuggerTypeProxy(typeof(DictionaryValueCollectionDebugView`2))]
	[Token(Token = "0x20005BF")]
	internal sealed class ValueCollection : ICollection<TValue>, IEnumerable<TValue>, IEnumerable, ICollection, IReadOnlyCollection<TValue>
	{
		[Token(Token = "0x20005C0")]
		internal struct Enumerator : IEnumerator<TValue>, IDisposable, IEnumerator
		{
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40017D1")]
			private Dictionary<TKey, TValue> _dictionary; //Field offset: 0x0
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40017D2")]
			private int _index; //Field offset: 0x0
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40017D3")]
			private int _version; //Field offset: 0x0
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40017D4")]
			private TValue _currentValue; //Field offset: 0x0

			[Token(Token = "0x170006FA")]
			public override TValue Current
			{
				[Address(RVA = "0xFE3AD4", Offset = "0xFE3AD4", Length = "0x8C")]
				[Token(Token = "0x6002B91")]
				 get { } //Length: 140
			}

			[Token(Token = "0x170006FB")]
			private override object System.Collections.IEnumerator.Current
			{
				[Address(RVA = "0xFE3B60", Offset = "0xFE3B60", Length = "0x1C4")]
				[Token(Token = "0x6002B92")]
				private get { } //Length: 452
			}

			[Address(RVA = "0xFE3590", Offset = "0xFE3590", Length = "0x158")]
			[Token(Token = "0x6002B8E")]
			internal Enumerator(Dictionary<TKey, TValue> dictionary) { }

			[Address(RVA = "0xFE36E8", Offset = "0xFE36E8", Length = "0x4")]
			[Token(Token = "0x6002B8F")]
			public override void Dispose() { }

			[Address(RVA = "0xFE3AD4", Offset = "0xFE3AD4", Length = "0x8C")]
			[Token(Token = "0x6002B91")]
			public override TValue get_Current() { }

			[Address(RVA = "0xFE36EC", Offset = "0xFE36EC", Length = "0x3E8")]
			[Token(Token = "0x6002B90")]
			public override bool MoveNext() { }

			[Address(RVA = "0xFE3B60", Offset = "0xFE3B60", Length = "0x1C4")]
			[Token(Token = "0x6002B92")]
			private override object System.Collections.IEnumerator.get_Current() { }

			[Address(RVA = "0xFE3D24", Offset = "0xFE3D24", Length = "0x148")]
			[Token(Token = "0x6002B93")]
			private override void System.Collections.IEnumerator.Reset() { }

		}

		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40017D0")]
		private Dictionary<TKey, TValue> _dictionary; //Field offset: 0x0

		[Token(Token = "0x170006F6")]
		public override int Count
		{
			[Address(RVA = "0x10875BC", Offset = "0x10875BC", Length = "0x20")]
			[Token(Token = "0x6002B83")]
			 get { } //Length: 32
		}

		[Token(Token = "0x170006F7")]
		private override bool System.Collections.Generic.ICollection<TValue>.IsReadOnly
		{
			[Address(RVA = "0x10875DC", Offset = "0x10875DC", Length = "0x8")]
			[Token(Token = "0x6002B84")]
			private get { } //Length: 8
		}

		[Token(Token = "0x170006F8")]
		private override bool System.Collections.ICollection.IsSynchronized
		{
			[Address(RVA = "0x1087CD8", Offset = "0x1087CD8", Length = "0x8")]
			[Token(Token = "0x6002B8C")]
			private get { } //Length: 8
		}

		[Token(Token = "0x170006F9")]
		private override object System.Collections.ICollection.SyncRoot
		{
			[Address(RVA = "0x1087CE0", Offset = "0x1087CE0", Length = "0xA4")]
			[Token(Token = "0x6002B8D")]
			private get { } //Length: 164
		}

		[Address(RVA = "0x1087328", Offset = "0x1087328", Length = "0x38")]
		[Token(Token = "0x6002B80")]
		public ValueCollection(Dictionary<TKey, TValue> dictionary) { }

		[Address(RVA = "0x108740C", Offset = "0x108740C", Length = "0x1B0")]
		[Token(Token = "0x6002B82")]
		public override void CopyTo(TValue[] array, int index) { }

		[Address(RVA = "0x10875BC", Offset = "0x10875BC", Length = "0x20")]
		[Token(Token = "0x6002B83")]
		public override int get_Count() { }

		[Address(RVA = "0x1087360", Offset = "0x1087360", Length = "0xAC")]
		[Token(Token = "0x6002B81")]
		public Enumerator<TKey, TValue> GetEnumerator() { }

		[Address(RVA = "0x10875E4", Offset = "0x10875E4", Length = "0xC")]
		[Token(Token = "0x6002B85")]
		private override void System.Collections.Generic.ICollection<TValue>.Add(TValue item) { }

		[Address(RVA = "0x108760C", Offset = "0x108760C", Length = "0xC")]
		[Token(Token = "0x6002B87")]
		private override void System.Collections.Generic.ICollection<TValue>.Clear() { }

		[Address(RVA = "0x1087618", Offset = "0x1087618", Length = "0xC8")]
		[Token(Token = "0x6002B88")]
		private override bool System.Collections.Generic.ICollection<TValue>.Contains(TValue item) { }

		[Address(RVA = "0x10875DC", Offset = "0x10875DC", Length = "0x8")]
		[Token(Token = "0x6002B84")]
		private override bool System.Collections.Generic.ICollection<TValue>.get_IsReadOnly() { }

		[Address(RVA = "0x10875F0", Offset = "0x10875F0", Length = "0x1C")]
		[Token(Token = "0x6002B86")]
		private override bool System.Collections.Generic.ICollection<TValue>.Remove(TValue item) { }

		[Address(RVA = "0x10876E0", Offset = "0x10876E0", Length = "0xAC")]
		[Token(Token = "0x6002B89")]
		private override IEnumerator<TValue> System.Collections.Generic.IEnumerable<TValue>.GetEnumerator() { }

		[Address(RVA = "0x1087838", Offset = "0x1087838", Length = "0x4A0")]
		[Token(Token = "0x6002B8B")]
		private override void System.Collections.ICollection.CopyTo(Array array, int index) { }

		[Address(RVA = "0x1087CD8", Offset = "0x1087CD8", Length = "0x8")]
		[Token(Token = "0x6002B8C")]
		private override bool System.Collections.ICollection.get_IsSynchronized() { }

		[Address(RVA = "0x1087CE0", Offset = "0x1087CE0", Length = "0xA4")]
		[Token(Token = "0x6002B8D")]
		private override object System.Collections.ICollection.get_SyncRoot() { }

		[Address(RVA = "0x108778C", Offset = "0x108778C", Length = "0xAC")]
		[Token(Token = "0x6002B8A")]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	}

	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40017B8")]
	private Int32[] _buckets; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40017B9")]
	private Entry<TKey, TValue>[] _entries; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40017BA")]
	private int _count; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40017BB")]
	private int _freeList; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40017BC")]
	private int _freeCount; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40017BD")]
	private int _version; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40017BE")]
	private IEqualityComparer<TKey> _comparer; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40017BF")]
	private KeyCollection<TKey, TValue> _keys; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40017C0")]
	private ValueCollection<TKey, TValue> _values; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40017C1")]
	private object _syncRoot; //Field offset: 0x0

	[Token(Token = "0x170006DC")]
	public override int Count
	{
		[Address(RVA = "0xFC3AFC", Offset = "0xFC3AFC", Length = "0x10")]
		[Token(Token = "0x6002B34")]
		 get { } //Length: 16
	}

	[Token(Token = "0x170006E3")]
	public override TValue Item
	{
		[Address(RVA = "0xFC3D64", Offset = "0xFC3D64", Length = "0x1BC")]
		[Token(Token = "0x6002B3B")]
		 get { } //Length: 444
		[Address(RVA = "0xFC3F20", Offset = "0xFC3F20", Length = "0x158")]
		[Token(Token = "0x6002B3C")]
		 set { } //Length: 344
	}

	[Token(Token = "0x170006DD")]
	public KeyCollection<TKey, TValue> Keys
	{
		[Address(RVA = "0xFC3B0C", Offset = "0xFC3B0C", Length = "0x64")]
		[Token(Token = "0x6002B35")]
		 get { } //Length: 100
	}

	[Token(Token = "0x170006E4")]
	private override bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.IsReadOnly
	{
		[Address(RVA = "0xFC8910", Offset = "0xFC8910", Length = "0x8")]
		[Token(Token = "0x6002B52")]
		private get { } //Length: 8
	}

	[Token(Token = "0x170006DE")]
	private override ICollection<TKey> System.Collections.Generic.IDictionary<TKey,TValue>.Keys
	{
		[Address(RVA = "0xFC3B70", Offset = "0xFC3B70", Length = "0x64")]
		[Token(Token = "0x6002B36")]
		private get { } //Length: 100
	}

	[Token(Token = "0x170006E1")]
	private override ICollection<TValue> System.Collections.Generic.IDictionary<TKey,TValue>.Values
	{
		[Address(RVA = "0xFC3C9C", Offset = "0xFC3C9C", Length = "0x64")]
		[Token(Token = "0x6002B39")]
		private get { } //Length: 100
	}

	[Token(Token = "0x170006DF")]
	private override IEnumerable<TKey> System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.Keys
	{
		[Address(RVA = "0xFC3BD4", Offset = "0xFC3BD4", Length = "0x64")]
		[Token(Token = "0x6002B37")]
		private get { } //Length: 100
	}

	[Token(Token = "0x170006E2")]
	private override IEnumerable<TValue> System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.Values
	{
		[Address(RVA = "0xFC3D00", Offset = "0xFC3D00", Length = "0x64")]
		[Token(Token = "0x6002B3A")]
		private get { } //Length: 100
	}

	[Token(Token = "0x170006E5")]
	private override bool System.Collections.ICollection.IsSynchronized
	{
		[Address(RVA = "0xFC9234", Offset = "0xFC9234", Length = "0x8")]
		[Token(Token = "0x6002B57")]
		private get { } //Length: 8
	}

	[Token(Token = "0x170006E6")]
	private override object System.Collections.ICollection.SyncRoot
	{
		[Address(RVA = "0xFC923C", Offset = "0xFC923C", Length = "0x70")]
		[Token(Token = "0x6002B58")]
		private get { } //Length: 112
	}

	[Token(Token = "0x170006E7")]
	private override bool System.Collections.IDictionary.IsReadOnly
	{
		[Address(RVA = "0xFC92AC", Offset = "0xFC92AC", Length = "0x8")]
		[Token(Token = "0x6002B59")]
		private get { } //Length: 8
	}

	[Token(Token = "0x170006EA")]
	private override object System.Collections.IDictionary.Item
	{
		[Address(RVA = "0xFC92D4", Offset = "0xFC92D4", Length = "0x1C8")]
		[Token(Token = "0x6002B5C")]
		private get { } //Length: 456
		[Address(RVA = "0xFC949C", Offset = "0xFC949C", Length = "0x3DC")]
		[Token(Token = "0x6002B5D")]
		private set { } //Length: 988
	}

	[Token(Token = "0x170006E8")]
	private override ICollection System.Collections.IDictionary.Keys
	{
		[Address(RVA = "0xFC92B4", Offset = "0xFC92B4", Length = "0x10")]
		[Token(Token = "0x6002B5A")]
		private get { } //Length: 16
	}

	[Token(Token = "0x170006E9")]
	private override ICollection System.Collections.IDictionary.Values
	{
		[Address(RVA = "0xFC92C4", Offset = "0xFC92C4", Length = "0x10")]
		[Token(Token = "0x6002B5B")]
		private get { } //Length: 16
	}

	[Token(Token = "0x170006E0")]
	public ValueCollection<TKey, TValue> Values
	{
		[Address(RVA = "0xFC3C38", Offset = "0xFC3C38", Length = "0x64")]
		[Token(Token = "0x6002B38")]
		 get { } //Length: 100
	}

	[Address(RVA = "0xFC3118", Offset = "0xFC3118", Length = "0x18")]
	[Token(Token = "0x6002B2D")]
	public Dictionary`2() { }

	[Address(RVA = "0xFC3130", Offset = "0xFC3130", Length = "0x14")]
	[Token(Token = "0x6002B2E")]
	public Dictionary`2(int capacity) { }

	[Address(RVA = "0xFC3144", Offset = "0xFC3144", Length = "0x18")]
	[Token(Token = "0x6002B2F")]
	public Dictionary`2(IEqualityComparer<TKey> comparer) { }

	[Address(RVA = "0xFC315C", Offset = "0xFC315C", Length = "0x80")]
	[Token(Token = "0x6002B30")]
	public Dictionary`2(int capacity, IEqualityComparer<TKey> comparer) { }

	[Address(RVA = "0xFC31DC", Offset = "0xFC31DC", Length = "0x14")]
	[Token(Token = "0x6002B31")]
	public Dictionary`2(IDictionary<TKey, TValue> dictionary) { }

	[Address(RVA = "0xFC31F0", Offset = "0xFC31F0", Length = "0x874")]
	[Token(Token = "0x6002B32")]
	public Dictionary`2(IDictionary<TKey, TValue> dictionary, IEqualityComparer<TKey> comparer) { }

	[Address(RVA = "0xFC3A64", Offset = "0xFC3A64", Length = "0x98")]
	[Token(Token = "0x6002B33")]
	protected Dictionary`2(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0xFC4078", Offset = "0xFC4078", Length = "0x158")]
	[Token(Token = "0x6002B3D")]
	public override void Add(TKey key, TValue value) { }

	[Address(RVA = "0xFC4A60", Offset = "0xFC4A60", Length = "0x6C")]
	[Token(Token = "0x6002B41")]
	public override void Clear() { }

	[Address(RVA = "0xFC4ACC", Offset = "0xFC4ACC", Length = "0xE4")]
	[Token(Token = "0x6002B42")]
	public override bool ContainsKey(TKey key) { }

	[Address(RVA = "0xFC4BB0", Offset = "0xFC4BB0", Length = "0x480")]
	[Token(Token = "0x6002B43")]
	public bool ContainsValue(TValue value) { }

	[Address(RVA = "0xFC5030", Offset = "0xFC5030", Length = "0x3A0")]
	[Token(Token = "0x6002B44")]
	private void CopyTo(KeyValuePair<TKey, TValue>[] array, int index) { }

	[Address(RVA = "0xFC914C", Offset = "0xFC914C", Length = "0xE8")]
	[Token(Token = "0x6002B56")]
	public int EnsureCapacity(int capacity) { }

	[Address(RVA = "0xFC572C", Offset = "0xFC572C", Length = "0x848")]
	[Token(Token = "0x6002B48")]
	private int FindEntry(TKey key) { }

	[Address(RVA = "0xFC3AFC", Offset = "0xFC3AFC", Length = "0x10")]
	[Token(Token = "0x6002B34")]
	public override int get_Count() { }

	[Address(RVA = "0xFC3D64", Offset = "0xFC3D64", Length = "0x1BC")]
	[Token(Token = "0x6002B3B")]
	public override TValue get_Item(TKey key) { }

	[Address(RVA = "0xFC3B0C", Offset = "0xFC3B0C", Length = "0x64")]
	[Token(Token = "0x6002B35")]
	public KeyCollection<TKey, TValue> get_Keys() { }

	[Address(RVA = "0xFC3C38", Offset = "0xFC3C38", Length = "0x64")]
	[Token(Token = "0x6002B38")]
	public ValueCollection<TKey, TValue> get_Values() { }

	[Address(RVA = "0xFC53D0", Offset = "0xFC53D0", Length = "0xB0")]
	[Token(Token = "0x6002B45")]
	public Enumerator<TKey, TValue> GetEnumerator() { }

	[Address(RVA = "0xFC5530", Offset = "0xFC5530", Length = "0x1FC")]
	[Token(Token = "0x6002B47")]
	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0xFC5F74", Offset = "0xFC5F74", Length = "0xCC")]
	[Token(Token = "0x6002B49")]
	private int Initialize(int capacity) { }

	[Address(RVA = "0xFC9878", Offset = "0xFC9878", Length = "0x70")]
	[Token(Token = "0x6002B5E")]
	private static bool IsCompatibleKey(object key) { }

	[Address(RVA = "0xFC6C3C", Offset = "0xFC6C3C", Length = "0x650")]
	[Token(Token = "0x6002B4B")]
	public override void OnDeserialization(object sender) { }

	[Address(RVA = "0xFC772C", Offset = "0xFC772C", Length = "0x764")]
	[Token(Token = "0x6002B4E")]
	public override bool Remove(TKey key) { }

	[Address(RVA = "0xFC7E90", Offset = "0xFC7E90", Length = "0x77C")]
	[Token(Token = "0x6002B4F")]
	public bool Remove(TKey key, out TValue value) { }

	[Address(RVA = "0xFC7310", Offset = "0xFC7310", Length = "0x41C")]
	[Token(Token = "0x6002B4D")]
	private void Resize(int newSize, bool forceNewHashCodes) { }

	[Address(RVA = "0xFC728C", Offset = "0xFC728C", Length = "0x84")]
	[Token(Token = "0x6002B4C")]
	private void Resize() { }

	[Address(RVA = "0xFC3F20", Offset = "0xFC3F20", Length = "0x158")]
	[Token(Token = "0x6002B3C")]
	public override void set_Item(TKey key, TValue value) { }

	[Address(RVA = "0xFC41D0", Offset = "0xFC41D0", Length = "0x210")]
	[Token(Token = "0x6002B3E")]
	private override void System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add(KeyValuePair<TKey, TValue> keyValuePair) { }

	[Address(RVA = "0xFC43E0", Offset = "0xFC43E0", Length = "0x2E0")]
	[Token(Token = "0x6002B3F")]
	private override bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains(KeyValuePair<TKey, TValue> keyValuePair) { }

	[Address(RVA = "0xFC8918", Offset = "0xFC8918", Length = "0x10")]
	[Token(Token = "0x6002B53")]
	private override void System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo(KeyValuePair<TKey, TValue>[] array, int index) { }

	[Address(RVA = "0xFC8910", Offset = "0xFC8910", Length = "0x8")]
	[Token(Token = "0x6002B52")]
	private override bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly() { }

	[Address(RVA = "0xFC46C0", Offset = "0xFC46C0", Length = "0x3A0")]
	[Token(Token = "0x6002B40")]
	private override bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove(KeyValuePair<TKey, TValue> keyValuePair) { }

	[Address(RVA = "0xFC3B70", Offset = "0xFC3B70", Length = "0x64")]
	[Token(Token = "0x6002B36")]
	private override ICollection<TKey> System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys() { }

	[Address(RVA = "0xFC3C9C", Offset = "0xFC3C9C", Length = "0x64")]
	[Token(Token = "0x6002B39")]
	private override ICollection<TValue> System.Collections.Generic.IDictionary<TKey,TValue>.get_Values() { }

	[Address(RVA = "0xFC5480", Offset = "0xFC5480", Length = "0xB0")]
	[Token(Token = "0x6002B46")]
	private override IEnumerator<KeyValuePair`2<TKey, TValue>> System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator() { }

	[Address(RVA = "0xFC3BD4", Offset = "0xFC3BD4", Length = "0x64")]
	[Token(Token = "0x6002B37")]
	private override IEnumerable<TKey> System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Keys() { }

	[Address(RVA = "0xFC3D00", Offset = "0xFC3D00", Length = "0x64")]
	[Token(Token = "0x6002B3A")]
	private override IEnumerable<TValue> System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Values() { }

	[Address(RVA = "0xFC8928", Offset = "0xFC8928", Length = "0x774")]
	[Token(Token = "0x6002B54")]
	private override void System.Collections.ICollection.CopyTo(Array array, int index) { }

	[Address(RVA = "0xFC9234", Offset = "0xFC9234", Length = "0x8")]
	[Token(Token = "0x6002B57")]
	private override bool System.Collections.ICollection.get_IsSynchronized() { }

	[Address(RVA = "0xFC923C", Offset = "0xFC923C", Length = "0x70")]
	[Token(Token = "0x6002B58")]
	private override object System.Collections.ICollection.get_SyncRoot() { }

	[Address(RVA = "0xFC98E8", Offset = "0xFC98E8", Length = "0x3DC")]
	[Token(Token = "0x6002B5F")]
	private override void System.Collections.IDictionary.Add(object key, object value) { }

	[Address(RVA = "0xFC9CC4", Offset = "0xFC9CC4", Length = "0x11C")]
	[Token(Token = "0x6002B60")]
	private override bool System.Collections.IDictionary.Contains(object key) { }

	[Address(RVA = "0xFC92AC", Offset = "0xFC92AC", Length = "0x8")]
	[Token(Token = "0x6002B59")]
	private override bool System.Collections.IDictionary.get_IsReadOnly() { }

	[Address(RVA = "0xFC92D4", Offset = "0xFC92D4", Length = "0x1C8")]
	[Token(Token = "0x6002B5C")]
	private override object System.Collections.IDictionary.get_Item(object key) { }

	[Address(RVA = "0xFC92B4", Offset = "0xFC92B4", Length = "0x10")]
	[Token(Token = "0x6002B5A")]
	private override ICollection System.Collections.IDictionary.get_Keys() { }

	[Address(RVA = "0xFC92C4", Offset = "0xFC92C4", Length = "0x10")]
	[Token(Token = "0x6002B5B")]
	private override ICollection System.Collections.IDictionary.get_Values() { }

	[Address(RVA = "0xFC9DE0", Offset = "0xFC9DE0", Length = "0xB0")]
	[Token(Token = "0x6002B61")]
	private override IDictionaryEnumerator System.Collections.IDictionary.GetEnumerator() { }

	[Address(RVA = "0xFC9E90", Offset = "0xFC9E90", Length = "0x110")]
	[Token(Token = "0x6002B62")]
	private override void System.Collections.IDictionary.Remove(object key) { }

	[Address(RVA = "0xFC949C", Offset = "0xFC949C", Length = "0x3DC")]
	[Token(Token = "0x6002B5D")]
	private override void System.Collections.IDictionary.set_Item(object key, object value) { }

	[Address(RVA = "0xFC909C", Offset = "0xFC909C", Length = "0xB0")]
	[Token(Token = "0x6002B55")]
	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	[Address(RVA = "0xFC87B4", Offset = "0xFC87B4", Length = "0x15C")]
	[Token(Token = "0x6002B51")]
	public bool TryAdd(TKey key, TValue value) { }

	[Address(RVA = "0xFC860C", Offset = "0xFC860C", Length = "0x1A8")]
	[Token(Token = "0x6002B50")]
	public override bool TryGetValue(TKey key, out TValue value) { }

	[Address(RVA = "0xFC6040", Offset = "0xFC6040", Length = "0xBFC")]
	[Token(Token = "0x6002B4A")]
	private bool TryInsert(TKey key, TValue value, InsertionBehavior behavior) { }

}

