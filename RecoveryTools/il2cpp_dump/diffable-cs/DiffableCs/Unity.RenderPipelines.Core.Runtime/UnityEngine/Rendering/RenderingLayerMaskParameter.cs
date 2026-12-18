namespace UnityEngine.Rendering;

[DebuggerDisplay("{m_Value} ({m_OverrideState})")]
[Token(Token = "0x20001F2")]
public class RenderingLayerMaskParameter : VolumeParameter<RenderingLayerMask>
{

	[Address(RVA = "0x19599AC", Offset = "0x19599AC", Length = "0x70")]
	[Token(Token = "0x6000E2A")]
	public RenderingLayerMaskParameter(RenderingLayerMask value, bool overrideState = false) { }

}

