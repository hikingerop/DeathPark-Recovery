namespace UnityEngine.UI;

[DisallowMultipleComponent]
[ExecuteAlways]
[RequireComponent(typeof(RectTransform))]
[Token(Token = "0x200001E")]
public abstract class Graphic : UIBehaviour, ICanvasElement
{
	[Token(Token = "0x400006D")]
	protected static Material s_DefaultUI; //Field offset: 0x0
	[Token(Token = "0x400006E")]
	protected static Texture2D s_WhiteTexture; //Field offset: 0x8
	[Token(Token = "0x400007E")]
	protected static Mesh s_Mesh; //Field offset: 0x10
	[Token(Token = "0x400007F")]
	private static readonly VertexHelper s_VertexHelper; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[FormerlySerializedAs("m_Mat")]
	[SerializeField]
	[Token(Token = "0x400006F")]
	protected Material m_Material; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	[Token(Token = "0x4000070")]
	private Color m_Color; //Field offset: 0x28
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000071")]
	protected bool m_SkipLayoutUpdate; //Field offset: 0x38
	[FieldOffset(Offset = "0x39")]
	[Token(Token = "0x4000072")]
	protected bool m_SkipMaterialUpdate; //Field offset: 0x39
	[FieldOffset(Offset = "0x3A")]
	[SerializeField]
	[Token(Token = "0x4000073")]
	private bool m_RaycastTarget; //Field offset: 0x3A
	[FieldOffset(Offset = "0x3B")]
	[Token(Token = "0x4000074")]
	private bool m_RaycastTargetCache; //Field offset: 0x3B
	[FieldOffset(Offset = "0x3C")]
	[SerializeField]
	[Token(Token = "0x4000075")]
	private Vector4 m_RaycastPadding; //Field offset: 0x3C
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000076")]
	private RectTransform m_RectTransform; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000077")]
	private CanvasRenderer m_CanvasRenderer; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000078")]
	private Canvas m_Canvas; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000079")]
	private bool m_VertsDirty; //Field offset: 0x68
	[FieldOffset(Offset = "0x69")]
	[Token(Token = "0x400007A")]
	private bool m_MaterialDirty; //Field offset: 0x69
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x400007B")]
	protected UnityAction m_OnDirtyLayoutCallback; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x400007C")]
	protected UnityAction m_OnDirtyVertsCallback; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x400007D")]
	protected UnityAction m_OnDirtyMaterialCallback; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x4000080")]
	protected Mesh m_CachedMesh; //Field offset: 0x88
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x4000081")]
	protected Vector2[] m_CachedUvs; //Field offset: 0x90
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x4000082")]
	private readonly TweenRunner<ColorTween> m_ColorTweenRunner; //Field offset: 0x98
	[CompilerGenerated]
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x4000083")]
	private bool <useLegacyMeshGeneration>k__BackingField; //Field offset: 0xA0

	[Token(Token = "0x1700003C")]
	public Canvas canvas
	{
		[Address(RVA = "0x1B1612C", Offset = "0x1B1612C", Length = "0x74")]
		[Token(Token = "0x60000F7")]
		 get { } //Length: 116
	}

	[Token(Token = "0x1700003D")]
	public CanvasRenderer canvasRenderer
	{
		[Address(RVA = "0x1B17090", Offset = "0x1B17090", Length = "0x98")]
		[Token(Token = "0x60000F9")]
		 get { } //Length: 152
	}

	[Token(Token = "0x17000036")]
	public override Color color
	{
		[Address(RVA = "0x1B16004", Offset = "0x1B16004", Length = "0xC")]
		[Token(Token = "0x60000E4")]
		 get { } //Length: 12
		[Address(RVA = "0x1B16010", Offset = "0x1B16010", Length = "0x38")]
		[Token(Token = "0x60000E5")]
		 set { } //Length: 56
	}

	[Token(Token = "0x17000035")]
	public static Material defaultGraphicMaterial
	{
		[Address(RVA = "0x1B15F28", Offset = "0x1B15F28", Length = "0xDC")]
		[Token(Token = "0x60000E3")]
		 get { } //Length: 220
	}

	[Token(Token = "0x1700003E")]
	public override Material defaultMaterial
	{
		[Address(RVA = "0x1B17128", Offset = "0x1B17128", Length = "0x4C")]
		[Token(Token = "0x60000FA")]
		 get { } //Length: 76
	}

	[Token(Token = "0x1700003A")]
	public int depth
	{
		[Address(RVA = "0x1B17074", Offset = "0x1B17074", Length = "0x1C")]
		[Token(Token = "0x60000F5")]
		 get { } //Length: 28
	}

	[Token(Token = "0x17000041")]
	public override Texture mainTexture
	{
		[Address(RVA = "0x1B17464", Offset = "0x1B17464", Length = "0x58")]
		[Token(Token = "0x60000FE")]
		 get { } //Length: 88
	}

	[Token(Token = "0x1700003F")]
	public override Material material
	{
		[Address(RVA = "0x1B17174", Offset = "0x1B17174", Length = "0x88")]
		[Token(Token = "0x60000FB")]
		 get { } //Length: 136
		[Address(RVA = "0x1B171FC", Offset = "0x1B171FC", Length = "0x98")]
		[Token(Token = "0x60000FC")]
		 set { } //Length: 152
	}

	[Token(Token = "0x17000040")]
	public override Material materialForRendering
	{
		[Address(RVA = "0x1B17294", Offset = "0x1B17294", Length = "0x1D0")]
		[Token(Token = "0x60000FD")]
		 get { } //Length: 464
	}

	[Token(Token = "0x17000038")]
	public Vector4 raycastPadding
	{
		[Address(RVA = "0x1B16508", Offset = "0x1B16508", Length = "0xC")]
		[Token(Token = "0x60000E8")]
		 get { } //Length: 12
		[Address(RVA = "0x1B16514", Offset = "0x1B16514", Length = "0xC")]
		[Token(Token = "0x60000E9")]
		 set { } //Length: 12
	}

	[Token(Token = "0x17000037")]
	public override bool raycastTarget
	{
		[Address(RVA = "0x1B16048", Offset = "0x1B16048", Length = "0x8")]
		[Token(Token = "0x60000E6")]
		 get { } //Length: 8
		[Address(RVA = "0x1B16050", Offset = "0x1B16050", Length = "0xDC")]
		[Token(Token = "0x60000E7")]
		 set { } //Length: 220
	}

	[Token(Token = "0x1700003B")]
	public override RectTransform rectTransform
	{
		[Address(RVA = "0x1B167C8", Offset = "0x1B167C8", Length = "0x60")]
		[Token(Token = "0x60000F6")]
		 get { } //Length: 96
	}

	[Token(Token = "0x17000039")]
	protected bool useLegacyMeshGeneration
	{
		[Address(RVA = "0x1B16520", Offset = "0x1B16520", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000EA")]
		 get { } //Length: 8
		[Address(RVA = "0x1B16528", Offset = "0x1B16528", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000EB")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000042")]
	protected static Mesh workerMesh
	{
		[Address(RVA = "0x1B18434", Offset = "0x1B18434", Length = "0x120")]
		[Token(Token = "0x600010B")]
		 get { } //Length: 288
	}

	[Address(RVA = "0x1B195B0", Offset = "0x1B195B0", Length = "0x88")]
	[Token(Token = "0x600011F")]
	private static Graphic() { }

	[Address(RVA = "0x1B16530", Offset = "0x1B16530", Length = "0xB0")]
	[Token(Token = "0x60000EC")]
	protected Graphic() { }

	[Address(RVA = "0x1B16CFC", Offset = "0x1B16CFC", Length = "0x18C")]
	[Token(Token = "0x60000F8")]
	private void CacheCanvas() { }

	[Address(RVA = "0x1B19200", Offset = "0x1B19200", Length = "0x14")]
	[Token(Token = "0x6000117")]
	private static Color CreateColorFromAlpha(float alpha) { }

	[Address(RVA = "0x1B19214", Offset = "0x1B19214", Length = "0x9C")]
	[Token(Token = "0x6000118")]
	public override void CrossFadeAlpha(float alpha, float duration, bool ignoreTimeScale) { }

	[Address(RVA = "0x1B18F8C", Offset = "0x1B18F8C", Length = "0x274")]
	[Token(Token = "0x6000116")]
	public override void CrossFadeColor(Color targetColor, float duration, bool ignoreTimeScale, bool useAlpha, bool useRGB) { }

	[Address(RVA = "0x1B18F78", Offset = "0x1B18F78", Length = "0x14")]
	[Token(Token = "0x6000115")]
	public override void CrossFadeColor(Color targetColor, float duration, bool ignoreTimeScale, bool useAlpha) { }

	[Address(RVA = "0x1B17D30", Offset = "0x1B17D30", Length = "0x368")]
	[Token(Token = "0x600010A")]
	private void DoLegacyMeshGeneration() { }

	[Address(RVA = "0x1B18098", Offset = "0x1B18098", Length = "0x39C")]
	[Token(Token = "0x6000109")]
	private void DoMeshGeneration() { }

	[Address(RVA = "0x1B1612C", Offset = "0x1B1612C", Length = "0x74")]
	[Token(Token = "0x60000F7")]
	public Canvas get_canvas() { }

	[Address(RVA = "0x1B17090", Offset = "0x1B17090", Length = "0x98")]
	[Token(Token = "0x60000F9")]
	public CanvasRenderer get_canvasRenderer() { }

	[Address(RVA = "0x1B16004", Offset = "0x1B16004", Length = "0xC")]
	[Token(Token = "0x60000E4")]
	public override Color get_color() { }

	[Address(RVA = "0x1B15F28", Offset = "0x1B15F28", Length = "0xDC")]
	[Token(Token = "0x60000E3")]
	public static Material get_defaultGraphicMaterial() { }

	[Address(RVA = "0x1B17128", Offset = "0x1B17128", Length = "0x4C")]
	[Token(Token = "0x60000FA")]
	public override Material get_defaultMaterial() { }

	[Address(RVA = "0x1B17074", Offset = "0x1B17074", Length = "0x1C")]
	[Token(Token = "0x60000F5")]
	public int get_depth() { }

	[Address(RVA = "0x1B17464", Offset = "0x1B17464", Length = "0x58")]
	[Token(Token = "0x60000FE")]
	public override Texture get_mainTexture() { }

	[Address(RVA = "0x1B17174", Offset = "0x1B17174", Length = "0x88")]
	[Token(Token = "0x60000FB")]
	public override Material get_material() { }

	[Address(RVA = "0x1B17294", Offset = "0x1B17294", Length = "0x1D0")]
	[Token(Token = "0x60000FD")]
	public override Material get_materialForRendering() { }

	[Address(RVA = "0x1B16508", Offset = "0x1B16508", Length = "0xC")]
	[Token(Token = "0x60000E8")]
	public Vector4 get_raycastPadding() { }

	[Address(RVA = "0x1B16048", Offset = "0x1B16048", Length = "0x8")]
	[Token(Token = "0x60000E6")]
	public override bool get_raycastTarget() { }

	[Address(RVA = "0x1B167C8", Offset = "0x1B167C8", Length = "0x60")]
	[Token(Token = "0x60000F6")]
	public override RectTransform get_rectTransform() { }

	[Address(RVA = "0x1B16520", Offset = "0x1B16520", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000EA")]
	protected bool get_useLegacyMeshGeneration() { }

	[Address(RVA = "0x1B18434", Offset = "0x1B18434", Length = "0x120")]
	[Token(Token = "0x600010B")]
	protected static Mesh get_workerMesh() { }

	[Address(RVA = "0x1B1874C", Offset = "0x1B1874C", Length = "0x12C")]
	[Token(Token = "0x6000114")]
	public Rect GetPixelAdjustedRect() { }

	[Address(RVA = "0x1B17C64", Offset = "0x1B17C64", Length = "0x4")]
	[Token(Token = "0x6000106")]
	public override void GraphicUpdateComplete() { }

	[Address(RVA = "0x1B17C60", Offset = "0x1B17C60", Length = "0x4")]
	[Token(Token = "0x6000105")]
	public override void LayoutComplete() { }

	[Address(RVA = "0x1B169FC", Offset = "0x1B169FC", Length = "0xA8")]
	[Token(Token = "0x60000F3")]
	protected virtual void OnBeforeTransformParentChanged() { }

	[Address(RVA = "0x1B179B8", Offset = "0x1B179B8", Length = "0x138")]
	[Token(Token = "0x6000102")]
	protected virtual void OnCanvasHierarchyChanged() { }

	[Address(RVA = "0x1B17AF0", Offset = "0x1B17AF0", Length = "0x8C")]
	[Token(Token = "0x6000103")]
	public override void OnCullingChanged() { }

	[Address(RVA = "0x1B178B4", Offset = "0x1B178B4", Length = "0x104")]
	[Token(Token = "0x6000101")]
	protected virtual void OnDestroy() { }

	[Address(RVA = "0x1B18878", Offset = "0x1B18878", Length = "0x10")]
	[Token(Token = "0x600010F")]
	protected virtual void OnDidApplyAnimationProperties() { }

	[Address(RVA = "0x1B175EC", Offset = "0x1B175EC", Length = "0x148")]
	[Token(Token = "0x6000100")]
	protected virtual void OnDisable() { }

	[Address(RVA = "0x1B174BC", Offset = "0x1B174BC", Length = "0x130")]
	[Token(Token = "0x60000FF")]
	protected virtual void OnEnable() { }

	[Address(RVA = "0x1B18554", Offset = "0x1B18554", Length = "0x4")]
	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[Obsolete("Use OnPopulateMesh instead.", True)]
	[Token(Token = "0x600010C")]
	protected override void OnFillVBO(List<UIVertex> vbo) { }

	[Address(RVA = "0x1B185F0", Offset = "0x1B185F0", Length = "0x15C")]
	[Token(Token = "0x600010E")]
	protected override void OnPopulateMesh(VertexHelper vh) { }

	[Address(RVA = "0x1B18558", Offset = "0x1B18558", Length = "0x98")]
	[Obsolete("Use OnPopulateMesh(VertexHelper vh) instead.", False)]
	[Token(Token = "0x600010D")]
	protected override void OnPopulateMesh(Mesh m) { }

	[Address(RVA = "0x1B16950", Offset = "0x1B16950", Length = "0xAC")]
	[Token(Token = "0x60000F2")]
	protected virtual void OnRectTransformDimensionsChange() { }

	[Address(RVA = "0x1B16C48", Offset = "0x1B16C48", Length = "0xB4")]
	[Token(Token = "0x60000F4")]
	protected virtual void OnTransformParentChanged() { }

	[Address(RVA = "0x1B18E38", Offset = "0x1B18E38", Length = "0x140")]
	[Token(Token = "0x6000113")]
	public Vector2 PixelAdjustPoint(Vector2 point) { }

	[Address(RVA = "0x1B1888C", Offset = "0x1B1888C", Length = "0x8")]
	[Token(Token = "0x6000111")]
	public override bool Raycast(Vector2 sp, Camera eventCamera) { }

	[Address(RVA = "0x1B18894", Offset = "0x1B18894", Length = "0x5A4")]
	[Token(Token = "0x6000112")]
	protected bool Raycast(Vector2 sp, Camera eventCamera, bool ignoreMasks) { }

	[Address(RVA = "0x1B17B7C", Offset = "0x1B17B7C", Length = "0xE4")]
	[Token(Token = "0x6000104")]
	public override void Rebuild(CanvasUpdate update) { }

	[Address(RVA = "0x1B192B0", Offset = "0x1B192B0", Length = "0x80")]
	[Token(Token = "0x6000119")]
	public void RegisterDirtyLayoutCallback(UnityAction action) { }

	[Address(RVA = "0x1B194B0", Offset = "0x1B194B0", Length = "0x80")]
	[Token(Token = "0x600011D")]
	public void RegisterDirtyMaterialCallback(UnityAction action) { }

	[Address(RVA = "0x1B193B0", Offset = "0x1B193B0", Length = "0x80")]
	[Token(Token = "0x600011B")]
	public void RegisterDirtyVerticesCallback(UnityAction action) { }

	[Address(RVA = "0x1B16010", Offset = "0x1B16010", Length = "0x38")]
	[Token(Token = "0x60000E5")]
	public override void set_color(Color value) { }

	[Address(RVA = "0x1B171FC", Offset = "0x1B171FC", Length = "0x98")]
	[Token(Token = "0x60000FC")]
	public override void set_material(Material value) { }

	[Address(RVA = "0x1B16514", Offset = "0x1B16514", Length = "0xC")]
	[Token(Token = "0x60000E9")]
	public void set_raycastPadding(Vector4 value) { }

	[Address(RVA = "0x1B16050", Offset = "0x1B16050", Length = "0xDC")]
	[Token(Token = "0x60000E7")]
	public override void set_raycastTarget(bool value) { }

	[Address(RVA = "0x1B16528", Offset = "0x1B16528", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000EB")]
	protected void set_useLegacyMeshGeneration(bool value) { }

	[Address(RVA = "0x1B165E0", Offset = "0x1B165E0", Length = "0x70")]
	[Token(Token = "0x60000ED")]
	public override void SetAllDirty() { }

	[Address(RVA = "0x1B16728", Offset = "0x1B16728", Length = "0xA0")]
	[Token(Token = "0x60000EE")]
	public override void SetLayoutDirty() { }

	[Address(RVA = "0x1B168BC", Offset = "0x1B168BC", Length = "0x94")]
	[Token(Token = "0x60000F0")]
	public override void SetMaterialDirty() { }

	[Address(RVA = "0x1B18888", Offset = "0x1B18888", Length = "0x4")]
	[Token(Token = "0x6000110")]
	public override void SetNativeSize() { }

	[Address(RVA = "0x1B16650", Offset = "0x1B16650", Length = "0xD8")]
	[Token(Token = "0x60000F1")]
	public void SetRaycastDirty() { }

	[Address(RVA = "0x1B16828", Offset = "0x1B16828", Length = "0x94")]
	[Token(Token = "0x60000EF")]
	public override void SetVerticesDirty() { }

	[Address(RVA = "0x1B19638", Offset = "0x1B19638", Length = "0x8")]
	[Token(Token = "0x6000120")]
	private override Transform UnityEngine.UI.ICanvasElement.get_transform() { }

	[Address(RVA = "0x1B19330", Offset = "0x1B19330", Length = "0x80")]
	[Token(Token = "0x600011A")]
	public void UnregisterDirtyLayoutCallback(UnityAction action) { }

	[Address(RVA = "0x1B19530", Offset = "0x1B19530", Length = "0x80")]
	[Token(Token = "0x600011E")]
	public void UnregisterDirtyMaterialCallback(UnityAction action) { }

	[Address(RVA = "0x1B19430", Offset = "0x1B19430", Length = "0x80")]
	[Token(Token = "0x600011C")]
	public void UnregisterDirtyVerticesCallback(UnityAction action) { }

	[Address(RVA = "0x1B17D20", Offset = "0x1B17D20", Length = "0x10")]
	[Token(Token = "0x6000108")]
	protected override void UpdateGeometry() { }

	[Address(RVA = "0x1B17C68", Offset = "0x1B17C68", Length = "0xB8")]
	[Token(Token = "0x6000107")]
	protected override void UpdateMaterial() { }

}

