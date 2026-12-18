namespace UnityEngine.Rendering.PostProcessing;

[Token(Token = "0x2000051")]
public sealed class FloatParameter : ParameterOverride<Single>
{

	[Address(RVA = "0x17BFAC8", Offset = "0x17BFAC8", Length = "0x48")]
	[Token(Token = "0x60000CD")]
	public FloatParameter() { }

	[Address(RVA = "0x17BFAB4", Offset = "0x17BFAB4", Length = "0x14")]
	[Token(Token = "0x60000CC")]
	public virtual void Interp(float from, float to, float t) { }

}

