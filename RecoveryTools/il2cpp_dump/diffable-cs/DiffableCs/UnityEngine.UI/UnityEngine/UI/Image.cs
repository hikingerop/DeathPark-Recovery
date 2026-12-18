namespace UnityEngine.UI;

[AddComponentMenu("UI/Image", 11)]
[RequireComponent(typeof(CanvasRenderer))]
[Token(Token = "0x2000024")]
public class Image : MaskableGraphic, ISerializationCallbackReceiver, ILayoutElement, ICanvasRaycastFilter
{
	[Token(Token = "0x2000026")]
	internal enum FillMethod
	{
		Horizontal = 0,
		Vertical = 1,
		Radial90 = 2,
		Radial180 = 3,
		Radial360 = 4,
	}

	[Token(Token = "0x200002A")]
	internal enum Origin180
	{
		Bottom = 0,
		Left = 1,
		Top = 2,
		Right = 3,
	}

	[Token(Token = "0x200002B")]
	internal enum Origin360
	{
		Bottom = 0,
		Right = 1,
		Top = 2,
		Left = 3,
	}

	[Token(Token = "0x2000029")]
	internal enum Origin90
	{
		BottomLeft = 0,
		TopLeft = 1,
		TopRight = 2,
		BottomRight = 3,
	}

	[Token(Token = "0x2000027")]
	internal enum OriginHorizontal
	{
		Left = 0,
		Right = 1,
	}

	[Token(Token = "0x2000028")]
	internal enum OriginVertical
	{
		Bottom = 0,
		Top = 1,
	}

	[Token(Token = "0x2000025")]
	internal enum Type
	{
		Simple = 0,
		Sliced = 1,
		Tiled = 2,
		Filled = 3,
	}

	[Token(Token = "0x4000096")]
	protected static Material s_ETC1DefaultUI; //Field offset: 0x0
	[Token(Token = "0x40000A5")]
	private static readonly Vector2[] s_VertScratch; //Field offset: 0x8
	[Token(Token = "0x40000A6")]
	private static readonly Vector2[] s_UVScratch; //Field offset: 0x10
	[Token(Token = "0x40000A7")]
	private static readonly Vector3[] s_Xy; //Field offset: 0x18
	[Token(Token = "0x40000A8")]
	private static readonly Vector3[] s_Uv; //Field offset: 0x20
	[Token(Token = "0x40000A9")]
	private static List<Image> m_TrackedTexturelessImages; //Field offset: 0x28
	[Token(Token = "0x40000AA")]
	private static bool s_Initialized; //Field offset: 0x30
	[FieldOffset(Offset = "0xD8")]
	[FormerlySerializedAs("m_Frame")]
	[SerializeField]
	[Token(Token = "0x4000097")]
	private Sprite m_Sprite; //Field offset: 0xD8
	[FieldOffset(Offset = "0xE0")]
	[Token(Token = "0x4000098")]
	private Sprite m_OverrideSprite; //Field offset: 0xE0
	[FieldOffset(Offset = "0xE8")]
	[SerializeField]
	[Token(Token = "0x4000099")]
	private Type m_Type; //Field offset: 0xE8
	[FieldOffset(Offset = "0xEC")]
	[SerializeField]
	[Token(Token = "0x400009A")]
	private bool m_PreserveAspect; //Field offset: 0xEC
	[FieldOffset(Offset = "0xED")]
	[SerializeField]
	[Token(Token = "0x400009B")]
	private bool m_FillCenter; //Field offset: 0xED
	[FieldOffset(Offset = "0xF0")]
	[SerializeField]
	[Token(Token = "0x400009C")]
	private FillMethod m_FillMethod; //Field offset: 0xF0
	[FieldOffset(Offset = "0xF4")]
	[Range(0, 1)]
	[SerializeField]
	[Token(Token = "0x400009D")]
	private float m_FillAmount; //Field offset: 0xF4
	[FieldOffset(Offset = "0xF8")]
	[SerializeField]
	[Token(Token = "0x400009E")]
	private bool m_FillClockwise; //Field offset: 0xF8
	[FieldOffset(Offset = "0xFC")]
	[SerializeField]
	[Token(Token = "0x400009F")]
	private int m_FillOrigin; //Field offset: 0xFC
	[FieldOffset(Offset = "0x100")]
	[Token(Token = "0x40000A0")]
	private float m_AlphaHitTestMinimumThreshold; //Field offset: 0x100
	[FieldOffset(Offset = "0x104")]
	[Token(Token = "0x40000A1")]
	private bool m_Tracked; //Field offset: 0x104
	[FieldOffset(Offset = "0x105")]
	[SerializeField]
	[Token(Token = "0x40000A2")]
	private bool m_UseSpriteMesh; //Field offset: 0x105
	[FieldOffset(Offset = "0x108")]
	[SerializeField]
	[Token(Token = "0x40000A3")]
	private float m_PixelsPerUnitMultiplier; //Field offset: 0x108
	[FieldOffset(Offset = "0x10C")]
	[Token(Token = "0x40000A4")]
	private float m_CachedReferencePixelsPerUnit; //Field offset: 0x10C

	[Token(Token = "0x1700004D")]
	private Sprite activeSprite
	{
		[Address(RVA = "0x1B1B190", Offset = "0x1B1B190", Length = "0x78")]
		[Token(Token = "0x6000143")]
		private get { } //Length: 120
	}

	[Token(Token = "0x17000056")]
	public float alphaHitTestMinimumThreshold
	{
		[Address(RVA = "0x1B1B71C", Offset = "0x1B1B71C", Length = "0x8")]
		[Token(Token = "0x6000154")]
		 get { } //Length: 8
		[Address(RVA = "0x1B1B5DC", Offset = "0x1B1B5DC", Length = "0x140")]
		[Token(Token = "0x6000155")]
		 set { } //Length: 320
	}

	[Token(Token = "0x17000058")]
	public static Material defaultETC1GraphicMaterial
	{
		[Address(RVA = "0x1B1B7E8", Offset = "0x1B1B7E8", Length = "0xDC")]
		[Token(Token = "0x6000159")]
		 get { } //Length: 220
	}

	[Obsolete("eventAlphaThreshold has been deprecated. Use eventMinimumAlphaThreshold instead (UnityUpgradable) -> alphaHitTestMinimumThreshold")]
	[Token(Token = "0x17000055")]
	public float eventAlphaThreshold
	{
		[Address(RVA = "0x1B1B5C0", Offset = "0x1B1B5C0", Length = "0x10")]
		[Token(Token = "0x6000152")]
		 get { } //Length: 16
		[Address(RVA = "0x1B1B5D0", Offset = "0x1B1B5D0", Length = "0xC")]
		[Token(Token = "0x6000153")]
		 set { } //Length: 12
	}

	[Token(Token = "0x17000052")]
	public float fillAmount
	{
		[Address(RVA = "0x1B1B424", Offset = "0x1B1B424", Length = "0x8")]
		[Token(Token = "0x600014C")]
		 get { } //Length: 8
		[Address(RVA = "0x1B1B42C", Offset = "0x1B1B42C", Length = "0x90")]
		[Token(Token = "0x600014D")]
		 set { } //Length: 144
	}

	[Token(Token = "0x17000050")]
	public bool fillCenter
	{
		[Address(RVA = "0x1B1B31C", Offset = "0x1B1B31C", Length = "0x8")]
		[Token(Token = "0x6000148")]
		 get { } //Length: 8
		[Address(RVA = "0x1B1B324", Offset = "0x1B1B324", Length = "0x7C")]
		[Token(Token = "0x6000149")]
		 set { } //Length: 124
	}

	[Token(Token = "0x17000053")]
	public bool fillClockwise
	{
		[Address(RVA = "0x1B1B4BC", Offset = "0x1B1B4BC", Length = "0x8")]
		[Token(Token = "0x600014E")]
		 get { } //Length: 8
		[Address(RVA = "0x1B1B4C4", Offset = "0x1B1B4C4", Length = "0x7C")]
		[Token(Token = "0x600014F")]
		 set { } //Length: 124
	}

	[Token(Token = "0x17000051")]
	public FillMethod fillMethod
	{
		[Address(RVA = "0x1B1B3A0", Offset = "0x1B1B3A0", Length = "0x8")]
		[Token(Token = "0x600014A")]
		 get { } //Length: 8
		[Address(RVA = "0x1B1B3A8", Offset = "0x1B1B3A8", Length = "0x7C")]
		[Token(Token = "0x600014B")]
		 set { } //Length: 124
	}

	[Token(Token = "0x17000054")]
	public int fillOrigin
	{
		[Address(RVA = "0x1B1B540", Offset = "0x1B1B540", Length = "0x8")]
		[Token(Token = "0x6000150")]
		 get { } //Length: 8
		[Address(RVA = "0x1B1B548", Offset = "0x1B1B548", Length = "0x78")]
		[Token(Token = "0x6000151")]
		 set { } //Length: 120
	}

	[Token(Token = "0x17000064")]
	public override float flexibleHeight
	{
		[Address(RVA = "0x1B1F4AC", Offset = "0x1B1F4AC", Length = "0x8")]
		[Token(Token = "0x600017E")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000061")]
	public override float flexibleWidth
	{
		[Address(RVA = "0x1B1F3D4", Offset = "0x1B1F3D4", Length = "0x8")]
		[Token(Token = "0x600017B")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700005A")]
	public bool hasBorder
	{
		[Address(RVA = "0x1B1BA3C", Offset = "0x1B1BA3C", Length = "0xB8")]
		[Token(Token = "0x600015B")]
		 get { } //Length: 184
	}

	[Token(Token = "0x17000065")]
	public override int layoutPriority
	{
		[Address(RVA = "0x1B1F4B4", Offset = "0x1B1F4B4", Length = "0x8")]
		[Token(Token = "0x600017F")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000059")]
	public virtual Texture mainTexture
	{
		[Address(RVA = "0x1B1B8C4", Offset = "0x1B1B8C4", Length = "0x178")]
		[Token(Token = "0x600015A")]
		 get { } //Length: 376
	}

	[Token(Token = "0x1700005E")]
	public virtual Material material
	{
		[Address(RVA = "0x1B1BC30", Offset = "0x1B1BC30", Length = "0x12C")]
		[Token(Token = "0x6000160")]
		 get { } //Length: 300
		[Address(RVA = "0x1B1BD5C", Offset = "0x1B1BD5C", Length = "0x4")]
		[Token(Token = "0x6000161")]
		 set { } //Length: 4
	}

	[Token(Token = "0x17000062")]
	public override float minHeight
	{
		[Address(RVA = "0x1B1F3DC", Offset = "0x1B1F3DC", Length = "0x8")]
		[Token(Token = "0x600017C")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700005F")]
	public override float minWidth
	{
		[Address(RVA = "0x1B1F304", Offset = "0x1B1F304", Length = "0x8")]
		[Token(Token = "0x6000179")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700005D")]
	protected float multipliedPixelsPerUnit
	{
		[Address(RVA = "0x1B1BC14", Offset = "0x1B1BC14", Length = "0x1C")]
		[Token(Token = "0x600015F")]
		 get { } //Length: 28
	}

	[Token(Token = "0x1700004C")]
	public Sprite overrideSprite
	{
		[Address(RVA = "0x1B1B18C", Offset = "0x1B1B18C", Length = "0x4")]
		[Token(Token = "0x6000141")]
		 get { } //Length: 4
		[Address(RVA = "0x1B1B208", Offset = "0x1B1B208", Length = "0x88")]
		[Token(Token = "0x6000142")]
		 set { } //Length: 136
	}

	[Token(Token = "0x1700005C")]
	public float pixelsPerUnit
	{
		[Address(RVA = "0x1B1BB20", Offset = "0x1B1BB20", Length = "0xF4")]
		[Token(Token = "0x600015E")]
		 get { } //Length: 244
	}

	[Token(Token = "0x1700005B")]
	public float pixelsPerUnitMultiplier
	{
		[Address(RVA = "0x1B1BAF4", Offset = "0x1B1BAF4", Length = "0x8")]
		[Token(Token = "0x600015C")]
		 get { } //Length: 8
		[Address(RVA = "0x1B1BAFC", Offset = "0x1B1BAFC", Length = "0x24")]
		[Token(Token = "0x600015D")]
		 set { } //Length: 36
	}

	[Token(Token = "0x17000063")]
	public override float preferredHeight
	{
		[Address(RVA = "0x1B1F3E4", Offset = "0x1B1F3E4", Length = "0xC8")]
		[Token(Token = "0x600017D")]
		 get { } //Length: 200
	}

	[Token(Token = "0x17000060")]
	public override float preferredWidth
	{
		[Address(RVA = "0x1B1F30C", Offset = "0x1B1F30C", Length = "0xC8")]
		[Token(Token = "0x600017A")]
		 get { } //Length: 200
	}

	[Token(Token = "0x1700004F")]
	public bool preserveAspect
	{
		[Address(RVA = "0x1B1B298", Offset = "0x1B1B298", Length = "0x8")]
		[Token(Token = "0x6000146")]
		 get { } //Length: 8
		[Address(RVA = "0x1B1B2A0", Offset = "0x1B1B2A0", Length = "0x7C")]
		[Token(Token = "0x6000147")]
		 set { } //Length: 124
	}

	[Token(Token = "0x1700004B")]
	public Sprite sprite
	{
		[Address(RVA = "0x1B1B000", Offset = "0x1B1B000", Length = "0x8")]
		[Token(Token = "0x600013E")]
		 get { } //Length: 8
		[Address(RVA = "0x1B0E5F8", Offset = "0x1B0E5F8", Length = "0x2B0")]
		[Token(Token = "0x600013F")]
		 set { } //Length: 688
	}

	[Token(Token = "0x1700004E")]
	public Type type
	{
		[Address(RVA = "0x1B1B290", Offset = "0x1B1B290", Length = "0x8")]
		[Token(Token = "0x6000144")]
		 get { } //Length: 8
		[Address(RVA = "0x1B0E8A8", Offset = "0x1B0E8A8", Length = "0x78")]
		[Token(Token = "0x6000145")]
		 set { } //Length: 120
	}

	[Token(Token = "0x17000057")]
	public bool useSpriteMesh
	{
		[Address(RVA = "0x1B1B724", Offset = "0x1B1B724", Length = "0x8")]
		[Token(Token = "0x6000156")]
		 get { } //Length: 8
		[Address(RVA = "0x1B1B72C", Offset = "0x1B1B72C", Length = "0x7C")]
		[Token(Token = "0x6000157")]
		 set { } //Length: 124
	}

	[Address(RVA = "0x1B1FCD8", Offset = "0x1B1FCD8", Length = "0x138")]
	[Token(Token = "0x6000186")]
	private static Image() { }

	[Address(RVA = "0x1B1B7A8", Offset = "0x1B1B7A8", Length = "0x40")]
	[Token(Token = "0x6000158")]
	protected Image() { }

	[Address(RVA = "0x1B1B008", Offset = "0x1B1B008", Length = "0x90")]
	[CompilerGenerated]
	[Token(Token = "0x6000187")]
	private void <set_sprite>g__ResetAlphaHitThresholdIfNeeded|11_0() { }

	[Address(RVA = "0x1B1FE10", Offset = "0x1B1FE10", Length = "0x170")]
	[CompilerGenerated]
	[Token(Token = "0x6000188")]
	private bool <set_sprite>g__SpriteSupportsAlphaHitTest|11_1() { }

	[Address(RVA = "0x1B1ED00", Offset = "0x1B1ED00", Length = "0xDC")]
	[Token(Token = "0x6000171")]
	private static void AddQuad(VertexHelper vertexHelper, Vector3[] quadPositions, Color32 color, Vector3[] quadUVs) { }

	[Address(RVA = "0x1B1EBB4", Offset = "0x1B1EBB4", Length = "0x14C")]
	[Token(Token = "0x6000172")]
	private static void AddQuad(VertexHelper vertexHelper, Vector2 posMin, Vector2 posMax, Color32 color, Vector2 uvMin, Vector2 uvMax) { }

	[Address(RVA = "0x1B1F2FC", Offset = "0x1B1F2FC", Length = "0x4")]
	[Token(Token = "0x6000177")]
	public override void CalculateLayoutInputHorizontal() { }

	[Address(RVA = "0x1B1F300", Offset = "0x1B1F300", Length = "0x4")]
	[Token(Token = "0x6000178")]
	public override void CalculateLayoutInputVertical() { }

	[Address(RVA = "0x1B1B184", Offset = "0x1B1B184", Length = "0x8")]
	[Token(Token = "0x6000140")]
	public void DisableSpriteOptimizations() { }

	[Address(RVA = "0x1B1DD30", Offset = "0x1B1DD30", Length = "0x8E8")]
	[Token(Token = "0x6000174")]
	private void GenerateFilledSprite(VertexHelper toFill, bool preserveAspect) { }

	[Address(RVA = "0x1B1C494", Offset = "0x1B1C494", Length = "0x2AC")]
	[Token(Token = "0x600016D")]
	private void GenerateSimpleSprite(VertexHelper vh, bool lPreserveAspect) { }

	[Address(RVA = "0x1B1CA28", Offset = "0x1B1CA28", Length = "0x5B4")]
	[Token(Token = "0x600016F")]
	private void GenerateSlicedSprite(VertexHelper toFill) { }

	[Address(RVA = "0x1B1C740", Offset = "0x1B1C740", Length = "0x2E8")]
	[Token(Token = "0x600016E")]
	private void GenerateSprite(VertexHelper vh, bool lPreserveAspect) { }

	[Address(RVA = "0x1B1CFDC", Offset = "0x1B1CFDC", Length = "0xD54")]
	[Token(Token = "0x6000170")]
	private void GenerateTiledSprite(VertexHelper toFill) { }

	[Address(RVA = "0x1B1B190", Offset = "0x1B1B190", Length = "0x78")]
	[Token(Token = "0x6000143")]
	private Sprite get_activeSprite() { }

	[Address(RVA = "0x1B1B71C", Offset = "0x1B1B71C", Length = "0x8")]
	[Token(Token = "0x6000154")]
	public float get_alphaHitTestMinimumThreshold() { }

	[Address(RVA = "0x1B1B7E8", Offset = "0x1B1B7E8", Length = "0xDC")]
	[Token(Token = "0x6000159")]
	public static Material get_defaultETC1GraphicMaterial() { }

	[Address(RVA = "0x1B1B5C0", Offset = "0x1B1B5C0", Length = "0x10")]
	[Token(Token = "0x6000152")]
	public float get_eventAlphaThreshold() { }

	[Address(RVA = "0x1B1B424", Offset = "0x1B1B424", Length = "0x8")]
	[Token(Token = "0x600014C")]
	public float get_fillAmount() { }

	[Address(RVA = "0x1B1B31C", Offset = "0x1B1B31C", Length = "0x8")]
	[Token(Token = "0x6000148")]
	public bool get_fillCenter() { }

	[Address(RVA = "0x1B1B4BC", Offset = "0x1B1B4BC", Length = "0x8")]
	[Token(Token = "0x600014E")]
	public bool get_fillClockwise() { }

	[Address(RVA = "0x1B1B3A0", Offset = "0x1B1B3A0", Length = "0x8")]
	[Token(Token = "0x600014A")]
	public FillMethod get_fillMethod() { }

	[Address(RVA = "0x1B1B540", Offset = "0x1B1B540", Length = "0x8")]
	[Token(Token = "0x6000150")]
	public int get_fillOrigin() { }

	[Address(RVA = "0x1B1F4AC", Offset = "0x1B1F4AC", Length = "0x8")]
	[Token(Token = "0x600017E")]
	public override float get_flexibleHeight() { }

	[Address(RVA = "0x1B1F3D4", Offset = "0x1B1F3D4", Length = "0x8")]
	[Token(Token = "0x600017B")]
	public override float get_flexibleWidth() { }

	[Address(RVA = "0x1B1BA3C", Offset = "0x1B1BA3C", Length = "0xB8")]
	[Token(Token = "0x600015B")]
	public bool get_hasBorder() { }

	[Address(RVA = "0x1B1F4B4", Offset = "0x1B1F4B4", Length = "0x8")]
	[Token(Token = "0x600017F")]
	public override int get_layoutPriority() { }

	[Address(RVA = "0x1B1B8C4", Offset = "0x1B1B8C4", Length = "0x178")]
	[Token(Token = "0x600015A")]
	public virtual Texture get_mainTexture() { }

	[Address(RVA = "0x1B1BC30", Offset = "0x1B1BC30", Length = "0x12C")]
	[Token(Token = "0x6000160")]
	public virtual Material get_material() { }

	[Address(RVA = "0x1B1F3DC", Offset = "0x1B1F3DC", Length = "0x8")]
	[Token(Token = "0x600017C")]
	public override float get_minHeight() { }

	[Address(RVA = "0x1B1F304", Offset = "0x1B1F304", Length = "0x8")]
	[Token(Token = "0x6000179")]
	public override float get_minWidth() { }

	[Address(RVA = "0x1B1BC14", Offset = "0x1B1BC14", Length = "0x1C")]
	[Token(Token = "0x600015F")]
	protected float get_multipliedPixelsPerUnit() { }

	[Address(RVA = "0x1B1B18C", Offset = "0x1B1B18C", Length = "0x4")]
	[Token(Token = "0x6000141")]
	public Sprite get_overrideSprite() { }

	[Address(RVA = "0x1B1BB20", Offset = "0x1B1BB20", Length = "0xF4")]
	[Token(Token = "0x600015E")]
	public float get_pixelsPerUnit() { }

	[Address(RVA = "0x1B1BAF4", Offset = "0x1B1BAF4", Length = "0x8")]
	[Token(Token = "0x600015C")]
	public float get_pixelsPerUnitMultiplier() { }

	[Address(RVA = "0x1B1F3E4", Offset = "0x1B1F3E4", Length = "0xC8")]
	[Token(Token = "0x600017D")]
	public override float get_preferredHeight() { }

	[Address(RVA = "0x1B1F30C", Offset = "0x1B1F30C", Length = "0xC8")]
	[Token(Token = "0x600017A")]
	public override float get_preferredWidth() { }

	[Address(RVA = "0x1B1B298", Offset = "0x1B1B298", Length = "0x8")]
	[Token(Token = "0x6000146")]
	public bool get_preserveAspect() { }

	[Address(RVA = "0x1B1B000", Offset = "0x1B1B000", Length = "0x8")]
	[Token(Token = "0x600013E")]
	public Sprite get_sprite() { }

	[Address(RVA = "0x1B1B290", Offset = "0x1B1B290", Length = "0x8")]
	[Token(Token = "0x6000144")]
	public Type get_type() { }

	[Address(RVA = "0x1B1B724", Offset = "0x1B1B724", Length = "0x8")]
	[Token(Token = "0x6000156")]
	public bool get_useSpriteMesh() { }

	[Address(RVA = "0x1B1EA30", Offset = "0x1B1EA30", Length = "0x184")]
	[Token(Token = "0x6000173")]
	private Vector4 GetAdjustedBorders(Vector4 border, Rect adjustedRect) { }

	[Address(RVA = "0x1B1BE54", Offset = "0x1B1BE54", Length = "0x3B8")]
	[Token(Token = "0x6000165")]
	private Vector4 GetDrawingDimensions(bool shouldPreserveAspect) { }

	[Address(RVA = "0x1B1F4BC", Offset = "0x1B1F4BC", Length = "0x3AC")]
	[Token(Token = "0x6000180")]
	public override bool IsRaycastLocationValid(Vector2 screenPoint, Camera eventCamera) { }

	[Address(RVA = "0x1B1F868", Offset = "0x1B1F868", Length = "0x290")]
	[Token(Token = "0x6000181")]
	private Vector2 MapCoordinate(Vector2 local, Rect rect) { }

	[Address(RVA = "0x1B1BD64", Offset = "0x1B1BD64", Length = "0x54")]
	[Token(Token = "0x6000163")]
	public override void OnAfterDeserialize() { }

	[Address(RVA = "0x1B1BD60", Offset = "0x1B1BD60", Length = "0x4")]
	[Token(Token = "0x6000162")]
	public override void OnBeforeSerialize() { }

	[Address(RVA = "0x1B1E928", Offset = "0x1B1E928", Length = "0x108")]
	[Token(Token = "0x600016C")]
	protected virtual void OnCanvasHierarchyChanged() { }

	[Address(RVA = "0x1B1FCA0", Offset = "0x1B1FCA0", Length = "0x38")]
	[Token(Token = "0x6000185")]
	protected virtual void OnDidApplyAnimationProperties() { }

	[Address(RVA = "0x1B1E740", Offset = "0x1B1E740", Length = "0x74")]
	[Token(Token = "0x600016A")]
	protected virtual void OnDisable() { }

	[Address(RVA = "0x1B1E724", Offset = "0x1B1E724", Length = "0x1C")]
	[Token(Token = "0x6000169")]
	protected virtual void OnEnable() { }

	[Address(RVA = "0x1B1C34C", Offset = "0x1B1C34C", Length = "0x148")]
	[Token(Token = "0x6000167")]
	protected virtual void OnPopulateMesh(VertexHelper toFill) { }

	[Address(RVA = "0x1B1BDB8", Offset = "0x1B1BDB8", Length = "0x9C")]
	[Token(Token = "0x6000164")]
	private void PreserveSpriteAspectRatio(ref Rect rect, Vector2 spriteSize) { }

	[Address(RVA = "0x1B1EDDC", Offset = "0x1B1EDDC", Length = "0x130")]
	[Token(Token = "0x6000175")]
	private static bool RadialCut(Vector3[] xy, Vector3[] uv, float fill, bool invert, int corner) { }

	[Address(RVA = "0x1B1EF0C", Offset = "0x1B1EF0C", Length = "0x3F0")]
	[Token(Token = "0x6000176")]
	private static void RadialCut(Vector3[] xy, float cos, float sin, bool invert, int corner) { }

	[Address(RVA = "0x1B1FAF8", Offset = "0x1B1FAF8", Length = "0x1A8")]
	[Token(Token = "0x6000182")]
	private static void RebuildImage(SpriteAtlas spriteAtlas) { }

	[Address(RVA = "0x1B1B5DC", Offset = "0x1B1B5DC", Length = "0x140")]
	[Token(Token = "0x6000155")]
	public void set_alphaHitTestMinimumThreshold(float value) { }

	[Address(RVA = "0x1B1B5D0", Offset = "0x1B1B5D0", Length = "0xC")]
	[Token(Token = "0x6000153")]
	public void set_eventAlphaThreshold(float value) { }

	[Address(RVA = "0x1B1B42C", Offset = "0x1B1B42C", Length = "0x90")]
	[Token(Token = "0x600014D")]
	public void set_fillAmount(float value) { }

	[Address(RVA = "0x1B1B324", Offset = "0x1B1B324", Length = "0x7C")]
	[Token(Token = "0x6000149")]
	public void set_fillCenter(bool value) { }

	[Address(RVA = "0x1B1B4C4", Offset = "0x1B1B4C4", Length = "0x7C")]
	[Token(Token = "0x600014F")]
	public void set_fillClockwise(bool value) { }

	[Address(RVA = "0x1B1B3A8", Offset = "0x1B1B3A8", Length = "0x7C")]
	[Token(Token = "0x600014B")]
	public void set_fillMethod(FillMethod value) { }

	[Address(RVA = "0x1B1B548", Offset = "0x1B1B548", Length = "0x78")]
	[Token(Token = "0x6000151")]
	public void set_fillOrigin(int value) { }

	[Address(RVA = "0x1B1BD5C", Offset = "0x1B1BD5C", Length = "0x4")]
	[Token(Token = "0x6000161")]
	public virtual void set_material(Material value) { }

	[Address(RVA = "0x1B1B208", Offset = "0x1B1B208", Length = "0x88")]
	[Token(Token = "0x6000142")]
	public void set_overrideSprite(Sprite value) { }

	[Address(RVA = "0x1B1BAFC", Offset = "0x1B1BAFC", Length = "0x24")]
	[Token(Token = "0x600015D")]
	public void set_pixelsPerUnitMultiplier(float value) { }

	[Address(RVA = "0x1B1B2A0", Offset = "0x1B1B2A0", Length = "0x7C")]
	[Token(Token = "0x6000147")]
	public void set_preserveAspect(bool value) { }

	[Address(RVA = "0x1B0E5F8", Offset = "0x1B0E5F8", Length = "0x2B0")]
	[Token(Token = "0x600013F")]
	public void set_sprite(Sprite value) { }

	[Address(RVA = "0x1B0E8A8", Offset = "0x1B0E8A8", Length = "0x78")]
	[Token(Token = "0x6000145")]
	public void set_type(Type value) { }

	[Address(RVA = "0x1B1B72C", Offset = "0x1B1B72C", Length = "0x7C")]
	[Token(Token = "0x6000157")]
	public void set_useSpriteMesh(bool value) { }

	[Address(RVA = "0x1B1C20C", Offset = "0x1B1C20C", Length = "0x140")]
	[Token(Token = "0x6000166")]
	public virtual void SetNativeSize() { }

	[Address(RVA = "0x1B1E618", Offset = "0x1B1E618", Length = "0x10C")]
	[Token(Token = "0x6000183")]
	private static void TrackImage(Image g) { }

	[Address(RVA = "0x1B1B098", Offset = "0x1B1B098", Length = "0xEC")]
	[Token(Token = "0x6000168")]
	private void TrackSprite() { }

	[Address(RVA = "0x1B1E7B4", Offset = "0x1B1E7B4", Length = "0x80")]
	[Token(Token = "0x6000184")]
	private static void UnTrackImage(Image g) { }

	[Address(RVA = "0x1B1E834", Offset = "0x1B1E834", Length = "0xF4")]
	[Token(Token = "0x600016B")]
	protected virtual void UpdateMaterial() { }

}

