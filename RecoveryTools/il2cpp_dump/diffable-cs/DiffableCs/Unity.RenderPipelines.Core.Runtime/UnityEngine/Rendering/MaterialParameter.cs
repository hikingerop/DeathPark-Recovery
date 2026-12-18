namespace UnityEngine.Rendering;

[DebuggerDisplay("{m_Value} ({m_OverrideState})")]
[Token(Token = "0x2000218")]
public class MaterialParameter : VolumeParameter<Material>
{

	[Address(RVA = "0x195B778", Offset = "0x195B778", Length = "0x60")]
	[Token(Token = "0x6000E8D")]
	public MaterialParameter(Material value, bool overrideState = false) { }

}

