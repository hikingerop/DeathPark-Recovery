namespace UnityEngine.Rendering;

[Token(Token = "0x2000335")]
public struct SortingLayerRange : IEquatable<SortingLayerRange>
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40009E2")]
	private short m_LowerBound; //Field offset: 0x0
	[FieldOffset(Offset = "0x2")]
	[Token(Token = "0x40009E3")]
	private short m_UpperBound; //Field offset: 0x2

	[Token(Token = "0x170002CA")]
	public static SortingLayerRange all
	{
		[Address(RVA = "0x1A64274", Offset = "0x1A64274", Length = "0x8")]
		[Token(Token = "0x6001229")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1A694C8", Offset = "0x1A694C8", Length = "0x24")]
	[Token(Token = "0x600122A")]
	public override bool Equals(SortingLayerRange other) { }

	[Address(RVA = "0x1A694EC", Offset = "0x1A694EC", Length = "0x84")]
	[Token(Token = "0x600122B")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1A64274", Offset = "0x1A64274", Length = "0x8")]
	[Token(Token = "0x6001229")]
	public static SortingLayerRange get_all() { }

	[Address(RVA = "0x1A69570", Offset = "0x1A69570", Length = "0x8")]
	[Token(Token = "0x600122C")]
	public virtual int GetHashCode() { }

}

