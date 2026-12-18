namespace UnityEngine.Rendering;

[DebuggerDisplay("{m_Value} ({m_OverrideState})")]
[Token(Token = "0x200020E")]
public class NoInterpTextureParameter : VolumeParameter<Texture>
{

	[Address(RVA = "0x195AB4C", Offset = "0x195AB4C", Length = "0x60")]
	[Token(Token = "0x6000E6D")]
	public NoInterpTextureParameter(Texture value, bool overrideState = false) { }

	[Address(RVA = "0x195ABAC", Offset = "0x195ABAC", Length = "0x104")]
	[Token(Token = "0x6000E6E")]
	public virtual int GetHashCode() { }

}

