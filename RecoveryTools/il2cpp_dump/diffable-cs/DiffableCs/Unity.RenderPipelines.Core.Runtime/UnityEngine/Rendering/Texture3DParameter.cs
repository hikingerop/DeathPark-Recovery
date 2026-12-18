namespace UnityEngine.Rendering;

[DebuggerDisplay("{m_Value} ({m_OverrideState})")]
[Token(Token = "0x2000210")]
public class Texture3DParameter : VolumeParameter<Texture>
{

	[Address(RVA = "0x195AE14", Offset = "0x195AE14", Length = "0x60")]
	[Token(Token = "0x6000E71")]
	public Texture3DParameter(Texture value, bool overrideState = false) { }

	[Address(RVA = "0x195AE74", Offset = "0x195AE74", Length = "0x104")]
	[Token(Token = "0x6000E72")]
	public virtual int GetHashCode() { }

}

