namespace UnityEngine.Rendering;

[Token(Token = "0x2000318")]
public struct DepthState : IEquatable<DepthState>
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400094B")]
	private byte m_WriteEnabled; //Field offset: 0x0
	[FieldOffset(Offset = "0x1")]
	[Token(Token = "0x400094C")]
	private sbyte m_CompareFunction; //Field offset: 0x1

	[Address(RVA = "0x1A63700", Offset = "0x1A63700", Length = "0x28")]
	[Token(Token = "0x6001179")]
	public override bool Equals(DepthState other) { }

	[Address(RVA = "0x1A63728", Offset = "0x1A63728", Length = "0x88")]
	[Token(Token = "0x600117A")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1A637B0", Offset = "0x1A637B0", Length = "0x3C")]
	[Token(Token = "0x600117B")]
	public virtual int GetHashCode() { }

}

