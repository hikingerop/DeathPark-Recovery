namespace UnityEngine.UIElements.Layout;

[Token(Token = "0x200059C")]
internal struct LayoutDataStore : IDisposable
{
	[Token(Token = "0x200059D")]
	private struct Chunk
	{
		[FieldOffset(Offset = "0x0")]
		[NativeDisableUnsafePtrRestriction]
		[Token(Token = "0x4001411")]
		public Byte* Buffer; //Field offset: 0x0

	}

	[Token(Token = "0x200059E")]
	private struct ComponentDataStore : IDisposable
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001412")]
		public Allocator Allocator; //Field offset: 0x0
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4001413")]
		public int Size; //Field offset: 0x4
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4001414")]
		public int ComponentCountPerChunk; //Field offset: 0x8
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4001415")]
		public int ChunkCount; //Field offset: 0xC
		[FieldOffset(Offset = "0x10")]
		[NativeDisableUnsafePtrRestriction]
		[Token(Token = "0x4001416")]
		private Chunk* m_Chunks; //Field offset: 0x10

		[Address(RVA = "0x1BF2A98", Offset = "0x1BF2A98", Length = "0x18")]
		[Token(Token = "0x60027A3")]
		public ComponentDataStore(int size, Allocator allocator) { }

		[Address(RVA = "0x1BF2C0C", Offset = "0x1BF2C0C", Length = "0x80")]
		[Token(Token = "0x60027A4")]
		public override void Dispose() { }

		[Address(RVA = "0x1BF2CF0", Offset = "0x1BF2CF0", Length = "0x34")]
		[Token(Token = "0x60027A5")]
		public Byte* GetComponentDataPtr(int index) { }

		[Address(RVA = "0x1BF3008", Offset = "0x1BF3008", Length = "0x19C")]
		[Token(Token = "0x60027A6")]
		public void ResizeCapacity(int capacity) { }

	}

	[Token(Token = "0x200059F")]
	private struct Data
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001417")]
		public int Capacity; //Field offset: 0x0
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4001418")]
		public int NextFreeIndex; //Field offset: 0x4
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4001419")]
		public int ComponentCount; //Field offset: 0x8
		[FieldOffset(Offset = "0x10")]
		[NativeDisableUnsafePtrRestriction]
		[Token(Token = "0x400141A")]
		public Int32* Versions; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[NativeDisableUnsafePtrRestriction]
		[Token(Token = "0x400141B")]
		public ComponentDataStore* Components; //Field offset: 0x18

	}

	[Token(Token = "0x400140E")]
	private const int k_ChunkSize = 32768; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400140F")]
	private readonly Allocator m_Allocator; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[NativeDisableUnsafePtrRestriction]
	[Token(Token = "0x4001410")]
	private Data* m_Data; //Field offset: 0x8

	[Token(Token = "0x17000A1E")]
	public bool IsValid
	{
		[Address(RVA = "0x1BF26EC", Offset = "0x1BF26EC", Length = "0x10")]
		[Token(Token = "0x6002795")]
		 get { } //Length: 16
	}

	[Address(RVA = "0x1BEE3F8", Offset = "0x1BEE3F8", Length = "0x2C8")]
	[Token(Token = "0x6002796")]
	public LayoutDataStore(ComponentType[] components, int initialCapacity, Allocator allocator) { }

	[Address(RVA = "0x1BF2D24", Offset = "0x1BF2D24", Length = "0x190")]
	[Token(Token = "0x600279A")]
	private LayoutHandle Allocate(Byte** data, int count) { }

	[Address(RVA = "0xF2CF30", Offset = "0xF2CF30", Length = "0x48")]
	[Token(Token = "0x60027A1")]
	public LayoutHandle Allocate(in T0 component0) { }

	[Address(RVA = "0xF2CF78", Offset = "0xF2CF78", Length = "0x54")]
	[Token(Token = "0x60027A2")]
	public LayoutHandle Allocate(in T0 component0, in T1 component1, in T2 component2, in T3 component3) { }

	[Address(RVA = "0x1BEE75C", Offset = "0x1BEE75C", Length = "0x94")]
	[Token(Token = "0x6002797")]
	public override void Dispose() { }

	[Address(RVA = "0x1BF2C8C", Offset = "0x1BF2C8C", Length = "0x40")]
	[Token(Token = "0x6002798")]
	public bool Exists(in LayoutHandle handle) { }

	[Address(RVA = "0x1BEE880", Offset = "0x1BEE880", Length = "0xFC")]
	[Token(Token = "0x600279B")]
	public void Free(in LayoutHandle handle) { }

	[Address(RVA = "0x1BF26EC", Offset = "0x1BF26EC", Length = "0x10")]
	[Token(Token = "0x6002795")]
	public bool get_IsValid() { }

	[Address(RVA = "0x1BF2CCC", Offset = "0x1BF2CCC", Length = "0x24")]
	[IsReadOnly]
	[Token(Token = "0x6002799")]
	internal Void* GetComponentDataPtr(int index, int componentIndex) { }

	[Address(RVA = "0x1BF2EB4", Offset = "0x1BF2EB4", Length = "0x14")]
	[Token(Token = "0x600279D")]
	private static int GetNextFreeIndex(ComponentDataStore* ptr, int index) { }

	[Address(RVA = "0x1BF2EC8", Offset = "0x1BF2EC8", Length = "0x3C")]
	[Token(Token = "0x600279E")]
	private void IncreaseCapacity() { }

	[Address(RVA = "0x1BF2F1C", Offset = "0x1BF2F1C", Length = "0xEC")]
	[Token(Token = "0x60027A0")]
	private static Void* ResizeArray(Void* fromPtr, long fromCount, long toCount, long size, int align, Allocator allocator) { }

	[Address(RVA = "0x1BF2AB0", Offset = "0x1BF2AB0", Length = "0x15C")]
	[Token(Token = "0x600279F")]
	private void ResizeCapacity(int capacity) { }

	[Address(RVA = "0x1BF2F04", Offset = "0x1BF2F04", Length = "0x18")]
	[Token(Token = "0x600279C")]
	private static void SetNextFreeIndex(ComponentDataStore* ptr, int index, int value) { }

}

