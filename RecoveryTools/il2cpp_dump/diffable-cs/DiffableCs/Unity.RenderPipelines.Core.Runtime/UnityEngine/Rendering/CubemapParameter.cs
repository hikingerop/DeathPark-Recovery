namespace UnityEngine.Rendering;

[DebuggerDisplay("{m_Value} ({m_OverrideState})")]
[Token(Token = "0x2000213")]
public class CubemapParameter : VolumeParameter<Texture>
{

	[Address(RVA = "0x195B240", Offset = "0x195B240", Length = "0x60")]
	[Token(Token = "0x6000E77")]
	public CubemapParameter(Texture value, bool overrideState = false) { }

	[Address(RVA = "0x195B2A0", Offset = "0x195B2A0", Length = "0x104")]
	[Token(Token = "0x6000E78")]
	public virtual int GetHashCode() { }

}

