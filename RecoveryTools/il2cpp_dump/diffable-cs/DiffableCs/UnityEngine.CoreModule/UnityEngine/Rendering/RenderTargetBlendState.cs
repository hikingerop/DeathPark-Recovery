namespace UnityEngine.Rendering;

[Token(Token = "0x200032A")]
public struct RenderTargetBlendState : IEquatable<RenderTargetBlendState>
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40009A3")]
	private byte m_WriteMask; //Field offset: 0x0
	[FieldOffset(Offset = "0x1")]
	[Token(Token = "0x40009A4")]
	private byte m_SourceColorBlendMode; //Field offset: 0x1
	[FieldOffset(Offset = "0x2")]
	[Token(Token = "0x40009A5")]
	private byte m_DestinationColorBlendMode; //Field offset: 0x2
	[FieldOffset(Offset = "0x3")]
	[Token(Token = "0x40009A6")]
	private byte m_SourceAlphaBlendMode; //Field offset: 0x3
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x40009A7")]
	private byte m_DestinationAlphaBlendMode; //Field offset: 0x4
	[FieldOffset(Offset = "0x5")]
	[Token(Token = "0x40009A8")]
	private byte m_ColorBlendOperation; //Field offset: 0x5
	[FieldOffset(Offset = "0x6")]
	[Token(Token = "0x40009A9")]
	private byte m_AlphaBlendOperation; //Field offset: 0x6
	[FieldOffset(Offset = "0x7")]
	[Token(Token = "0x40009AA")]
	private byte m_Padding; //Field offset: 0x7

	[Address(RVA = "0x1A61AF8", Offset = "0x1A61AF8", Length = "0x78")]
	[Token(Token = "0x60011E2")]
	public override bool Equals(RenderTargetBlendState other) { }

	[Address(RVA = "0x1A66534", Offset = "0x1A66534", Length = "0x7C")]
	[Token(Token = "0x60011E3")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1A61CBC", Offset = "0x1A61CBC", Length = "0xA0")]
	[Token(Token = "0x60011E4")]
	public virtual int GetHashCode() { }

}

