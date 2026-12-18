namespace UnityEngine.Rendering;

[Token(Token = "0x200019A")]
internal class AtlasAllocator
{
	[CompilerGenerated]
	[Token(Token = "0x200019C")]
	private sealed class <>c
	{
		[Token(Token = "0x40007F1")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x40007F2")]
		public static UnityAction<AtlasNode> <>9__6_0; //Field offset: 0x8
		[Token(Token = "0x40007F3")]
		public static UnityAction<AtlasNode> <>9__6_1; //Field offset: 0x10

		[Address(RVA = "0x193E820", Offset = "0x193E820", Length = "0x5C")]
		[Token(Token = "0x6000BAE")]
		private static <>c() { }

		[Address(RVA = "0x193E87C", Offset = "0x193E87C", Length = "0x8")]
		[Token(Token = "0x6000BAF")]
		public <>c() { }

		[Address(RVA = "0x193E884", Offset = "0x193E884", Length = "0x4")]
		[Token(Token = "0x6000BB0")]
		internal void <.ctor>b__6_0(AtlasNode _) { }

		[Address(RVA = "0x193E888", Offset = "0x193E888", Length = "0x4")]
		[Token(Token = "0x6000BB1")]
		internal void <.ctor>b__6_1(AtlasNode _) { }

	}

	[Token(Token = "0x200019B")]
	private class AtlasNode
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40007EE")]
		public AtlasNode m_RightChild; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40007EF")]
		public AtlasNode m_BottomChild; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40007F0")]
		public Vector4 m_Rect; //Field offset: 0x20

		[Address(RVA = "0x193E478", Offset = "0x193E478", Length = "0xC")]
		[Token(Token = "0x6000BAD")]
		public AtlasNode() { }

		[Address(RVA = "0x193E508", Offset = "0x193E508", Length = "0x204")]
		[Token(Token = "0x6000BAB")]
		public AtlasNode Allocate(ref ObjectPool<AtlasNode>& pool, int width, int height, bool powerOfTwoPadding) { }

		[Address(RVA = "0x193E748", Offset = "0x193E748", Length = "0xD8")]
		[Token(Token = "0x6000BAC")]
		public void Release(ref ObjectPool<AtlasNode>& pool) { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40007E9")]
	private AtlasNode m_Root; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40007EA")]
	private int m_Width; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x40007EB")]
	private int m_Height; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40007EC")]
	private bool powerOfTwoPadding; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40007ED")]
	private ObjectPool<AtlasNode> m_NodePool; //Field offset: 0x28

	[Address(RVA = "0x193E27C", Offset = "0x193E27C", Length = "0x1FC")]
	[Token(Token = "0x6000BA8")]
	public AtlasAllocator(int width, int height, bool potPadding) { }

	[Address(RVA = "0x193E484", Offset = "0x193E484", Length = "0x84")]
	[Token(Token = "0x6000BA9")]
	public bool Allocate(ref Vector4 result, int width, int height) { }

	[Address(RVA = "0x193E70C", Offset = "0x193E70C", Length = "0x3C")]
	[Token(Token = "0x6000BAA")]
	public void Reset() { }

}

