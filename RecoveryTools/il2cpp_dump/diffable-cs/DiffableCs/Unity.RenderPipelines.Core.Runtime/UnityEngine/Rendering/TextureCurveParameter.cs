namespace UnityEngine.Rendering;

[Token(Token = "0x20001DD")]
public class TextureCurveParameter : VolumeParameter<TextureCurve>
{

	[Address(RVA = "0x1955034", Offset = "0x1955034", Length = "0x60")]
	[Token(Token = "0x6000DBC")]
	public TextureCurveParameter(TextureCurve value, bool overrideState = false) { }

	[Address(RVA = "0x1955094", Offset = "0x1955094", Length = "0x14")]
	[Token(Token = "0x6000DBD")]
	public virtual void Release() { }

}

