namespace UnityEngine.Rendering.PostProcessing;

[Token(Token = "0x2000054")]
public sealed class ColorParameter : ParameterOverride<Color>
{

	[Address(RVA = "0x17BFC1C", Offset = "0x17BFC1C", Length = "0x48")]
	[Token(Token = "0x60000D3")]
	public ColorParameter() { }

	[Address(RVA = "0x17BFBD4", Offset = "0x17BFBD4", Length = "0x30")]
	[Token(Token = "0x60000D1")]
	public virtual void Interp(Color from, Color to, float t) { }

	[Address(RVA = "0x17BFC04", Offset = "0x17BFC04", Length = "0x18")]
	[Token(Token = "0x60000D2")]
	public static Vector4 op_Implicit(ColorParameter prop) { }

}

