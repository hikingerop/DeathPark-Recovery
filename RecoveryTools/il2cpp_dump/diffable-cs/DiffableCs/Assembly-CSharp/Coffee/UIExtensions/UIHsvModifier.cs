namespace Coffee.UIExtensions;

[AddComponentMenu("UI/UIEffect/UIHsvModifier", 4)]
[Token(Token = "0x2000278")]
public class UIHsvModifier : UIEffectBase
{
	[Token(Token = "0x4000A0A")]
	public const string shaderName = "UI/Hidden/UI-Effect-HSV"; //Field offset: 0x0
	[Token(Token = "0x4000A0B")]
	private static readonly ParameterTexture _ptex; //Field offset: 0x0
	[ColorUsage(False)]
	[FieldOffset(Offset = "0x5C")]
	[Header("Target")]
	[SerializeField]
	[Token(Token = "0x4000A0C")]
	[Tooltip("Target color to affect hsv shift.")]
	private Color m_TargetColor; //Field offset: 0x5C
	[FieldOffset(Offset = "0x6C")]
	[Range(0, 1)]
	[SerializeField]
	[Token(Token = "0x4000A0D")]
	[Tooltip("Color range to affect hsv shift [0 ~ 1].")]
	private float m_Range; //Field offset: 0x6C
	[FieldOffset(Offset = "0x70")]
	[Header("Adjustment")]
	[Range(-0.5, 0.5)]
	[SerializeField]
	[Token(Token = "0x4000A0E")]
	[Tooltip("Hue shift [-0.5 ~ 0.5].")]
	private float m_Hue; //Field offset: 0x70
	[FieldOffset(Offset = "0x74")]
	[Range(-0.5, 0.5)]
	[SerializeField]
	[Token(Token = "0x4000A0F")]
	[Tooltip("Saturation shift [-0.5 ~ 0.5].")]
	private float m_Saturation; //Field offset: 0x74
	[FieldOffset(Offset = "0x78")]
	[Range(-0.5, 0.5)]
	[SerializeField]
	[Token(Token = "0x4000A10")]
	[Tooltip("Value shift [-0.5 ~ 0.5].")]
	private float m_Value; //Field offset: 0x78

	[Token(Token = "0x1700027F")]
	public float hue
	{
		[Address(RVA = "0xE8CB68", Offset = "0xE8CB68", Length = "0x8")]
		[Token(Token = "0x6000D35")]
		 get { } //Length: 8
		[Address(RVA = "0xE8CB70", Offset = "0xE8CB70", Length = "0xCC")]
		[Token(Token = "0x6000D36")]
		 set { } //Length: 204
	}

	[Token(Token = "0x17000280")]
	public virtual ParameterTexture ptex
	{
		[Address(RVA = "0xE8CC3C", Offset = "0xE8CC3C", Length = "0x58")]
		[Token(Token = "0x6000D37")]
		 get { } //Length: 88
	}

	[Token(Token = "0x1700027C")]
	public float range
	{
		[Address(RVA = "0xE8C8EC", Offset = "0xE8C8EC", Length = "0x8")]
		[Token(Token = "0x6000D2F")]
		 get { } //Length: 8
		[Address(RVA = "0xE8C8F4", Offset = "0xE8C8F4", Length = "0xCC")]
		[Token(Token = "0x6000D30")]
		 set { } //Length: 204
	}

	[Token(Token = "0x1700027D")]
	public float saturation
	{
		[Address(RVA = "0xE8C9C0", Offset = "0xE8C9C0", Length = "0x8")]
		[Token(Token = "0x6000D31")]
		 get { } //Length: 8
		[Address(RVA = "0xE8C9C8", Offset = "0xE8C9C8", Length = "0xCC")]
		[Token(Token = "0x6000D32")]
		 set { } //Length: 204
	}

	[Token(Token = "0x1700027B")]
	public Color targetColor
	{
		[Address(RVA = "0xE8C880", Offset = "0xE8C880", Length = "0xC")]
		[Token(Token = "0x6000D2D")]
		 get { } //Length: 12
		[Address(RVA = "0xE8C88C", Offset = "0xE8C88C", Length = "0x60")]
		[Token(Token = "0x6000D2E")]
		 set { } //Length: 96
	}

	[Token(Token = "0x1700027E")]
	public float value
	{
		[Address(RVA = "0xE8CA94", Offset = "0xE8CA94", Length = "0x8")]
		[Token(Token = "0x6000D33")]
		 get { } //Length: 8
		[Address(RVA = "0xE8CA9C", Offset = "0xE8CA9C", Length = "0xCC")]
		[Token(Token = "0x6000D34")]
		 set { } //Length: 204
	}

	[Address(RVA = "0xE8D000", Offset = "0xE8D000", Length = "0x94")]
	[Token(Token = "0x6000D3B")]
	private static UIHsvModifier() { }

	[Address(RVA = "0xE8CF94", Offset = "0xE8CF94", Length = "0x6C")]
	[Token(Token = "0x6000D3A")]
	public UIHsvModifier() { }

	[Address(RVA = "0xE8CB68", Offset = "0xE8CB68", Length = "0x8")]
	[Token(Token = "0x6000D35")]
	public float get_hue() { }

	[Address(RVA = "0xE8CC3C", Offset = "0xE8CC3C", Length = "0x58")]
	[Token(Token = "0x6000D37")]
	public virtual ParameterTexture get_ptex() { }

	[Address(RVA = "0xE8C8EC", Offset = "0xE8C8EC", Length = "0x8")]
	[Token(Token = "0x6000D2F")]
	public float get_range() { }

	[Address(RVA = "0xE8C9C0", Offset = "0xE8C9C0", Length = "0x8")]
	[Token(Token = "0x6000D31")]
	public float get_saturation() { }

	[Address(RVA = "0xE8C880", Offset = "0xE8C880", Length = "0xC")]
	[Token(Token = "0x6000D2D")]
	public Color get_targetColor() { }

	[Address(RVA = "0xE8CA94", Offset = "0xE8CA94", Length = "0x8")]
	[Token(Token = "0x6000D33")]
	public float get_value() { }

	[Address(RVA = "0xE8CC94", Offset = "0xE8CC94", Length = "0x108")]
	[Token(Token = "0x6000D38")]
	public virtual void ModifyMesh(VertexHelper vh) { }

	[Address(RVA = "0xE8CB70", Offset = "0xE8CB70", Length = "0xCC")]
	[Token(Token = "0x6000D36")]
	public void set_hue(float value) { }

	[Address(RVA = "0xE8C8F4", Offset = "0xE8C8F4", Length = "0xCC")]
	[Token(Token = "0x6000D30")]
	public void set_range(float value) { }

	[Address(RVA = "0xE8C9C8", Offset = "0xE8C9C8", Length = "0xCC")]
	[Token(Token = "0x6000D32")]
	public void set_saturation(float value) { }

	[Address(RVA = "0xE8C88C", Offset = "0xE8C88C", Length = "0x60")]
	[Token(Token = "0x6000D2E")]
	public void set_targetColor(Color value) { }

	[Address(RVA = "0xE8CA9C", Offset = "0xE8CA9C", Length = "0xCC")]
	[Token(Token = "0x6000D34")]
	public void set_value(float value) { }

	[Address(RVA = "0xE8CD9C", Offset = "0xE8CD9C", Length = "0x1F8")]
	[Token(Token = "0x6000D39")]
	protected virtual void SetDirty() { }

}

