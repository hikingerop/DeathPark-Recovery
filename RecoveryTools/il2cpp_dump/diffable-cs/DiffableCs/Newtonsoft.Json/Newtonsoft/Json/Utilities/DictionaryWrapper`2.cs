namespace Newtonsoft.Json.Utilities;

[DefaultMember("Item")]
[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x200004F")]
internal class DictionaryWrapper : IDictionary<TKey, TValue>, ICollection<KeyValuePair`2<TKey, TValue>>, IEnumerable<KeyValuePair`2<TKey, TValue>>, IEnumerable, IWrappedDictionary, IDictionary, ICollection
{
	[CompilerGenerated]
	[Token(Token = "0x2000051")]
	private sealed class <>c
	{
		[Nullable(0)]
		[Token(Token = "0x40001CC")]
		public static readonly <>c<TKey, TValue> <>9; //Field offset: 0x0
		[Nullable(0)]
		[Token(Token = "0x40001CD")]
		public static Func<DictionaryEntry, KeyValuePair`2<TKey, TValue>> <>9__29_0; //Field offset: 0x0

		[Address(RVA = "0xF690F8", Offset = "0xF690F8", Length = "0xD8")]
		[Token(Token = "0x6000277")]
		private static <>c() { }

		[Address(RVA = "0xF691D0", Offset = "0xF691D0", Length = "0x8")]
		[Token(Token = "0x6000278")]
		public <>c() { }

		[Address(RVA = "0xF691D8", Offset = "0xF691D8", Length = "0x1CC")]
		[NullableContext(0)]
		[Token(Token = "0x6000279")]
		internal KeyValuePair<TKey, TValue> <GetEnumerator>b__29_0(DictionaryEntry de) { }

	}

	[IsReadOnly]
	[Nullable(0)]
	[Token(Token = "0x2000050")]
	private struct DictionaryEnumerator : IDictionaryEnumerator, IEnumerator
	{
		[FieldOffset(Offset = "0x0")]
		[Nullable(new IL2CPP_TYPE_U1[] {1, 0, 1, 1})]
		[Token(Token = "0x40001CB")]
		private readonly IEnumerator<KeyValuePair`2<TEnumeratorKey, TEnumeratorValue>> _e; //Field offset: 0x0

		[Token(Token = "0x17000074")]
		public override object Current
		{
			[Address(RVA = "0xFBE1AC", Offset = "0xFBE1AC", Length = "0x474")]
			[Token(Token = "0x6000274")]
			 get { } //Length: 1140
		}

		[Token(Token = "0x17000071")]
		public override DictionaryEntry Entry
		{
			[Address(RVA = "0xFBE09C", Offset = "0xFBE09C", Length = "0x98")]
			[Token(Token = "0x6000271")]
			 get { } //Length: 152
		}

		[Token(Token = "0x17000072")]
		public override object Key
		{
			[Address(RVA = "0xFBE134", Offset = "0xFBE134", Length = "0x38")]
			[Token(Token = "0x6000272")]
			 get { } //Length: 56
		}

		[Nullable(2)]
		[Token(Token = "0x17000073")]
		public override object Value
		{
			[Address(RVA = "0xFBE16C", Offset = "0xFBE16C", Length = "0x40")]
			[NullableContext(2)]
			[Token(Token = "0x6000273")]
			 get { } //Length: 64
		}

		[Address(RVA = "0xFBE03C", Offset = "0xFBE03C", Length = "0x60")]
		[Token(Token = "0x6000270")]
		public DictionaryEnumerator`2(IEnumerator<KeyValuePair`2<TEnumeratorKey, TEnumeratorValue>> e) { }

		[Address(RVA = "0xFBE1AC", Offset = "0xFBE1AC", Length = "0x474")]
		[Token(Token = "0x6000274")]
		public override object get_Current() { }

		[Address(RVA = "0xFBE09C", Offset = "0xFBE09C", Length = "0x98")]
		[Token(Token = "0x6000271")]
		public override DictionaryEntry get_Entry() { }

		[Address(RVA = "0xFBE134", Offset = "0xFBE134", Length = "0x38")]
		[Token(Token = "0x6000272")]
		public override object get_Key() { }

		[Address(RVA = "0xFBE16C", Offset = "0xFBE16C", Length = "0x40")]
		[NullableContext(2)]
		[Token(Token = "0x6000273")]
		public override object get_Value() { }

		[Address(RVA = "0xFBE620", Offset = "0xFBE620", Length = "0xA0")]
		[Token(Token = "0x6000275")]
		public override bool MoveNext() { }

		[Address(RVA = "0xFBE6C0", Offset = "0xFBE6C0", Length = "0xA4")]
		[Token(Token = "0x6000276")]
		public override void Reset() { }

	}

	[FieldOffset(Offset = "0x0")]
	[Nullable(2)]
	[Token(Token = "0x40001C7")]
	private readonly IDictionary _dictionary; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	[Token(Token = "0x40001C8")]
	private readonly IDictionary<TKey, TValue> _genericDictionary; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	[Token(Token = "0x40001C9")]
	private readonly IReadOnlyDictionary<TKey, TValue> _readOnlyDictionary; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Nullable(2)]
	[Token(Token = "0x40001CA")]
	private object _syncRoot; //Field offset: 0x0

	[Token(Token = "0x17000069")]
	public override int Count
	{
		[Address(RVA = "0xFC0FFC", Offset = "0xFC0FFC", Length = "0x174")]
		[Token(Token = "0x600025F")]
		 get { } //Length: 372
	}

	[Token(Token = "0x17000065")]
	internal IDictionary<TKey, TValue> GenericDictionary
	{
		[Address(RVA = "0xFBEC18", Offset = "0xFBEC18", Length = "0x8")]
		[Token(Token = "0x6000252")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x1700006A")]
	public override bool IsReadOnly
	{
		[Address(RVA = "0xFC1170", Offset = "0xFC1170", Length = "0x130")]
		[Token(Token = "0x6000260")]
		 get { } //Length: 304
	}

	[Token(Token = "0x17000068")]
	public override TValue Item
	{
		[Address(RVA = "0xFBFC8C", Offset = "0xFBFC8C", Length = "0x328")]
		[Token(Token = "0x6000259")]
		 get { } //Length: 808
		[Address(RVA = "0xFBFFB4", Offset = "0xFBFFB4", Length = "0x310")]
		[Token(Token = "0x600025A")]
		 set { } //Length: 784
	}

	[Token(Token = "0x17000066")]
	public override ICollection<TKey> Keys
	{
		[Address(RVA = "0xFBF1DC", Offset = "0xFBF1DC", Length = "0x1DC")]
		[Token(Token = "0x6000255")]
		 get { } //Length: 476
	}

	[Token(Token = "0x1700006E")]
	private override bool System.Collections.ICollection.IsSynchronized
	{
		[Address(RVA = "0xFC2FD4", Offset = "0xFC2FD4", Length = "0xB0")]
		[Token(Token = "0x600026D")]
		private get { } //Length: 176
	}

	[Token(Token = "0x1700006F")]
	private override object System.Collections.ICollection.SyncRoot
	{
		[Address(RVA = "0xFC3084", Offset = "0xFC3084", Length = "0x74")]
		[Token(Token = "0x600026E")]
		private get { } //Length: 116
	}

	[Nullable(2)]
	[Token(Token = "0x1700006B")]
	private override object System.Collections.IDictionary.Item
	{
		[Address(RVA = "0xFC1DD8", Offset = "0xFC1DD8", Length = "0x300")]
		[Token(Token = "0x6000265")]
		private get { } //Length: 768
		[Address(RVA = "0xFC20D8", Offset = "0xFC20D8", Length = "0x2CC")]
		[Token(Token = "0x6000266")]
		private set { } //Length: 716
	}

	[Token(Token = "0x1700006C")]
	private override ICollection System.Collections.IDictionary.Keys
	{
		[Address(RVA = "0xFC2844", Offset = "0xFC2844", Length = "0x1B4")]
		[Token(Token = "0x6000269")]
		private get { } //Length: 436
	}

	[Token(Token = "0x1700006D")]
	private override ICollection System.Collections.IDictionary.Values
	{
		[Address(RVA = "0xFC2C54", Offset = "0xFC2C54", Length = "0x1B4")]
		[Token(Token = "0x600026B")]
		private get { } //Length: 436
	}

	[Token(Token = "0x17000070")]
	public override object UnderlyingDictionary
	{
		[Address(RVA = "0xFC30F8", Offset = "0xFC30F8", Length = "0x20")]
		[Token(Token = "0x600026F")]
		 get { } //Length: 32
	}

	[Token(Token = "0x17000067")]
	public override ICollection<TValue> Values
	{
		[Address(RVA = "0xFBFAB0", Offset = "0xFBFAB0", Length = "0x1DC")]
		[Token(Token = "0x6000258")]
		 get { } //Length: 476
	}

	[Address(RVA = "0xFBEC20", Offset = "0xFBEC20", Length = "0x2F0")]
	[Token(Token = "0x6000253")]
	public override void Add(TKey key, TValue value) { }

	[Address(RVA = "0xFC02C4", Offset = "0xFC02C4", Length = "0x274")]
	[Token(Token = "0x600025B")]
	public override void Add(KeyValuePair<TKey, TValue> item) { }

	[Address(RVA = "0xFC0538", Offset = "0xFC0538", Length = "0x148")]
	[Token(Token = "0x600025C")]
	public override void Clear() { }

	[Address(RVA = "0xFC0680", Offset = "0xFC0680", Length = "0x2B0")]
	[Token(Token = "0x600025D")]
	public override bool Contains(KeyValuePair<TKey, TValue> item) { }

	[Address(RVA = "0xFBEF10", Offset = "0xFBEF10", Length = "0x2CC")]
	[Token(Token = "0x6000254")]
	public override bool ContainsKey(TKey key) { }

	[Address(RVA = "0xFC0930", Offset = "0xFC0930", Length = "0x6CC")]
	[Token(Token = "0x600025E")]
	public override void CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex) { }

	[Address(RVA = "0xFC0FFC", Offset = "0xFC0FFC", Length = "0x174")]
	[Token(Token = "0x600025F")]
	public override int get_Count() { }

	[Address(RVA = "0xFBEC18", Offset = "0xFBEC18", Length = "0x8")]
	[Token(Token = "0x6000252")]
	internal IDictionary<TKey, TValue> get_GenericDictionary() { }

	[Address(RVA = "0xFC1170", Offset = "0xFC1170", Length = "0x130")]
	[Token(Token = "0x6000260")]
	public override bool get_IsReadOnly() { }

	[Address(RVA = "0xFBFC8C", Offset = "0xFBFC8C", Length = "0x328")]
	[Token(Token = "0x6000259")]
	public override TValue get_Item(TKey key) { }

	[Address(RVA = "0xFBF1DC", Offset = "0xFBF1DC", Length = "0x1DC")]
	[Token(Token = "0x6000255")]
	public override ICollection<TKey> get_Keys() { }

	[Address(RVA = "0xFC30F8", Offset = "0xFC30F8", Length = "0x20")]
	[Token(Token = "0x600026F")]
	public override object get_UnderlyingDictionary() { }

	[Address(RVA = "0xFBFAB0", Offset = "0xFBFAB0", Length = "0x1DC")]
	[Token(Token = "0x6000258")]
	public override ICollection<TValue> get_Values() { }

	[Address(RVA = "0xFC1820", Offset = "0xFC1820", Length = "0x2DC")]
	[Token(Token = "0x6000262")]
	public override IEnumerator<KeyValuePair`2<TKey, TValue>> GetEnumerator() { }

	[Address(RVA = "0xFBF3B8", Offset = "0xFBF3B8", Length = "0x330")]
	[Token(Token = "0x6000256")]
	public override bool Remove(TKey key) { }

	[Address(RVA = "0xFC12A0", Offset = "0xFC12A0", Length = "0x580")]
	[Token(Token = "0x6000261")]
	public override bool Remove(KeyValuePair<TKey, TValue> item) { }

	[Address(RVA = "0xFC29F8", Offset = "0xFC29F8", Length = "0x25C")]
	[Token(Token = "0x600026A")]
	public override void Remove(object key) { }

	[Address(RVA = "0xFBFFB4", Offset = "0xFBFFB4", Length = "0x310")]
	[Token(Token = "0x600025A")]
	public override void set_Item(TKey key, TValue value) { }

	[Address(RVA = "0xFC2E08", Offset = "0xFC2E08", Length = "0x1CC")]
	[Token(Token = "0x600026C")]
	private override void System.Collections.ICollection.CopyTo(Array array, int index) { }

	[Address(RVA = "0xFC2FD4", Offset = "0xFC2FD4", Length = "0xB0")]
	[Token(Token = "0x600026D")]
	private override bool System.Collections.ICollection.get_IsSynchronized() { }

	[Address(RVA = "0xFC3084", Offset = "0xFC3084", Length = "0x74")]
	[Token(Token = "0x600026E")]
	private override object System.Collections.ICollection.get_SyncRoot() { }

	[Address(RVA = "0xFC1B0C", Offset = "0xFC1B0C", Length = "0x2CC")]
	[Token(Token = "0x6000264")]
	private override void System.Collections.IDictionary.Add(object key, object value) { }

	[Address(RVA = "0xFC256C", Offset = "0xFC256C", Length = "0x2D8")]
	[Token(Token = "0x6000268")]
	private override bool System.Collections.IDictionary.Contains(object key) { }

	[Address(RVA = "0xFC1DD8", Offset = "0xFC1DD8", Length = "0x300")]
	[Token(Token = "0x6000265")]
	private override object System.Collections.IDictionary.get_Item(object key) { }

	[Address(RVA = "0xFC2844", Offset = "0xFC2844", Length = "0x1B4")]
	[Token(Token = "0x6000269")]
	private override ICollection System.Collections.IDictionary.get_Keys() { }

	[Address(RVA = "0xFC2C54", Offset = "0xFC2C54", Length = "0x1B4")]
	[Token(Token = "0x600026B")]
	private override ICollection System.Collections.IDictionary.get_Values() { }

	[Address(RVA = "0xFC23A4", Offset = "0xFC23A4", Length = "0x1C8")]
	[Token(Token = "0x6000267")]
	private override IDictionaryEnumerator System.Collections.IDictionary.GetEnumerator() { }

	[Address(RVA = "0xFC20D8", Offset = "0xFC20D8", Length = "0x2CC")]
	[Token(Token = "0x6000266")]
	private override void System.Collections.IDictionary.set_Item(object key, object value) { }

	[Address(RVA = "0xFC1AFC", Offset = "0xFC1AFC", Length = "0x10")]
	[Token(Token = "0x6000263")]
	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	[Address(RVA = "0xFBF6E8", Offset = "0xFBF6E8", Length = "0x3C8")]
	[Token(Token = "0x6000257")]
	public override bool TryGetValue(TKey key, out TValue value) { }

}

