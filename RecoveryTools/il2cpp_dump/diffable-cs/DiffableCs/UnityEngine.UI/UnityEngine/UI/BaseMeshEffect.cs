namespace UnityEngine.UI;

[ExecuteAlways]
[Token(Token = "0x2000083")]
public abstract class BaseMeshEffect : UIBehaviour, IMeshModifier
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400026F")]
	private Graphic m_Graphic; //Field offset: 0x20

	[Token(Token = "0x17000154")]
	protected Graphic graphic
	{
		[Address(RVA = "0x1CFEB98", Offset = "0x1CFEB98", Length = "0xA4")]
		[Token(Token = "0x6000530")]
		 get { } //Length: 164
	}

	[Address(RVA = "0x1CFEF8C", Offset = "0x1CFEF8C", Length = "0x8")]
	[Token(Token = "0x6000536")]
	protected BaseMeshEffect() { }

	[Address(RVA = "0x1CFEB98", Offset = "0x1CFEB98", Length = "0xA4")]
	[Token(Token = "0x6000530")]
	protected Graphic get_graphic() { }

	[Address(RVA = "0x1CFEE1C", Offset = "0x1CFEE1C", Length = "0x170")]
	[Token(Token = "0x6000534")]
	public override void ModifyMesh(Mesh mesh) { }

	[Token(Token = "0x6000535")]
	public abstract void ModifyMesh(VertexHelper vh) { }

	[Address(RVA = "0x1CFED80", Offset = "0x1CFED80", Length = "0x9C")]
	[Token(Token = "0x6000533")]
	protected virtual void OnDidApplyAnimationProperties() { }

	[Address(RVA = "0x1CFECE4", Offset = "0x1CFECE4", Length = "0x9C")]
	[Token(Token = "0x6000532")]
	protected virtual void OnDisable() { }

	[Address(RVA = "0x1CFEC3C", Offset = "0x1CFEC3C", Length = "0xA8")]
	[Token(Token = "0x6000531")]
	protected virtual void OnEnable() { }

}

