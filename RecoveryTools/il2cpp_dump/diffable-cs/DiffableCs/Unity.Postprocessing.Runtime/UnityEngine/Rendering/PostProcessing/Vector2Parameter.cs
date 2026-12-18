namespace UnityEngine.Rendering.PostProcessing;

[Token(Token = "0x2000055")]
public sealed class Vector2Parameter : ParameterOverride<Vector2>
{

	[Address(RVA = "0x17BFCB8", Offset = "0x17BFCB8", Length = "0x48")]
	[Token(Token = "0x60000D7")]
	public Vector2Parameter() { }

	[Address(RVA = "0x17BFC64", Offset = "0x17BFC64", Length = "0x20")]
	[Token(Token = "0x60000D4")]
	public virtual void Interp(Vector2 from, Vector2 to, float t) { }

	[Address(RVA = "0x17BFC84", Offset = "0x17BFC84", Length = "0x18")]
	[Token(Token = "0x60000D5")]
	public static Vector3 op_Implicit(Vector2Parameter prop) { }

	[Address(RVA = "0x17BFC9C", Offset = "0x17BFC9C", Length = "0x1C")]
	[Token(Token = "0x60000D6")]
	public static Vector4 op_Implicit(Vector2Parameter prop) { }

}

