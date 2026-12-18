namespace Coffee.UIExtensions;

[AddComponentMenu("UI/UIEffect/UIShadow", 100)]
[RequireComponent(typeof(Graphic))]
[Token(Token = "0x2000279")]
public class UIShadow : BaseMeshEffect, IParameterTexture
{
	[Obsolete]
	[Token(Token = "0x200027A")]
	internal class AdditionalShadow
	{
		[FieldOffset(Offset = "0x10")]
		[FormerlySerializedAs("shadowBlur")]
		[Range(0, 1)]
		[Token(Token = "0x4000A1E")]
		public float blur; //Field offset: 0x10
		[FieldOffset(Offset = "0x14")]
		[FormerlySerializedAs("shadowMode")]
		[Token(Token = "0x4000A1F")]
		public ShadowStyle style; //Field offset: 0x14
		[FieldOffset(Offset = "0x18")]
		[FormerlySerializedAs("shadowColor")]
		[Token(Token = "0x4000A20")]
		public Color effectColor; //Field offset: 0x18
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000A21")]
		public Vector2 effectDistance; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000A22")]
		public bool useGraphicAlpha; //Field offset: 0x30

		[Address(RVA = "0xE8E578", Offset = "0xE8E578", Length = "0x34")]
		[Token(Token = "0x6000D54")]
		public AdditionalShadow() { }

	}

	[Token(Token = "0x4000A17")]
	private const float kMaxEffectDistance = 600; //Field offset: 0x0
	[Token(Token = "0x4000A1B")]
	private static readonly List<UIShadow> tmpShadows; //Field offset: 0x0
	[Token(Token = "0x4000A1D")]
	private static readonly List<UIVertex> s_Verts; //Field offset: 0x8
	[FieldOffset(Offset = "0x48")]
	[FormerlySerializedAs("m_Blur")]
	[Range(0, 1)]
	[SerializeField]
	[Token(Token = "0x4000A11")]
	[Tooltip("How far is the blurring shadow from the graphic.")]
	private float m_BlurFactor; //Field offset: 0x48
	[FieldOffset(Offset = "0x4C")]
	[SerializeField]
	[Token(Token = "0x4000A12")]
	[Tooltip("Shadow effect style.")]
	private ShadowStyle m_Style; //Field offset: 0x4C
	[FieldOffset(Offset = "0x50")]
	[HideInInspector]
	[Obsolete]
	[SerializeField]
	[Token(Token = "0x4000A13")]
	private List<AdditionalShadow> m_AdditionalShadows; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[SerializeField]
	[Token(Token = "0x4000A14")]
	private Color m_EffectColor; //Field offset: 0x58
	[FieldOffset(Offset = "0x68")]
	[SerializeField]
	[Token(Token = "0x4000A15")]
	private Vector2 m_EffectDistance; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[SerializeField]
	[Token(Token = "0x4000A16")]
	private bool m_UseGraphicAlpha; //Field offset: 0x70
	[CompilerGenerated]
	[FieldOffset(Offset = "0x74")]
	[Token(Token = "0x4000A18")]
	private int <parameterIndex>k__BackingField; //Field offset: 0x74
	[CompilerGenerated]
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000A19")]
	private ParameterTexture <ptex>k__BackingField; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4000A1A")]
	private int _graphicVertexCount; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x4000A1C")]
	private UIEffect _uiEffect; //Field offset: 0x88

	[Obsolete("Use blurFactor instead (UnityUpgradable) -> blurFactor")]
	[Token(Token = "0x17000284")]
	public float blur
	{
		[Address(RVA = "0xE8D36C", Offset = "0xE8D36C", Length = "0x8")]
		[Token(Token = "0x6000D42")]
		 get { } //Length: 8
		[Address(RVA = "0xE8D374", Offset = "0xE8D374", Length = "0x20")]
		[Token(Token = "0x6000D43")]
		 set { } //Length: 32
	}

	[Token(Token = "0x17000285")]
	public float blurFactor
	{
		[Address(RVA = "0xE8D444", Offset = "0xE8D444", Length = "0x8")]
		[Token(Token = "0x6000D44")]
		 get { } //Length: 8
		[Address(RVA = "0xE8D44C", Offset = "0xE8D44C", Length = "0x20")]
		[Token(Token = "0x6000D45")]
		 set { } //Length: 32
	}

	[Token(Token = "0x17000281")]
	public Color effectColor
	{
		[Address(RVA = "0xE8D094", Offset = "0xE8D094", Length = "0xC")]
		[Token(Token = "0x6000D3C")]
		 get { } //Length: 12
		[Address(RVA = "0xE8D0A0", Offset = "0xE8D0A0", Length = "0xE4")]
		[Token(Token = "0x6000D3D")]
		 set { } //Length: 228
	}

	[Token(Token = "0x17000282")]
	public Vector2 effectDistance
	{
		[Address(RVA = "0xE8D184", Offset = "0xE8D184", Length = "0x8")]
		[Token(Token = "0x6000D3E")]
		 get { } //Length: 8
		[Address(RVA = "0xE8D18C", Offset = "0xE8D18C", Length = "0x110")]
		[Token(Token = "0x6000D3F")]
		 set { } //Length: 272
	}

	[Token(Token = "0x17000287")]
	public override int parameterIndex
	{
		[Address(RVA = "0xE8D47C", Offset = "0xE8D47C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000D48")]
		 get { } //Length: 8
		[Address(RVA = "0xE8D484", Offset = "0xE8D484", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000D49")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000288")]
	public private override ParameterTexture ptex
	{
		[Address(RVA = "0xE8D48C", Offset = "0xE8D48C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000D4A")]
		 get { } //Length: 8
		[Address(RVA = "0xE8D494", Offset = "0xE8D494", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000D4B")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000286")]
	public ShadowStyle style
	{
		[Address(RVA = "0xE8D46C", Offset = "0xE8D46C", Length = "0x8")]
		[Token(Token = "0x6000D46")]
		 get { } //Length: 8
		[Address(RVA = "0xE8D474", Offset = "0xE8D474", Length = "0x8")]
		[Token(Token = "0x6000D47")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000283")]
	public bool useGraphicAlpha
	{
		[Address(RVA = "0xE8D29C", Offset = "0xE8D29C", Length = "0x8")]
		[Token(Token = "0x6000D40")]
		 get { } //Length: 8
		[Address(RVA = "0xE8D2A4", Offset = "0xE8D2A4", Length = "0xC8")]
		[Token(Token = "0x6000D41")]
		 set { } //Length: 200
	}

	[Address(RVA = "0xE8DC58", Offset = "0xE8DC58", Length = "0x39C")]
	[Token(Token = "0x6000D4F")]
	private void _ApplyShadow(List<UIVertex> verts, Color color, ref int start, ref int end, Vector2 effectDistance, ShadowStyle style, bool useGraphicAlpha) { }

	[Address(RVA = "0xE8DFF4", Offset = "0xE8DFF4", Length = "0x3DC")]
	[Token(Token = "0x6000D50")]
	private void _ApplyShadowZeroAlloc(List<UIVertex> verts, Color color, ref int start, ref int end, float x, float y, bool useGraphicAlpha) { }

	[Address(RVA = "0xE8D394", Offset = "0xE8D394", Length = "0xB0")]
	[Token(Token = "0x6000D51")]
	private void _SetDirty() { }

	[Address(RVA = "0xE8E498", Offset = "0xE8E498", Length = "0xE0")]
	[Token(Token = "0x6000D53")]
	private static UIShadow() { }

	[Address(RVA = "0xE8E3D0", Offset = "0xE8E3D0", Length = "0xC8")]
	[Token(Token = "0x6000D52")]
	public UIShadow() { }

	[Address(RVA = "0xE8D36C", Offset = "0xE8D36C", Length = "0x8")]
	[Token(Token = "0x6000D42")]
	public float get_blur() { }

	[Address(RVA = "0xE8D444", Offset = "0xE8D444", Length = "0x8")]
	[Token(Token = "0x6000D44")]
	public float get_blurFactor() { }

	[Address(RVA = "0xE8D094", Offset = "0xE8D094", Length = "0xC")]
	[Token(Token = "0x6000D3C")]
	public Color get_effectColor() { }

	[Address(RVA = "0xE8D184", Offset = "0xE8D184", Length = "0x8")]
	[Token(Token = "0x6000D3E")]
	public Vector2 get_effectDistance() { }

	[Address(RVA = "0xE8D47C", Offset = "0xE8D47C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000D48")]
	public override int get_parameterIndex() { }

	[Address(RVA = "0xE8D48C", Offset = "0xE8D48C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000D4A")]
	public override ParameterTexture get_ptex() { }

	[Address(RVA = "0xE8D46C", Offset = "0xE8D46C", Length = "0x8")]
	[Token(Token = "0x6000D46")]
	public ShadowStyle get_style() { }

	[Address(RVA = "0xE8D29C", Offset = "0xE8D29C", Length = "0x8")]
	[Token(Token = "0x6000D40")]
	public bool get_useGraphicAlpha() { }

	[Address(RVA = "0xE8D59C", Offset = "0xE8D59C", Length = "0x6BC")]
	[Token(Token = "0x6000D4E")]
	public virtual void ModifyMesh(VertexHelper vh) { }

	[Address(RVA = "0xE8D564", Offset = "0xE8D564", Length = "0x38")]
	[Token(Token = "0x6000D4D")]
	protected virtual void OnDisable() { }

	[Address(RVA = "0xE8D49C", Offset = "0xE8D49C", Length = "0xC8")]
	[Token(Token = "0x6000D4C")]
	protected virtual void OnEnable() { }

	[Address(RVA = "0xE8D374", Offset = "0xE8D374", Length = "0x20")]
	[Token(Token = "0x6000D43")]
	public void set_blur(float value) { }

	[Address(RVA = "0xE8D44C", Offset = "0xE8D44C", Length = "0x20")]
	[Token(Token = "0x6000D45")]
	public void set_blurFactor(float value) { }

	[Address(RVA = "0xE8D0A0", Offset = "0xE8D0A0", Length = "0xE4")]
	[Token(Token = "0x6000D3D")]
	public void set_effectColor(Color value) { }

	[Address(RVA = "0xE8D18C", Offset = "0xE8D18C", Length = "0x110")]
	[Token(Token = "0x6000D3F")]
	public void set_effectDistance(Vector2 value) { }

	[Address(RVA = "0xE8D484", Offset = "0xE8D484", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000D49")]
	public override void set_parameterIndex(int value) { }

	[Address(RVA = "0xE8D494", Offset = "0xE8D494", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000D4B")]
	private void set_ptex(ParameterTexture value) { }

	[Address(RVA = "0xE8D474", Offset = "0xE8D474", Length = "0x8")]
	[Token(Token = "0x6000D47")]
	public void set_style(ShadowStyle value) { }

	[Address(RVA = "0xE8D2A4", Offset = "0xE8D2A4", Length = "0xC8")]
	[Token(Token = "0x6000D41")]
	public void set_useGraphicAlpha(bool value) { }

}

