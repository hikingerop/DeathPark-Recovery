namespace UnityEngine.UI;

[AddComponentMenu("UI/Effects/Position As UV1", 82)]
[Token(Token = "0x2000087")]
public class PositionAsUV1 : BaseMeshEffect
{

	[Address(RVA = "0x1CFF1DC", Offset = "0x1CFF1DC", Length = "0x8")]
	[Token(Token = "0x600053C")]
	protected PositionAsUV1() { }

	[Address(RVA = "0x1CFF1E4", Offset = "0x1CFF1E4", Length = "0xD0")]
	[Token(Token = "0x600053D")]
	public virtual void ModifyMesh(VertexHelper vh) { }

}

