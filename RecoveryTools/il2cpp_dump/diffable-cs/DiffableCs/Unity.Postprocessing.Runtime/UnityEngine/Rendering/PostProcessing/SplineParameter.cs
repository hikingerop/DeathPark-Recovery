namespace UnityEngine.Rendering.PostProcessing;

[Token(Token = "0x2000058")]
public sealed class SplineParameter : ParameterOverride<Spline>
{

	[Address(RVA = "0x17C0024", Offset = "0x17C0024", Length = "0x48")]
	[Token(Token = "0x60000E3")]
	public SplineParameter() { }

	[Address(RVA = "0x17BFEEC", Offset = "0x17BFEEC", Length = "0x138")]
	[Token(Token = "0x60000E2")]
	public virtual void Interp(Spline from, Spline to, float t) { }

	[Address(RVA = "0x17BFE4C", Offset = "0x17BFE4C", Length = "0x18")]
	[Token(Token = "0x60000E0")]
	protected private virtual void OnEnable() { }

	[Address(RVA = "0x17BFE64", Offset = "0x17BFE64", Length = "0x88")]
	[Token(Token = "0x60000E1")]
	internal virtual void SetValue(ParameterOverride parameter) { }

}

