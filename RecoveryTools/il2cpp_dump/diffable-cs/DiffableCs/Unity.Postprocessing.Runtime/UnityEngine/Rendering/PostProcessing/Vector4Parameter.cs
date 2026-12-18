namespace UnityEngine.Rendering.PostProcessing;

[Token(Token = "0x2000057")]
public sealed class Vector4Parameter : ParameterOverride<Vector4>
{

	[Address(RVA = "0x17BFE04", Offset = "0x17BFE04", Length = "0x48")]
	[Token(Token = "0x60000DF")]
	public Vector4Parameter() { }

	[Address(RVA = "0x17BFDA8", Offset = "0x17BFDA8", Length = "0x30")]
	[Token(Token = "0x60000DC")]
	public virtual void Interp(Vector4 from, Vector4 to, float t) { }

	[Address(RVA = "0x17BFDD8", Offset = "0x17BFDD8", Length = "0x14")]
	[Token(Token = "0x60000DD")]
	public static Vector2 op_Implicit(Vector4Parameter prop) { }

	[Address(RVA = "0x17BFDEC", Offset = "0x17BFDEC", Length = "0x18")]
	[Token(Token = "0x60000DE")]
	public static Vector3 op_Implicit(Vector4Parameter prop) { }

}

