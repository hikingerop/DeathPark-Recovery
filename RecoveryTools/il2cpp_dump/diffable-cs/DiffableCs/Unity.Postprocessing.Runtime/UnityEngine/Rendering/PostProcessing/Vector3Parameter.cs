namespace UnityEngine.Rendering.PostProcessing;

[Token(Token = "0x2000056")]
public sealed class Vector3Parameter : ParameterOverride<Vector3>
{

	[Address(RVA = "0x17BFD60", Offset = "0x17BFD60", Length = "0x48")]
	[Token(Token = "0x60000DB")]
	public Vector3Parameter() { }

	[Address(RVA = "0x17BFD00", Offset = "0x17BFD00", Length = "0x30")]
	[Token(Token = "0x60000D8")]
	public virtual void Interp(Vector3 from, Vector3 to, float t) { }

	[Address(RVA = "0x17BFD30", Offset = "0x17BFD30", Length = "0x14")]
	[Token(Token = "0x60000D9")]
	public static Vector2 op_Implicit(Vector3Parameter prop) { }

	[Address(RVA = "0x17BFD44", Offset = "0x17BFD44", Length = "0x1C")]
	[Token(Token = "0x60000DA")]
	public static Vector4 op_Implicit(Vector3Parameter prop) { }

}

