namespace System.Collections.ObjectModel;

[DebuggerDisplay("Count = {Count}")]
[DebuggerTypeProxy(typeof(DictionaryDebugView`2))]
[DefaultMember("Item")]
[Token(Token = "0x20005B4")]
public class ReadOnlyDictionary : IDictionary<TKey, TValue>, ICollection<KeyValuePair`2<TKey, TValue>>, IEnumerable<KeyValuePair`2<TKey, TValue>>, IEnumerable, IDictionary, ICollection, IReadOnlyDictionary<TKey, TValue>, IReadOnlyCollection<KeyValuePair`2<TKey, TValue>>
{
	[Token(Token = "0x20005B5")]
	private struct DictionaryEnumerator : IDictionaryEnumerator, IEnumerator
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40017AE")]
		private readonly IDictionary<TKey, TValue> _dictionary; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40017AF")]
		private IEnumerator<KeyValuePair`2<TKey, TValue>> _enumerator; //Field offset: 0x0

		[Token(Token = "0x170006D3")]
		public override object Current
		{
			[Address(RVA = "0xFBDE74", Offset = "0xFBDE74", Length = "0x84")]
			[Token(Token = "0x6002B0D")]
			 get { } //Length: 132
		}

		[Token(Token = "0x170006D0")]
		public override DictionaryEntry Entry
		{
			[Address(RVA = "0xFBD564", Offset = "0xFBD564", Length = "0x43C")]
			[Token(Token = "0x6002B0A")]
			 get { } //Length: 1084
		}

		[Token(Token = "0x170006D1")]
		public override object Key
		{
			[Address(RVA = "0xFBD9A0", Offset = "0xFBD9A0", Length = "0x268")]
			[Token(Token = "0x6002B0B")]
			 get { } //Length: 616
		}

		[Token(Token = "0x170006D2")]
		public override object Value
		{
			[Address(RVA = "0xFBDC08", Offset = "0xFBDC08", Length = "0x26C")]
			[Token(Token = "0x6002B0C")]
			 get { } //Length: 620
		}

		[Address(RVA = "0xFBD4B0", Offset = "0xFBD4B0", Length = "0xB4")]
		[Token(Token = "0x6002B09")]
		public DictionaryEnumerator(IDictionary<TKey, TValue> dictionary) { }

		[Address(RVA = "0xFBDE74", Offset = "0xFBDE74", Length = "0x84")]
		[Token(Token = "0x6002B0D")]
		public override object get_Current() { }

		[Address(RVA = "0xFBD564", Offset = "0xFBD564", Length = "0x43C")]
		[Token(Token = "0x6002B0A")]
		public override DictionaryEntry get_Entry() { }

		[Address(RVA = "0xFBD9A0", Offset = "0xFBD9A0", Length = "0x268")]
		[Token(Token = "0x6002B0B")]
		public override object get_Key() { }

		[Address(RVA = "0xFBDC08", Offset = "0xFBDC08", Length = "0x26C")]
		[Token(Token = "0x6002B0C")]
		public override object get_Value() { }

		[Address(RVA = "0xFBDEF8", Offset = "0xFBDEF8", Length = "0xA0")]
		[Token(Token = "0x6002B0E")]
		public override bool MoveNext() { }

		[Address(RVA = "0xFBDF98", Offset = "0xFBDF98", Length = "0xA4")]
		[Token(Token = "0x6002B0F")]
		public override void Reset() { }

	}

	[DebuggerDisplay("Count = {Count}")]
	[DebuggerTypeProxy(typeof(CollectionDebugView`1))]
	[Token(Token = "0x20005B6")]
	internal sealed class KeyCollection : ICollection<TKey>, IEnumerable<TKey>, IEnumerable, ICollection, IReadOnlyCollection<TKey>
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40017B0")]
		private readonly ICollection<TKey> _collection; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40017B1")]
		private object _syncRoot; //Field offset: 0x0

		[Token(Token = "0x170006D4")]
		public override int Count
		{
			[Address(RVA = "0x10057A8", Offset = "0x10057A8", Length = "0x8C")]
			[Token(Token = "0x6002B15")]
			 get { } //Length: 140
		}

		[Token(Token = "0x170006D5")]
		private override bool System.Collections.Generic.ICollection<TKey>.IsReadOnly
		{
			[Address(RVA = "0x1005834", Offset = "0x1005834", Length = "0x8")]
			[Token(Token = "0x6002B16")]
			private get { } //Length: 8
		}

		[Token(Token = "0x170006D6")]
		private override bool System.Collections.ICollection.IsSynchronized
		{
			[Address(RVA = "0x10059C4", Offset = "0x10059C4", Length = "0x8")]
			[Token(Token = "0x6002B1B")]
			private get { } //Length: 8
		}

		[Token(Token = "0x170006D7")]
		private override object System.Collections.ICollection.SyncRoot
		{
			[Address(RVA = "0x10059CC", Offset = "0x10059CC", Length = "0x100")]
			[Token(Token = "0x6002B1C")]
			private get { } //Length: 256
		}

		[Address(RVA = "0x10054AC", Offset = "0x10054AC", Length = "0x6C")]
		[Token(Token = "0x6002B10")]
		internal KeyCollection(ICollection<TKey> collection) { }

		[Address(RVA = "0x1005ACC", Offset = "0x1005ACC", Length = "0x22C")]
		[Token(Token = "0x6002B1D")]
		internal KeyCollection() { }

		[Address(RVA = "0x1005700", Offset = "0x1005700", Length = "0xA8")]
		[Token(Token = "0x6002B14")]
		public override void CopyTo(TKey[] array, int arrayIndex) { }

		[Address(RVA = "0x10057A8", Offset = "0x10057A8", Length = "0x8C")]
		[Token(Token = "0x6002B15")]
		public override int get_Count() { }

		[Address(RVA = "0x1005884", Offset = "0x1005884", Length = "0x8C")]
		[Token(Token = "0x6002B18")]
		public override IEnumerator<TKey> GetEnumerator() { }

		[Address(RVA = "0x1005518", Offset = "0x1005518", Length = "0x48")]
		[Token(Token = "0x6002B11")]
		private override void System.Collections.Generic.ICollection<TKey>.Add(TKey item) { }

		[Address(RVA = "0x1005560", Offset = "0x1005560", Length = "0x48")]
		[Token(Token = "0x6002B12")]
		private override void System.Collections.Generic.ICollection<TKey>.Clear() { }

		[Address(RVA = "0x10055A8", Offset = "0x10055A8", Length = "0x158")]
		[Token(Token = "0x6002B13")]
		private override bool System.Collections.Generic.ICollection<TKey>.Contains(TKey item) { }

		[Address(RVA = "0x1005834", Offset = "0x1005834", Length = "0x8")]
		[Token(Token = "0x6002B16")]
		private override bool System.Collections.Generic.ICollection<TKey>.get_IsReadOnly() { }

		[Address(RVA = "0x100583C", Offset = "0x100583C", Length = "0x48")]
		[Token(Token = "0x6002B17")]
		private override bool System.Collections.Generic.ICollection<TKey>.Remove(TKey item) { }

		[Address(RVA = "0x10059B0", Offset = "0x10059B0", Length = "0x14")]
		[Token(Token = "0x6002B1A")]
		private override void System.Collections.ICollection.CopyTo(Array array, int index) { }

		[Address(RVA = "0x10059C4", Offset = "0x10059C4", Length = "0x8")]
		[Token(Token = "0x6002B1B")]
		private override bool System.Collections.ICollection.get_IsSynchronized() { }

		[Address(RVA = "0x10059CC", Offset = "0x10059CC", Length = "0x100")]
		[Token(Token = "0x6002B1C")]
		private override object System.Collections.ICollection.get_SyncRoot() { }

		[Address(RVA = "0x1005910", Offset = "0x1005910", Length = "0xA0")]
		[Token(Token = "0x6002B19")]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	}

	[DebuggerDisplay("Count = {Count}")]
	[DebuggerTypeProxy(typeof(CollectionDebugView`1))]
	[Token(Token = "0x20005B7")]
	internal sealed class ValueCollection : ICollection<TValue>, IEnumerable<TValue>, IEnumerable, ICollection, IReadOnlyCollection<TValue>
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40017B2")]
		private readonly ICollection<TValue> _collection; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40017B3")]
		private object _syncRoot; //Field offset: 0x0

		[Token(Token = "0x170006D8")]
		public override int Count
		{
			[Address(RVA = "0x1088080", Offset = "0x1088080", Length = "0x8C")]
			[Token(Token = "0x6002B23")]
			 get { } //Length: 140
		}

		[Token(Token = "0x170006D9")]
		private override bool System.Collections.Generic.ICollection<TValue>.IsReadOnly
		{
			[Address(RVA = "0x108810C", Offset = "0x108810C", Length = "0x8")]
			[Token(Token = "0x6002B24")]
			private get { } //Length: 8
		}

		[Token(Token = "0x170006DA")]
		private override bool System.Collections.ICollection.IsSynchronized
		{
			[Address(RVA = "0x108829C", Offset = "0x108829C", Length = "0x8")]
			[Token(Token = "0x6002B29")]
			private get { } //Length: 8
		}

		[Token(Token = "0x170006DB")]
		private override object System.Collections.ICollection.SyncRoot
		{
			[Address(RVA = "0x10882A4", Offset = "0x10882A4", Length = "0x100")]
			[Token(Token = "0x6002B2A")]
			private get { } //Length: 256
		}

		[Address(RVA = "0x1087D84", Offset = "0x1087D84", Length = "0x6C")]
		[Token(Token = "0x6002B1E")]
		internal ValueCollection(ICollection<TValue> collection) { }

		[Address(RVA = "0x10883A4", Offset = "0x10883A4", Length = "0xC")]
		[Token(Token = "0x6002B2B")]
		internal ValueCollection() { }

		[Address(RVA = "0x1087FD8", Offset = "0x1087FD8", Length = "0xA8")]
		[Token(Token = "0x6002B22")]
		public override void CopyTo(TValue[] array, int arrayIndex) { }

		[Address(RVA = "0x1088080", Offset = "0x1088080", Length = "0x8C")]
		[Token(Token = "0x6002B23")]
		public override int get_Count() { }

		[Address(RVA = "0x108815C", Offset = "0x108815C", Length = "0x8C")]
		[Token(Token = "0x6002B26")]
		public override IEnumerator<TValue> GetEnumerator() { }

		[Address(RVA = "0x1087DF0", Offset = "0x1087DF0", Length = "0x48")]
		[Token(Token = "0x6002B1F")]
		private override void System.Collections.Generic.ICollection<TValue>.Add(TValue item) { }

		[Address(RVA = "0x1087E38", Offset = "0x1087E38", Length = "0x48")]
		[Token(Token = "0x6002B20")]
		private override void System.Collections.Generic.ICollection<TValue>.Clear() { }

		[Address(RVA = "0x1087E80", Offset = "0x1087E80", Length = "0x158")]
		[Token(Token = "0x6002B21")]
		private override bool System.Collections.Generic.ICollection<TValue>.Contains(TValue item) { }

		[Address(RVA = "0x108810C", Offset = "0x108810C", Length = "0x8")]
		[Token(Token = "0x6002B24")]
		private override bool System.Collections.Generic.ICollection<TValue>.get_IsReadOnly() { }

		[Address(RVA = "0x1088114", Offset = "0x1088114", Length = "0x48")]
		[Token(Token = "0x6002B25")]
		private override bool System.Collections.Generic.ICollection<TValue>.Remove(TValue item) { }

		[Address(RVA = "0x1088288", Offset = "0x1088288", Length = "0x14")]
		[Token(Token = "0x6002B28")]
		private override void System.Collections.ICollection.CopyTo(Array array, int index) { }

		[Address(RVA = "0x108829C", Offset = "0x108829C", Length = "0x8")]
		[Token(Token = "0x6002B29")]
		private override bool System.Collections.ICollection.get_IsSynchronized() { }

		[Address(RVA = "0x10882A4", Offset = "0x10882A4", Length = "0x100")]
		[Token(Token = "0x6002B2A")]
		private override object System.Collections.ICollection.get_SyncRoot() { }

		[Address(RVA = "0x10881E8", Offset = "0x10881E8", Length = "0xA0")]
		[Token(Token = "0x6002B27")]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	}

	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40017AA")]
	private readonly IDictionary<TKey, TValue> m_dictionary; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40017AB")]
	private object _syncRoot; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40017AC")]
	private KeyCollection<TKey, TValue> _keys; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40017AD")]
	private ValueCollection<TKey, TValue> _values; //Field offset: 0x0

	[Token(Token = "0x170006C6")]
	public override int Count
	{
		[Address(RVA = "0x10414E4", Offset = "0x10414E4", Length = "0x8C")]
		[Token(Token = "0x6002AF0")]
		 get { } //Length: 140
	}

	[Token(Token = "0x170006C4")]
	public override TValue Item
	{
		[Address(RVA = "0x10410FC", Offset = "0x10410FC", Length = "0x188")]
		[Token(Token = "0x6002AEB")]
		 get { } //Length: 392
	}

	[Token(Token = "0x170006C0")]
	public KeyCollection<TKey, TValue> Keys
	{
		[Address(RVA = "0x1040C18", Offset = "0x1040C18", Length = "0x104")]
		[Token(Token = "0x6002AE5")]
		 get { } //Length: 260
	}

	[Token(Token = "0x170006C7")]
	private override bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.IsReadOnly
	{
		[Address(RVA = "0x1041738", Offset = "0x1041738", Length = "0x8")]
		[Token(Token = "0x6002AF3")]
		private get { } //Length: 8
	}

	[Token(Token = "0x170006C5")]
	private override TValue System.Collections.Generic.IDictionary<TKey,TValue>.Item
	{
		[Address(RVA = "0x1041314", Offset = "0x1041314", Length = "0x188")]
		[Token(Token = "0x6002AEE")]
		private get { } //Length: 392
		[Address(RVA = "0x104149C", Offset = "0x104149C", Length = "0x48")]
		[Token(Token = "0x6002AEF")]
		private set { } //Length: 72
	}

	[Token(Token = "0x170006C2")]
	private override ICollection<TKey> System.Collections.Generic.IDictionary<TKey,TValue>.Keys
	{
		[Address(RVA = "0x1040F78", Offset = "0x1040F78", Length = "0x10")]
		[Token(Token = "0x6002AE8")]
		private get { } //Length: 16
	}

	[Token(Token = "0x170006C3")]
	private override ICollection<TValue> System.Collections.Generic.IDictionary<TKey,TValue>.Values
	{
		[Address(RVA = "0x10410EC", Offset = "0x10410EC", Length = "0x10")]
		[Token(Token = "0x6002AEA")]
		private get { } //Length: 16
	}

	[Token(Token = "0x170006CE")]
	private override IEnumerable<TKey> System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.Keys
	{
		[Address(RVA = "0x1042E54", Offset = "0x1042E54", Length = "0x10")]
		[Token(Token = "0x6002B07")]
		private get { } //Length: 16
	}

	[Token(Token = "0x170006CF")]
	private override IEnumerable<TValue> System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.Values
	{
		[Address(RVA = "0x1042E64", Offset = "0x1042E64", Length = "0x10")]
		[Token(Token = "0x6002B08")]
		private get { } //Length: 16
	}

	[Token(Token = "0x170006CC")]
	private override bool System.Collections.ICollection.IsSynchronized
	{
		[Address(RVA = "0x1042D4C", Offset = "0x1042D4C", Length = "0x8")]
		[Token(Token = "0x6002B05")]
		private get { } //Length: 8
	}

	[Token(Token = "0x170006CD")]
	private override object System.Collections.ICollection.SyncRoot
	{
		[Address(RVA = "0x1042D54", Offset = "0x1042D54", Length = "0x100")]
		[Token(Token = "0x6002B06")]
		private get { } //Length: 256
	}

	[Token(Token = "0x170006C8")]
	private override bool System.Collections.IDictionary.IsReadOnly
	{
		[Address(RVA = "0x1041C9C", Offset = "0x1041C9C", Length = "0x8")]
		[Token(Token = "0x6002AFE")]
		private get { } //Length: 8
	}

	[Token(Token = "0x170006CB")]
	private override object System.Collections.IDictionary.Item
	{
		[Address(RVA = "0x1041D0C", Offset = "0x1041D0C", Length = "0x14C")]
		[Token(Token = "0x6002B02")]
		private get { } //Length: 332
		[Address(RVA = "0x1041E58", Offset = "0x1041E58", Length = "0x48")]
		[Token(Token = "0x6002B03")]
		private set { } //Length: 72
	}

	[Token(Token = "0x170006C9")]
	private override ICollection System.Collections.IDictionary.Keys
	{
		[Address(RVA = "0x1041CA4", Offset = "0x1041CA4", Length = "0x10")]
		[Token(Token = "0x6002AFF")]
		private get { } //Length: 16
	}

	[Token(Token = "0x170006CA")]
	private override ICollection System.Collections.IDictionary.Values
	{
		[Address(RVA = "0x1041CFC", Offset = "0x1041CFC", Length = "0x10")]
		[Token(Token = "0x6002B01")]
		private get { } //Length: 16
	}

	[Token(Token = "0x170006C1")]
	public ValueCollection<TKey, TValue> Values
	{
		[Address(RVA = "0x1040D1C", Offset = "0x1040D1C", Length = "0x104")]
		[Token(Token = "0x6002AE6")]
		 get { } //Length: 260
	}

	[Address(RVA = "0x1040E20", Offset = "0x1040E20", Length = "0x158")]
	[Token(Token = "0x6002AE7")]
	public override bool ContainsKey(TKey key) { }

	[Address(RVA = "0x10414E4", Offset = "0x10414E4", Length = "0x8C")]
	[Token(Token = "0x6002AF0")]
	public override int get_Count() { }

	[Address(RVA = "0x10410FC", Offset = "0x10410FC", Length = "0x188")]
	[Token(Token = "0x6002AEB")]
	public override TValue get_Item(TKey key) { }

	[Address(RVA = "0x1040C18", Offset = "0x1040C18", Length = "0x104")]
	[Token(Token = "0x6002AE5")]
	public KeyCollection<TKey, TValue> get_Keys() { }

	[Address(RVA = "0x1040D1C", Offset = "0x1040D1C", Length = "0x104")]
	[Token(Token = "0x6002AE6")]
	public ValueCollection<TKey, TValue> get_Values() { }

	[Address(RVA = "0x1041818", Offset = "0x1041818", Length = "0x8C")]
	[Token(Token = "0x6002AF7")]
	public override IEnumerator<KeyValuePair`2<TKey, TValue>> GetEnumerator() { }

	[Address(RVA = "0x1041944", Offset = "0x1041944", Length = "0xA0")]
	[Token(Token = "0x6002AF9")]
	private static bool IsCompatibleKey(object key) { }

	[Address(RVA = "0x1041740", Offset = "0x1041740", Length = "0x48")]
	[Token(Token = "0x6002AF4")]
	private override void System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add(KeyValuePair<TKey, TValue> item) { }

	[Address(RVA = "0x1041788", Offset = "0x1041788", Length = "0x48")]
	[Token(Token = "0x6002AF5")]
	private override void System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Clear() { }

	[Address(RVA = "0x1041570", Offset = "0x1041570", Length = "0x120")]
	[Token(Token = "0x6002AF1")]
	private override bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains(KeyValuePair<TKey, TValue> item) { }

	[Address(RVA = "0x1041690", Offset = "0x1041690", Length = "0xA8")]
	[Token(Token = "0x6002AF2")]
	private override void System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex) { }

	[Address(RVA = "0x1041738", Offset = "0x1041738", Length = "0x8")]
	[Token(Token = "0x6002AF3")]
	private override bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly() { }

	[Address(RVA = "0x10417D0", Offset = "0x10417D0", Length = "0x48")]
	[Token(Token = "0x6002AF6")]
	private override bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove(KeyValuePair<TKey, TValue> item) { }

	[Address(RVA = "0x1041284", Offset = "0x1041284", Length = "0x48")]
	[Token(Token = "0x6002AEC")]
	private override void System.Collections.Generic.IDictionary<TKey,TValue>.Add(TKey key, TValue value) { }

	[Address(RVA = "0x1041314", Offset = "0x1041314", Length = "0x188")]
	[Token(Token = "0x6002AEE")]
	private override TValue System.Collections.Generic.IDictionary<TKey,TValue>.get_Item(TKey key) { }

	[Address(RVA = "0x1040F78", Offset = "0x1040F78", Length = "0x10")]
	[Token(Token = "0x6002AE8")]
	private override ICollection<TKey> System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys() { }

	[Address(RVA = "0x10410EC", Offset = "0x10410EC", Length = "0x10")]
	[Token(Token = "0x6002AEA")]
	private override ICollection<TValue> System.Collections.Generic.IDictionary<TKey,TValue>.get_Values() { }

	[Address(RVA = "0x10412CC", Offset = "0x10412CC", Length = "0x48")]
	[Token(Token = "0x6002AED")]
	private override bool System.Collections.Generic.IDictionary<TKey,TValue>.Remove(TKey key) { }

	[Address(RVA = "0x104149C", Offset = "0x104149C", Length = "0x48")]
	[Token(Token = "0x6002AEF")]
	private override void System.Collections.Generic.IDictionary<TKey,TValue>.set_Item(TKey key, TValue value) { }

	[Address(RVA = "0x1042E54", Offset = "0x1042E54", Length = "0x10")]
	[Token(Token = "0x6002B07")]
	private override IEnumerable<TKey> System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Keys() { }

	[Address(RVA = "0x1042E64", Offset = "0x1042E64", Length = "0x10")]
	[Token(Token = "0x6002B08")]
	private override IEnumerable<TValue> System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Values() { }

	[Address(RVA = "0x1041EA0", Offset = "0x1041EA0", Length = "0xEAC")]
	[Token(Token = "0x6002B04")]
	private override void System.Collections.ICollection.CopyTo(Array array, int index) { }

	[Address(RVA = "0x1042D4C", Offset = "0x1042D4C", Length = "0x8")]
	[Token(Token = "0x6002B05")]
	private override bool System.Collections.ICollection.get_IsSynchronized() { }

	[Address(RVA = "0x1042D54", Offset = "0x1042D54", Length = "0x100")]
	[Token(Token = "0x6002B06")]
	private override object System.Collections.ICollection.get_SyncRoot() { }

	[Address(RVA = "0x10419E4", Offset = "0x10419E4", Length = "0x48")]
	[Token(Token = "0x6002AFA")]
	private override void System.Collections.IDictionary.Add(object key, object value) { }

	[Address(RVA = "0x1041A2C", Offset = "0x1041A2C", Length = "0x48")]
	[Token(Token = "0x6002AFB")]
	private override void System.Collections.IDictionary.Clear() { }

	[Address(RVA = "0x1041A74", Offset = "0x1041A74", Length = "0x11C")]
	[Token(Token = "0x6002AFC")]
	private override bool System.Collections.IDictionary.Contains(object key) { }

	[Address(RVA = "0x1041C9C", Offset = "0x1041C9C", Length = "0x8")]
	[Token(Token = "0x6002AFE")]
	private override bool System.Collections.IDictionary.get_IsReadOnly() { }

	[Address(RVA = "0x1041D0C", Offset = "0x1041D0C", Length = "0x14C")]
	[Token(Token = "0x6002B02")]
	private override object System.Collections.IDictionary.get_Item(object key) { }

	[Address(RVA = "0x1041CA4", Offset = "0x1041CA4", Length = "0x10")]
	[Token(Token = "0x6002AFF")]
	private override ICollection System.Collections.IDictionary.get_Keys() { }

	[Address(RVA = "0x1041CFC", Offset = "0x1041CFC", Length = "0x10")]
	[Token(Token = "0x6002B01")]
	private override ICollection System.Collections.IDictionary.get_Values() { }

	[Address(RVA = "0x1041B90", Offset = "0x1041B90", Length = "0x10C")]
	[Token(Token = "0x6002AFD")]
	private override IDictionaryEnumerator System.Collections.IDictionary.GetEnumerator() { }

	[Address(RVA = "0x1041CB4", Offset = "0x1041CB4", Length = "0x48")]
	[Token(Token = "0x6002B00")]
	private override void System.Collections.IDictionary.Remove(object key) { }

	[Address(RVA = "0x1041E58", Offset = "0x1041E58", Length = "0x48")]
	[Token(Token = "0x6002B03")]
	private override void System.Collections.IDictionary.set_Item(object key, object value) { }

	[Address(RVA = "0x10418A4", Offset = "0x10418A4", Length = "0xA0")]
	[Token(Token = "0x6002AF8")]
	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	[Address(RVA = "0x1040F88", Offset = "0x1040F88", Length = "0x164")]
	[Token(Token = "0x6002AE9")]
	public override bool TryGetValue(TKey key, out TValue value) { }

}

