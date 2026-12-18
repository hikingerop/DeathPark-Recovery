namespace UnityEngine.UIElements.UIR;

[Token(Token = "0x2000576")]
internal class BestFitAllocator
{
	[Token(Token = "0x2000578")]
	private class Block : LinkedPoolItem<Block>
	{
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4001379")]
		public uint start; //Field offset: 0x18
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x400137A")]
		public uint end; //Field offset: 0x1C
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400137B")]
		public Block prev; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400137C")]
		public Block next; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x400137D")]
		public Block prevAvailable; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x400137E")]
		public Block nextAvailable; //Field offset: 0x38
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x400137F")]
		public bool allocated; //Field offset: 0x40

		[Token(Token = "0x170009CA")]
		public uint size
		{
			[Address(RVA = "0x1BEB5F0", Offset = "0x1BEB5F0", Length = "0xC")]
			[Token(Token = "0x60026C6")]
			 get { } //Length: 12
		}

		[Address(RVA = "0x1BEBA7C", Offset = "0x1BEBA7C", Length = "0x48")]
		[Token(Token = "0x60026C7")]
		public Block() { }

		[Address(RVA = "0x1BEB5F0", Offset = "0x1BEB5F0", Length = "0xC")]
		[Token(Token = "0x60026C6")]
		public uint get_size() { }

	}

	[Token(Token = "0x2000577")]
	private class BlockPool : LinkedPool<Block>
	{

		[Address(RVA = "0x1BEB328", Offset = "0x1BEB328", Length = "0xEC")]
		[Token(Token = "0x60026C5")]
		public BlockPool() { }

		[Address(RVA = "0x1BEBA2C", Offset = "0x1BEBA2C", Length = "0x50")]
		[Token(Token = "0x60026C3")]
		private static Block CreateBlock() { }

		[Address(RVA = "0x1BEBAC4", Offset = "0x1BEBAC4", Length = "0x4")]
		[Token(Token = "0x60026C4")]
		private static void ResetBlock(Block block) { }

	}

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4001374")]
	private readonly uint <totalSize>k__BackingField; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4001375")]
	private Block m_FirstBlock; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4001376")]
	private Block m_FirstAvailableBlock; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4001377")]
	private BlockPool m_BlockPool; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4001378")]
	private uint m_HighWatermark; //Field offset: 0x30

	[Token(Token = "0x170009C9")]
	public uint highWatermark
	{
		[Address(RVA = "0x1BEB41C", Offset = "0x1BEB41C", Length = "0x8")]
		[Token(Token = "0x60026BD")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170009C8")]
	public uint totalSize
	{
		[Address(RVA = "0x1BEB414", Offset = "0x1BEB414", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60026BC")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1BEB284", Offset = "0x1BEB284", Length = "0xA4")]
	[Token(Token = "0x60026BB")]
	public BestFitAllocator(uint size) { }

	[Address(RVA = "0x1BEB424", Offset = "0x1BEB424", Length = "0x188")]
	[Token(Token = "0x60026BE")]
	public Alloc Allocate(uint size) { }

	[Address(RVA = "0x1BEB5AC", Offset = "0x1BEB5AC", Length = "0x44")]
	[Token(Token = "0x60026C1")]
	private Block BestFitFindAvailableBlock(uint size) { }

	[Address(RVA = "0x1BEB92C", Offset = "0x1BEB92C", Length = "0x100")]
	[Token(Token = "0x60026C0")]
	private Block CoalesceBlockWithPrevious(Block block) { }

	[Address(RVA = "0x1BEB6E4", Offset = "0x1BEB6E4", Length = "0x248")]
	[Token(Token = "0x60026BF")]
	public void Free(Alloc alloc) { }

	[Address(RVA = "0x1BEB41C", Offset = "0x1BEB41C", Length = "0x8")]
	[Token(Token = "0x60026BD")]
	public uint get_highWatermark() { }

	[Address(RVA = "0x1BEB414", Offset = "0x1BEB414", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60026BC")]
	public uint get_totalSize() { }

	[Address(RVA = "0x1BEB5FC", Offset = "0x1BEB5FC", Length = "0xE8")]
	[Token(Token = "0x60026C2")]
	private void SplitBlock(Block block, uint size) { }

}

