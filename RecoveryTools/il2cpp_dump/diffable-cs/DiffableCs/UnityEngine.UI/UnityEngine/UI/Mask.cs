namespace UnityEngine.UI;

[AddComponentMenu("UI/Mask", 13)]
[DisallowMultipleComponent]
[ExecuteAlways]
[RequireComponent(typeof(RectTransform))]
[Token(Token = "0x2000055")]
public class Mask : UIBehaviour, ICanvasRaycastFilter, IMaterialModifier
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000197")]
	private RectTransform m_RectTransform; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	[Token(Token = "0x4000198")]
	private bool m_ShowMaskGraphic; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000199")]
	private Graphic m_Graphic; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400019A")]
	private Material m_MaskMaterial; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400019B")]
	private Material m_UnmaskMaterial; //Field offset: 0x40

	[Token(Token = "0x170000D7")]
	public Graphic graphic
	{
		[Address(RVA = "0x1CEAABC", Offset = "0x1CEAABC", Length = "0x60")]
		[Token(Token = "0x600033C")]
		 get { } //Length: 96
	}

	[Token(Token = "0x170000D5")]
	public RectTransform rectTransform
	{
		[Address(RVA = "0x1CEA9A4", Offset = "0x1CEA9A4", Length = "0x60")]
		[Token(Token = "0x6000339")]
		 get { } //Length: 96
	}

	[Token(Token = "0x170000D6")]
	public bool showMaskGraphic
	{
		[Address(RVA = "0x1CEAA04", Offset = "0x1CEAA04", Length = "0x8")]
		[Token(Token = "0x600033A")]
		 get { } //Length: 8
		[Address(RVA = "0x1CEAA0C", Offset = "0x1CEAA0C", Length = "0xB0")]
		[Token(Token = "0x600033B")]
		 set { } //Length: 176
	}

	[Address(RVA = "0x1CEAB1C", Offset = "0x1CEAB1C", Length = "0x10")]
	[Token(Token = "0x600033D")]
	protected Mask() { }

	[Address(RVA = "0x1CEAABC", Offset = "0x1CEAABC", Length = "0x60")]
	[Token(Token = "0x600033C")]
	public Graphic get_graphic() { }

	[Address(RVA = "0x1CEA9A4", Offset = "0x1CEA9A4", Length = "0x60")]
	[Token(Token = "0x6000339")]
	public RectTransform get_rectTransform() { }

	[Address(RVA = "0x1CEAA04", Offset = "0x1CEAA04", Length = "0x8")]
	[Token(Token = "0x600033A")]
	public bool get_showMaskGraphic() { }

	[Address(RVA = "0x1CEB218", Offset = "0x1CEB218", Length = "0x2A4")]
	[Token(Token = "0x6000343")]
	public override Material GetModifiedMaterial(Material baseMaterial) { }

	[Address(RVA = "0x1CEB16C", Offset = "0x1CEB16C", Length = "0xAC")]
	[Token(Token = "0x6000342")]
	public override bool IsRaycastLocationValid(Vector2 sp, Camera eventCamera) { }

	[Address(RVA = "0x1CEAB2C", Offset = "0x1CEAB2C", Length = "0x90")]
	[Token(Token = "0x600033E")]
	public override bool MaskEnabled() { }

	[Address(RVA = "0x1CEAFA8", Offset = "0x1CEAFA8", Length = "0x1C4")]
	[Token(Token = "0x6000341")]
	protected virtual void OnDisable() { }

	[Address(RVA = "0x1CEABC0", Offset = "0x1CEABC0", Length = "0x15C")]
	[Token(Token = "0x6000340")]
	protected virtual void OnEnable() { }

	[Address(RVA = "0x1CEABBC", Offset = "0x1CEABBC", Length = "0x4")]
	[Obsolete("Not used anymore.")]
	[Token(Token = "0x600033F")]
	public override void OnSiblingGraphicEnabledDisabled() { }

	[Address(RVA = "0x1CEAA0C", Offset = "0x1CEAA0C", Length = "0xB0")]
	[Token(Token = "0x600033B")]
	public void set_showMaskGraphic(bool value) { }

}

