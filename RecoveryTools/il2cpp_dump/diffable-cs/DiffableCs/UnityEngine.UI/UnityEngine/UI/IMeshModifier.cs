namespace UnityEngine.UI;

[Token(Token = "0x2000085")]
public interface IMeshModifier
{

	[Obsolete("use IMeshModifier.ModifyMesh (VertexHelper verts) instead", False)]
	[Token(Token = "0x6000538")]
	public void ModifyMesh(Mesh mesh) { }

	[Token(Token = "0x6000539")]
	public void ModifyMesh(VertexHelper verts) { }

}

