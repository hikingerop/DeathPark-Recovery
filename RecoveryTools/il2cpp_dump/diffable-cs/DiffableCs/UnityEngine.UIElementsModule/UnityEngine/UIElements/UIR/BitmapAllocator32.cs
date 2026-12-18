namespace UnityEngine.UIElements.UIR;

[Token(Token = "0x2000563")]
internal struct BitmapAllocator32
{
	[Token(Token = "0x2000564")]
	private struct Page
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40012EC")]
		public ushort x; //Field offset: 0x0
		[FieldOffset(Offset = "0x2")]
		[Token(Token = "0x40012ED")]
		public ushort y; //Field offset: 0x2
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x40012EE")]
		public int freeSlots; //Field offset: 0x4

	}

	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40012E7")]
	private int m_PageHeight; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x40012E8")]
	private List<Page> m_Pages; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40012E9")]
	private List<UInt32> m_AllocMap; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40012EA")]
	private int m_EntryWidth; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x40012EB")]
	private int m_EntryHeight; //Field offset: 0x1C

	[Token(Token = "0x170009B9")]
	public int entryHeight
	{
		[Address(RVA = "0x1BE45E8", Offset = "0x1BE45E8", Length = "0x8")]
		[Token(Token = "0x600264B")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170009B8")]
	public int entryWidth
	{
		[Address(RVA = "0x1BE45E0", Offset = "0x1BE45E0", Length = "0x8")]
		[Token(Token = "0x600264A")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1BE4024", Offset = "0x1BE4024", Length = "0x3F4")]
	[Token(Token = "0x6002648")]
	public BMPAlloc Allocate(BaseShaderInfoStorage storage) { }

	[Address(RVA = "0x1BE3E20", Offset = "0x1BE3E20", Length = "0x10C")]
	[Token(Token = "0x6002646")]
	public void Construct(int pageHeight, int entryWidth = 1, int entryHeight = 1) { }

	[Address(RVA = "0x1BE4418", Offset = "0x1BE4418", Length = "0x64")]
	[Token(Token = "0x600264D")]
	private static byte CountTrailingZeroes(uint val) { }

	[Address(RVA = "0x1BE3F2C", Offset = "0x1BE3F2C", Length = "0xF8")]
	[Token(Token = "0x6002647")]
	public void ForceFirstAlloc(ushort firstPageX, ushort firstPageY) { }

	[Address(RVA = "0x1BE447C", Offset = "0x1BE447C", Length = "0x164")]
	[Token(Token = "0x6002649")]
	public void Free(BMPAlloc alloc) { }

	[Address(RVA = "0x1BE45E8", Offset = "0x1BE45E8", Length = "0x8")]
	[Token(Token = "0x600264B")]
	public int get_entryHeight() { }

	[Address(RVA = "0x1BE45E0", Offset = "0x1BE45E0", Length = "0x8")]
	[Token(Token = "0x600264A")]
	public int get_entryWidth() { }

	[Address(RVA = "0x1BE45F0", Offset = "0x1BE45F0", Length = "0x88")]
	[Token(Token = "0x600264C")]
	internal void GetAllocPageAtlasLocation(int page, out ushort x, out ushort y) { }

}

