namespace UnityEngine.ProBuilder.KdTree;

[Token(Token = "0x200000C")]
internal class PriorityQueue
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400001F")]
	private ITypeMath<TPriority> priorityMath; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000020")]
	private ItemPriority<TItem, TPriority>[] queue; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000021")]
	private int capacity; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000022")]
	private int count; //Field offset: 0x0

	[Token(Token = "0x1700000E")]
	public override int Count
	{
		[Address(RVA = "0x1033400", Offset = "0x1033400", Length = "0x8")]
		[Token(Token = "0x6000034")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x103335C", Offset = "0x103335C", Length = "0xA4")]
	[Token(Token = "0x6000033")]
	public PriorityQueue`2(int capacity, ITypeMath<TPriority> priorityMath) { }

	[Address(RVA = "0x10336CC", Offset = "0x10336CC", Length = "0x234")]
	[Token(Token = "0x6000037")]
	public override TItem Dequeue() { }

	[Address(RVA = "0x1033478", Offset = "0x1033478", Length = "0x254")]
	[Token(Token = "0x6000036")]
	public override void Enqueue(TItem item, TPriority priority) { }

	[Address(RVA = "0x1033408", Offset = "0x1033408", Length = "0x70")]
	[Token(Token = "0x6000035")]
	private void ExpandCapacity() { }

	[Address(RVA = "0x1033400", Offset = "0x1033400", Length = "0x8")]
	[Token(Token = "0x6000034")]
	public override int get_Count() { }

	[Address(RVA = "0x1033DB0", Offset = "0x1033DB0", Length = "0xA8")]
	[Token(Token = "0x6000039")]
	public TPriority GetHighestPriority() { }

	[Address(RVA = "0x1033900", Offset = "0x1033900", Length = "0x4B0")]
	[Token(Token = "0x6000038")]
	private void ReorderItem(int index, int direction) { }

}

