namespace UnityEngine.EventSystems;

[Token(Token = "0x20000C9")]
public abstract class UIBehaviour : MonoBehaviour
{

	[Address(RVA = "0x1D023C4", Offset = "0x1D023C4", Length = "0x8")]
	[Token(Token = "0x6000773")]
	protected UIBehaviour() { }

	[Address(RVA = "0x1D0F76C", Offset = "0x1D0F76C", Length = "0x4")]
	[Token(Token = "0x6000766")]
	protected override void Awake() { }

	[Address(RVA = "0x1D0F774", Offset = "0x1D0F774", Length = "0x8")]
	[Token(Token = "0x600076B")]
	public override bool IsActive() { }

	[Address(RVA = "0x1D0F78C", Offset = "0x1D0F78C", Length = "0x5C")]
	[Token(Token = "0x6000772")]
	public override bool IsDestroyed() { }

	[Address(RVA = "0x1D0F780", Offset = "0x1D0F780", Length = "0x4")]
	[Token(Token = "0x600076D")]
	protected override void OnBeforeTransformParentChanged() { }

	[Address(RVA = "0x1D0F788", Offset = "0x1D0F788", Length = "0x4")]
	[Token(Token = "0x6000770")]
	protected override void OnCanvasGroupChanged() { }

	[Address(RVA = "0x1D0E654", Offset = "0x1D0E654", Length = "0x4")]
	[Token(Token = "0x6000771")]
	protected override void OnCanvasHierarchyChanged() { }

	[Address(RVA = "0x1D0F770", Offset = "0x1D0F770", Length = "0x4")]
	[Token(Token = "0x600076A")]
	protected override void OnDestroy() { }

	[Address(RVA = "0x1D0F784", Offset = "0x1D0F784", Length = "0x4")]
	[Token(Token = "0x600076F")]
	protected override void OnDidApplyAnimationProperties() { }

	[Address(RVA = "0x1D00318", Offset = "0x1D00318", Length = "0x4")]
	[Token(Token = "0x6000769")]
	protected override void OnDisable() { }

	[Address(RVA = "0x1D00310", Offset = "0x1D00310", Length = "0x4")]
	[Token(Token = "0x6000767")]
	protected override void OnEnable() { }

	[Address(RVA = "0x1D0F77C", Offset = "0x1D0F77C", Length = "0x4")]
	[Token(Token = "0x600076C")]
	protected override void OnRectTransformDimensionsChange() { }

	[Address(RVA = "0x1D0E660", Offset = "0x1D0E660", Length = "0x4")]
	[Token(Token = "0x600076E")]
	protected override void OnTransformParentChanged() { }

	[Address(RVA = "0x1D05700", Offset = "0x1D05700", Length = "0x4")]
	[Token(Token = "0x6000768")]
	protected override void Start() { }

}

