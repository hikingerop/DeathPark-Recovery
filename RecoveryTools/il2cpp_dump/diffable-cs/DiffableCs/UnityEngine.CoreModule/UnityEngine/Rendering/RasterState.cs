namespace UnityEngine.Rendering;

[Token(Token = "0x2000321")]
public struct RasterState : IEquatable<RasterState>
{
	[Token(Token = "0x400097A")]
	public static readonly RasterState defaultValue; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400097B")]
	private CullMode m_CullingMode; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x400097C")]
	private int m_OffsetUnits; //Field offset: 0x4
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x400097D")]
	private float m_OffsetFactor; //Field offset: 0x8
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x400097E")]
	private byte m_DepthClip; //Field offset: 0xC
	[FieldOffset(Offset = "0xD")]
	[Token(Token = "0x400097F")]
	private byte m_Conservative; //Field offset: 0xD
	[FieldOffset(Offset = "0xE")]
	[Token(Token = "0x4000980")]
	private byte m_Padding1; //Field offset: 0xE
	[FieldOffset(Offset = "0xF")]
	[Token(Token = "0x4000981")]
	private byte m_Padding2; //Field offset: 0xF

	[Address(RVA = "0x1A647A0", Offset = "0x1A647A0", Length = "0x70")]
	[Token(Token = "0x6001197")]
	private static RasterState() { }

	[Address(RVA = "0x1A64574", Offset = "0x1A64574", Length = "0xA4")]
	[Token(Token = "0x6001193")]
	public RasterState(CullMode cullingMode = 2, int offsetUnits = 0, float offsetFactor = 0, bool depthClip = true) { }

	[Address(RVA = "0x1A64618", Offset = "0x1A64618", Length = "0x7C")]
	[Token(Token = "0x6001194")]
	public override bool Equals(RasterState other) { }

	[Address(RVA = "0x1A64694", Offset = "0x1A64694", Length = "0xAC")]
	[Token(Token = "0x6001195")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1A64740", Offset = "0x1A64740", Length = "0x60")]
	[Token(Token = "0x6001196")]
	public virtual int GetHashCode() { }

}

