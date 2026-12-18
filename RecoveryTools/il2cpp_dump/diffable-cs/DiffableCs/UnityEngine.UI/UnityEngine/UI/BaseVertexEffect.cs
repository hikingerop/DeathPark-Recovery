namespace UnityEngine.UI;

[Obsolete("Use BaseMeshEffect instead", True)]
[Token(Token = "0x2000082")]
public abstract class BaseVertexEffect
{

	[Address(RVA = "0x1CFEB90", Offset = "0x1CFEB90", Length = "0x8")]
	[Token(Token = "0x600052F")]
	protected BaseVertexEffect() { }

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[Obsolete("Use BaseMeshEffect.ModifyMeshes instead", True)]
	[Token(Token = "0x600052E")]
	public abstract void ModifyVertices(List<UIVertex> vertices) { }

}

