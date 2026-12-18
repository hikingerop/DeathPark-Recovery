namespace UnityEngine.UI;

[AddComponentMenu("UI/Effects/Outline", 81)]
[Token(Token = "0x2000086")]
public class Outline : Shadow
{

	[Address(RVA = "0x1CFEF94", Offset = "0x1CFEF94", Length = "0x8")]
	[Token(Token = "0x600053A")]
	protected Outline() { }

	[Address(RVA = "0x1CFEF9C", Offset = "0x1CFEF9C", Length = "0x240")]
	[Token(Token = "0x600053B")]
	public virtual void ModifyMesh(VertexHelper vh) { }

}

