namespace UnityEngine.Rendering;

[DebuggerDisplay("{m_Value} ({m_OverrideState})")]
[Token(Token = "0x2000214")]
public class NoInterpCubemapParameter : VolumeParameter<Cubemap>
{

	[Address(RVA = "0x195B3A4", Offset = "0x195B3A4", Length = "0x60")]
	[Token(Token = "0x6000E79")]
	public NoInterpCubemapParameter(Cubemap value, bool overrideState = false) { }

	[Address(RVA = "0x195B404", Offset = "0x195B404", Length = "0x104")]
	[Token(Token = "0x6000E7A")]
	public virtual int GetHashCode() { }

}

