namespace Coffee.UIExtensions;

[AddComponentMenu("UI/UIEffect/UIEffect", 1)]
[DisallowMultipleComponent]
[ExecuteInEditMode]
[RequireComponent(typeof(Graphic))]
[Token(Token = "0x200026E")]
public class UIEffect : UIEffectBase
{
	[Token(Token = "0x200026F")]
	internal enum BlurEx
	{
		None = 0,
		Ex = 1,
	}

	[Token(Token = "0x40009BA")]
	public const string shaderName = "UI/Hidden/UI-Effect"; //Field offset: 0x0
	[Token(Token = "0x40009BB")]
	private static readonly ParameterTexture _ptex; //Field offset: 0x0
	[FieldOffset(Offset = "0x5C")]
	[FormerlySerializedAs("m_ToneLevel")]
	[Range(0, 1)]
	[SerializeField]
	[Token(Token = "0x40009BC")]
	[Tooltip("Effect factor between 0(no effect) and 1(complete effect).")]
	private float m_EffectFactor; //Field offset: 0x5C
	[FieldOffset(Offset = "0x60")]
	[Range(0, 1)]
	[SerializeField]
	[Token(Token = "0x40009BD")]
	[Tooltip("Color effect factor between 0(no effect) and 1(complete effect).")]
	private float m_ColorFactor; //Field offset: 0x60
	[FieldOffset(Offset = "0x64")]
	[FormerlySerializedAs("m_Blur")]
	[Range(0, 1)]
	[SerializeField]
	[Token(Token = "0x40009BE")]
	[Tooltip("How far is the blurring from the graphic.")]
	private float m_BlurFactor; //Field offset: 0x64
	[FieldOffset(Offset = "0x68")]
	[FormerlySerializedAs("m_ToneMode")]
	[SerializeField]
	[Token(Token = "0x40009BF")]
	[Tooltip("Effect mode")]
	private EffectMode m_EffectMode; //Field offset: 0x68
	[FieldOffset(Offset = "0x6C")]
	[SerializeField]
	[Token(Token = "0x40009C0")]
	[Tooltip("Color effect mode")]
	private ColorMode m_ColorMode; //Field offset: 0x6C
	[FieldOffset(Offset = "0x70")]
	[SerializeField]
	[Token(Token = "0x40009C1")]
	[Tooltip("Blur effect mode")]
	private BlurMode m_BlurMode; //Field offset: 0x70
	[FieldOffset(Offset = "0x74")]
	[SerializeField]
	[Token(Token = "0x40009C2")]
	[Tooltip("Advanced blurring remove common artifacts in the blur effect for uGUI.")]
	private bool m_AdvancedBlur; //Field offset: 0x74
	[FieldOffset(Offset = "0x78")]
	[HideInInspector]
	[Obsolete]
	[Range(0, 1)]
	[SerializeField]
	[Token(Token = "0x40009C3")]
	private float m_ShadowBlur; //Field offset: 0x78
	[FieldOffset(Offset = "0x7C")]
	[HideInInspector]
	[Obsolete]
	[SerializeField]
	[Token(Token = "0x40009C4")]
	private ShadowStyle m_ShadowStyle; //Field offset: 0x7C
	[FieldOffset(Offset = "0x80")]
	[HideInInspector]
	[Obsolete]
	[SerializeField]
	[Token(Token = "0x40009C5")]
	private Color m_ShadowColor; //Field offset: 0x80
	[FieldOffset(Offset = "0x90")]
	[HideInInspector]
	[Obsolete]
	[SerializeField]
	[Token(Token = "0x40009C6")]
	private Vector2 m_EffectDistance; //Field offset: 0x90
	[FieldOffset(Offset = "0x98")]
	[HideInInspector]
	[Obsolete]
	[SerializeField]
	[Token(Token = "0x40009C7")]
	private bool m_UseGraphicAlpha; //Field offset: 0x98
	[FieldOffset(Offset = "0x9C")]
	[HideInInspector]
	[Obsolete]
	[SerializeField]
	[Token(Token = "0x40009C8")]
	private Color m_EffectColor; //Field offset: 0x9C
	[FieldOffset(Offset = "0xB0")]
	[HideInInspector]
	[Obsolete]
	[SerializeField]
	[Token(Token = "0x40009C9")]
	private List<AdditionalShadow> m_AdditionalShadows; //Field offset: 0xB0

	[Token(Token = "0x17000255")]
	public bool advancedBlur
	{
		[Address(RVA = "0xE89928", Offset = "0xE89928", Length = "0x48")]
		[Token(Token = "0x6000CCD")]
		 get { } //Length: 72
	}

	[Obsolete("Use blurFactor instead (UnityUpgradable) -> blurFactor")]
	[Token(Token = "0x1700024D")]
	public float blur
	{
		[Address(RVA = "0xE89A0C", Offset = "0xE89A0C", Length = "0x8")]
		[Token(Token = "0x6000CC2")]
		 get { } //Length: 8
		[Address(RVA = "0xE89A14", Offset = "0xE89A14", Length = "0x2C")]
		[Token(Token = "0x6000CC3")]
		 set { } //Length: 44
	}

	[Obsolete("Use effectFactor instead (UnityUpgradable) -> effectFactor")]
	[Token(Token = "0x1700024E")]
	public float blurFactor
	{
		[Address(RVA = "0xE89A40", Offset = "0xE89A40", Length = "0x8")]
		[Token(Token = "0x6000CC4")]
		 get { } //Length: 8
		[Address(RVA = "0xE89A48", Offset = "0xE89A48", Length = "0x2C")]
		[Token(Token = "0x6000CC5")]
		 set { } //Length: 44
	}

	[Token(Token = "0x17000252")]
	public BlurMode blurMode
	{
		[Address(RVA = "0xE89A8C", Offset = "0xE89A8C", Length = "0x8")]
		[Token(Token = "0x6000CC9")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700024C")]
	public float colorFactor
	{
		[Address(RVA = "0xE899D8", Offset = "0xE899D8", Length = "0x8")]
		[Token(Token = "0x6000CC0")]
		 get { } //Length: 8
		[Address(RVA = "0xE899E0", Offset = "0xE899E0", Length = "0x2C")]
		[Token(Token = "0x6000CC1")]
		 set { } //Length: 44
	}

	[Token(Token = "0x17000251")]
	public ColorMode colorMode
	{
		[Address(RVA = "0xE89A84", Offset = "0xE89A84", Length = "0x8")]
		[Token(Token = "0x6000CC8")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000253")]
	public Color effectColor
	{
		[Address(RVA = "0xE89A94", Offset = "0xE89A94", Length = "0x38")]
		[Token(Token = "0x6000CCA")]
		 get { } //Length: 56
		[Address(RVA = "0xE89ACC", Offset = "0xE89ACC", Length = "0x7C")]
		[Token(Token = "0x6000CCB")]
		 set { } //Length: 124
	}

	[Token(Token = "0x1700024B")]
	public float effectFactor
	{
		[Address(RVA = "0xE899A4", Offset = "0xE899A4", Length = "0x8")]
		[Token(Token = "0x6000CBE")]
		 get { } //Length: 8
		[Address(RVA = "0xE899AC", Offset = "0xE899AC", Length = "0x2C")]
		[Token(Token = "0x6000CBF")]
		 set { } //Length: 44
	}

	[Token(Token = "0x17000250")]
	public EffectMode effectMode
	{
		[Address(RVA = "0xE89A7C", Offset = "0xE89A7C", Length = "0x8")]
		[Token(Token = "0x6000CC7")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000254")]
	public virtual ParameterTexture ptex
	{
		[Address(RVA = "0xE89B48", Offset = "0xE89B48", Length = "0x58")]
		[Token(Token = "0x6000CCC")]
		 get { } //Length: 88
	}

	[Token(Token = "0x17000249")]
	public virtual AdditionalCanvasShaderChannels requiredChannels
	{
		[Address(RVA = "0xE89914", Offset = "0xE89914", Length = "0x14")]
		[Token(Token = "0x6000CBB")]
		 get { } //Length: 20
	}

	[Obsolete("Use effectFactor instead (UnityUpgradable) -> effectFactor")]
	[Token(Token = "0x1700024A")]
	public float toneLevel
	{
		[Address(RVA = "0xE89970", Offset = "0xE89970", Length = "0x8")]
		[Token(Token = "0x6000CBC")]
		 get { } //Length: 8
		[Address(RVA = "0xE89978", Offset = "0xE89978", Length = "0x2C")]
		[Token(Token = "0x6000CBD")]
		 set { } //Length: 44
	}

	[Obsolete("Use effectMode instead (UnityUpgradable) -> effectMode")]
	[Token(Token = "0x1700024F")]
	public EffectMode toneMode
	{
		[Address(RVA = "0xE89A74", Offset = "0xE89A74", Length = "0x8")]
		[Token(Token = "0x6000CC6")]
		 get { } //Length: 8
	}

	[Address(RVA = "0xE8A730", Offset = "0xE8A730", Length = "0x94")]
	[Token(Token = "0x6000CD2")]
	private static UIEffect() { }

	[Address(RVA = "0xE8A658", Offset = "0xE8A658", Length = "0xD8")]
	[Token(Token = "0x6000CD1")]
	public UIEffect() { }

	[Address(RVA = "0xE89928", Offset = "0xE89928", Length = "0x48")]
	[Token(Token = "0x6000CCD")]
	public bool get_advancedBlur() { }

	[Address(RVA = "0xE89A0C", Offset = "0xE89A0C", Length = "0x8")]
	[Token(Token = "0x6000CC2")]
	public float get_blur() { }

	[Address(RVA = "0xE89A40", Offset = "0xE89A40", Length = "0x8")]
	[Token(Token = "0x6000CC4")]
	public float get_blurFactor() { }

	[Address(RVA = "0xE89A8C", Offset = "0xE89A8C", Length = "0x8")]
	[Token(Token = "0x6000CC9")]
	public BlurMode get_blurMode() { }

	[Address(RVA = "0xE899D8", Offset = "0xE899D8", Length = "0x8")]
	[Token(Token = "0x6000CC0")]
	public float get_colorFactor() { }

	[Address(RVA = "0xE89A84", Offset = "0xE89A84", Length = "0x8")]
	[Token(Token = "0x6000CC8")]
	public ColorMode get_colorMode() { }

	[Address(RVA = "0xE89A94", Offset = "0xE89A94", Length = "0x38")]
	[Token(Token = "0x6000CCA")]
	public Color get_effectColor() { }

	[Address(RVA = "0xE899A4", Offset = "0xE899A4", Length = "0x8")]
	[Token(Token = "0x6000CBE")]
	public float get_effectFactor() { }

	[Address(RVA = "0xE89A7C", Offset = "0xE89A7C", Length = "0x8")]
	[Token(Token = "0x6000CC7")]
	public EffectMode get_effectMode() { }

	[Address(RVA = "0xE89B48", Offset = "0xE89B48", Length = "0x58")]
	[Token(Token = "0x6000CCC")]
	public virtual ParameterTexture get_ptex() { }

	[Address(RVA = "0xE89914", Offset = "0xE89914", Length = "0x14")]
	[Token(Token = "0x6000CBB")]
	public virtual AdditionalCanvasShaderChannels get_requiredChannels() { }

	[Address(RVA = "0xE89970", Offset = "0xE89970", Length = "0x8")]
	[Token(Token = "0x6000CBC")]
	public float get_toneLevel() { }

	[Address(RVA = "0xE89A74", Offset = "0xE89A74", Length = "0x8")]
	[Token(Token = "0x6000CC6")]
	public EffectMode get_toneMode() { }

	[Address(RVA = "0xE8A38C", Offset = "0xE8A38C", Length = "0x1C4")]
	[Token(Token = "0x6000CD0")]
	private static void GetBounds(List<UIVertex> verts, int start, int count, ref Rect posBounds, ref Rect uvBounds, bool global) { }

	[Address(RVA = "0xE89BA0", Offset = "0xE89BA0", Length = "0x7EC")]
	[Token(Token = "0x6000CCE")]
	public virtual void ModifyMesh(VertexHelper vh) { }

	[Address(RVA = "0xE89A14", Offset = "0xE89A14", Length = "0x2C")]
	[Token(Token = "0x6000CC3")]
	public void set_blur(float value) { }

	[Address(RVA = "0xE89A48", Offset = "0xE89A48", Length = "0x2C")]
	[Token(Token = "0x6000CC5")]
	public void set_blurFactor(float value) { }

	[Address(RVA = "0xE899E0", Offset = "0xE899E0", Length = "0x2C")]
	[Token(Token = "0x6000CC1")]
	public void set_colorFactor(float value) { }

	[Address(RVA = "0xE89ACC", Offset = "0xE89ACC", Length = "0x7C")]
	[Token(Token = "0x6000CCB")]
	public void set_effectColor(Color value) { }

	[Address(RVA = "0xE899AC", Offset = "0xE899AC", Length = "0x2C")]
	[Token(Token = "0x6000CBF")]
	public void set_effectFactor(float value) { }

	[Address(RVA = "0xE89978", Offset = "0xE89978", Length = "0x2C")]
	[Token(Token = "0x6000CBD")]
	public void set_toneLevel(float value) { }

	[Address(RVA = "0xE8A550", Offset = "0xE8A550", Length = "0x108")]
	[Token(Token = "0x6000CCF")]
	protected virtual void SetDirty() { }

}

