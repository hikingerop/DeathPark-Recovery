namespace UnityEngine.Rendering;

[Token(Token = "0x2000331")]
[UsedByNativeCode]
public struct ShadowDrawingSettings : IEquatable<ShadowDrawingSettings>
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40009C7")]
	private CullingResults m_CullingResults; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40009C8")]
	private int m_LightIndex; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x40009C9")]
	private int m_SplitIndex; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40009CA")]
	private int m_UseRenderingLayerMaskTest; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x40009CB")]
	private uint m_BatchLayerMask; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40009CC")]
	private ShadowSplitData m_SplitData; //Field offset: 0x20
	[FieldOffset(Offset = "0x11C")]
	[Token(Token = "0x40009CD")]
	private ShadowObjectsFilter m_ObjectsFilter; //Field offset: 0x11C
	[FieldOffset(Offset = "0x120")]
	[Token(Token = "0x40009CE")]
	private BatchCullingProjectionType m_ProjectionType; //Field offset: 0x120

	[Address(RVA = "0x1A68D54", Offset = "0x1A68D54", Length = "0x164")]
	[Token(Token = "0x6001220")]
	public override bool Equals(ShadowDrawingSettings other) { }

	[Address(RVA = "0x1A6902C", Offset = "0x1A6902C", Length = "0xB8")]
	[Token(Token = "0x6001221")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1A690E4", Offset = "0x1A690E4", Length = "0xD0")]
	[Token(Token = "0x6001222")]
	public virtual int GetHashCode() { }

}

