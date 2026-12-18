namespace System.Threading.Tasks;

[Token(Token = "0x2000248")]
internal class StackGuard
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000A77")]
	private int m_inliningDepth; //Field offset: 0x10

	[Address(RVA = "0x130B0A8", Offset = "0x130B0A8", Length = "0x8")]
	[Token(Token = "0x600140D")]
	public StackGuard() { }

	[Address(RVA = "0x13118FC", Offset = "0x13118FC", Length = "0x14")]
	[Token(Token = "0x600140C")]
	internal void EndInliningScope() { }

	[Address(RVA = "0x13118BC", Offset = "0x13118BC", Length = "0x40")]
	[Token(Token = "0x600140B")]
	internal bool TryBeginInliningScope() { }

}

