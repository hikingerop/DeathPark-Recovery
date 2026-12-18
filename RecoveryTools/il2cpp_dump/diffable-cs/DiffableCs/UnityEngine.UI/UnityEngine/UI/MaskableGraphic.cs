namespace UnityEngine.UI;

[Token(Token = "0x2000056")]
public abstract class MaskableGraphic : Graphic, IClippable, IMaskable, IMaterialModifier
{
	[Token(Token = "0x2000057")]
	internal class CullStateChangedEvent : UnityEvent<Boolean>
	{

		[Address(RVA = "0x1CEC6CC", Offset = "0x1CEC6CC", Length = "0x48")]
		[Token(Token = "0x600035B")]
		public CullStateChangedEvent() { }

	}

	[FieldOffset(Offset = "0xA1")]
	[Token(Token = "0x400019C")]
	protected bool m_ShouldRecalculateStencil; //Field offset: 0xA1
	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x400019D")]
	protected Material m_MaskMaterial; //Field offset: 0xA8
	[FieldOffset(Offset = "0xB0")]
	[Token(Token = "0x400019E")]
	private RectMask2D m_ParentMask; //Field offset: 0xB0
	[FieldOffset(Offset = "0xB8")]
	[SerializeField]
	[Token(Token = "0x400019F")]
	private bool m_Maskable; //Field offset: 0xB8
	[FieldOffset(Offset = "0xB9")]
	[Token(Token = "0x40001A0")]
	private bool m_IsMaskingGraphic; //Field offset: 0xB9
	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[FieldOffset(Offset = "0xBA")]
	[Obsolete("Not used anymore.", True)]
	[Token(Token = "0x40001A1")]
	protected bool m_IncludeForMasking; //Field offset: 0xBA
	[FieldOffset(Offset = "0xC0")]
	[SerializeField]
	[Token(Token = "0x40001A2")]
	private CullStateChangedEvent m_OnCullStateChanged; //Field offset: 0xC0
	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[FieldOffset(Offset = "0xC8")]
	[Obsolete("Not used anymore", True)]
	[Token(Token = "0x40001A3")]
	protected bool m_ShouldRecalculate; //Field offset: 0xC8
	[FieldOffset(Offset = "0xCC")]
	[Token(Token = "0x40001A4")]
	protected int m_StencilValue; //Field offset: 0xCC
	[FieldOffset(Offset = "0xD0")]
	[Token(Token = "0x40001A5")]
	private readonly Vector3[] m_Corners; //Field offset: 0xD0

	[Token(Token = "0x170000DA")]
	public bool isMaskingGraphic
	{
		[Address(RVA = "0x1CEB944", Offset = "0x1CEB944", Length = "0x8")]
		[Token(Token = "0x6000348")]
		 get { } //Length: 8
		[Address(RVA = "0x1CEAD1C", Offset = "0x1CEAD1C", Length = "0x18")]
		[Token(Token = "0x6000349")]
		 set { } //Length: 24
	}

	[Token(Token = "0x170000D9")]
	public bool maskable
	{
		[Address(RVA = "0x1CEB90C", Offset = "0x1CEB90C", Length = "0x8")]
		[Token(Token = "0x6000346")]
		 get { } //Length: 8
		[Address(RVA = "0x1CEB914", Offset = "0x1CEB914", Length = "0x30")]
		[Token(Token = "0x6000347")]
		 set { } //Length: 48
	}

	[Token(Token = "0x170000D8")]
	public CullStateChangedEvent onCullStateChanged
	{
		[Address(RVA = "0x1CEB8FC", Offset = "0x1CEB8FC", Length = "0x8")]
		[Token(Token = "0x6000344")]
		 get { } //Length: 8
		[Address(RVA = "0x1CEB904", Offset = "0x1CEB904", Length = "0x8")]
		[Token(Token = "0x6000345")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170000DB")]
	private Rect rootCanvasRect
	{
		[Address(RVA = "0x1CEBB10", Offset = "0x1CEBB10", Length = "0x1A4")]
		[Token(Token = "0x6000354")]
		private get { } //Length: 420
	}

	[Address(RVA = "0x1CEC60C", Offset = "0x1CEC60C", Length = "0xC0")]
	[Token(Token = "0x6000359")]
	protected MaskableGraphic() { }

	[Address(RVA = "0x1CEBA4C", Offset = "0x1CEBA4C", Length = "0xC4")]
	[Token(Token = "0x600034B")]
	public override void Cull(Rect clipRect, bool validRect) { }

	[Address(RVA = "0x1CEB944", Offset = "0x1CEB944", Length = "0x8")]
	[Token(Token = "0x6000348")]
	public bool get_isMaskingGraphic() { }

	[Address(RVA = "0x1CEB90C", Offset = "0x1CEB90C", Length = "0x8")]
	[Token(Token = "0x6000346")]
	public bool get_maskable() { }

	[Address(RVA = "0x1CEB8FC", Offset = "0x1CEB8FC", Length = "0x8")]
	[Token(Token = "0x6000344")]
	public CullStateChangedEvent get_onCullStateChanged() { }

	[Address(RVA = "0x1CEBB10", Offset = "0x1CEBB10", Length = "0x1A4")]
	[Token(Token = "0x6000354")]
	private Rect get_rootCanvasRect() { }

	[Address(RVA = "0x1CEB94C", Offset = "0x1CEB94C", Length = "0x100")]
	[Token(Token = "0x600034A")]
	public override Material GetModifiedMaterial(Material baseMaterial) { }

	[Address(RVA = "0x1CEC0E8", Offset = "0x1CEC0E8", Length = "0x50")]
	[Token(Token = "0x6000353")]
	protected virtual void OnCanvasHierarchyChanged() { }

	[Address(RVA = "0x1CEBFE8", Offset = "0x1CEBFE8", Length = "0xAC")]
	[Token(Token = "0x6000350")]
	protected virtual void OnDisable() { }

	[Address(RVA = "0x1CEBE44", Offset = "0x1CEBE44", Length = "0x50")]
	[Token(Token = "0x600034F")]
	protected virtual void OnEnable() { }

	[Address(RVA = "0x1CEC094", Offset = "0x1CEC094", Length = "0x50")]
	[Token(Token = "0x6000351")]
	protected virtual void OnTransformParentChanged() { }

	[Address(RVA = "0x1CEC0E4", Offset = "0x1CEC0E4", Length = "0x4")]
	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[Obsolete("Not used anymore.", True)]
	[Token(Token = "0x6000352")]
	public override void ParentMaskStateChanged() { }

	[Address(RVA = "0x1CEC5F8", Offset = "0x1CEC5F8", Length = "0x14")]
	[Token(Token = "0x6000358")]
	public virtual bool Raycast(Vector2 sp, Camera eventCamera) { }

	[Address(RVA = "0x1CEC578", Offset = "0x1CEC578", Length = "0x4")]
	[Token(Token = "0x6000356")]
	public override void RecalculateClipping() { }

	[Address(RVA = "0x1CEC57C", Offset = "0x1CEC57C", Length = "0x7C")]
	[Token(Token = "0x6000357")]
	public override void RecalculateMasking() { }

	[Address(RVA = "0x1CEAD1C", Offset = "0x1CEAD1C", Length = "0x18")]
	[Token(Token = "0x6000349")]
	public void set_isMaskingGraphic(bool value) { }

	[Address(RVA = "0x1CEB914", Offset = "0x1CEB914", Length = "0x30")]
	[Token(Token = "0x6000347")]
	public void set_maskable(bool value) { }

	[Address(RVA = "0x1CEB904", Offset = "0x1CEB904", Length = "0x8")]
	[Token(Token = "0x6000345")]
	public void set_onCullStateChanged(CullStateChangedEvent value) { }

	[Address(RVA = "0x1CEBD9C", Offset = "0x1CEBD9C", Length = "0x70")]
	[Token(Token = "0x600034D")]
	public override void SetClipRect(Rect clipRect, bool validRect) { }

	[Address(RVA = "0x1CEBE0C", Offset = "0x1CEBE0C", Length = "0x38")]
	[Token(Token = "0x600034E")]
	public override void SetClipSoftness(Vector2 clipSoftness) { }

	[Address(RVA = "0x1CEC714", Offset = "0x1CEC714", Length = "0x8")]
	[Token(Token = "0x600035A")]
	private override GameObject UnityEngine.UI.IClippable.get_gameObject() { }

	[Address(RVA = "0x1CEBE94", Offset = "0x1CEBE94", Length = "0x154")]
	[Token(Token = "0x6000355")]
	private void UpdateClipParent() { }

	[Address(RVA = "0x1CEBCB4", Offset = "0x1CEBCB4", Length = "0xE8")]
	[Token(Token = "0x600034C")]
	private void UpdateCull(bool cull) { }

}

