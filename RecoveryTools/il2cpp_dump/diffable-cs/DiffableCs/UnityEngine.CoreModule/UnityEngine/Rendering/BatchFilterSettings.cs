namespace UnityEngine.Rendering;

[Token(Token = "0x200034D")]
public struct BatchFilterSettings
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000A93")]
	public uint renderingLayerMask; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x4000A94")]
	public int rendererPriority; //Field offset: 0x4
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000A95")]
	private ulong m_sceneCullingMask; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000A96")]
	public byte layer; //Field offset: 0x10
	[FieldOffset(Offset = "0x11")]
	[Token(Token = "0x4000A97")]
	private byte m_batchLayer; //Field offset: 0x11
	[FieldOffset(Offset = "0x12")]
	[Token(Token = "0x4000A98")]
	private byte m_motionMode; //Field offset: 0x12
	[FieldOffset(Offset = "0x13")]
	[Token(Token = "0x4000A99")]
	private byte m_shadowMode; //Field offset: 0x13
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000A9A")]
	private byte m_receiveShadows; //Field offset: 0x14
	[FieldOffset(Offset = "0x15")]
	[Token(Token = "0x4000A9B")]
	private byte m_staticShadowCaster; //Field offset: 0x15
	[FieldOffset(Offset = "0x16")]
	[Token(Token = "0x4000A9C")]
	private byte m_allDepthSorted; //Field offset: 0x16
	[FieldOffset(Offset = "0x17")]
	[Token(Token = "0x4000A9D")]
	private byte m_isSceneCullingMaskSet; //Field offset: 0x17

}

