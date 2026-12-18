namespace Firebase;

[DefaultMember("Item")]
[Token(Token = "0x200000D")]
internal class StringList : IDisposable, IEnumerable, IList<String>, ICollection<String>, IEnumerable<String>
{
	[Token(Token = "0x200000E")]
	internal sealed class StringListEnumerator : IEnumerator, IEnumerator<String>, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000024")]
		private StringList collectionRef; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000025")]
		private int currentIndex; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000026")]
		private object currentObject; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000027")]
		private int currentSize; //Field offset: 0x28

		[Token(Token = "0x1700000F")]
		public override string Current
		{
			[Address(RVA = "0xED786C", Offset = "0xED786C", Length = "0xD4")]
			[Token(Token = "0x600005A")]
			 get { } //Length: 212
		}

		[Token(Token = "0x17000010")]
		private override object global::System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xED7940", Offset = "0xED7940", Length = "0x4")]
			[Token(Token = "0x600005B")]
			private get { } //Length: 4
		}

		[Address(RVA = "0xED6B98", Offset = "0xED6B98", Length = "0x48")]
		[Token(Token = "0x6000059")]
		public StringListEnumerator(StringList collection) { }

		[Address(RVA = "0xED7A28", Offset = "0xED7A28", Length = "0x10")]
		[Token(Token = "0x600005E")]
		public override void Dispose() { }

		[Address(RVA = "0xED786C", Offset = "0xED786C", Length = "0xD4")]
		[Token(Token = "0x600005A")]
		public override string get_Current() { }

		[Address(RVA = "0xED7940", Offset = "0xED7940", Length = "0x4")]
		[Token(Token = "0x600005B")]
		private override object global::System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xED7944", Offset = "0xED7944", Length = "0x64")]
		[Token(Token = "0x600005C")]
		public override bool MoveNext() { }

		[Address(RVA = "0xED79A8", Offset = "0xED79A8", Length = "0x80")]
		[Token(Token = "0x600005D")]
		public override void Reset() { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000022")]
	private HandleRef swigCPtr; //Field offset: 0x10
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000023")]
	protected bool swigCMemOwn; //Field offset: 0x20

	[Token(Token = "0x1700000E")]
	public override int Count
	{
		[Address(RVA = "0xED676C", Offset = "0xED676C", Length = "0x4")]
		[Token(Token = "0x6000049")]
		 get { } //Length: 4
	}

	[Token(Token = "0x1700000C")]
	public override bool IsReadOnly
	{
		[Address(RVA = "0xED65B0", Offset = "0xED65B0", Length = "0x8")]
		[Token(Token = "0x6000046")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700000D")]
	public override string Item
	{
		[Address(RVA = "0xED65B8", Offset = "0xED65B8", Length = "0x4")]
		[Token(Token = "0x6000047")]
		 get { } //Length: 4
		[Address(RVA = "0xED6694", Offset = "0xED6694", Length = "0x4")]
		[Token(Token = "0x6000048")]
		 set { } //Length: 4
	}

	[Address(RVA = "0xED623C", Offset = "0xED623C", Length = "0x54")]
	[Token(Token = "0x6000042")]
	internal StringList(IntPtr cPtr, bool cMemoryOwn) { }

	[Address(RVA = "0xED6D70", Offset = "0xED6D70", Length = "0xCC")]
	[Token(Token = "0x600004F")]
	public override void Add(string x) { }

	[Address(RVA = "0xED6C38", Offset = "0xED6C38", Length = "0xBC")]
	[Token(Token = "0x600004E")]
	public override void Clear() { }

	[Address(RVA = "0xED73FC", Offset = "0xED73FC", Length = "0xD8")]
	[Token(Token = "0x6000056")]
	public override bool Contains(string value) { }

	[Address(RVA = "0xED6838", Offset = "0xED6838", Length = "0x38")]
	[Token(Token = "0x600004A")]
	public override void CopyTo(String[] array, int arrayIndex) { }

	[Address(RVA = "0xED6870", Offset = "0xED6870", Length = "0x1F8")]
	[Token(Token = "0x600004B")]
	public void CopyTo(int index, String[] array, int arrayIndex, int count) { }

	[Address(RVA = "0xED6324", Offset = "0xED6324", Length = "0x70")]
	[Token(Token = "0x6000044")]
	public override void Dispose() { }

	[Address(RVA = "0xED6394", Offset = "0xED6394", Length = "0x1A0")]
	[Token(Token = "0x6000045")]
	public override void Dispose(bool disposing) { }

	[Address(RVA = "0xED6290", Offset = "0xED6290", Length = "0x94")]
	[Token(Token = "0x6000043")]
	protected virtual void Finalize() { }

	[Address(RVA = "0xED676C", Offset = "0xED676C", Length = "0x4")]
	[Token(Token = "0x6000049")]
	public override int get_Count() { }

	[Address(RVA = "0xED65B0", Offset = "0xED65B0", Length = "0x8")]
	[Token(Token = "0x6000046")]
	public override bool get_IsReadOnly() { }

	[Address(RVA = "0xED65B8", Offset = "0xED65B8", Length = "0x4")]
	[Token(Token = "0x6000047")]
	public override string get_Item(int index) { }

	[Address(RVA = "0xED65BC", Offset = "0xED65BC", Length = "0xD8")]
	[Token(Token = "0x6000052")]
	private string getitem(int index) { }

	[Address(RVA = "0xED6A68", Offset = "0xED6A68", Length = "0xD8")]
	[Token(Token = "0x6000051")]
	private string getitemcopy(int index) { }

	[Address(RVA = "0xED6B40", Offset = "0xED6B40", Length = "0x58")]
	[Token(Token = "0x600004C")]
	private override IEnumerator<String> global::System.Collections.Generic.IEnumerable<System.String>.GetEnumerator() { }

	[Address(RVA = "0xED6BE0", Offset = "0xED6BE0", Length = "0x58")]
	[Token(Token = "0x600004D")]
	private override IEnumerator global::System.Collections.IEnumerable.GetEnumerator() { }

	[Address(RVA = "0xED7578", Offset = "0xED7578", Length = "0xD8")]
	[Token(Token = "0x6000057")]
	public override int IndexOf(string value) { }

	[Address(RVA = "0xED7130", Offset = "0xED7130", Length = "0xD4")]
	[Token(Token = "0x6000054")]
	public override void Insert(int index, string x) { }

	[Address(RVA = "0xED76F0", Offset = "0xED76F0", Length = "0xD8")]
	[Token(Token = "0x6000058")]
	public override bool Remove(string value) { }

	[Address(RVA = "0xED72AC", Offset = "0xED72AC", Length = "0xCC")]
	[Token(Token = "0x6000055")]
	public override void RemoveAt(int index) { }

	[Address(RVA = "0xED6694", Offset = "0xED6694", Length = "0x4")]
	[Token(Token = "0x6000048")]
	public override void set_Item(int index, string value) { }

	[Address(RVA = "0xED6698", Offset = "0xED6698", Length = "0xD4")]
	[Token(Token = "0x6000053")]
	private void setitem(int index, string val) { }

	[Address(RVA = "0xED6770", Offset = "0xED6770", Length = "0xC8")]
	[Token(Token = "0x6000050")]
	private uint size() { }

}

