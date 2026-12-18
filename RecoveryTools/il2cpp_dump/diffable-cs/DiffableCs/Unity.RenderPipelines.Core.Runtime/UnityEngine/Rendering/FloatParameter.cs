namespace UnityEngine.Rendering;

[DebuggerDisplay("{m_Value} ({m_OverrideState})")]
[Token(Token = "0x20001FB")]
public class FloatParameter : VolumeParameter<Single>
{

	[Address(RVA = "0x1959DD8", Offset = "0x1959DD8", Length = "0x78")]
	[Token(Token = "0x6000E40")]
	public FloatParameter(float value, bool overrideState = false) { }

	[Address(RVA = "0x1959E50", Offset = "0x1959E50", Length = "0x14")]
	[Token(Token = "0x6000E41")]
	public virtual void Interp(float from, float to, float t) { }

}

