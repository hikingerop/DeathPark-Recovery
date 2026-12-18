namespace Unity.Collections.LowLevel.Unsafe;

[GenerateTestsForBurstCompatibility]
[Token(Token = "0x2000052")]
public struct UnsafeStream : IDisposable
{
	[BurstCompile]
	[Token(Token = "0x2000055")]
	private struct ConstructJob : IJob
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000C4")]
		public UnsafeStream Container; //Field offset: 0x0
		[FieldOffset(Offset = "0x20")]
		[ReadOnly]
		[Token(Token = "0x40000C5")]
		public NativeArray<Int32> Length; //Field offset: 0x20

		[Address(RVA = "0x17AA244", Offset = "0x17AA244", Length = "0xC")]
		[Token(Token = "0x60000A3")]
		public override void Execute() { }

	}

	[BurstCompile]
	[Token(Token = "0x2000054")]
	private struct ConstructJobList : IJob
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000C2")]
		public UnsafeStream Container; //Field offset: 0x0
		[FieldOffset(Offset = "0x20")]
		[NativeDisableUnsafePtrRestriction]
		[ReadOnly]
		[Token(Token = "0x40000C3")]
		public UntypedUnsafeList* List; //Field offset: 0x20

		[Address(RVA = "0x17AA22C", Offset = "0x17AA22C", Length = "0x18")]
		[Token(Token = "0x60000A2")]
		public override void Execute() { }

	}

	[BurstCompile]
	[Token(Token = "0x2000053")]
	private struct DisposeJob : IJob
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000C1")]
		public UnsafeStream Container; //Field offset: 0x0

		[Address(RVA = "0x17AA228", Offset = "0x17AA228", Length = "0x4")]
		[Token(Token = "0x60000A1")]
		public override void Execute() { }

	}

	[FieldOffset(Offset = "0x0")]
	[NativeDisableUnsafePtrRestriction]
	[Token(Token = "0x40000C0")]
	internal Block m_BlockData; //Field offset: 0x0

	[Token(Token = "0x1700001B")]
	public bool IsCreated
	{
		[Address(RVA = "0x17AA178", Offset = "0x17AA178", Length = "0x10")]
		[IsReadOnly]
		[Token(Token = "0x600009E")]
		 get { } //Length: 16
	}

	[Address(RVA = "0x17A99F0", Offset = "0x17A99F0", Length = "0xDC")]
	[Token(Token = "0x600009D")]
	internal void AllocateForEach(int forEachCount) { }

	[Address(RVA = "0x17AA188", Offset = "0x17AA188", Length = "0xA0")]
	[Token(Token = "0x600009F")]
	private void Deallocate() { }

	[Address(RVA = "0x17A99DC", Offset = "0x17A99DC", Length = "0x10")]
	[Token(Token = "0x60000A0")]
	public override void Dispose() { }

	[Address(RVA = "0x17AA178", Offset = "0x17AA178", Length = "0x10")]
	[IsReadOnly]
	[Token(Token = "0x600009E")]
	public bool get_IsCreated() { }

}

