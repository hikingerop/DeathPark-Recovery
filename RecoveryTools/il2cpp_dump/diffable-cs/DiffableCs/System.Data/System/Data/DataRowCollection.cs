namespace System.Data;

[DefaultMember("Item")]
[Token(Token = "0x2000040")]
public sealed class DataRowCollection : InternalDataCollectionBase
{
	[Token(Token = "0x2000041")]
	private sealed class DataRowTree : RBTree<DataRow>
	{

		[Address(RVA = "0x147F750", Offset = "0x147F750", Length = "0x4C")]
		[Token(Token = "0x6000481")]
		internal DataRowTree() { }

		[Address(RVA = "0x147FE14", Offset = "0x147FE14", Length = "0x2C")]
		[Token(Token = "0x6000482")]
		protected virtual int CompareNode(DataRow record1, DataRow record2) { }

		[Address(RVA = "0x147FE40", Offset = "0x147FE40", Length = "0x2C")]
		[Token(Token = "0x6000483")]
		protected virtual int CompareSateliteTreeNode(DataRow record1, DataRow record2) { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000151")]
	private readonly DataTable _table; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000152")]
	private readonly DataRowTree _list; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000153")]
	internal int _nullInList; //Field offset: 0x20

	[Token(Token = "0x170000BD")]
	public virtual int Count
	{
		[Address(RVA = "0x147F79C", Offset = "0x147F79C", Length = "0x50")]
		[Token(Token = "0x6000474")]
		 get { } //Length: 80
	}

	[Token(Token = "0x170000BE")]
	public DataRow Item
	{
		[Address(RVA = "0x147447C", Offset = "0x147447C", Length = "0x6C")]
		[Token(Token = "0x6000475")]
		 get { } //Length: 108
	}

	[Address(RVA = "0x147F6BC", Offset = "0x147F6BC", Length = "0x94")]
	[Token(Token = "0x6000473")]
	internal DataRowCollection(DataTable table) { }

	[Address(RVA = "0x147F7EC", Offset = "0x147F7EC", Length = "0x1C")]
	[Token(Token = "0x6000476")]
	public void Add(DataRow row) { }

	[Address(RVA = "0x147FAD0", Offset = "0x147FAD0", Length = "0x60")]
	[Token(Token = "0x6000479")]
	internal DataRow AddWithColumnEvents(Object[] values) { }

	[Address(RVA = "0x147FB30", Offset = "0x147FB30", Length = "0x68")]
	[Token(Token = "0x600047A")]
	internal void ArrayAdd(DataRow row) { }

	[Address(RVA = "0x147FC10", Offset = "0x147FC10", Length = "0x50")]
	[Token(Token = "0x600047C")]
	internal void ArrayClear() { }

	[Address(RVA = "0x147FB98", Offset = "0x147FB98", Length = "0x78")]
	[Token(Token = "0x600047B")]
	internal void ArrayInsert(DataRow row, int pos) { }

	[Address(RVA = "0x147FC60", Offset = "0x147FC60", Length = "0x94")]
	[Token(Token = "0x600047D")]
	internal void ArrayRemove(DataRow row) { }

	[Address(RVA = "0x147FCF4", Offset = "0x147FCF4", Length = "0x68")]
	[Token(Token = "0x600047E")]
	public virtual void CopyTo(Array ar, int index) { }

	[Address(RVA = "0x147FD5C", Offset = "0x147FD5C", Length = "0x68")]
	[Token(Token = "0x600047F")]
	public void CopyTo(DataRow[] array, int index) { }

	[Address(RVA = "0x147F808", Offset = "0x147F808", Length = "0x230")]
	[Token(Token = "0x6000477")]
	internal void DiffInsertAt(DataRow row, int pos) { }

	[Address(RVA = "0x147F79C", Offset = "0x147F79C", Length = "0x50")]
	[Token(Token = "0x6000474")]
	public virtual int get_Count() { }

	[Address(RVA = "0x147447C", Offset = "0x147447C", Length = "0x6C")]
	[Token(Token = "0x6000475")]
	public DataRow get_Item(int index) { }

	[Address(RVA = "0x147FDC4", Offset = "0x147FDC4", Length = "0x50")]
	[Token(Token = "0x6000480")]
	public virtual IEnumerator GetEnumerator() { }

	[Address(RVA = "0x147FA38", Offset = "0x147FA38", Length = "0x98")]
	[Token(Token = "0x6000478")]
	public int IndexOf(DataRow row) { }

}

