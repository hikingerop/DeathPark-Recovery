namespace UnityEngine.UIElements;

[DefaultMember("Item")]
[Token(Token = "0x2000052")]
internal class ReadOnlyHierarchyViewModelList : IList, ICollection, IEnumerable
{
	[Token(Token = "0x2000053")]
	private struct Enumerator : IEnumerator
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400018B")]
		private readonly HierarchyViewModel m_HierarchyViewModel; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400018C")]
		private Enumerator m_Enumerator; //Field offset: 0x8

		[Token(Token = "0x17000057")]
		public override object Current
		{
			[Address(RVA = "0x1B401F4", Offset = "0x1B401F4", Length = "0x68")]
			[Token(Token = "0x6000293")]
			 get { } //Length: 104
		}

		[Address(RVA = "0x1B40020", Offset = "0x1B40020", Length = "0x4C")]
		[Token(Token = "0x6000292")]
		public Enumerator(HierarchyViewModel hierarchyViewModel) { }

		[Address(RVA = "0x1B401F4", Offset = "0x1B401F4", Length = "0x68")]
		[Token(Token = "0x6000293")]
		public override object get_Current() { }

		[Address(RVA = "0x1B4025C", Offset = "0x1B4025C", Length = "0x20")]
		[Token(Token = "0x6000294")]
		public override bool MoveNext() { }

		[Address(RVA = "0x1B4027C", Offset = "0x1B4027C", Length = "0x48")]
		[Token(Token = "0x6000295")]
		public override void Reset() { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400018A")]
	private readonly HierarchyViewModel m_HierarchyViewModel; //Field offset: 0x10

	[Token(Token = "0x17000053")]
	public override int Count
	{
		[Address(RVA = "0x1B3FC9C", Offset = "0x1B3FC9C", Length = "0x18")]
		[Token(Token = "0x6000283")]
		 get { } //Length: 24
	}

	[Token(Token = "0x17000051")]
	public override bool IsFixedSize
	{
		[Address(RVA = "0x1B3FC8C", Offset = "0x1B3FC8C", Length = "0x8")]
		[Token(Token = "0x6000281")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000052")]
	public override bool IsReadOnly
	{
		[Address(RVA = "0x1B3FC94", Offset = "0x1B3FC94", Length = "0x8")]
		[Token(Token = "0x6000282")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000055")]
	public override bool IsSynchronized
	{
		[Address(RVA = "0x1B4006C", Offset = "0x1B4006C", Length = "0x38")]
		[Token(Token = "0x600028B")]
		 get { } //Length: 56
	}

	[Token(Token = "0x17000054")]
	public override object Item
	{
		[Address(RVA = "0x1B3FE3C", Offset = "0x1B3FE3C", Length = "0x78")]
		[Token(Token = "0x6000287")]
		 get { } //Length: 120
		[Address(RVA = "0x1B3FEB4", Offset = "0x1B3FEB4", Length = "0x38")]
		[Token(Token = "0x6000288")]
		 set { } //Length: 56
	}

	[Token(Token = "0x17000056")]
	public override object SyncRoot
	{
		[Address(RVA = "0x1B400A4", Offset = "0x1B400A4", Length = "0x38")]
		[Token(Token = "0x600028C")]
		 get { } //Length: 56
	}

	[Address(RVA = "0x1B3FE14", Offset = "0x1B3FE14", Length = "0x28")]
	[Token(Token = "0x6000286")]
	public ReadOnlyHierarchyViewModelList(HierarchyViewModel viewModel) { }

	[Address(RVA = "0x1B400DC", Offset = "0x1B400DC", Length = "0x38")]
	[Token(Token = "0x600028D")]
	public override int Add(object value) { }

	[Address(RVA = "0x1B40114", Offset = "0x1B40114", Length = "0x38")]
	[Token(Token = "0x600028E")]
	public override void Clear() { }

	[Address(RVA = "0x1B3FCB4", Offset = "0x1B3FCB4", Length = "0x9C")]
	[Token(Token = "0x6000284")]
	public override bool Contains(object value) { }

	[Address(RVA = "0x1B3FEEC", Offset = "0x1B3FEEC", Length = "0xB8")]
	[Token(Token = "0x6000289")]
	public override void CopyTo(Array array, int index) { }

	[Address(RVA = "0x1B3FC9C", Offset = "0x1B3FC9C", Length = "0x18")]
	[Token(Token = "0x6000283")]
	public override int get_Count() { }

	[Address(RVA = "0x1B3FC8C", Offset = "0x1B3FC8C", Length = "0x8")]
	[Token(Token = "0x6000281")]
	public override bool get_IsFixedSize() { }

	[Address(RVA = "0x1B3FC94", Offset = "0x1B3FC94", Length = "0x8")]
	[Token(Token = "0x6000282")]
	public override bool get_IsReadOnly() { }

	[Address(RVA = "0x1B4006C", Offset = "0x1B4006C", Length = "0x38")]
	[Token(Token = "0x600028B")]
	public override bool get_IsSynchronized() { }

	[Address(RVA = "0x1B3FE3C", Offset = "0x1B3FE3C", Length = "0x78")]
	[Token(Token = "0x6000287")]
	public override object get_Item(int index) { }

	[Address(RVA = "0x1B400A4", Offset = "0x1B400A4", Length = "0x38")]
	[Token(Token = "0x600028C")]
	public override object get_SyncRoot() { }

	[Address(RVA = "0x1B3FFA4", Offset = "0x1B3FFA4", Length = "0x7C")]
	[Token(Token = "0x600028A")]
	public override IEnumerator GetEnumerator() { }

	[Address(RVA = "0x1B3FD50", Offset = "0x1B3FD50", Length = "0xC4")]
	[Token(Token = "0x6000285")]
	public override int IndexOf(object value) { }

	[Address(RVA = "0x1B4014C", Offset = "0x1B4014C", Length = "0x38")]
	[Token(Token = "0x600028F")]
	public override void Insert(int index, object value) { }

	[Address(RVA = "0x1B40184", Offset = "0x1B40184", Length = "0x38")]
	[Token(Token = "0x6000290")]
	public override void Remove(object value) { }

	[Address(RVA = "0x1B401BC", Offset = "0x1B401BC", Length = "0x38")]
	[Token(Token = "0x6000291")]
	public override void RemoveAt(int index) { }

	[Address(RVA = "0x1B3FEB4", Offset = "0x1B3FEB4", Length = "0x38")]
	[Token(Token = "0x6000288")]
	public override void set_Item(int index, object value) { }

}

