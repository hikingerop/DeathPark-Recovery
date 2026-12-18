namespace Firebase;

[DefaultMember("Item")]
[Token(Token = "0x200000B")]
internal class StringStringMap : IDisposable, IDictionary<String, String>, ICollection<KeyValuePair`2<String, String>>, IEnumerable<KeyValuePair`2<String, String>>, IEnumerable
{
	[Token(Token = "0x200000C")]
	internal sealed class StringStringMapEnumerator : IEnumerator, IEnumerator<KeyValuePair`2<String, String>>, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400001D")]
		private StringStringMap collectionRef; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400001E")]
		private IList<String> keyCollection; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400001F")]
		private int currentIndex; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000020")]
		private object currentObject; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000021")]
		private int currentSize; //Field offset: 0x30

		[Token(Token = "0x1700000A")]
		public override KeyValuePair<String, String> Current
		{
			[Address(RVA = "0xED4C94", Offset = "0xED4C94", Length = "0x110")]
			[Token(Token = "0x600003D")]
			 get { } //Length: 272
		}

		[Token(Token = "0x1700000B")]
		private override object global::System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xED6148", Offset = "0xED6148", Length = "0x64")]
			[Token(Token = "0x600003E")]
			private get { } //Length: 100
		}

		[Address(RVA = "0xED581C", Offset = "0xED581C", Length = "0xC0")]
		[Token(Token = "0x600003C")]
		public StringStringMapEnumerator(StringStringMap collection) { }

		[Address(RVA = "0xED622C", Offset = "0xED622C", Length = "0x10")]
		[Token(Token = "0x6000041")]
		public override void Dispose() { }

		[Address(RVA = "0xED4C94", Offset = "0xED4C94", Length = "0x110")]
		[Token(Token = "0x600003D")]
		public override KeyValuePair<String, String> get_Current() { }

		[Address(RVA = "0xED6148", Offset = "0xED6148", Length = "0x64")]
		[Token(Token = "0x600003E")]
		private override object global::System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xED4DA4", Offset = "0xED4DA4", Length = "0x160")]
		[Token(Token = "0x600003F")]
		public override bool MoveNext() { }

		[Address(RVA = "0xED61AC", Offset = "0xED61AC", Length = "0x80")]
		[Token(Token = "0x6000040")]
		public override void Reset() { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400001B")]
	private HandleRef swigCPtr; //Field offset: 0x10
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400001C")]
	protected bool swigCMemOwn; //Field offset: 0x20

	[Token(Token = "0x17000006")]
	public override int Count
	{
		[Address(RVA = "0xED450C", Offset = "0xED450C", Length = "0x4")]
		[Token(Token = "0x6000026")]
		 get { } //Length: 4
	}

	[Token(Token = "0x17000007")]
	public override bool IsReadOnly
	{
		[Address(RVA = "0xED45D8", Offset = "0xED45D8", Length = "0x8")]
		[Token(Token = "0x6000027")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000005")]
	public override string Item
	{
		[Address(RVA = "0xED422C", Offset = "0xED422C", Length = "0x4")]
		[Token(Token = "0x6000023")]
		 get { } //Length: 4
		[Address(RVA = "0xED4308", Offset = "0xED4308", Length = "0x4")]
		[Token(Token = "0x6000024")]
		 set { } //Length: 4
	}

	[Token(Token = "0x17000008")]
	public override ICollection<String> Keys
	{
		[Address(RVA = "0xED45E0", Offset = "0xED45E0", Length = "0x144")]
		[Token(Token = "0x6000028")]
		 get { } //Length: 324
	}

	[Token(Token = "0x17000009")]
	public override ICollection<String> Values
	{
		[Address(RVA = "0xED4990", Offset = "0xED4990", Length = "0x2AC")]
		[Token(Token = "0x6000029")]
		 get { } //Length: 684
	}

	[Address(RVA = "0xED3E74", Offset = "0xED3E74", Length = "0x54")]
	[Token(Token = "0x600001E")]
	internal StringStringMap(IntPtr cPtr, bool cMemoryOwn) { }

	[Address(RVA = "0xED5934", Offset = "0xED5934", Length = "0xF0")]
	[Token(Token = "0x6000031")]
	public StringStringMap() { }

	[Address(RVA = "0xED505C", Offset = "0xED505C", Length = "0xD4")]
	[Token(Token = "0x6000037")]
	public override void Add(string key, string value) { }

	[Address(RVA = "0xED4F04", Offset = "0xED4F04", Length = "0x158")]
	[Token(Token = "0x600002A")]
	public override void Add(KeyValuePair<String, String> item) { }

	[Address(RVA = "0xED5B04", Offset = "0xED5B04", Length = "0xBC")]
	[Token(Token = "0x6000033")]
	public override void Clear() { }

	[Address(RVA = "0xED5228", Offset = "0xED5228", Length = "0x168")]
	[Token(Token = "0x600002C")]
	public override bool Contains(KeyValuePair<String, String> item) { }

	[Address(RVA = "0xED4434", Offset = "0xED4434", Length = "0xD8")]
	[Token(Token = "0x6000036")]
	public override bool ContainsKey(string key) { }

	[Address(RVA = "0xED5468", Offset = "0xED5468", Length = "0x35C")]
	[Token(Token = "0x600002D")]
	public override void CopyTo(KeyValuePair<String, String>[] array, int arrayIndex) { }

	[Address(RVA = "0xED4724", Offset = "0xED4724", Length = "0xC8")]
	[Token(Token = "0x6000039")]
	private IntPtr create_iterator_begin() { }

	[Address(RVA = "0xED48C4", Offset = "0xED48C4", Length = "0xCC")]
	[Token(Token = "0x600003B")]
	private void destroy_iterator(IntPtr swigiterator) { }

	[Address(RVA = "0xED4010", Offset = "0xED4010", Length = "0x1A0")]
	[Token(Token = "0x6000022")]
	public override void Dispose(bool disposing) { }

	[Address(RVA = "0xED3FA0", Offset = "0xED3FA0", Length = "0x70")]
	[Token(Token = "0x6000021")]
	public override void Dispose() { }

	[Address(RVA = "0xED3F0C", Offset = "0xED3F0C", Length = "0x94")]
	[Token(Token = "0x6000020")]
	protected virtual void Finalize() { }

	[Address(RVA = "0xED450C", Offset = "0xED450C", Length = "0x4")]
	[Token(Token = "0x6000026")]
	public override int get_Count() { }

	[Address(RVA = "0xED45D8", Offset = "0xED45D8", Length = "0x8")]
	[Token(Token = "0x6000027")]
	public override bool get_IsReadOnly() { }

	[Address(RVA = "0xED422C", Offset = "0xED422C", Length = "0x4")]
	[Token(Token = "0x6000023")]
	public override string get_Item(string key) { }

	[Address(RVA = "0xED45E0", Offset = "0xED45E0", Length = "0x144")]
	[Token(Token = "0x6000028")]
	public override ICollection<String> get_Keys() { }

	[Address(RVA = "0xED47EC", Offset = "0xED47EC", Length = "0xD8")]
	[Token(Token = "0x600003A")]
	private string get_next_key(IntPtr swigiterator) { }

	[Address(RVA = "0xED4990", Offset = "0xED4990", Length = "0x2AC")]
	[Token(Token = "0x6000029")]
	public override ICollection<String> get_Values() { }

	[Address(RVA = "0xED3EC8", Offset = "0xED3EC8", Length = "0x44")]
	[Token(Token = "0x600001F")]
	internal static HandleRef getCPtr(StringStringMap obj) { }

	[Address(RVA = "0xED4C3C", Offset = "0xED4C3C", Length = "0x58")]
	[Token(Token = "0x6000030")]
	public StringStringMapEnumerator GetEnumerator() { }

	[Address(RVA = "0xED4230", Offset = "0xED4230", Length = "0xD8")]
	[Token(Token = "0x6000034")]
	private string getitem(string key) { }

	[Address(RVA = "0xED57C4", Offset = "0xED57C4", Length = "0x58")]
	[Token(Token = "0x600002E")]
	private override IEnumerator<KeyValuePair`2<String, String>> global::System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<System.String,System.String>>.GetEnumerator() { }

	[Address(RVA = "0xED58DC", Offset = "0xED58DC", Length = "0x58")]
	[Token(Token = "0x600002F")]
	private override IEnumerator global::System.Collections.IEnumerable.GetEnumerator() { }

	[Address(RVA = "0xED5130", Offset = "0xED5130", Length = "0xF8")]
	[Token(Token = "0x600002B")]
	public override bool Remove(KeyValuePair<String, String> item) { }

	[Address(RVA = "0xED5390", Offset = "0xED5390", Length = "0xD8")]
	[Token(Token = "0x6000038")]
	public override bool Remove(string key) { }

	[Address(RVA = "0xED4308", Offset = "0xED4308", Length = "0x4")]
	[Token(Token = "0x6000024")]
	public override void set_Item(string key, string value) { }

	[Address(RVA = "0xED430C", Offset = "0xED430C", Length = "0xD4")]
	[Token(Token = "0x6000035")]
	private void setitem(string key, string x) { }

	[Address(RVA = "0xED4510", Offset = "0xED4510", Length = "0xC8")]
	[Token(Token = "0x6000032")]
	private uint size() { }

	[Address(RVA = "0xED43E0", Offset = "0xED43E0", Length = "0x54")]
	[Token(Token = "0x6000025")]
	public override bool TryGetValue(string key, out string value) { }

}

