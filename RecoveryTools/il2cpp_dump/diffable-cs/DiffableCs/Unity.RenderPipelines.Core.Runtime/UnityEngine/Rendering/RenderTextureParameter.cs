namespace UnityEngine.Rendering;

[DebuggerDisplay("{m_Value} ({m_OverrideState})")]
[Token(Token = "0x2000211")]
public class RenderTextureParameter : VolumeParameter<RenderTexture>
{

	[Address(RVA = "0x195AF78", Offset = "0x195AF78", Length = "0x60")]
	[Token(Token = "0x6000E73")]
	public RenderTextureParameter(RenderTexture value, bool overrideState = false) { }

	[Address(RVA = "0x195AFD8", Offset = "0x195AFD8", Length = "0x104")]
	[Token(Token = "0x6000E74")]
	public virtual int GetHashCode() { }

}

