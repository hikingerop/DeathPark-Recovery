namespace UnityEngine.UIElements.UIR;

[Token(Token = "0x2000512")]
internal class Allocator2D
{
	[Token(Token = "0x2000515")]
	internal struct Alloc2D
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40010B4")]
		public RectInt rect; //Field offset: 0x0
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40010B5")]
		public Row row; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40010B6")]
		public Alloc alloc; //Field offset: 0x18

		[Address(RVA = "0x1BC4A90", Offset = "0x1BC4A90", Length = "0x108")]
		[Token(Token = "0x600247F")]
		public Alloc2D(Row row, Alloc alloc, int width, int height) { }

	}

	[Token(Token = "0x2000513")]
	internal class Area
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40010AC")]
		public RectInt rect; //Field offset: 0x10
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40010AD")]
		public BestFitAllocator allocator; //Field offset: 0x20

		[Address(RVA = "0x1BC4D70", Offset = "0x1BC4D70", Length = "0x80")]
		[Token(Token = "0x600247A")]
		public Area(RectInt rect) { }

	}

	[Token(Token = "0x2000514")]
	internal class Row : LinkedPoolItem<Row>
	{
		[Token(Token = "0x40010B3")]
		public static readonly LinkedPool<Row> pool; //Field offset: 0x0
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40010AE")]
		public RectInt rect; //Field offset: 0x18
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40010AF")]
		public Area area; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40010B0")]
		public BestFitAllocator allocator; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x40010B1")]
		public Alloc alloc; //Field offset: 0x38
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x40010B2")]
		public Row next; //Field offset: 0x50

		[Address(RVA = "0x1BC4EAC", Offset = "0x1BC4EAC", Length = "0x130")]
		[Token(Token = "0x600247E")]
		private static Row() { }

		[Address(RVA = "0x1BC4E40", Offset = "0x1BC4E40", Length = "0x48")]
		[Token(Token = "0x600247D")]
		public Row() { }

		[Address(RVA = "0x1BC4DF0", Offset = "0x1BC4DF0", Length = "0x50")]
		[Token(Token = "0x600247B")]
		private static Row Create() { }

		[Address(RVA = "0x1BC4E88", Offset = "0x1BC4E88", Length = "0x24")]
		[Token(Token = "0x600247C")]
		private static void Reset(Row row) { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40010A6")]
	private readonly Vector2Int m_MinSize; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40010A7")]
	private readonly Vector2Int m_MaxSize; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40010A8")]
	private readonly Vector2Int m_MaxAllocSize; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40010A9")]
	private readonly int m_RowHeightBias; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40010AA")]
	private readonly Row[] m_Rows; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40010AB")]
	private readonly List<Area> m_Areas; //Field offset: 0x38

	[Address(RVA = "0x1BC4104", Offset = "0x1BC4104", Length = "0x204")]
	[Token(Token = "0x6002474")]
	public Allocator2D(Vector2Int minSize, Vector2Int maxSize, int rowHeightBias) { }

	[Address(RVA = "0x1BC4308", Offset = "0x1BC4308", Length = "0x154")]
	[Token(Token = "0x6002477")]
	private static void BuildAreas(List<Area> areas, Vector2Int minSize, Vector2Int maxSize) { }

	[Address(RVA = "0x1BC4564", Offset = "0x1BC4564", Length = "0x88")]
	[Token(Token = "0x6002479")]
	private static Row[] BuildRowArray(int maxRowHeight, int rowHeightBias) { }

	[Address(RVA = "0x1BC445C", Offset = "0x1BC445C", Length = "0x108")]
	[Token(Token = "0x6002478")]
	private static Vector2Int ComputeMaxAllocSize(List<Area> areas, int rowHeightBias) { }

	[Address(RVA = "0x1BC4B98", Offset = "0x1BC4B98", Length = "0x1D8")]
	[Token(Token = "0x6002476")]
	public void Free(Alloc2D alloc2D) { }

	[Address(RVA = "0x1BC45EC", Offset = "0x1BC45EC", Length = "0x4A4")]
	[Token(Token = "0x6002475")]
	public bool TryAllocate(int width, int height, out Alloc2D alloc2D) { }

}

