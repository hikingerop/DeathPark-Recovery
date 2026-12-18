namespace UnityEngine.UI;

[AddComponentMenu("Layout/Canvas Scaler", 101)]
[DisallowMultipleComponent]
[ExecuteAlways]
[RequireComponent(typeof(Canvas))]
[Token(Token = "0x200003C")]
public class CanvasScaler : UIBehaviour
{
	[Token(Token = "0x200003D")]
	internal enum ScaleMode
	{
		ConstantPixelSize = 0,
		ScaleWithScreenSize = 1,
		ConstantPhysicalSize = 2,
	}

	[Token(Token = "0x200003E")]
	internal enum ScreenMatchMode
	{
		MatchWidthOrHeight = 0,
		Expand = 1,
		Shrink = 2,
	}

	[Token(Token = "0x200003F")]
	internal enum Unit
	{
		Centimeters = 0,
		Millimeters = 1,
		Inches = 2,
		Points = 3,
		Picas = 4,
	}

	[Token(Token = "0x4000139")]
	private const float kLogBase = 2; //Field offset: 0x0
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	[Token(Token = "0x4000133")]
	[Tooltip("Determines how UI elements in the Canvas are scaled.")]
	private ScaleMode m_UiScaleMode; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[SerializeField]
	[Token(Token = "0x4000134")]
	[Tooltip("If a sprite has this 'Pixels Per Unit' setting, then one pixel in the sprite will cover one unit in the UI.")]
	protected float m_ReferencePixelsPerUnit; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	[Token(Token = "0x4000135")]
	[Tooltip("Scales all UI elements in the Canvas by this factor.")]
	protected float m_ScaleFactor; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[SerializeField]
	[Token(Token = "0x4000136")]
	[Tooltip("The resolution the UI layout is designed for. If the screen resolution is larger, the UI will be scaled up, and if it's smaller, the UI will be scaled down. This is done in accordance with the Screen Match Mode.")]
	protected Vector2 m_ReferenceResolution; //Field offset: 0x2C
	[FieldOffset(Offset = "0x34")]
	[SerializeField]
	[Token(Token = "0x4000137")]
	[Tooltip("A mode used to scale the canvas area if the aspect ratio of the current resolution doesn't fit the reference resolution.")]
	protected ScreenMatchMode m_ScreenMatchMode; //Field offset: 0x34
	[FieldOffset(Offset = "0x38")]
	[Range(0, 1)]
	[SerializeField]
	[Token(Token = "0x4000138")]
	[Tooltip("Determines if the scaling is using the width or height as reference, or a mix in between.")]
	protected float m_MatchWidthOrHeight; //Field offset: 0x38
	[FieldOffset(Offset = "0x3C")]
	[SerializeField]
	[Token(Token = "0x400013A")]
	[Tooltip("The physical unit to specify positions and sizes in.")]
	protected Unit m_PhysicalUnit; //Field offset: 0x3C
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	[Token(Token = "0x400013B")]
	[Tooltip("The DPI to assume if the screen DPI is not known.")]
	protected float m_FallbackScreenDPI; //Field offset: 0x40
	[FieldOffset(Offset = "0x44")]
	[SerializeField]
	[Token(Token = "0x400013C")]
	[Tooltip("The pixels per inch to use for sprites that have a 'Pixels Per Unit' setting that matches the 'Reference Pixels Per Unit' setting.")]
	protected float m_DefaultSpriteDPI; //Field offset: 0x44
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	[Token(Token = "0x400013D")]
	[Tooltip("The amount of pixels per unit to use for dynamically created bitmaps in the UI, such as Text.")]
	protected float m_DynamicPixelsPerUnit; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x400013E")]
	private Canvas m_Canvas; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x400013F")]
	private float m_PrevScaleFactor; //Field offset: 0x58
	[FieldOffset(Offset = "0x5C")]
	[Token(Token = "0x4000140")]
	private float m_PrevReferencePixelsPerUnit; //Field offset: 0x5C
	[FieldOffset(Offset = "0x60")]
	[SerializeField]
	[Token(Token = "0x4000141")]
	protected bool m_PresetInfoIsWorld; //Field offset: 0x60

	[Token(Token = "0x170000A3")]
	public float defaultSpriteDPI
	{
		[Address(RVA = "0x1CE41B0", Offset = "0x1CE41B0", Length = "0x8")]
		[Token(Token = "0x600026A")]
		 get { } //Length: 8
		[Address(RVA = "0x1CE41B8", Offset = "0x1CE41B8", Length = "0x14")]
		[Token(Token = "0x600026B")]
		 set { } //Length: 20
	}

	[Token(Token = "0x170000A4")]
	public float dynamicPixelsPerUnit
	{
		[Address(RVA = "0x1CE41CC", Offset = "0x1CE41CC", Length = "0x8")]
		[Token(Token = "0x600026C")]
		 get { } //Length: 8
		[Address(RVA = "0x1CE41D4", Offset = "0x1CE41D4", Length = "0x8")]
		[Token(Token = "0x600026D")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170000A2")]
	public float fallbackScreenDPI
	{
		[Address(RVA = "0x1CE41A0", Offset = "0x1CE41A0", Length = "0x8")]
		[Token(Token = "0x6000268")]
		 get { } //Length: 8
		[Address(RVA = "0x1CE41A8", Offset = "0x1CE41A8", Length = "0x8")]
		[Token(Token = "0x6000269")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170000A0")]
	public float matchWidthOrHeight
	{
		[Address(RVA = "0x1CE4180", Offset = "0x1CE4180", Length = "0x8")]
		[Token(Token = "0x6000264")]
		 get { } //Length: 8
		[Address(RVA = "0x1CE4188", Offset = "0x1CE4188", Length = "0x8")]
		[Token(Token = "0x6000265")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170000A1")]
	public Unit physicalUnit
	{
		[Address(RVA = "0x1CE4190", Offset = "0x1CE4190", Length = "0x8")]
		[Token(Token = "0x6000266")]
		 get { } //Length: 8
		[Address(RVA = "0x1CE4198", Offset = "0x1CE4198", Length = "0x8")]
		[Token(Token = "0x6000267")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700009C")]
	public float referencePixelsPerUnit
	{
		[Address(RVA = "0x1CE40CC", Offset = "0x1CE40CC", Length = "0x8")]
		[Token(Token = "0x600025C")]
		 get { } //Length: 8
		[Address(RVA = "0x1CE40D4", Offset = "0x1CE40D4", Length = "0x8")]
		[Token(Token = "0x600025D")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700009E")]
	public Vector2 referenceResolution
	{
		[Address(RVA = "0x1CE40FC", Offset = "0x1CE40FC", Length = "0x8")]
		[Token(Token = "0x6000260")]
		 get { } //Length: 8
		[Address(RVA = "0x1CE4104", Offset = "0x1CE4104", Length = "0x6C")]
		[Token(Token = "0x6000261")]
		 set { } //Length: 108
	}

	[Token(Token = "0x1700009D")]
	public float scaleFactor
	{
		[Address(RVA = "0x1CE40DC", Offset = "0x1CE40DC", Length = "0x8")]
		[Token(Token = "0x600025E")]
		 get { } //Length: 8
		[Address(RVA = "0x1CE40E4", Offset = "0x1CE40E4", Length = "0x18")]
		[Token(Token = "0x600025F")]
		 set { } //Length: 24
	}

	[Token(Token = "0x1700009F")]
	public ScreenMatchMode screenMatchMode
	{
		[Address(RVA = "0x1CE4170", Offset = "0x1CE4170", Length = "0x8")]
		[Token(Token = "0x6000262")]
		 get { } //Length: 8
		[Address(RVA = "0x1CE4178", Offset = "0x1CE4178", Length = "0x8")]
		[Token(Token = "0x6000263")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700009B")]
	public ScaleMode uiScaleMode
	{
		[Address(RVA = "0x1CE40BC", Offset = "0x1CE40BC", Length = "0x8")]
		[Token(Token = "0x600025A")]
		 get { } //Length: 8
		[Address(RVA = "0x1CE40C4", Offset = "0x1CE40C4", Length = "0x8")]
		[Token(Token = "0x600025B")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1CE41DC", Offset = "0x1CE41DC", Length = "0x48")]
	[Token(Token = "0x600026E")]
	protected CanvasScaler() { }

	[Address(RVA = "0x1CE42FC", Offset = "0x1CE42FC", Length = "0x10")]
	[Token(Token = "0x6000270")]
	private void Canvas_preWillRenderCanvases() { }

	[Address(RVA = "0x1CE41B0", Offset = "0x1CE41B0", Length = "0x8")]
	[Token(Token = "0x600026A")]
	public float get_defaultSpriteDPI() { }

	[Address(RVA = "0x1CE41CC", Offset = "0x1CE41CC", Length = "0x8")]
	[Token(Token = "0x600026C")]
	public float get_dynamicPixelsPerUnit() { }

	[Address(RVA = "0x1CE41A0", Offset = "0x1CE41A0", Length = "0x8")]
	[Token(Token = "0x6000268")]
	public float get_fallbackScreenDPI() { }

	[Address(RVA = "0x1CE4180", Offset = "0x1CE4180", Length = "0x8")]
	[Token(Token = "0x6000264")]
	public float get_matchWidthOrHeight() { }

	[Address(RVA = "0x1CE4190", Offset = "0x1CE4190", Length = "0x8")]
	[Token(Token = "0x6000266")]
	public Unit get_physicalUnit() { }

	[Address(RVA = "0x1CE40CC", Offset = "0x1CE40CC", Length = "0x8")]
	[Token(Token = "0x600025C")]
	public float get_referencePixelsPerUnit() { }

	[Address(RVA = "0x1CE40FC", Offset = "0x1CE40FC", Length = "0x8")]
	[Token(Token = "0x6000260")]
	public Vector2 get_referenceResolution() { }

	[Address(RVA = "0x1CE40DC", Offset = "0x1CE40DC", Length = "0x8")]
	[Token(Token = "0x600025E")]
	public float get_scaleFactor() { }

	[Address(RVA = "0x1CE4170", Offset = "0x1CE4170", Length = "0x8")]
	[Token(Token = "0x6000262")]
	public ScreenMatchMode get_screenMatchMode() { }

	[Address(RVA = "0x1CE40BC", Offset = "0x1CE40BC", Length = "0x8")]
	[Token(Token = "0x600025A")]
	public ScaleMode get_uiScaleMode() { }

	[Address(RVA = "0x1CE4444", Offset = "0x1CE4444", Length = "0x104")]
	[Token(Token = "0x6000272")]
	protected override void Handle() { }

	[Address(RVA = "0x1CE47C0", Offset = "0x1CE47C0", Length = "0x68")]
	[Token(Token = "0x6000276")]
	protected override void HandleConstantPhysicalSize() { }

	[Address(RVA = "0x1CE4568", Offset = "0x1CE4568", Length = "0x20")]
	[Token(Token = "0x6000274")]
	protected override void HandleConstantPixelSize() { }

	[Address(RVA = "0x1CE4588", Offset = "0x1CE4588", Length = "0x238")]
	[Token(Token = "0x6000275")]
	protected override void HandleScaleWithScreenSize() { }

	[Address(RVA = "0x1CE4548", Offset = "0x1CE4548", Length = "0x20")]
	[Token(Token = "0x6000273")]
	protected override void HandleWorldCanvas() { }

	[Address(RVA = "0x1CE430C", Offset = "0x1CE430C", Length = "0xA8")]
	[Token(Token = "0x6000271")]
	protected virtual void OnDisable() { }

	[Address(RVA = "0x1CE4224", Offset = "0x1CE4224", Length = "0xD8")]
	[Token(Token = "0x600026F")]
	protected virtual void OnEnable() { }

	[Address(RVA = "0x1CE41B8", Offset = "0x1CE41B8", Length = "0x14")]
	[Token(Token = "0x600026B")]
	public void set_defaultSpriteDPI(float value) { }

	[Address(RVA = "0x1CE41D4", Offset = "0x1CE41D4", Length = "0x8")]
	[Token(Token = "0x600026D")]
	public void set_dynamicPixelsPerUnit(float value) { }

	[Address(RVA = "0x1CE41A8", Offset = "0x1CE41A8", Length = "0x8")]
	[Token(Token = "0x6000269")]
	public void set_fallbackScreenDPI(float value) { }

	[Address(RVA = "0x1CE4188", Offset = "0x1CE4188", Length = "0x8")]
	[Token(Token = "0x6000265")]
	public void set_matchWidthOrHeight(float value) { }

	[Address(RVA = "0x1CE4198", Offset = "0x1CE4198", Length = "0x8")]
	[Token(Token = "0x6000267")]
	public void set_physicalUnit(Unit value) { }

	[Address(RVA = "0x1CE40D4", Offset = "0x1CE40D4", Length = "0x8")]
	[Token(Token = "0x600025D")]
	public void set_referencePixelsPerUnit(float value) { }

	[Address(RVA = "0x1CE4104", Offset = "0x1CE4104", Length = "0x6C")]
	[Token(Token = "0x6000261")]
	public void set_referenceResolution(Vector2 value) { }

	[Address(RVA = "0x1CE40E4", Offset = "0x1CE40E4", Length = "0x18")]
	[Token(Token = "0x600025F")]
	public void set_scaleFactor(float value) { }

	[Address(RVA = "0x1CE4178", Offset = "0x1CE4178", Length = "0x8")]
	[Token(Token = "0x6000263")]
	public void set_screenMatchMode(ScreenMatchMode value) { }

	[Address(RVA = "0x1CE40C4", Offset = "0x1CE40C4", Length = "0x8")]
	[Token(Token = "0x600025B")]
	public void set_uiScaleMode(ScaleMode value) { }

	[Address(RVA = "0x1CE4404", Offset = "0x1CE4404", Length = "0x40")]
	[Token(Token = "0x6000278")]
	protected void SetReferencePixelsPerUnit(float referencePixelsPerUnit) { }

	[Address(RVA = "0x1CE43B4", Offset = "0x1CE43B4", Length = "0x50")]
	[Token(Token = "0x6000277")]
	protected void SetScaleFactor(float scaleFactor) { }

}

