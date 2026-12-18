namespace UnityEngine.Rendering;

[DebuggerDisplay("{m_Value} ({m_OverrideState})")]
[Token(Token = "0x20001F1")]
public class LayerMaskParameter : VolumeParameter<LayerMask>
{

	[Address(RVA = "0x195993C", Offset = "0x195993C", Length = "0x70")]
	[Token(Token = "0x6000E29")]
	public LayerMaskParameter(LayerMask value, bool overrideState = false) { }

}

