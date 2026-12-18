namespace UnityEngine.Rendering;

[Token(Token = "0x2000317")]
internal struct CullingAllocationInfo
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000945")]
	public VisibleLight* visibleLightsPtr; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000946")]
	public VisibleLight* visibleOffscreenVertexLightsPtr; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000947")]
	public VisibleReflectionProbe* visibleReflectionProbesPtr; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000948")]
	public int visibleLightCount; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000949")]
	public int visibleOffscreenVertexLightCount; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400094A")]
	public int visibleReflectionProbeCount; //Field offset: 0x20

}

