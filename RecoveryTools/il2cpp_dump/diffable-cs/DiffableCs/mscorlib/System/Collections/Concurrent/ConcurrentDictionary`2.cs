namespace System.Collections.Concurrent;

[DebuggerDisplay("Count = {Count}")]
[DebuggerTypeProxy(typeof(IDictionaryDebugView`2))]
[DefaultMember("Item")]
[Token(Token = "0x20005AA")]
public class ConcurrentDictionary : IDictionary<TKey, TValue>, ICollection<KeyValuePair`2<TKey, TValue>>, IEnumerable<KeyValuePair`2<TKey, TValue>>, IEnumerable, IDictionary, ICollection, IReadOnlyDictionary<TKey, TValue>, IReadOnlyCollection<KeyValuePair`2<TKey, TValue>>
{
	[CompilerGenerated]
	[Token(Token = "0x20005AE")]
	private sealed class <GetEnumerator>d__35 : IEnumerator<KeyValuePair`2<TKey, TValue>>, IDisposable, IEnumerator
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400179D")]
		private int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400179E")]
		private KeyValuePair<TKey, TValue> <>2__current; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400179F")]
		public ConcurrentDictionary<TKey, TValue> <>4__this; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40017A0")]
		private Node<TKey, TValue>[] <buckets>5__2; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40017A1")]
		private int <i>5__3; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40017A2")]
		private Node<TKey, TValue> <current>5__4; //Field offset: 0x0

		[Token(Token = "0x170006A8")]
		private override KeyValuePair<TKey, TValue> System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Current
		{
			[Address(RVA = "0xF785F8", Offset = "0xF785F8", Length = "0x44")]
			[DebuggerHidden]
			[Token(Token = "0x6002A90")]
			private get { } //Length: 68
		}

		[Token(Token = "0x170006A9")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xF78670", Offset = "0xF78670", Length = "0xA4")]
			[DebuggerHidden]
			[Token(Token = "0x6002A92")]
			private get { } //Length: 164
		}

		[Address(RVA = "0xF78078", Offset = "0xF78078", Length = "0x54")]
		[DebuggerHidden]
		[Token(Token = "0x6002A8D")]
		public <GetEnumerator>d__35(int <>1__state) { }

		[Address(RVA = "0xF780D0", Offset = "0xF780D0", Length = "0x528")]
		[Token(Token = "0x6002A8F")]
		private override bool MoveNext() { }

		[Address(RVA = "0xF785F8", Offset = "0xF785F8", Length = "0x44")]
		[DebuggerHidden]
		[Token(Token = "0x6002A90")]
		private override KeyValuePair<TKey, TValue> System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_Current() { }

		[Address(RVA = "0xF78670", Offset = "0xF78670", Length = "0xA4")]
		[DebuggerHidden]
		[Token(Token = "0x6002A92")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xF7863C", Offset = "0xF7863C", Length = "0x34")]
		[DebuggerHidden]
		[Token(Token = "0x6002A91")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xF780CC", Offset = "0xF780CC", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x6002A8E")]
		private override void System.IDisposable.Dispose() { }

	}

	[Token(Token = "0x20005AD")]
	private sealed class DictionaryEnumerator : IDictionaryEnumerator, IEnumerator
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400179C")]
		private IEnumerator<KeyValuePair`2<TKey, TValue>> _enumerator; //Field offset: 0x0

		[Token(Token = "0x170006A7")]
		public override object Current
		{
			[Address(RVA = "0xFBD2F0", Offset = "0xFBD2F0", Length = "0x7C")]
			[Token(Token = "0x6002A8A")]
			 get { } //Length: 124
		}

		[Token(Token = "0x170006A4")]
		public override DictionaryEntry Entry
		{
			[Address(RVA = "0xFBCB84", Offset = "0xFBCB84", Length = "0x380")]
			[Token(Token = "0x6002A87")]
			 get { } //Length: 896
		}

		[Token(Token = "0x170006A5")]
		public override object Key
		{
			[Address(RVA = "0xFBCF04", Offset = "0xFBCF04", Length = "0x1F4")]
			[Token(Token = "0x6002A88")]
			 get { } //Length: 500
		}

		[Token(Token = "0x170006A6")]
		public override object Value
		{
			[Address(RVA = "0xFBD0F8", Offset = "0xFBD0F8", Length = "0x1F8")]
			[Token(Token = "0x6002A89")]
			 get { } //Length: 504
		}

		[Address(RVA = "0xFBCB3C", Offset = "0xFBCB3C", Length = "0x48")]
		[Token(Token = "0x6002A86")]
		internal DictionaryEnumerator(ConcurrentDictionary<TKey, TValue> dictionary) { }

		[Address(RVA = "0xFBD2F0", Offset = "0xFBD2F0", Length = "0x7C")]
		[Token(Token = "0x6002A8A")]
		public override object get_Current() { }

		[Address(RVA = "0xFBCB84", Offset = "0xFBCB84", Length = "0x380")]
		[Token(Token = "0x6002A87")]
		public override DictionaryEntry get_Entry() { }

		[Address(RVA = "0xFBCF04", Offset = "0xFBCF04", Length = "0x1F4")]
		[Token(Token = "0x6002A88")]
		public override object get_Key() { }

		[Address(RVA = "0xFBD0F8", Offset = "0xFBD0F8", Length = "0x1F8")]
		[Token(Token = "0x6002A89")]
		public override object get_Value() { }

		[Address(RVA = "0xFBD36C", Offset = "0xFBD36C", Length = "0xA0")]
		[Token(Token = "0x6002A8B")]
		public override bool MoveNext() { }

		[Address(RVA = "0xFBD40C", Offset = "0xFBD40C", Length = "0xA4")]
		[Token(Token = "0x6002A8C")]
		public override void Reset() { }

	}

	[Token(Token = "0x20005AC")]
	private sealed class Node
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001798")]
		internal readonly TKey _key; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001799")]
		internal TValue _value; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400179A")]
		internal Node<TKey, TValue> _next; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400179B")]
		internal readonly int _hashcode; //Field offset: 0x0

		[Address(RVA = "0x1023078", Offset = "0x1023078", Length = "0x1AC")]
		[Token(Token = "0x6002A85")]
		internal Node(TKey key, TValue value, int hashcode, Node<TKey, TValue> next) { }

	}

	[Token(Token = "0x20005AB")]
	private sealed class Tables
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001795")]
		internal readonly Node<TKey, TValue>[] _buckets; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001796")]
		internal readonly Object[] _locks; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001797")]
		internal Int32[] _countPerLock; //Field offset: 0x0

		[Address(RVA = "0x1060634", Offset = "0x1060634", Length = "0x40")]
		[Token(Token = "0x6002A84")]
		internal Tables(Node<TKey, TValue>[] buckets, Object[] locks, Int32[] countPerLock) { }

	}

	[Token(Token = "0x4001794")]
	private static readonly bool s_isValueWriteAtomic; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400178D")]
	private Tables<TKey, TValue> _tables; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400178E")]
	private IEqualityComparer<TKey> _comparer; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400178F")]
	private readonly bool _growLockArray; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4001790")]
	private int _budget; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4001791")]
	private KeyValuePair<TKey, TValue>[] _serializationArray; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4001792")]
	private int _serializationConcurrencyLevel; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4001793")]
	private int _serializationCapacity; //Field offset: 0x0

	[Token(Token = "0x17000697")]
	public override int Count
	{
		[Address(RVA = "0xFAF7EC", Offset = "0xFAF7EC", Length = "0xCC")]
		[Token(Token = "0x6002A5C")]
		 get { } //Length: 204
	}

	[Token(Token = "0x170006A3")]
	private static int DefaultConcurrencyLevel
	{
		[Address(RVA = "0xFB2824", Offset = "0xFB2824", Length = "0x50")]
		[Token(Token = "0x6002A7A")]
		private get { } //Length: 80
	}

	[Token(Token = "0x17000696")]
	public override TValue Item
	{
		[Address(RVA = "0xFAF230", Offset = "0xFAF230", Length = "0x1D4")]
		[Token(Token = "0x6002A58")]
		 get { } //Length: 468
		[Address(RVA = "0xFAF404", Offset = "0xFAF404", Length = "0x330")]
		[Token(Token = "0x6002A59")]
		 set { } //Length: 816
	}

	[Token(Token = "0x17000698")]
	public override ICollection<TKey> Keys
	{
		[Address(RVA = "0xFB0440", Offset = "0xFB0440", Length = "0x10")]
		[Token(Token = "0x6002A62")]
		 get { } //Length: 16
	}

	[Token(Token = "0x1700069C")]
	private override bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.IsReadOnly
	{
		[Address(RVA = "0xFB0980", Offset = "0xFB0980", Length = "0x8")]
		[Token(Token = "0x6002A68")]
		private get { } //Length: 8
	}

	[Token(Token = "0x17000699")]
	private override IEnumerable<TKey> System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.Keys
	{
		[Address(RVA = "0xFB0450", Offset = "0xFB0450", Length = "0x10")]
		[Token(Token = "0x6002A63")]
		private get { } //Length: 16
	}

	[Token(Token = "0x1700069B")]
	private override IEnumerable<TValue> System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.Values
	{
		[Address(RVA = "0xFB0470", Offset = "0xFB0470", Length = "0x10")]
		[Token(Token = "0x6002A65")]
		private get { } //Length: 16
	}

	[Token(Token = "0x170006A1")]
	private override bool System.Collections.ICollection.IsSynchronized
	{
		[Address(RVA = "0xFB1C38", Offset = "0xFB1C38", Length = "0x8")]
		[Token(Token = "0x6002A75")]
		private get { } //Length: 8
	}

	[Token(Token = "0x170006A2")]
	private override object System.Collections.ICollection.SyncRoot
	{
		[Address(RVA = "0xFB1C40", Offset = "0xFB1C40", Length = "0x48")]
		[Token(Token = "0x6002A76")]
		private get { } //Length: 72
	}

	[Token(Token = "0x1700069D")]
	private override bool System.Collections.IDictionary.IsReadOnly
	{
		[Address(RVA = "0xFB1284", Offset = "0xFB1284", Length = "0x8")]
		[Token(Token = "0x6002A6E")]
		private get { } //Length: 8
	}

	[Token(Token = "0x170006A0")]
	private override object System.Collections.IDictionary.Item
	{
		[Address(RVA = "0xFB144C", Offset = "0xFB144C", Length = "0x1EC")]
		[Token(Token = "0x6002A72")]
		private get { } //Length: 492
		[Address(RVA = "0xFB1638", Offset = "0xFB1638", Length = "0x24C")]
		[Token(Token = "0x6002A73")]
		private set { } //Length: 588
	}

	[Token(Token = "0x1700069E")]
	private override ICollection System.Collections.IDictionary.Keys
	{
		[Address(RVA = "0xFB128C", Offset = "0xFB128C", Length = "0x10")]
		[Token(Token = "0x6002A6F")]
		private get { } //Length: 16
	}

	[Token(Token = "0x1700069F")]
	private override ICollection System.Collections.IDictionary.Values
	{
		[Address(RVA = "0xFB143C", Offset = "0xFB143C", Length = "0x10")]
		[Token(Token = "0x6002A71")]
		private get { } //Length: 16
	}

	[Token(Token = "0x1700069A")]
	public override ICollection<TValue> Values
	{
		[Address(RVA = "0xFB0460", Offset = "0xFB0460", Length = "0x10")]
		[Token(Token = "0x6002A64")]
		 get { } //Length: 16
	}

	[Address(RVA = "0xFB3454", Offset = "0xFB3454", Length = "0x74")]
	[Token(Token = "0x6002A83")]
	private static ConcurrentDictionary`2() { }

	[Address(RVA = "0xFAB4E0", Offset = "0xFAB4E0", Length = "0x74")]
	[Token(Token = "0x6002A46")]
	public ConcurrentDictionary`2() { }

	[Address(RVA = "0xFAB554", Offset = "0xFAB554", Length = "0x78")]
	[Token(Token = "0x6002A47")]
	public ConcurrentDictionary`2(IEqualityComparer<TKey> comparer) { }

	[Address(RVA = "0xFABE64", Offset = "0xFABE64", Length = "0x284")]
	[Token(Token = "0x6002A49")]
	internal ConcurrentDictionary`2(int concurrencyLevel, int capacity, bool growLockArray, IEqualityComparer<TKey> comparer) { }

	[Address(RVA = "0xFB2874", Offset = "0xFB2874", Length = "0xF8")]
	[Token(Token = "0x6002A7B")]
	private void AcquireAllLocks(ref int locksAcquired) { }

	[Address(RVA = "0xFB296C", Offset = "0xFB296C", Length = "0x138")]
	[Token(Token = "0x6002A7C")]
	private void AcquireLocks(int fromInclusive, int toExclusive, ref int locksAcquired) { }

	[Address(RVA = "0xFAD5D8", Offset = "0xFAD5D8", Length = "0x24C")]
	[Token(Token = "0x6002A50")]
	public override void Clear() { }

	[Address(RVA = "0xFAC41C", Offset = "0xFAC41C", Length = "0x19C")]
	[Token(Token = "0x6002A4B")]
	public override bool ContainsKey(TKey key) { }

	[Address(RVA = "0xFADFB8", Offset = "0xFADFB8", Length = "0x220")]
	[Token(Token = "0x6002A54")]
	private void CopyToEntries(DictionaryEntry[] array, int index) { }

	[Address(RVA = "0xFAE1D8", Offset = "0xFAE1D8", Length = "0x2F8")]
	[Token(Token = "0x6002A55")]
	private void CopyToObjects(Object[] array, int index) { }

	[Address(RVA = "0xFADCBC", Offset = "0xFADCBC", Length = "0x2FC")]
	[Token(Token = "0x6002A53")]
	private void CopyToPairs(KeyValuePair<TKey, TValue>[] array, int index) { }

	[Address(RVA = "0xFAF7EC", Offset = "0xFAF7EC", Length = "0xCC")]
	[Token(Token = "0x6002A5C")]
	public override int get_Count() { }

	[Address(RVA = "0xFB2824", Offset = "0xFB2824", Length = "0x50")]
	[Token(Token = "0x6002A7A")]
	private static int get_DefaultConcurrencyLevel() { }

	[Address(RVA = "0xFAF230", Offset = "0xFAF230", Length = "0x1D4")]
	[Token(Token = "0x6002A58")]
	public override TValue get_Item(TKey key) { }

	[Address(RVA = "0xFB0440", Offset = "0xFB0440", Length = "0x10")]
	[Token(Token = "0x6002A62")]
	public override ICollection<TKey> get_Keys() { }

	[Address(RVA = "0xFB0460", Offset = "0xFB0460", Length = "0x10")]
	[Token(Token = "0x6002A64")]
	public override ICollection<TValue> get_Values() { }

	[Address(RVA = "0xFB27F4", Offset = "0xFB27F4", Length = "0x10")]
	[Token(Token = "0x6002A78")]
	private static int GetBucket(int hashcode, int bucketCount) { }

	[Address(RVA = "0xFB2804", Offset = "0xFB2804", Length = "0x20")]
	[Token(Token = "0x6002A79")]
	private static void GetBucketAndLockNo(int hashcode, out int bucketNo, out int lockNo, int bucketCount, int lockCount) { }

	[Address(RVA = "0xFAF8B8", Offset = "0xFAF8B8", Length = "0x98")]
	[Token(Token = "0x6002A5D")]
	private int GetCountInternal() { }

	[Address(RVA = "0xFAE4D0", Offset = "0xFAE4D0", Length = "0x9C")]
	[IteratorStateMachine(typeof(<GetEnumerator>d__35))]
	[Token(Token = "0x6002A56")]
	public override IEnumerator<KeyValuePair`2<TKey, TValue>> GetEnumerator() { }

	[Address(RVA = "0xFB2B18", Offset = "0xFB2B18", Length = "0x38C")]
	[Token(Token = "0x6002A7E")]
	private ReadOnlyCollection<TKey> GetKeys() { }

	[Address(RVA = "0xFAFD98", Offset = "0xFAFD98", Length = "0x3E4")]
	[Token(Token = "0x6002A5F")]
	public TValue GetOrAdd(TKey key, TValue value) { }

	[Address(RVA = "0xFAF950", Offset = "0xFAF950", Length = "0x448")]
	[Token(Token = "0x6002A5E")]
	public TValue GetOrAdd(TKey key, Func<TKey, TValue> valueFactory) { }

	[Address(RVA = "0xFB2EA4", Offset = "0xFB2EA4", Length = "0x390")]
	[Token(Token = "0x6002A7F")]
	private ReadOnlyCollection<TValue> GetValues() { }

	[Address(RVA = "0xFB1C88", Offset = "0xFB1C88", Length = "0xB6C")]
	[Token(Token = "0x6002A77")]
	private void GrowTable(Tables<TKey, TValue> tables) { }

	[Address(RVA = "0xFAB5CC", Offset = "0xFAB5CC", Length = "0x898")]
	[Token(Token = "0x6002A48")]
	private void InitializeFromCollection(IEnumerable<KeyValuePair`2<TKey, TValue>> collection) { }

	[Address(RVA = "0xFAB40C", Offset = "0xFAB40C", Length = "0xD4")]
	[Token(Token = "0x6002A45")]
	private static bool IsValueWriteAtomic() { }

	[Address(RVA = "0xFB32A0", Offset = "0xFB32A0", Length = "0x1B4")]
	[OnDeserialized]
	[Token(Token = "0x6002A82")]
	private void OnDeserialized(StreamingContext context) { }

	[Address(RVA = "0xFB3298", Offset = "0xFB3298", Length = "0x8")]
	[OnSerialized]
	[Token(Token = "0x6002A81")]
	private void OnSerialized(StreamingContext context) { }

	[Address(RVA = "0xFB3234", Offset = "0xFB3234", Length = "0x64")]
	[OnSerializing]
	[Token(Token = "0x6002A80")]
	private void OnSerializing(StreamingContext context) { }

	[Address(RVA = "0xFB2AA4", Offset = "0xFB2AA4", Length = "0x74")]
	[Token(Token = "0x6002A7D")]
	private void ReleaseLocks(int fromInclusive, int toExclusive) { }

	[Address(RVA = "0xFAF404", Offset = "0xFAF404", Length = "0x330")]
	[Token(Token = "0x6002A59")]
	public override void set_Item(TKey key, TValue value) { }

	[Address(RVA = "0xFB0480", Offset = "0xFB0480", Length = "0x25C")]
	[Token(Token = "0x6002A66")]
	private override void System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add(KeyValuePair<TKey, TValue> keyValuePair) { }

	[Address(RVA = "0xFB06DC", Offset = "0xFB06DC", Length = "0x2A4")]
	[Token(Token = "0x6002A67")]
	private override bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains(KeyValuePair<TKey, TValue> keyValuePair) { }

	[Address(RVA = "0xFAD824", Offset = "0xFAD824", Length = "0x270")]
	[Token(Token = "0x6002A51")]
	private override void System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo(KeyValuePair<TKey, TValue>[] array, int index) { }

	[Address(RVA = "0xFB0980", Offset = "0xFB0980", Length = "0x8")]
	[Token(Token = "0x6002A68")]
	private override bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly() { }

	[Address(RVA = "0xFB0988", Offset = "0xFB0988", Length = "0x338")]
	[Token(Token = "0x6002A69")]
	private override bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove(KeyValuePair<TKey, TValue> keyValuePair) { }

	[Address(RVA = "0xFB017C", Offset = "0xFB017C", Length = "0x1AC")]
	[Token(Token = "0x6002A60")]
	private override void System.Collections.Generic.IDictionary<TKey,TValue>.Add(TKey key, TValue value) { }

	[Address(RVA = "0xFB0328", Offset = "0xFB0328", Length = "0x118")]
	[Token(Token = "0x6002A61")]
	private override bool System.Collections.Generic.IDictionary<TKey,TValue>.Remove(TKey key) { }

	[Address(RVA = "0xFB0450", Offset = "0xFB0450", Length = "0x10")]
	[Token(Token = "0x6002A63")]
	private override IEnumerable<TKey> System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Keys() { }

	[Address(RVA = "0xFB0470", Offset = "0xFB0470", Length = "0x10")]
	[Token(Token = "0x6002A65")]
	private override IEnumerable<TValue> System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Values() { }

	[Address(RVA = "0xFB1884", Offset = "0xFB1884", Length = "0x3B4")]
	[Token(Token = "0x6002A74")]
	private override void System.Collections.ICollection.CopyTo(Array array, int index) { }

	[Address(RVA = "0xFB1C38", Offset = "0xFB1C38", Length = "0x8")]
	[Token(Token = "0x6002A75")]
	private override bool System.Collections.ICollection.get_IsSynchronized() { }

	[Address(RVA = "0xFB1C40", Offset = "0xFB1C40", Length = "0x48")]
	[Token(Token = "0x6002A76")]
	private override object System.Collections.ICollection.get_SyncRoot() { }

	[Address(RVA = "0xFB0CD0", Offset = "0xFB0CD0", Length = "0x3E4")]
	[Token(Token = "0x6002A6B")]
	private override void System.Collections.IDictionary.Add(object key, object value) { }

	[Address(RVA = "0xFB10B4", Offset = "0xFB10B4", Length = "0x16C")]
	[Token(Token = "0x6002A6C")]
	private override bool System.Collections.IDictionary.Contains(object key) { }

	[Address(RVA = "0xFB1284", Offset = "0xFB1284", Length = "0x8")]
	[Token(Token = "0x6002A6E")]
	private override bool System.Collections.IDictionary.get_IsReadOnly() { }

	[Address(RVA = "0xFB144C", Offset = "0xFB144C", Length = "0x1EC")]
	[Token(Token = "0x6002A72")]
	private override object System.Collections.IDictionary.get_Item(object key) { }

	[Address(RVA = "0xFB128C", Offset = "0xFB128C", Length = "0x10")]
	[Token(Token = "0x6002A6F")]
	private override ICollection System.Collections.IDictionary.get_Keys() { }

	[Address(RVA = "0xFB143C", Offset = "0xFB143C", Length = "0x10")]
	[Token(Token = "0x6002A71")]
	private override ICollection System.Collections.IDictionary.get_Values() { }

	[Address(RVA = "0xFB1220", Offset = "0xFB1220", Length = "0x64")]
	[Token(Token = "0x6002A6D")]
	private override IDictionaryEnumerator System.Collections.IDictionary.GetEnumerator() { }

	[Address(RVA = "0xFB129C", Offset = "0xFB129C", Length = "0x1A0")]
	[Token(Token = "0x6002A70")]
	private override void System.Collections.IDictionary.Remove(object key) { }

	[Address(RVA = "0xFB1638", Offset = "0xFB1638", Length = "0x24C")]
	[Token(Token = "0x6002A73")]
	private override void System.Collections.IDictionary.set_Item(object key, object value) { }

	[Address(RVA = "0xFB0CC0", Offset = "0xFB0CC0", Length = "0x10")]
	[Token(Token = "0x6002A6A")]
	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	[Address(RVA = "0xFAF734", Offset = "0xFAF734", Length = "0x70")]
	[Token(Token = "0x6002A5A")]
	private static void ThrowKeyNotFoundException(object key) { }

	[Address(RVA = "0xFAF7A4", Offset = "0xFAF7A4", Length = "0x48")]
	[Token(Token = "0x6002A5B")]
	private static void ThrowKeyNullException() { }

	[Address(RVA = "0xFADA94", Offset = "0xFADA94", Length = "0x228")]
	[Token(Token = "0x6002A52")]
	public KeyValuePair<TKey, TValue>[] ToArray() { }

	[Address(RVA = "0xFAC0E8", Offset = "0xFAC0E8", Length = "0x334")]
	[Token(Token = "0x6002A4A")]
	public bool TryAdd(TKey key, TValue value) { }

	[Address(RVA = "0xFAE56C", Offset = "0xFAE56C", Length = "0xCC4")]
	[Token(Token = "0x6002A57")]
	private bool TryAddInternal(TKey key, int hashcode, TValue value, bool updateIfExists, bool acquireLock, out TValue resultingValue) { }

	[Address(RVA = "0xFAD01C", Offset = "0xFAD01C", Length = "0x290")]
	[Token(Token = "0x6002A4E")]
	public override bool TryGetValue(TKey key, out TValue value) { }

	[Address(RVA = "0xFAD2AC", Offset = "0xFAD2AC", Length = "0x32C")]
	[Token(Token = "0x6002A4F")]
	private bool TryGetValueInternal(TKey key, int hashcode, out TValue value) { }

	[Address(RVA = "0xFAC5B8", Offset = "0xFAC5B8", Length = "0x1E0")]
	[Token(Token = "0x6002A4C")]
	public bool TryRemove(TKey key, out TValue value) { }

	[Address(RVA = "0xFAC798", Offset = "0xFAC798", Length = "0x884")]
	[Token(Token = "0x6002A4D")]
	private bool TryRemoveInternal(TKey key, out TValue value, bool matchValue, TValue oldValue) { }

}

