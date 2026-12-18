namespace UnityEngine.Rendering;

[DebuggerDisplay("{m_Value} ({m_OverrideState})")]
[Token(Token = "0x200020F")]
public class Texture2DParameter : VolumeParameter<Texture>
{

	[Address(RVA = "0x195ACB0", Offset = "0x195ACB0", Length = "0x60")]
	[Token(Token = "0x6000E6F")]
	public Texture2DParameter(Texture value, bool overrideState = false) { }

	[Address(RVA = "0x195AD10", Offset = "0x195AD10", Length = "0x104")]
	[Token(Token = "0x6000E70")]
	public virtual int GetHashCode() { }

}

