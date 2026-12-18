namespace System.Collections.Generic;

[DebuggerDisplay("Count = {Count}")]
[DebuggerTypeProxy(typeof(IDictionaryDebugView`2))]
[DefaultMember("Item")]
[Token(Token = "0x200019E")]
public class SortedDictionary : IDictionary<TKey, TValue>, ICollection<KeyValuePair`2<TKey, TValue>>, IEnumerable<KeyValuePair`2<TKey, TValue>>, IEnumerable, IDictionary, ICollection, IReadOnlyDictionary<TKey, TValue>, IReadOnlyCollection<KeyValuePair`2<TKey, TValue>>
{
	[CompilerGenerated]
	[Token(Token = "0x20001A9")]
	private sealed class <>c__DisplayClass34_0
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000613")]
		public bool found; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000614")]
		public TValue value; //Field offset: 0x0

		[Address(RVA = "0xF6E94C", Offset = "0xF6E94C", Length = "0x8")]
		[Token(Token = "0x6000AA6")]
		public <>c__DisplayClass34_0() { }

		[Address(RVA = "0xF6E954", Offset = "0xF6E954", Length = "0x1F0")]
		[Token(Token = "0x6000AA7")]
		internal bool <ContainsValue>b__0(Node<KeyValuePair<TKey, TValue>> node) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x20001AA")]
	private sealed class <>c__DisplayClass34_1
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000615")]
		public EqualityComparer<TValue> valueComparer; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000616")]
		public <>c__DisplayClass34_0<TKey, TValue> CS$<>8__locals1; //Field offset: 0x0

		[Address(RVA = "0xF6EB44", Offset = "0xF6EB44", Length = "0x8")]
		[Token(Token = "0x6000AA8")]
		public <>c__DisplayClass34_1() { }

		[Address(RVA = "0xF6EB4C", Offset = "0xF6EB4C", Length = "0x27C")]
		[Token(Token = "0x6000AA9")]
		internal bool <ContainsValue>b__1(Node<KeyValuePair<TKey, TValue>> node) { }

	}

	[Token(Token = "0x200019F")]
	internal struct Enumerator : IEnumerator<KeyValuePair`2<TKey, TValue>>, IDisposable, IEnumerator, IDictionaryEnumerator
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000604")]
		private Enumerator<KeyValuePair<TKey, TValue>> _treeEnum; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000605")]
		private int _getEnumeratorRetType; //Field offset: 0x0

		[Token(Token = "0x1700021A")]
		public override KeyValuePair<TKey, TValue> Current
		{
			[Address(RVA = "0xFE0188", Offset = "0xFE0188", Length = "0x114")]
			[Token(Token = "0x6000A6E")]
			 get { } //Length: 276
		}

		[Token(Token = "0x1700021B")]
		internal bool NotStartedOrEnded
		{
			[Address(RVA = "0xFE029C", Offset = "0xFE029C", Length = "0x7C")]
			[Token(Token = "0x6000A6F")]
			internal get { } //Length: 124
		}

		[Token(Token = "0x1700021F")]
		private override DictionaryEntry System.Collections.IDictionaryEnumerator.Entry
		{
			[Address(RVA = "0xFE0F68", Offset = "0xFE0F68", Length = "0x3C0")]
			[Token(Token = "0x6000A75")]
			private get { } //Length: 960
		}

		[Token(Token = "0x1700021D")]
		private override object System.Collections.IDictionaryEnumerator.Key
		{
			[Address(RVA = "0xFE0AAC", Offset = "0xFE0AAC", Length = "0x25C")]
			[Token(Token = "0x6000A73")]
			private get { } //Length: 604
		}

		[Token(Token = "0x1700021E")]
		private override object System.Collections.IDictionaryEnumerator.Value
		{
			[Address(RVA = "0xFE0D08", Offset = "0xFE0D08", Length = "0x260")]
			[Token(Token = "0x6000A74")]
			private get { } //Length: 608
		}

		[Token(Token = "0x1700021C")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xFE0410", Offset = "0xFE0410", Length = "0x69C")]
			[Token(Token = "0x6000A72")]
			private get { } //Length: 1692
		}

		[Address(RVA = "0xFE001C", Offset = "0xFE001C", Length = "0x74")]
		[Token(Token = "0x6000A6B")]
		internal Enumerator(SortedDictionary<TKey, TValue> dictionary, int getEnumeratorRetType) { }

		[Address(RVA = "0xFE010C", Offset = "0xFE010C", Length = "0x7C")]
		[Token(Token = "0x6000A6D")]
		public override void Dispose() { }

		[Address(RVA = "0xFE0188", Offset = "0xFE0188", Length = "0x114")]
		[Token(Token = "0x6000A6E")]
		public override KeyValuePair<TKey, TValue> get_Current() { }

		[Address(RVA = "0xFE029C", Offset = "0xFE029C", Length = "0x7C")]
		[Token(Token = "0x6000A6F")]
		internal bool get_NotStartedOrEnded() { }

		[Address(RVA = "0xFE0090", Offset = "0xFE0090", Length = "0x7C")]
		[Token(Token = "0x6000A6C")]
		public override bool MoveNext() { }

		[Address(RVA = "0xFE0318", Offset = "0xFE0318", Length = "0x7C")]
		[Token(Token = "0x6000A70")]
		internal void Reset() { }

		[Address(RVA = "0xFE0F68", Offset = "0xFE0F68", Length = "0x3C0")]
		[Token(Token = "0x6000A75")]
		private override DictionaryEntry System.Collections.IDictionaryEnumerator.get_Entry() { }

		[Address(RVA = "0xFE0AAC", Offset = "0xFE0AAC", Length = "0x25C")]
		[Token(Token = "0x6000A73")]
		private override object System.Collections.IDictionaryEnumerator.get_Key() { }

		[Address(RVA = "0xFE0D08", Offset = "0xFE0D08", Length = "0x260")]
		[Token(Token = "0x6000A74")]
		private override object System.Collections.IDictionaryEnumerator.get_Value() { }

		[Address(RVA = "0xFE0410", Offset = "0xFE0410", Length = "0x69C")]
		[Token(Token = "0x6000A72")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xFE0394", Offset = "0xFE0394", Length = "0x7C")]
		[Token(Token = "0x6000A71")]
		private override void System.Collections.IEnumerator.Reset() { }

	}

	[DebuggerDisplay("Count = {Count}")]
	[DebuggerTypeProxy(typeof(DictionaryKeyCollectionDebugView`2))]
	[Token(Token = "0x20001A0")]
	internal sealed class KeyCollection : ICollection<TKey>, IEnumerable<TKey>, IEnumerable, ICollection, IReadOnlyCollection<TKey>
	{
		[CompilerGenerated]
		[Token(Token = "0x20001A2")]
		private sealed class <>c__DisplayClass5_0
		{
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000608")]
			public TKey[] array; //Field offset: 0x0
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000609")]
			public int index; //Field offset: 0x0

			[Address(RVA = "0xF6FB1C", Offset = "0xF6FB1C", Length = "0x8")]
			[Token(Token = "0x6000A89")]
			public <>c__DisplayClass5_0() { }

			[Address(RVA = "0xF6FB24", Offset = "0xF6FB24", Length = "0x230")]
			[Token(Token = "0x6000A8A")]
			internal bool <CopyTo>b__0(Node<KeyValuePair<TKey, TValue>> node) { }

		}

		[CompilerGenerated]
		[Token(Token = "0x20001A3")]
		private sealed class <>c__DisplayClass6_0
		{
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400060A")]
			public int index; //Field offset: 0x0
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400060B")]
			public Object[] objects; //Field offset: 0x0

			[Address(RVA = "0xF70744", Offset = "0xF70744", Length = "0x8")]
			[Token(Token = "0x6000A8B")]
			public <>c__DisplayClass6_0() { }

			[Address(RVA = "0xF7074C", Offset = "0xF7074C", Length = "0x23C")]
			[Token(Token = "0x6000A8C")]
			internal bool <System.Collections.ICollection.CopyTo>b__0(Node<KeyValuePair<TKey, TValue>> node) { }

		}

		[Token(Token = "0x20001A1")]
		internal struct Enumerator : IEnumerator<TKey>, IDisposable, IEnumerator
		{
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000607")]
			private Enumerator<TKey, TValue> _dictEnum; //Field offset: 0x0

			[Token(Token = "0x17000224")]
			public override TKey Current
			{
				[Address(RVA = "0xFE3F40", Offset = "0xFE3F40", Length = "0x1E0")]
				[Token(Token = "0x6000A86")]
				 get { } //Length: 480
			}

			[Token(Token = "0x17000225")]
			private override object System.Collections.IEnumerator.Current
			{
				[Address(RVA = "0xFE4120", Offset = "0xFE4120", Length = "0x158")]
				[Token(Token = "0x6000A87")]
				private get { } //Length: 344
			}

			[Address(RVA = "0xFE3E6C", Offset = "0xFE3E6C", Length = "0x64")]
			[Token(Token = "0x6000A83")]
			internal Enumerator(SortedDictionary<TKey, TValue> dictionary) { }

			[Address(RVA = "0xFE3ED0", Offset = "0xFE3ED0", Length = "0x38")]
			[Token(Token = "0x6000A84")]
			public override void Dispose() { }

			[Address(RVA = "0xFE3F40", Offset = "0xFE3F40", Length = "0x1E0")]
			[Token(Token = "0x6000A86")]
			public override TKey get_Current() { }

			[Address(RVA = "0xFE3F08", Offset = "0xFE3F08", Length = "0x38")]
			[Token(Token = "0x6000A85")]
			public override bool MoveNext() { }

			[Address(RVA = "0xFE4120", Offset = "0xFE4120", Length = "0x158")]
			[Token(Token = "0x6000A87")]
			private override object System.Collections.IEnumerator.get_Current() { }

			[Address(RVA = "0xFE4278", Offset = "0xFE4278", Length = "0x38")]
			[Token(Token = "0x6000A88")]
			private override void System.Collections.IEnumerator.Reset() { }

		}

		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000606")]
		private SortedDictionary<TKey, TValue> _dictionary; //Field offset: 0x0

		[Token(Token = "0x17000220")]
		public override int Count
		{
			[Address(RVA = "0x1006410", Offset = "0x1006410", Length = "0x20")]
			[Token(Token = "0x6000A7B")]
			 get { } //Length: 32
		}

		[Token(Token = "0x17000221")]
		private override bool System.Collections.Generic.ICollection<TKey>.IsReadOnly
		{
			[Address(RVA = "0x1006430", Offset = "0x1006430", Length = "0x8")]
			[Token(Token = "0x6000A7C")]
			private get { } //Length: 8
		}

		[Token(Token = "0x17000222")]
		private override bool System.Collections.ICollection.IsSynchronized
		{
			[Address(RVA = "0x10065D8", Offset = "0x10065D8", Length = "0x8")]
			[Token(Token = "0x6000A81")]
			private get { } //Length: 8
		}

		[Token(Token = "0x17000223")]
		private override object System.Collections.ICollection.SyncRoot
		{
			[Address(RVA = "0x10065E0", Offset = "0x10065E0", Length = "0xA4")]
			[Token(Token = "0x6000A82")]
			private get { } //Length: 164
		}

		[Address(RVA = "0x1005CF8", Offset = "0x1005CF8", Length = "0x6C")]
		[Token(Token = "0x6000A76")]
		public KeyCollection(SortedDictionary<TKey, TValue> dictionary) { }

		[Address(RVA = "0x1005E24", Offset = "0x1005E24", Length = "0x1F8")]
		[Token(Token = "0x6000A79")]
		public override void CopyTo(TKey[] array, int index) { }

		[Address(RVA = "0x1006410", Offset = "0x1006410", Length = "0x20")]
		[Token(Token = "0x6000A7B")]
		public override int get_Count() { }

		[Address(RVA = "0x1006438", Offset = "0x1006438", Length = "0x48")]
		[Token(Token = "0x6000A7D")]
		private override void System.Collections.Generic.ICollection<TKey>.Add(TKey item) { }

		[Address(RVA = "0x1006480", Offset = "0x1006480", Length = "0x48")]
		[Token(Token = "0x6000A7E")]
		private override void System.Collections.Generic.ICollection<TKey>.Clear() { }

		[Address(RVA = "0x10064C8", Offset = "0x10064C8", Length = "0xC8")]
		[Token(Token = "0x6000A7F")]
		private override bool System.Collections.Generic.ICollection<TKey>.Contains(TKey item) { }

		[Address(RVA = "0x1006430", Offset = "0x1006430", Length = "0x8")]
		[Token(Token = "0x6000A7C")]
		private override bool System.Collections.Generic.ICollection<TKey>.get_IsReadOnly() { }

		[Address(RVA = "0x1006590", Offset = "0x1006590", Length = "0x48")]
		[Token(Token = "0x6000A80")]
		private override bool System.Collections.Generic.ICollection<TKey>.Remove(TKey item) { }

		[Address(RVA = "0x1005D64", Offset = "0x1005D64", Length = "0x60")]
		[Token(Token = "0x6000A77")]
		private override IEnumerator<TKey> System.Collections.Generic.IEnumerable<TKey>.GetEnumerator() { }

		[Address(RVA = "0x100601C", Offset = "0x100601C", Length = "0x3F4")]
		[Token(Token = "0x6000A7A")]
		private override void System.Collections.ICollection.CopyTo(Array array, int index) { }

		[Address(RVA = "0x10065D8", Offset = "0x10065D8", Length = "0x8")]
		[Token(Token = "0x6000A81")]
		private override bool System.Collections.ICollection.get_IsSynchronized() { }

		[Address(RVA = "0x10065E0", Offset = "0x10065E0", Length = "0xA4")]
		[Token(Token = "0x6000A82")]
		private override object System.Collections.ICollection.get_SyncRoot() { }

		[Address(RVA = "0x1005DC4", Offset = "0x1005DC4", Length = "0x60")]
		[Token(Token = "0x6000A78")]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	}

	[Token(Token = "0x20001A8")]
	public sealed class KeyValuePairComparer : Comparer<KeyValuePair`2<TKey, TValue>>
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000612")]
		internal IComparer<TKey> keyComparer; //Field offset: 0x0

		[Address(RVA = "0x1007814", Offset = "0x1007814", Length = "0x4C")]
		[Token(Token = "0x6000AA4")]
		public KeyValuePairComparer(IComparer<TKey> keyComparer) { }

		[Address(RVA = "0x1007860", Offset = "0x1007860", Length = "0x240")]
		[Token(Token = "0x6000AA5")]
		public virtual int Compare(KeyValuePair<TKey, TValue> x, KeyValuePair<TKey, TValue> y) { }

	}

	[DebuggerDisplay("Count = {Count}")]
	[DebuggerTypeProxy(typeof(DictionaryValueCollectionDebugView`2))]
	[Token(Token = "0x20001A4")]
	internal sealed class ValueCollection : ICollection<TValue>, IEnumerable<TValue>, IEnumerable, ICollection, IReadOnlyCollection<TValue>
	{
		[CompilerGenerated]
		[Token(Token = "0x20001A6")]
		private sealed class <>c__DisplayClass5_0
		{
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400060E")]
			public TValue[] array; //Field offset: 0x0
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400060F")]
			public int index; //Field offset: 0x0

			[Address(RVA = "0xF6FD54", Offset = "0xF6FD54", Length = "0x8")]
			[Token(Token = "0x6000AA0")]
			public <>c__DisplayClass5_0() { }

			[Address(RVA = "0xF6FD5C", Offset = "0xF6FD5C", Length = "0x234")]
			[Token(Token = "0x6000AA1")]
			internal bool <CopyTo>b__0(Node<KeyValuePair<TKey, TValue>> node) { }

		}

		[CompilerGenerated]
		[Token(Token = "0x20001A7")]
		private sealed class <>c__DisplayClass6_0
		{
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000610")]
			public int index; //Field offset: 0x0
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000611")]
			public Object[] objects; //Field offset: 0x0

			[Address(RVA = "0xF70988", Offset = "0xF70988", Length = "0x8")]
			[Token(Token = "0x6000AA2")]
			public <>c__DisplayClass6_0() { }

			[Address(RVA = "0xF70990", Offset = "0xF70990", Length = "0x240")]
			[Token(Token = "0x6000AA3")]
			internal bool <System.Collections.ICollection.CopyTo>b__0(Node<KeyValuePair<TKey, TValue>> node) { }

		}

		[Token(Token = "0x20001A5")]
		internal struct Enumerator : IEnumerator<TValue>, IDisposable, IEnumerator
		{
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400060D")]
			private Enumerator<TKey, TValue> _dictEnum; //Field offset: 0x0

			[Token(Token = "0x1700022A")]
			public override TValue Current
			{
				[Address(RVA = "0xFE4384", Offset = "0xFE4384", Length = "0x1E4")]
				[Token(Token = "0x6000A9D")]
				 get { } //Length: 484
			}

			[Token(Token = "0x1700022B")]
			private override object System.Collections.IEnumerator.Current
			{
				[Address(RVA = "0xFE4568", Offset = "0xFE4568", Length = "0x158")]
				[Token(Token = "0x6000A9E")]
				private get { } //Length: 344
			}

			[Address(RVA = "0xFE42B0", Offset = "0xFE42B0", Length = "0x64")]
			[Token(Token = "0x6000A9A")]
			internal Enumerator(SortedDictionary<TKey, TValue> dictionary) { }

			[Address(RVA = "0xFE4314", Offset = "0xFE4314", Length = "0x38")]
			[Token(Token = "0x6000A9B")]
			public override void Dispose() { }

			[Address(RVA = "0xFE4384", Offset = "0xFE4384", Length = "0x1E4")]
			[Token(Token = "0x6000A9D")]
			public override TValue get_Current() { }

			[Address(RVA = "0xFE434C", Offset = "0xFE434C", Length = "0x38")]
			[Token(Token = "0x6000A9C")]
			public override bool MoveNext() { }

			[Address(RVA = "0xFE4568", Offset = "0xFE4568", Length = "0x158")]
			[Token(Token = "0x6000A9E")]
			private override object System.Collections.IEnumerator.get_Current() { }

			[Address(RVA = "0xFE46C0", Offset = "0xFE46C0", Length = "0x38")]
			[Token(Token = "0x6000A9F")]
			private override void System.Collections.IEnumerator.Reset() { }

		}

		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400060C")]
		private SortedDictionary<TKey, TValue> _dictionary; //Field offset: 0x0

		[Token(Token = "0x17000226")]
		public override int Count
		{
			[Address(RVA = "0x1088AC0", Offset = "0x1088AC0", Length = "0x20")]
			[Token(Token = "0x6000A92")]
			 get { } //Length: 32
		}

		[Token(Token = "0x17000227")]
		private override bool System.Collections.Generic.ICollection<TValue>.IsReadOnly
		{
			[Address(RVA = "0x1088AE0", Offset = "0x1088AE0", Length = "0x8")]
			[Token(Token = "0x6000A93")]
			private get { } //Length: 8
		}

		[Token(Token = "0x17000228")]
		private override bool System.Collections.ICollection.IsSynchronized
		{
			[Address(RVA = "0x1088C88", Offset = "0x1088C88", Length = "0x8")]
			[Token(Token = "0x6000A98")]
			private get { } //Length: 8
		}

		[Token(Token = "0x17000229")]
		private override object System.Collections.ICollection.SyncRoot
		{
			[Address(RVA = "0x1088C90", Offset = "0x1088C90", Length = "0xA4")]
			[Token(Token = "0x6000A99")]
			private get { } //Length: 164
		}

		[Address(RVA = "0x10883B0", Offset = "0x10883B0", Length = "0x6C")]
		[Token(Token = "0x6000A8D")]
		public ValueCollection(SortedDictionary<TKey, TValue> dictionary) { }

		[Address(RVA = "0x10884DC", Offset = "0x10884DC", Length = "0x1F4")]
		[Token(Token = "0x6000A90")]
		public override void CopyTo(TValue[] array, int index) { }

		[Address(RVA = "0x1088AC0", Offset = "0x1088AC0", Length = "0x20")]
		[Token(Token = "0x6000A92")]
		public override int get_Count() { }

		[Address(RVA = "0x1088AE8", Offset = "0x1088AE8", Length = "0x48")]
		[Token(Token = "0x6000A94")]
		private override void System.Collections.Generic.ICollection<TValue>.Add(TValue item) { }

		[Address(RVA = "0x1088B30", Offset = "0x1088B30", Length = "0x48")]
		[Token(Token = "0x6000A95")]
		private override void System.Collections.Generic.ICollection<TValue>.Clear() { }

		[Address(RVA = "0x1088B78", Offset = "0x1088B78", Length = "0xC8")]
		[Token(Token = "0x6000A96")]
		private override bool System.Collections.Generic.ICollection<TValue>.Contains(TValue item) { }

		[Address(RVA = "0x1088AE0", Offset = "0x1088AE0", Length = "0x8")]
		[Token(Token = "0x6000A93")]
		private override bool System.Collections.Generic.ICollection<TValue>.get_IsReadOnly() { }

		[Address(RVA = "0x1088C40", Offset = "0x1088C40", Length = "0x48")]
		[Token(Token = "0x6000A97")]
		private override bool System.Collections.Generic.ICollection<TValue>.Remove(TValue item) { }

		[Address(RVA = "0x108841C", Offset = "0x108841C", Length = "0x60")]
		[Token(Token = "0x6000A8E")]
		private override IEnumerator<TValue> System.Collections.Generic.IEnumerable<TValue>.GetEnumerator() { }

		[Address(RVA = "0x10886D0", Offset = "0x10886D0", Length = "0x3F0")]
		[Token(Token = "0x6000A91")]
		private override void System.Collections.ICollection.CopyTo(Array array, int index) { }

		[Address(RVA = "0x1088C88", Offset = "0x1088C88", Length = "0x8")]
		[Token(Token = "0x6000A98")]
		private override bool System.Collections.ICollection.get_IsSynchronized() { }

		[Address(RVA = "0x1088C90", Offset = "0x1088C90", Length = "0xA4")]
		[Token(Token = "0x6000A99")]
		private override object System.Collections.ICollection.get_SyncRoot() { }

		[Address(RVA = "0x108847C", Offset = "0x108847C", Length = "0x60")]
		[Token(Token = "0x6000A8F")]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	}

	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000601")]
	private KeyCollection<TKey, TValue> _keys; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000602")]
	private ValueCollection<TKey, TValue> _values; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000603")]
	private TreeSet<KeyValuePair`2<TKey, TValue>> _set; //Field offset: 0x0

	[Token(Token = "0x1700020D")]
	public override int Count
	{
		[Address(RVA = "0x1050C9C", Offset = "0x1050C9C", Length = "0x30")]
		[Token(Token = "0x6000A4D")]
		 get { } //Length: 48
	}

	[Token(Token = "0x1700020C")]
	public override TValue Item
	{
		[Address(RVA = "0x10502A0", Offset = "0x10502A0", Length = "0x460")]
		[Token(Token = "0x6000A4B")]
		 get { } //Length: 1120
		[Address(RVA = "0x1050700", Offset = "0x1050700", Length = "0x59C")]
		[Token(Token = "0x6000A4C")]
		 set { } //Length: 1436
	}

	[Token(Token = "0x1700020E")]
	public KeyCollection<TKey, TValue> Keys
	{
		[Address(RVA = "0x1050CCC", Offset = "0x1050CCC", Length = "0x64")]
		[Token(Token = "0x6000A4E")]
		 get { } //Length: 100
	}

	[Token(Token = "0x1700020B")]
	private override bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.IsReadOnly
	{
		[Address(RVA = "0x1050298", Offset = "0x1050298", Length = "0x8")]
		[Token(Token = "0x6000A4A")]
		private get { } //Length: 8
	}

	[Token(Token = "0x1700020F")]
	private override ICollection<TKey> System.Collections.Generic.IDictionary<TKey,TValue>.Keys
	{
		[Address(RVA = "0x1050D30", Offset = "0x1050D30", Length = "0x10")]
		[Token(Token = "0x6000A4F")]
		private get { } //Length: 16
	}

	[Token(Token = "0x17000212")]
	private override ICollection<TValue> System.Collections.Generic.IDictionary<TKey,TValue>.Values
	{
		[Address(RVA = "0x1050DB4", Offset = "0x1050DB4", Length = "0x10")]
		[Token(Token = "0x6000A52")]
		private get { } //Length: 16
	}

	[Token(Token = "0x17000210")]
	private override IEnumerable<TKey> System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.Keys
	{
		[Address(RVA = "0x1050D40", Offset = "0x1050D40", Length = "0x10")]
		[Token(Token = "0x6000A50")]
		private get { } //Length: 16
	}

	[Token(Token = "0x17000213")]
	private override IEnumerable<TValue> System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.Values
	{
		[Address(RVA = "0x1050DC4", Offset = "0x1050DC4", Length = "0x10")]
		[Token(Token = "0x6000A53")]
		private get { } //Length: 16
	}

	[Token(Token = "0x17000218")]
	private override bool System.Collections.ICollection.IsSynchronized
	{
		[Address(RVA = "0x1052C48", Offset = "0x1052C48", Length = "0x8")]
		[Token(Token = "0x6000A68")]
		private get { } //Length: 8
	}

	[Token(Token = "0x17000219")]
	private override object System.Collections.ICollection.SyncRoot
	{
		[Address(RVA = "0x1052C50", Offset = "0x1052C50", Length = "0xA4")]
		[Token(Token = "0x6000A69")]
		private get { } //Length: 164
	}

	[Token(Token = "0x17000214")]
	private override bool System.Collections.IDictionary.IsReadOnly
	{
		[Address(RVA = "0x1051D54", Offset = "0x1051D54", Length = "0x8")]
		[Token(Token = "0x6000A5E")]
		private get { } //Length: 8
	}

	[Token(Token = "0x17000217")]
	private override object System.Collections.IDictionary.Item
	{
		[Address(RVA = "0x1051D7C", Offset = "0x1051D7C", Length = "0x184")]
		[Token(Token = "0x6000A61")]
		private get { } //Length: 388
		[Address(RVA = "0x1051F00", Offset = "0x1051F00", Length = "0x50C")]
		[Token(Token = "0x6000A62")]
		private set { } //Length: 1292
	}

	[Token(Token = "0x17000215")]
	private override ICollection System.Collections.IDictionary.Keys
	{
		[Address(RVA = "0x1051D5C", Offset = "0x1051D5C", Length = "0x10")]
		[Token(Token = "0x6000A5F")]
		private get { } //Length: 16
	}

	[Token(Token = "0x17000216")]
	private override ICollection System.Collections.IDictionary.Values
	{
		[Address(RVA = "0x1051D6C", Offset = "0x1051D6C", Length = "0x10")]
		[Token(Token = "0x6000A60")]
		private get { } //Length: 16
	}

	[Token(Token = "0x17000211")]
	public ValueCollection<TKey, TValue> Values
	{
		[Address(RVA = "0x1050D50", Offset = "0x1050D50", Length = "0x64")]
		[Token(Token = "0x6000A51")]
		 get { } //Length: 100
	}

	[Address(RVA = "0x104F9D8", Offset = "0x104F9D8", Length = "0x14")]
	[Token(Token = "0x6000A45")]
	public SortedDictionary`2() { }

	[Address(RVA = "0x104F9EC", Offset = "0x104F9EC", Length = "0xA4")]
	[Token(Token = "0x6000A46")]
	public SortedDictionary`2(IComparer<TKey> comparer) { }

	[Address(RVA = "0x1050DD4", Offset = "0x1050DD4", Length = "0x280")]
	[Token(Token = "0x6000A54")]
	public override void Add(TKey key, TValue value) { }

	[Address(RVA = "0x1051054", Offset = "0x1051054", Length = "0x20")]
	[Token(Token = "0x6000A55")]
	public override void Clear() { }

	[Address(RVA = "0x1051074", Offset = "0x1051074", Length = "0x26C")]
	[Token(Token = "0x6000A56")]
	public override bool ContainsKey(TKey key) { }

	[Address(RVA = "0x10512E0", Offset = "0x10512E0", Length = "0x2BC")]
	[Token(Token = "0x6000A57")]
	public bool ContainsValue(TValue value) { }

	[Address(RVA = "0x105159C", Offset = "0x105159C", Length = "0x6C")]
	[Token(Token = "0x6000A58")]
	public override void CopyTo(KeyValuePair<TKey, TValue>[] array, int index) { }

	[Address(RVA = "0x1050C9C", Offset = "0x1050C9C", Length = "0x30")]
	[Token(Token = "0x6000A4D")]
	public override int get_Count() { }

	[Address(RVA = "0x10502A0", Offset = "0x10502A0", Length = "0x460")]
	[Token(Token = "0x6000A4B")]
	public override TValue get_Item(TKey key) { }

	[Address(RVA = "0x1050CCC", Offset = "0x1050CCC", Length = "0x64")]
	[Token(Token = "0x6000A4E")]
	public KeyCollection<TKey, TValue> get_Keys() { }

	[Address(RVA = "0x1050D50", Offset = "0x1050D50", Length = "0x64")]
	[Token(Token = "0x6000A51")]
	public ValueCollection<TKey, TValue> get_Values() { }

	[Address(RVA = "0x1051608", Offset = "0x1051608", Length = "0x28")]
	[Token(Token = "0x6000A59")]
	public Enumerator<TKey, TValue> GetEnumerator() { }

	[Address(RVA = "0x1052A34", Offset = "0x1052A34", Length = "0xA0")]
	[Token(Token = "0x6000A65")]
	private static bool IsCompatibleKey(object key) { }

	[Address(RVA = "0x1051694", Offset = "0x1051694", Length = "0x264")]
	[Token(Token = "0x6000A5B")]
	public override bool Remove(TKey key) { }

	[Address(RVA = "0x1050700", Offset = "0x1050700", Length = "0x59C")]
	[Token(Token = "0x6000A4C")]
	public override void set_Item(TKey key, TValue value) { }

	[Address(RVA = "0x104FA90", Offset = "0x104FA90", Length = "0xA0")]
	[Token(Token = "0x6000A47")]
	private override void System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add(KeyValuePair<TKey, TValue> keyValuePair) { }

	[Address(RVA = "0x104FB30", Offset = "0x104FB30", Length = "0x450")]
	[Token(Token = "0x6000A48")]
	private override bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains(KeyValuePair<TKey, TValue> keyValuePair) { }

	[Address(RVA = "0x1050298", Offset = "0x1050298", Length = "0x8")]
	[Token(Token = "0x6000A4A")]
	private override bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly() { }

	[Address(RVA = "0x104FF80", Offset = "0x104FF80", Length = "0x318")]
	[Token(Token = "0x6000A49")]
	private override bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove(KeyValuePair<TKey, TValue> keyValuePair) { }

	[Address(RVA = "0x1050D30", Offset = "0x1050D30", Length = "0x10")]
	[Token(Token = "0x6000A4F")]
	private override ICollection<TKey> System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys() { }

	[Address(RVA = "0x1050DB4", Offset = "0x1050DB4", Length = "0x10")]
	[Token(Token = "0x6000A52")]
	private override ICollection<TValue> System.Collections.Generic.IDictionary<TKey,TValue>.get_Values() { }

	[Address(RVA = "0x1051630", Offset = "0x1051630", Length = "0x64")]
	[Token(Token = "0x6000A5A")]
	private override IEnumerator<KeyValuePair`2<TKey, TValue>> System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator() { }

	[Address(RVA = "0x1050D40", Offset = "0x1050D40", Length = "0x10")]
	[Token(Token = "0x6000A50")]
	private override IEnumerable<TKey> System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Keys() { }

	[Address(RVA = "0x1050DC4", Offset = "0x1050DC4", Length = "0x10")]
	[Token(Token = "0x6000A53")]
	private override IEnumerable<TValue> System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Values() { }

	[Address(RVA = "0x1051C9C", Offset = "0x1051C9C", Length = "0xB8")]
	[Token(Token = "0x6000A5D")]
	private override void System.Collections.ICollection.CopyTo(Array array, int index) { }

	[Address(RVA = "0x1052C48", Offset = "0x1052C48", Length = "0x8")]
	[Token(Token = "0x6000A68")]
	private override bool System.Collections.ICollection.get_IsSynchronized() { }

	[Address(RVA = "0x1052C50", Offset = "0x1052C50", Length = "0xA4")]
	[Token(Token = "0x6000A69")]
	private override object System.Collections.ICollection.get_SyncRoot() { }

	[Address(RVA = "0x105240C", Offset = "0x105240C", Length = "0x50C")]
	[Token(Token = "0x6000A63")]
	private override void System.Collections.IDictionary.Add(object key, object value) { }

	[Address(RVA = "0x1052918", Offset = "0x1052918", Length = "0x11C")]
	[Token(Token = "0x6000A64")]
	private override bool System.Collections.IDictionary.Contains(object key) { }

	[Address(RVA = "0x1051D54", Offset = "0x1051D54", Length = "0x8")]
	[Token(Token = "0x6000A5E")]
	private override bool System.Collections.IDictionary.get_IsReadOnly() { }

	[Address(RVA = "0x1051D7C", Offset = "0x1051D7C", Length = "0x184")]
	[Token(Token = "0x6000A61")]
	private override object System.Collections.IDictionary.get_Item(object key) { }

	[Address(RVA = "0x1051D5C", Offset = "0x1051D5C", Length = "0x10")]
	[Token(Token = "0x6000A5F")]
	private override ICollection System.Collections.IDictionary.get_Keys() { }

	[Address(RVA = "0x1051D6C", Offset = "0x1051D6C", Length = "0x10")]
	[Token(Token = "0x6000A60")]
	private override ICollection System.Collections.IDictionary.get_Values() { }

	[Address(RVA = "0x1052AD4", Offset = "0x1052AD4", Length = "0x64")]
	[Token(Token = "0x6000A66")]
	private override IDictionaryEnumerator System.Collections.IDictionary.GetEnumerator() { }

	[Address(RVA = "0x1052B38", Offset = "0x1052B38", Length = "0x110")]
	[Token(Token = "0x6000A67")]
	private override void System.Collections.IDictionary.Remove(object key) { }

	[Address(RVA = "0x1051F00", Offset = "0x1051F00", Length = "0x50C")]
	[Token(Token = "0x6000A62")]
	private override void System.Collections.IDictionary.set_Item(object key, object value) { }

	[Address(RVA = "0x1052CF4", Offset = "0x1052CF4", Length = "0x64")]
	[Token(Token = "0x6000A6A")]
	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	[Address(RVA = "0x10518F8", Offset = "0x10518F8", Length = "0x3A4")]
	[Token(Token = "0x6000A5C")]
	public override bool TryGetValue(TKey key, out TValue value) { }

}

