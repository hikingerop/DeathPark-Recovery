namespace UnityEngine.Rendering;

[Token(Token = "0x200030B")]
public struct BlendState : IEquatable<BlendState>
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40008EA")]
	private RenderTargetBlendState m_BlendState0; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x40008EB")]
	private RenderTargetBlendState m_BlendState1; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40008EC")]
	private RenderTargetBlendState m_BlendState2; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40008ED")]
	private RenderTargetBlendState m_BlendState3; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40008EE")]
	private RenderTargetBlendState m_BlendState4; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40008EF")]
	private RenderTargetBlendState m_BlendState5; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40008F0")]
	private RenderTargetBlendState m_BlendState6; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40008F1")]
	private RenderTargetBlendState m_BlendState7; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40008F2")]
	private byte m_SeparateMRTBlendStates; //Field offset: 0x40
	[FieldOffset(Offset = "0x41")]
	[Token(Token = "0x40008F3")]
	private byte m_AlphaToMask; //Field offset: 0x41
	[FieldOffset(Offset = "0x42")]
	[Token(Token = "0x40008F4")]
	private short m_Padding; //Field offset: 0x42

	[Address(RVA = "0x1A61A38", Offset = "0x1A61A38", Length = "0xC0")]
	[Token(Token = "0x6001161")]
	public override bool Equals(BlendState other) { }

	[Address(RVA = "0x1A61B70", Offset = "0x1A61B70", Length = "0x90")]
	[Token(Token = "0x6001162")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1A61C00", Offset = "0x1A61C00", Length = "0xBC")]
	[Token(Token = "0x6001163")]
	public virtual int GetHashCode() { }

}

