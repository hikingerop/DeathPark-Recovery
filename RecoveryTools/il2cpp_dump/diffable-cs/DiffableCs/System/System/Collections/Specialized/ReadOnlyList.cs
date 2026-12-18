namespace System.Collections.Specialized;

[DefaultMember("Item")]
[Token(Token = "0x200018E")]
internal sealed class ReadOnlyList : IList, ICollection, IEnumerable
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40005CA")]
	private readonly IList _list; //Field offset: 0x10

	[Token(Token = "0x170001E8")]
	public override int Count
	{
		[Address(RVA = "0x1746714", Offset = "0x1746714", Length = "0xA4")]
		[Token(Token = "0x60009BF")]
		 get { } //Length: 164
	}

	[Token(Token = "0x170001EA")]
	public override bool IsFixedSize
	{
		[Address(RVA = "0x17467C0", Offset = "0x17467C0", Length = "0x8")]
		[Token(Token = "0x60009C1")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170001E9")]
	public override bool IsReadOnly
	{
		[Address(RVA = "0x17467B8", Offset = "0x17467B8", Length = "0x8")]
		[Token(Token = "0x60009C0")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170001EB")]
	public override bool IsSynchronized
	{
		[Address(RVA = "0x17467C8", Offset = "0x17467C8", Length = "0xA4")]
		[Token(Token = "0x60009C2")]
		 get { } //Length: 164
	}

	[Token(Token = "0x170001EC")]
	public override object Item
	{
		[Address(RVA = "0x174686C", Offset = "0x174686C", Length = "0xA8")]
		[Token(Token = "0x60009C3")]
		 get { } //Length: 168
		[Address(RVA = "0x1746914", Offset = "0x1746914", Length = "0x4C")]
		[Token(Token = "0x60009C4")]
		 set { } //Length: 76
	}

	[Token(Token = "0x170001ED")]
	public override object SyncRoot
	{
		[Address(RVA = "0x1746960", Offset = "0x1746960", Length = "0xA4")]
		[Token(Token = "0x60009C5")]
		 get { } //Length: 164
	}

	[Address(RVA = "0x17465D4", Offset = "0x17465D4", Length = "0x28")]
	[Token(Token = "0x60009BE")]
	internal ReadOnlyList(IList list) { }

	[Address(RVA = "0x1746A04", Offset = "0x1746A04", Length = "0x4C")]
	[Token(Token = "0x60009C6")]
	public override int Add(object value) { }

	[Address(RVA = "0x1746A50", Offset = "0x1746A50", Length = "0x4C")]
	[Token(Token = "0x60009C7")]
	public override void Clear() { }

	[Address(RVA = "0x1746A9C", Offset = "0x1746A9C", Length = "0xAC")]
	[Token(Token = "0x60009C8")]
	public override bool Contains(object value) { }

	[Address(RVA = "0x1746B48", Offset = "0x1746B48", Length = "0xB8")]
	[Token(Token = "0x60009C9")]
	public override void CopyTo(Array array, int index) { }

	[Address(RVA = "0x1746714", Offset = "0x1746714", Length = "0xA4")]
	[Token(Token = "0x60009BF")]
	public override int get_Count() { }

	[Address(RVA = "0x17467C0", Offset = "0x17467C0", Length = "0x8")]
	[Token(Token = "0x60009C1")]
	public override bool get_IsFixedSize() { }

	[Address(RVA = "0x17467B8", Offset = "0x17467B8", Length = "0x8")]
	[Token(Token = "0x60009C0")]
	public override bool get_IsReadOnly() { }

	[Address(RVA = "0x17467C8", Offset = "0x17467C8", Length = "0xA4")]
	[Token(Token = "0x60009C2")]
	public override bool get_IsSynchronized() { }

	[Address(RVA = "0x174686C", Offset = "0x174686C", Length = "0xA8")]
	[Token(Token = "0x60009C3")]
	public override object get_Item(int index) { }

	[Address(RVA = "0x1746960", Offset = "0x1746960", Length = "0xA4")]
	[Token(Token = "0x60009C5")]
	public override object get_SyncRoot() { }

	[Address(RVA = "0x1746C00", Offset = "0x1746C00", Length = "0xA0")]
	[Token(Token = "0x60009CA")]
	public override IEnumerator GetEnumerator() { }

	[Address(RVA = "0x1746CA0", Offset = "0x1746CA0", Length = "0xAC")]
	[Token(Token = "0x60009CB")]
	public override int IndexOf(object value) { }

	[Address(RVA = "0x1746D4C", Offset = "0x1746D4C", Length = "0x4C")]
	[Token(Token = "0x60009CC")]
	public override void Insert(int index, object value) { }

	[Address(RVA = "0x1746D98", Offset = "0x1746D98", Length = "0x4C")]
	[Token(Token = "0x60009CD")]
	public override void Remove(object value) { }

	[Address(RVA = "0x1746DE4", Offset = "0x1746DE4", Length = "0x4C")]
	[Token(Token = "0x60009CE")]
	public override void RemoveAt(int index) { }

	[Address(RVA = "0x1746914", Offset = "0x1746914", Length = "0x4C")]
	[Token(Token = "0x60009C4")]
	public override void set_Item(int index, object value) { }

}

