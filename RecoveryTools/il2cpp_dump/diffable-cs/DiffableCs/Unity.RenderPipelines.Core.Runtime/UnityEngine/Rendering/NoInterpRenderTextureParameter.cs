namespace UnityEngine.Rendering;

[DebuggerDisplay("{m_Value} ({m_OverrideState})")]
[Token(Token = "0x2000212")]
public class NoInterpRenderTextureParameter : VolumeParameter<RenderTexture>
{

	[Address(RVA = "0x195B0DC", Offset = "0x195B0DC", Length = "0x60")]
	[Token(Token = "0x6000E75")]
	public NoInterpRenderTextureParameter(RenderTexture value, bool overrideState = false) { }

	[Address(RVA = "0x195B13C", Offset = "0x195B13C", Length = "0x104")]
	[Token(Token = "0x6000E76")]
	public virtual int GetHashCode() { }

}

