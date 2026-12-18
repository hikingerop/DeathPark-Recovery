namespace UnityEngine.UIElements.UIR;

[Token(Token = "0x2000579")]
internal class GPUBufferAllocator
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4001380")]
	private BestFitAllocator m_Low; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4001381")]
	private BestFitAllocator m_High; //Field offset: 0x18

	[Token(Token = "0x170009CB")]
	public bool isEmpty
	{
		[Address(RVA = "0x1BEBD38", Offset = "0x1BEBD38", Length = "0x3C")]
		[Token(Token = "0x60026CB")]
		 get { } //Length: 60
	}

	[Address(RVA = "0x1BEBAC8", Offset = "0x1BEBAC8", Length = "0x88")]
	[Token(Token = "0x60026C8")]
	public GPUBufferAllocator(uint maxSize) { }

	[Address(RVA = "0x1BEBB50", Offset = "0x1BEBB50", Length = "0x13C")]
	[Token(Token = "0x60026C9")]
	public Alloc Allocate(uint size, bool shortLived) { }

	[Address(RVA = "0x1BEBCC4", Offset = "0x1BEBCC4", Length = "0x74")]
	[Token(Token = "0x60026CA")]
	public void Free(Alloc alloc) { }

	[Address(RVA = "0x1BEBD38", Offset = "0x1BEBD38", Length = "0x3C")]
	[Token(Token = "0x60026CB")]
	public bool get_isEmpty() { }

	[Address(RVA = "0x1BEBC8C", Offset = "0x1BEBC8C", Length = "0x38")]
	[Token(Token = "0x60026CC")]
	private bool HighLowCollide() { }

}

