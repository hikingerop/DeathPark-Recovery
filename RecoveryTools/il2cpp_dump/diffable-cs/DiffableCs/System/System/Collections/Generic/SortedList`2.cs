namespace System.Collections.Generic;

[DebuggerDisplay("Count = {Count}")]
[DebuggerTypeProxy(typeof(IDictionaryDebugView`2))]
[DefaultMember("Item")]
[Token(Token = "0x20001AC")]
public class SortedList : IDictionary<TKey, TValue>, ICollection<KeyValuePair`2<TKey, TValue>>, IEnumerable<KeyValuePair`2<TKey, TValue>>, IEnumerable, IDictionary, ICollection, IReadOnlyDictionary<TKey, TValue>, IReadOnlyCollection<KeyValuePair`2<TKey, TValue>>
{
	[Token(Token = "0x20001AD")]
	private struct Enumerator : IEnumerator<KeyValuePair`2<TKey, TValue>>, IDisposable, IEnumerator, IDictionaryEnumerator
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400061F")]
		private SortedList<TKey, TValue> _sortedList; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000620")]
		private TKey _key; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000621")]
		private TValue _value; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000622")]
		private int _index; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000623")]
		private int _version; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000624")]
		private int _getEnumeratorRetType; //Field offset: 0x0

		[Token(Token = "0x1700023E")]
		public override KeyValuePair<TKey, TValue> Current
		{
			[Address(RVA = "0xFE20FC", Offset = "0xFE20FC", Length = "0x28C")]
			[Token(Token = "0x6000AE2")]
			 get { } //Length: 652
		}

		[Token(Token = "0x1700023D")]
		private override DictionaryEntry System.Collections.IDictionaryEnumerator.Entry
		{
			[Address(RVA = "0xFE1E08", Offset = "0xFE1E08", Length = "0x2F4")]
			[Token(Token = "0x6000AE1")]
			private get { } //Length: 756
		}

		[Token(Token = "0x1700023C")]
		private override object System.Collections.IDictionaryEnumerator.Key
		{
			[Address(RVA = "0xFE168C", Offset = "0xFE168C", Length = "0x224")]
			[Token(Token = "0x6000ADF")]
			private get { } //Length: 548
		}

		[Token(Token = "0x17000240")]
		private override object System.Collections.IDictionaryEnumerator.Value
		{
			[Address(RVA = "0xFE28B0", Offset = "0xFE28B0", Length = "0x224")]
			[Token(Token = "0x6000AE4")]
			private get { } //Length: 548
		}

		[Token(Token = "0x1700023F")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xFE2388", Offset = "0xFE2388", Length = "0x528")]
			[Token(Token = "0x6000AE3")]
			private get { } //Length: 1320
		}

		[Address(RVA = "0xFE1328", Offset = "0xFE1328", Length = "0x234")]
		[Token(Token = "0x6000ADD")]
		internal Enumerator(SortedList<TKey, TValue> sortedList, int getEnumeratorRetType) { }

		[Address(RVA = "0xFE155C", Offset = "0xFE155C", Length = "0x130")]
		[Token(Token = "0x6000ADE")]
		public override void Dispose() { }

		[Address(RVA = "0xFE20FC", Offset = "0xFE20FC", Length = "0x28C")]
		[Token(Token = "0x6000AE2")]
		public override KeyValuePair<TKey, TValue> get_Current() { }

		[Address(RVA = "0xFE18B0", Offset = "0xFE18B0", Length = "0x558")]
		[Token(Token = "0x6000AE0")]
		public override bool MoveNext() { }

		[Address(RVA = "0xFE1E08", Offset = "0xFE1E08", Length = "0x2F4")]
		[Token(Token = "0x6000AE1")]
		private override DictionaryEntry System.Collections.IDictionaryEnumerator.get_Entry() { }

		[Address(RVA = "0xFE168C", Offset = "0xFE168C", Length = "0x224")]
		[Token(Token = "0x6000ADF")]
		private override object System.Collections.IDictionaryEnumerator.get_Key() { }

		[Address(RVA = "0xFE28B0", Offset = "0xFE28B0", Length = "0x224")]
		[Token(Token = "0x6000AE4")]
		private override object System.Collections.IDictionaryEnumerator.get_Value() { }

		[Address(RVA = "0xFE2388", Offset = "0xFE2388", Length = "0x528")]
		[Token(Token = "0x6000AE3")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xFE2AD4", Offset = "0xFE2AD4", Length = "0x1E0")]
		[Token(Token = "0x6000AE5")]
		private override void System.Collections.IEnumerator.Reset() { }

	}

	[DebuggerDisplay("Count = {Count}")]
	[DebuggerTypeProxy(typeof(DictionaryKeyCollectionDebugView`2))]
	[DefaultMember("Item")]
	[Token(Token = "0x20001B0")]
	private sealed class KeyList : IList<TKey>, ICollection<TKey>, IEnumerable<TKey>, IEnumerable, ICollection
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400062D")]
		private SortedList<TKey, TValue> _dict; //Field offset: 0x0

		[Token(Token = "0x17000245")]
		public override int Count
		{
			[Address(RVA = "0x10069F0", Offset = "0x10069F0", Length = "0x18")]
			[Token(Token = "0x6000AF3")]
			 get { } //Length: 24
		}

		[Token(Token = "0x17000246")]
		public override bool IsReadOnly
		{
			[Address(RVA = "0x1006A08", Offset = "0x1006A08", Length = "0x8")]
			[Token(Token = "0x6000AF4")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000249")]
		public override TKey Item
		{
			[Address(RVA = "0x1006DD4", Offset = "0x1006DD4", Length = "0xA8")]
			[Token(Token = "0x6000AFD")]
			 get { } //Length: 168
			[Address(RVA = "0x1006E7C", Offset = "0x1006E7C", Length = "0x48")]
			[Token(Token = "0x6000AFE")]
			 set { } //Length: 72
		}

		[Token(Token = "0x17000247")]
		private override bool System.Collections.ICollection.IsSynchronized
		{
			[Address(RVA = "0x1006A10", Offset = "0x1006A10", Length = "0x8")]
			[Token(Token = "0x6000AF5")]
			private get { } //Length: 8
		}

		[Token(Token = "0x17000248")]
		private override object System.Collections.ICollection.SyncRoot
		{
			[Address(RVA = "0x1006A18", Offset = "0x1006A18", Length = "0xA4")]
			[Token(Token = "0x6000AF6")]
			private get { } //Length: 164
		}

		[Address(RVA = "0x10069C8", Offset = "0x10069C8", Length = "0x28")]
		[Token(Token = "0x6000AF2")]
		internal KeyList(SortedList<TKey, TValue> dictionary) { }

		[Address(RVA = "0x1006ABC", Offset = "0x1006ABC", Length = "0x48")]
		[Token(Token = "0x6000AF7")]
		public override void Add(TKey key) { }

		[Address(RVA = "0x1006B04", Offset = "0x1006B04", Length = "0x48")]
		[Token(Token = "0x6000AF8")]
		public override void Clear() { }

		[Address(RVA = "0x1006B4C", Offset = "0x1006B4C", Length = "0xC8")]
		[Token(Token = "0x6000AF9")]
		public override bool Contains(TKey key) { }

		[Address(RVA = "0x1006C14", Offset = "0x1006C14", Length = "0x2C")]
		[Token(Token = "0x6000AFA")]
		public override void CopyTo(TKey[] array, int arrayIndex) { }

		[Address(RVA = "0x10069F0", Offset = "0x10069F0", Length = "0x18")]
		[Token(Token = "0x6000AF3")]
		public override int get_Count() { }

		[Address(RVA = "0x1006A08", Offset = "0x1006A08", Length = "0x8")]
		[Token(Token = "0x6000AF4")]
		public override bool get_IsReadOnly() { }

		[Address(RVA = "0x1006DD4", Offset = "0x1006DD4", Length = "0xA8")]
		[Token(Token = "0x6000AFD")]
		public override TKey get_Item(int index) { }

		[Address(RVA = "0x1006EC4", Offset = "0x1006EC4", Length = "0x5C")]
		[Token(Token = "0x6000AFF")]
		public override IEnumerator<TKey> GetEnumerator() { }

		[Address(RVA = "0x1006F7C", Offset = "0x1006F7C", Length = "0x1B8")]
		[Token(Token = "0x6000B01")]
		public override int IndexOf(TKey key) { }

		[Address(RVA = "0x1006D8C", Offset = "0x1006D8C", Length = "0x48")]
		[Token(Token = "0x6000AFC")]
		public override void Insert(int index, TKey value) { }

		[Address(RVA = "0x1007134", Offset = "0x1007134", Length = "0x48")]
		[Token(Token = "0x6000B02")]
		public override bool Remove(TKey key) { }

		[Address(RVA = "0x100717C", Offset = "0x100717C", Length = "0x48")]
		[Token(Token = "0x6000B03")]
		public override void RemoveAt(int index) { }

		[Address(RVA = "0x1006E7C", Offset = "0x1006E7C", Length = "0x48")]
		[Token(Token = "0x6000AFE")]
		public override void set_Item(int index, TKey value) { }

		[Address(RVA = "0x1006C40", Offset = "0x1006C40", Length = "0x14C")]
		[Token(Token = "0x6000AFB")]
		private override void System.Collections.ICollection.CopyTo(Array array, int arrayIndex) { }

		[Address(RVA = "0x1006A10", Offset = "0x1006A10", Length = "0x8")]
		[Token(Token = "0x6000AF5")]
		private override bool System.Collections.ICollection.get_IsSynchronized() { }

		[Address(RVA = "0x1006A18", Offset = "0x1006A18", Length = "0xA4")]
		[Token(Token = "0x6000AF6")]
		private override object System.Collections.ICollection.get_SyncRoot() { }

		[Address(RVA = "0x1006F20", Offset = "0x1006F20", Length = "0x5C")]
		[Token(Token = "0x6000B00")]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	}

	[Token(Token = "0x20001AE")]
	private sealed class SortedListKeyEnumerator : IEnumerator<TKey>, IDisposable, IEnumerator
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000625")]
		private SortedList<TKey, TValue> _sortedList; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000626")]
		private int _index; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000627")]
		private int _version; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000628")]
		private TKey _currentKey; //Field offset: 0x0

		[Token(Token = "0x17000241")]
		public override TKey Current
		{
			[Address(RVA = "0x1053138", Offset = "0x1053138", Length = "0x40")]
			[Token(Token = "0x6000AE9")]
			 get { } //Length: 64
		}

		[Token(Token = "0x17000242")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0x1053178", Offset = "0x1053178", Length = "0x180")]
			[Token(Token = "0x6000AEA")]
			private get { } //Length: 384
		}

		[Address(RVA = "0x1052D58", Offset = "0x1052D58", Length = "0x94")]
		[Token(Token = "0x6000AE6")]
		internal SortedListKeyEnumerator(SortedList<TKey, TValue> sortedList) { }

		[Address(RVA = "0x1052DEC", Offset = "0x1052DEC", Length = "0x78")]
		[Token(Token = "0x6000AE7")]
		public override void Dispose() { }

		[Address(RVA = "0x1053138", Offset = "0x1053138", Length = "0x40")]
		[Token(Token = "0x6000AE9")]
		public override TKey get_Current() { }

		[Address(RVA = "0x1052E64", Offset = "0x1052E64", Length = "0x2D4")]
		[Token(Token = "0x6000AE8")]
		public override bool MoveNext() { }

		[Address(RVA = "0x1053178", Offset = "0x1053178", Length = "0x180")]
		[Token(Token = "0x6000AEA")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0x10532F8", Offset = "0x10532F8", Length = "0x100")]
		[Token(Token = "0x6000AEB")]
		private override void System.Collections.IEnumerator.Reset() { }

	}

	[Token(Token = "0x20001AF")]
	private sealed class SortedListValueEnumerator : IEnumerator<TValue>, IDisposable, IEnumerator
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000629")]
		private SortedList<TKey, TValue> _sortedList; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400062A")]
		private int _index; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400062B")]
		private int _version; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400062C")]
		private TValue _currentValue; //Field offset: 0x0

		[Token(Token = "0x17000243")]
		public override TValue Current
		{
			[Address(RVA = "0x10537D8", Offset = "0x10537D8", Length = "0x40")]
			[Token(Token = "0x6000AEF")]
			 get { } //Length: 64
		}

		[Token(Token = "0x17000244")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0x1053818", Offset = "0x1053818", Length = "0x180")]
			[Token(Token = "0x6000AF0")]
			private get { } //Length: 384
		}

		[Address(RVA = "0x10533F8", Offset = "0x10533F8", Length = "0x94")]
		[Token(Token = "0x6000AEC")]
		internal SortedListValueEnumerator(SortedList<TKey, TValue> sortedList) { }

		[Address(RVA = "0x105348C", Offset = "0x105348C", Length = "0x78")]
		[Token(Token = "0x6000AED")]
		public override void Dispose() { }

		[Address(RVA = "0x10537D8", Offset = "0x10537D8", Length = "0x40")]
		[Token(Token = "0x6000AEF")]
		public override TValue get_Current() { }

		[Address(RVA = "0x1053504", Offset = "0x1053504", Length = "0x2D4")]
		[Token(Token = "0x6000AEE")]
		public override bool MoveNext() { }

		[Address(RVA = "0x1053818", Offset = "0x1053818", Length = "0x180")]
		[Token(Token = "0x6000AF0")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0x1053998", Offset = "0x1053998", Length = "0x100")]
		[Token(Token = "0x6000AF1")]
		private override void System.Collections.IEnumerator.Reset() { }

	}

	[DebuggerDisplay("Count = {Count}")]
	[DebuggerTypeProxy(typeof(DictionaryValueCollectionDebugView`2))]
	[DefaultMember("Item")]
	[Token(Token = "0x20001B1")]
	private sealed class ValueList : IList<TValue>, ICollection<TValue>, IEnumerable<TValue>, IEnumerable, ICollection
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400062E")]
		private SortedList<TKey, TValue> _dict; //Field offset: 0x0

		[Token(Token = "0x1700024A")]
		public override int Count
		{
			[Address(RVA = "0x1088D5C", Offset = "0x1088D5C", Length = "0x18")]
			[Token(Token = "0x6000B05")]
			 get { } //Length: 24
		}

		[Token(Token = "0x1700024B")]
		public override bool IsReadOnly
		{
			[Address(RVA = "0x1088D74", Offset = "0x1088D74", Length = "0x8")]
			[Token(Token = "0x6000B06")]
			 get { } //Length: 8
		}

		[Token(Token = "0x1700024E")]
		public override TValue Item
		{
			[Address(RVA = "0x1089140", Offset = "0x1089140", Length = "0xA8")]
			[Token(Token = "0x6000B0F")]
			 get { } //Length: 168
			[Address(RVA = "0x10891E8", Offset = "0x10891E8", Length = "0x48")]
			[Token(Token = "0x6000B10")]
			 set { } //Length: 72
		}

		[Token(Token = "0x1700024C")]
		private override bool System.Collections.ICollection.IsSynchronized
		{
			[Address(RVA = "0x1088D7C", Offset = "0x1088D7C", Length = "0x8")]
			[Token(Token = "0x6000B07")]
			private get { } //Length: 8
		}

		[Token(Token = "0x1700024D")]
		private override object System.Collections.ICollection.SyncRoot
		{
			[Address(RVA = "0x1088D84", Offset = "0x1088D84", Length = "0xA4")]
			[Token(Token = "0x6000B08")]
			private get { } //Length: 164
		}

		[Address(RVA = "0x1088D34", Offset = "0x1088D34", Length = "0x28")]
		[Token(Token = "0x6000B04")]
		internal ValueList(SortedList<TKey, TValue> dictionary) { }

		[Address(RVA = "0x1088E28", Offset = "0x1088E28", Length = "0x48")]
		[Token(Token = "0x6000B09")]
		public override void Add(TValue key) { }

		[Address(RVA = "0x1088E70", Offset = "0x1088E70", Length = "0x48")]
		[Token(Token = "0x6000B0A")]
		public override void Clear() { }

		[Address(RVA = "0x1088EB8", Offset = "0x1088EB8", Length = "0xC8")]
		[Token(Token = "0x6000B0B")]
		public override bool Contains(TValue value) { }

		[Address(RVA = "0x1088F80", Offset = "0x1088F80", Length = "0x2C")]
		[Token(Token = "0x6000B0C")]
		public override void CopyTo(TValue[] array, int arrayIndex) { }

		[Address(RVA = "0x1088D5C", Offset = "0x1088D5C", Length = "0x18")]
		[Token(Token = "0x6000B05")]
		public override int get_Count() { }

		[Address(RVA = "0x1088D74", Offset = "0x1088D74", Length = "0x8")]
		[Token(Token = "0x6000B06")]
		public override bool get_IsReadOnly() { }

		[Address(RVA = "0x1089140", Offset = "0x1089140", Length = "0xA8")]
		[Token(Token = "0x6000B0F")]
		public override TValue get_Item(int index) { }

		[Address(RVA = "0x1089230", Offset = "0x1089230", Length = "0x5C")]
		[Token(Token = "0x6000B11")]
		public override IEnumerator<TValue> GetEnumerator() { }

		[Address(RVA = "0x10892E8", Offset = "0x10892E8", Length = "0x10C")]
		[Token(Token = "0x6000B13")]
		public override int IndexOf(TValue value) { }

		[Address(RVA = "0x10890F8", Offset = "0x10890F8", Length = "0x48")]
		[Token(Token = "0x6000B0E")]
		public override void Insert(int index, TValue value) { }

		[Address(RVA = "0x10893F4", Offset = "0x10893F4", Length = "0x48")]
		[Token(Token = "0x6000B14")]
		public override bool Remove(TValue value) { }

		[Address(RVA = "0x108943C", Offset = "0x108943C", Length = "0x48")]
		[Token(Token = "0x6000B15")]
		public override void RemoveAt(int index) { }

		[Address(RVA = "0x10891E8", Offset = "0x10891E8", Length = "0x48")]
		[Token(Token = "0x6000B10")]
		public override void set_Item(int index, TValue value) { }

		[Address(RVA = "0x1088FAC", Offset = "0x1088FAC", Length = "0x14C")]
		[Token(Token = "0x6000B0D")]
		private override void System.Collections.ICollection.CopyTo(Array array, int index) { }

		[Address(RVA = "0x1088D7C", Offset = "0x1088D7C", Length = "0x8")]
		[Token(Token = "0x6000B07")]
		private override bool System.Collections.ICollection.get_IsSynchronized() { }

		[Address(RVA = "0x1088D84", Offset = "0x1088D84", Length = "0xA4")]
		[Token(Token = "0x6000B08")]
		private override object System.Collections.ICollection.get_SyncRoot() { }

		[Address(RVA = "0x108928C", Offset = "0x108928C", Length = "0x5C")]
		[Token(Token = "0x6000B12")]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	}

	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000617")]
	private TKey[] keys; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000618")]
	private TValue[] values; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000619")]
	private int _size; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400061A")]
	private int version; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400061B")]
	private IComparer<TKey> comparer; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400061C")]
	private KeyList<TKey, TValue> keyList; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400061D")]
	private ValueList<TKey, TValue> valueList; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400061E")]
	private object _syncRoot; //Field offset: 0x0

	[Token(Token = "0x1700022C")]
	public int Capacity
	{
		[Address(RVA = "0x1054674", Offset = "0x1054674", Length = "0x228")]
		[Token(Token = "0x6000AB3")]
		 set { } //Length: 552
	}

	[Token(Token = "0x1700022D")]
	public override int Count
	{
		[Address(RVA = "0x1054C3C", Offset = "0x1054C3C", Length = "0x8")]
		[Token(Token = "0x6000AB5")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700023A")]
	public override TValue Item
	{
		[Address(RVA = "0x10562CC", Offset = "0x10562CC", Length = "0x24C")]
		[Token(Token = "0x6000AD1")]
		 get { } //Length: 588
		[Address(RVA = "0x1056518", Offset = "0x1056518", Length = "0x37C")]
		[Token(Token = "0x6000AD2")]
		 set { } //Length: 892
	}

	[Token(Token = "0x1700022E")]
	public IList<TKey> Keys
	{
		[Address(RVA = "0x1054C44", Offset = "0x1054C44", Length = "0x10")]
		[Token(Token = "0x6000AB6")]
		 get { } //Length: 16
	}

	[Token(Token = "0x17000236")]
	private override bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.IsReadOnly
	{
		[Address(RVA = "0x1054D8C", Offset = "0x1054D8C", Length = "0x8")]
		[Token(Token = "0x6000AC0")]
		private get { } //Length: 8
	}

	[Token(Token = "0x1700022F")]
	private override ICollection<TKey> System.Collections.Generic.IDictionary<TKey,TValue>.Keys
	{
		[Address(RVA = "0x1054C54", Offset = "0x1054C54", Length = "0x10")]
		[Token(Token = "0x6000AB7")]
		private get { } //Length: 16
	}

	[Token(Token = "0x17000233")]
	private override ICollection<TValue> System.Collections.Generic.IDictionary<TKey,TValue>.Values
	{
		[Address(RVA = "0x1054C94", Offset = "0x1054C94", Length = "0x10")]
		[Token(Token = "0x6000ABB")]
		private get { } //Length: 16
	}

	[Token(Token = "0x17000231")]
	private override IEnumerable<TKey> System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.Keys
	{
		[Address(RVA = "0x1054C74", Offset = "0x1054C74", Length = "0x10")]
		[Token(Token = "0x6000AB9")]
		private get { } //Length: 16
	}

	[Token(Token = "0x17000235")]
	private override IEnumerable<TValue> System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.Values
	{
		[Address(RVA = "0x1054CB4", Offset = "0x1054CB4", Length = "0x10")]
		[Token(Token = "0x6000ABD")]
		private get { } //Length: 16
	}

	[Token(Token = "0x17000238")]
	private override bool System.Collections.ICollection.IsSynchronized
	{
		[Address(RVA = "0x1054D9C", Offset = "0x1054D9C", Length = "0x8")]
		[Token(Token = "0x6000AC2")]
		private get { } //Length: 8
	}

	[Token(Token = "0x17000239")]
	private override object System.Collections.ICollection.SyncRoot
	{
		[Address(RVA = "0x1054DA4", Offset = "0x1054DA4", Length = "0x74")]
		[Token(Token = "0x6000AC3")]
		private get { } //Length: 116
	}

	[Token(Token = "0x17000237")]
	private override bool System.Collections.IDictionary.IsReadOnly
	{
		[Address(RVA = "0x1054D94", Offset = "0x1054D94", Length = "0x8")]
		[Token(Token = "0x6000AC1")]
		private get { } //Length: 8
	}

	[Token(Token = "0x1700023B")]
	private override object System.Collections.IDictionary.Item
	{
		[Address(RVA = "0x1056894", Offset = "0x1056894", Length = "0x1B0")]
		[Token(Token = "0x6000AD3")]
		private get { } //Length: 432
		[Address(RVA = "0x1056A44", Offset = "0x1056A44", Length = "0x3B4")]
		[Token(Token = "0x6000AD4")]
		private set { } //Length: 948
	}

	[Token(Token = "0x17000230")]
	private override ICollection System.Collections.IDictionary.Keys
	{
		[Address(RVA = "0x1054C64", Offset = "0x1054C64", Length = "0x10")]
		[Token(Token = "0x6000AB8")]
		private get { } //Length: 16
	}

	[Token(Token = "0x17000234")]
	private override ICollection System.Collections.IDictionary.Values
	{
		[Address(RVA = "0x1054CA4", Offset = "0x1054CA4", Length = "0x10")]
		[Token(Token = "0x6000ABC")]
		private get { } //Length: 16
	}

	[Token(Token = "0x17000232")]
	public IList<TValue> Values
	{
		[Address(RVA = "0x1054C84", Offset = "0x1054C84", Length = "0x10")]
		[Token(Token = "0x6000ABA")]
		 get { } //Length: 16
	}

	[Address(RVA = "0x1053A98", Offset = "0x1053A98", Length = "0x104")]
	[Token(Token = "0x6000AAE")]
	public SortedList`2() { }

	[Address(RVA = "0x1053B9C", Offset = "0x1053B9C", Length = "0x31C")]
	[Token(Token = "0x6000AAF")]
	public override void Add(TKey key, TValue value) { }

	[Address(RVA = "0x1054E18", Offset = "0x1054E18", Length = "0x7C")]
	[Token(Token = "0x6000AC4")]
	public override void Clear() { }

	[Address(RVA = "0x1054FB0", Offset = "0x1054FB0", Length = "0xE4")]
	[Token(Token = "0x6000AC6")]
	public override bool ContainsKey(TKey key) { }

	[Address(RVA = "0x1055094", Offset = "0x1055094", Length = "0xE4")]
	[Token(Token = "0x6000AC7")]
	public bool ContainsValue(TValue value) { }

	[Address(RVA = "0x1055DF4", Offset = "0x1055DF4", Length = "0x48")]
	[Token(Token = "0x6000ACA")]
	private void EnsureCapacity(int min) { }

	[Address(RVA = "0x1054C3C", Offset = "0x1054C3C", Length = "0x8")]
	[Token(Token = "0x6000AB5")]
	public override int get_Count() { }

	[Address(RVA = "0x10562CC", Offset = "0x10562CC", Length = "0x24C")]
	[Token(Token = "0x6000AD1")]
	public override TValue get_Item(TKey key) { }

	[Address(RVA = "0x1054C44", Offset = "0x1054C44", Length = "0x10")]
	[Token(Token = "0x6000AB6")]
	public IList<TKey> get_Keys() { }

	[Address(RVA = "0x1054C84", Offset = "0x1054C84", Length = "0x10")]
	[Token(Token = "0x6000ABA")]
	public IList<TValue> get_Values() { }

	[Address(RVA = "0x1055E3C", Offset = "0x1055E3C", Length = "0xE8")]
	[Token(Token = "0x6000ACB")]
	private TValue GetByIndex(int index) { }

	[Address(RVA = "0x1055F24", Offset = "0x1055F24", Length = "0xB0")]
	[Token(Token = "0x6000ACC")]
	public IEnumerator<KeyValuePair`2<TKey, TValue>> GetEnumerator() { }

	[Address(RVA = "0x10561E4", Offset = "0x10561E4", Length = "0xE8")]
	[Token(Token = "0x6000AD0")]
	private TKey GetKey(int index) { }

	[Address(RVA = "0x1054CC4", Offset = "0x1054CC4", Length = "0x64")]
	[Token(Token = "0x6000ABE")]
	private KeyList<TKey, TValue> GetKeyListHelper() { }

	[Address(RVA = "0x1054D28", Offset = "0x1054D28", Length = "0x64")]
	[Token(Token = "0x6000ABF")]
	private ValueList<TKey, TValue> GetValueListHelper() { }

	[Address(RVA = "0x1056DF8", Offset = "0x1056DF8", Length = "0x198")]
	[Token(Token = "0x6000AD5")]
	public int IndexOfKey(TKey key) { }

	[Address(RVA = "0x1056F90", Offset = "0x1056F90", Length = "0xF4")]
	[Token(Token = "0x6000AD6")]
	public int IndexOfValue(TValue value) { }

	[Address(RVA = "0x1057084", Offset = "0x1057084", Length = "0x1D8")]
	[Token(Token = "0x6000AD7")]
	private void Insert(int index, TKey key, TValue value) { }

	[Address(RVA = "0x1057818", Offset = "0x1057818", Length = "0xA0")]
	[Token(Token = "0x6000ADC")]
	private static bool IsCompatibleKey(object key) { }

	[Address(RVA = "0x10575F8", Offset = "0x10575F8", Length = "0x110")]
	[Token(Token = "0x6000ADA")]
	public override bool Remove(TKey key) { }

	[Address(RVA = "0x10573EC", Offset = "0x10573EC", Length = "0x20C")]
	[Token(Token = "0x6000AD9")]
	public void RemoveAt(int index) { }

	[Address(RVA = "0x1054674", Offset = "0x1054674", Length = "0x228")]
	[Token(Token = "0x6000AB3")]
	public void set_Capacity(int value) { }

	[Address(RVA = "0x1056518", Offset = "0x1056518", Length = "0x37C")]
	[Token(Token = "0x6000AD2")]
	public override void set_Item(TKey key, TValue value) { }

	[Address(RVA = "0x1053EB8", Offset = "0x1053EB8", Length = "0x214")]
	[Token(Token = "0x6000AB0")]
	private override void System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add(KeyValuePair<TKey, TValue> keyValuePair) { }

	[Address(RVA = "0x10540CC", Offset = "0x10540CC", Length = "0x2C8")]
	[Token(Token = "0x6000AB1")]
	private override bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains(KeyValuePair<TKey, TValue> keyValuePair) { }

	[Address(RVA = "0x1055178", Offset = "0x1055178", Length = "0x400")]
	[Token(Token = "0x6000AC8")]
	private override void System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex) { }

	[Address(RVA = "0x1054D8C", Offset = "0x1054D8C", Length = "0x8")]
	[Token(Token = "0x6000AC0")]
	private override bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly() { }

	[Address(RVA = "0x1054394", Offset = "0x1054394", Length = "0x2E0")]
	[Token(Token = "0x6000AB2")]
	private override bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove(KeyValuePair<TKey, TValue> keyValuePair) { }

	[Address(RVA = "0x1054C54", Offset = "0x1054C54", Length = "0x10")]
	[Token(Token = "0x6000AB7")]
	private override ICollection<TKey> System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys() { }

	[Address(RVA = "0x1054C94", Offset = "0x1054C94", Length = "0x10")]
	[Token(Token = "0x6000ABB")]
	private override ICollection<TValue> System.Collections.Generic.IDictionary<TKey,TValue>.get_Values() { }

	[Address(RVA = "0x1055FD4", Offset = "0x1055FD4", Length = "0xB0")]
	[Token(Token = "0x6000ACD")]
	private override IEnumerator<KeyValuePair`2<TKey, TValue>> System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator() { }

	[Address(RVA = "0x1054C74", Offset = "0x1054C74", Length = "0x10")]
	[Token(Token = "0x6000AB9")]
	private override IEnumerable<TKey> System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Keys() { }

	[Address(RVA = "0x1054CB4", Offset = "0x1054CB4", Length = "0x10")]
	[Token(Token = "0x6000ABD")]
	private override IEnumerable<TValue> System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Values() { }

	[Address(RVA = "0x1055578", Offset = "0x1055578", Length = "0x87C")]
	[Token(Token = "0x6000AC9")]
	private override void System.Collections.ICollection.CopyTo(Array array, int index) { }

	[Address(RVA = "0x1054D9C", Offset = "0x1054D9C", Length = "0x8")]
	[Token(Token = "0x6000AC2")]
	private override bool System.Collections.ICollection.get_IsSynchronized() { }

	[Address(RVA = "0x1054DA4", Offset = "0x1054DA4", Length = "0x74")]
	[Token(Token = "0x6000AC3")]
	private override object System.Collections.ICollection.get_SyncRoot() { }

	[Address(RVA = "0x105489C", Offset = "0x105489C", Length = "0x3A0")]
	[Token(Token = "0x6000AB4")]
	private override void System.Collections.IDictionary.Add(object key, object value) { }

	[Address(RVA = "0x1054E94", Offset = "0x1054E94", Length = "0x11C")]
	[Token(Token = "0x6000AC5")]
	private override bool System.Collections.IDictionary.Contains(object key) { }

	[Address(RVA = "0x1054D94", Offset = "0x1054D94", Length = "0x8")]
	[Token(Token = "0x6000AC1")]
	private override bool System.Collections.IDictionary.get_IsReadOnly() { }

	[Address(RVA = "0x1056894", Offset = "0x1056894", Length = "0x1B0")]
	[Token(Token = "0x6000AD3")]
	private override object System.Collections.IDictionary.get_Item(object key) { }

	[Address(RVA = "0x1054C64", Offset = "0x1054C64", Length = "0x10")]
	[Token(Token = "0x6000AB8")]
	private override ICollection System.Collections.IDictionary.get_Keys() { }

	[Address(RVA = "0x1054CA4", Offset = "0x1054CA4", Length = "0x10")]
	[Token(Token = "0x6000ABC")]
	private override ICollection System.Collections.IDictionary.get_Values() { }

	[Address(RVA = "0x1056084", Offset = "0x1056084", Length = "0xB0")]
	[Token(Token = "0x6000ACE")]
	private override IDictionaryEnumerator System.Collections.IDictionary.GetEnumerator() { }

	[Address(RVA = "0x1057708", Offset = "0x1057708", Length = "0x110")]
	[Token(Token = "0x6000ADB")]
	private override void System.Collections.IDictionary.Remove(object key) { }

	[Address(RVA = "0x1056A44", Offset = "0x1056A44", Length = "0x3B4")]
	[Token(Token = "0x6000AD4")]
	private override void System.Collections.IDictionary.set_Item(object key, object value) { }

	[Address(RVA = "0x1056134", Offset = "0x1056134", Length = "0xB0")]
	[Token(Token = "0x6000ACF")]
	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	[Address(RVA = "0x105725C", Offset = "0x105725C", Length = "0x190")]
	[Token(Token = "0x6000AD8")]
	public override bool TryGetValue(TKey key, out TValue value) { }

}

