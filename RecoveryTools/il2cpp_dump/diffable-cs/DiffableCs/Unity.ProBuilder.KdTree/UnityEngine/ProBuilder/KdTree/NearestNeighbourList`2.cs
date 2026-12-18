namespace UnityEngine.ProBuilder.KdTree;

[Token(Token = "0x200000A")]
internal class NearestNeighbourList
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400001A")]
	private PriorityQueue<TItem, TDistance> queue; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400001B")]
	private ITypeMath<TDistance> distanceMath; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400001C")]
	private int maxCapacity; //Field offset: 0x0

	[Token(Token = "0x1700000C")]
	public override int Count
	{
		[Address(RVA = "0x1021A54", Offset = "0x1021A54", Length = "0x18")]
		[Token(Token = "0x600002E")]
		 get { } //Length: 24
	}

	[Token(Token = "0x1700000D")]
	public bool IsCapacityReached
	{
		[Address(RVA = "0x1021F18", Offset = "0x1021F18", Length = "0x24")]
		[Token(Token = "0x6000032")]
		 get { } //Length: 36
	}

	[Token(Token = "0x1700000B")]
	public override int MaxCapacity
	{
		[Address(RVA = "0x1021A4C", Offset = "0x1021A4C", Length = "0x8")]
		[Token(Token = "0x600002D")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x10219D0", Offset = "0x10219D0", Length = "0x7C")]
	[Token(Token = "0x600002C")]
	public NearestNeighbourList`2(int maxCapacity, ITypeMath<TDistance> distanceMath) { }

	[Address(RVA = "0x1021A6C", Offset = "0x1021A6C", Length = "0x304")]
	[Token(Token = "0x600002F")]
	public override bool Add(TItem item, TDistance distance) { }

	[Address(RVA = "0x1021A54", Offset = "0x1021A54", Length = "0x18")]
	[Token(Token = "0x600002E")]
	public override int get_Count() { }

	[Address(RVA = "0x1021F18", Offset = "0x1021F18", Length = "0x24")]
	[Token(Token = "0x6000032")]
	public bool get_IsCapacityReached() { }

	[Address(RVA = "0x1021A4C", Offset = "0x1021A4C", Length = "0x8")]
	[Token(Token = "0x600002D")]
	public override int get_MaxCapacity() { }

	[Address(RVA = "0x1021D70", Offset = "0x1021D70", Length = "0x100")]
	[Token(Token = "0x6000030")]
	public TDistance GetFurtherestDistance() { }

	[Address(RVA = "0x1021E70", Offset = "0x1021E70", Length = "0xA8")]
	[Token(Token = "0x6000031")]
	public override TItem RemoveFurtherest() { }

}

