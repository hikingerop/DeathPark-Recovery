namespace UnityEngine.Rendering;

[Token(Token = "0x2000328")]
public struct RenderStateBlock : IEquatable<RenderStateBlock>
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000996")]
	private BlendState m_BlendState; //Field offset: 0x0
	[FieldOffset(Offset = "0x44")]
	[Token(Token = "0x4000997")]
	private RasterState m_RasterState; //Field offset: 0x44
	[FieldOffset(Offset = "0x54")]
	[Token(Token = "0x4000998")]
	private DepthState m_DepthState; //Field offset: 0x54
	[FieldOffset(Offset = "0x56")]
	[Token(Token = "0x4000999")]
	private StencilState m_StencilState; //Field offset: 0x56
	[FieldOffset(Offset = "0x64")]
	[Token(Token = "0x400099A")]
	private int m_StencilReference; //Field offset: 0x64
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x400099B")]
	private RenderStateMask m_Mask; //Field offset: 0x68

	[Address(RVA = "0x1A6613C", Offset = "0x1A6613C", Length = "0xFC")]
	[Token(Token = "0x60011DF")]
	public override bool Equals(RenderStateBlock other) { }

	[Address(RVA = "0x1A662E8", Offset = "0x1A662E8", Length = "0x90")]
	[Token(Token = "0x60011E0")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1A66378", Offset = "0x1A66378", Length = "0xCC")]
	[Token(Token = "0x60011E1")]
	public virtual int GetHashCode() { }

}

