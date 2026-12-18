namespace Coffee.UIExtensions;

[AddComponentMenu("UI/MeshEffectForTextMeshPro/UIGradient", 101)]
[DisallowMultipleComponent]
[Token(Token = "0x2000274")]
public class UIGradient : BaseMeshEffect
{
	[Token(Token = "0x2000275")]
	internal enum Direction
	{
		Horizontal = 0,
		Vertical = 1,
		Angle = 2,
		Diagonal = 3,
	}

	[Token(Token = "0x2000276")]
	internal enum GradientStyle
	{
		Rect = 0,
		Fit = 1,
		Split = 2,
	}

	[Token(Token = "0x2000277")]
	private struct Matrix2x3
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000A04")]
		public float m00; //Field offset: 0x0
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000A05")]
		public float m01; //Field offset: 0x4
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000A06")]
		public float m02; //Field offset: 0x8
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000A07")]
		public float m10; //Field offset: 0xC
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000A08")]
		public float m11; //Field offset: 0x10
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000A09")]
		public float m12; //Field offset: 0x14

		[Address(RVA = "0xE8C60C", Offset = "0xE8C60C", Length = "0x5C")]
		[Token(Token = "0x6000D2B")]
		public Matrix2x3(Rect rect, float cos, float sin) { }

		[Address(RVA = "0xE8C668", Offset = "0xE8C668", Length = "0x34")]
		[Token(Token = "0x6000D2C")]
		public static Vector2 op_Multiply(Matrix2x3 m, Vector2 v) { }

	}

	[Token(Token = "0x40009FA")]
	private static readonly Vector2[] s_SplitedCharacterPosition; //Field offset: 0x0
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	[Token(Token = "0x40009EF")]
	[Tooltip("Gradient Direction.")]
	private Direction m_Direction; //Field offset: 0x48
	[FieldOffset(Offset = "0x4C")]
	[SerializeField]
	[Token(Token = "0x40009F0")]
	[Tooltip("Color1: Top or Left.")]
	private Color m_Color1; //Field offset: 0x4C
	[FieldOffset(Offset = "0x5C")]
	[SerializeField]
	[Token(Token = "0x40009F1")]
	[Tooltip("Color2: Bottom or Right.")]
	private Color m_Color2; //Field offset: 0x5C
	[FieldOffset(Offset = "0x6C")]
	[SerializeField]
	[Token(Token = "0x40009F2")]
	[Tooltip("Color3: For diagonal.")]
	private Color m_Color3; //Field offset: 0x6C
	[FieldOffset(Offset = "0x7C")]
	[SerializeField]
	[Token(Token = "0x40009F3")]
	[Tooltip("Color4: For diagonal.")]
	private Color m_Color4; //Field offset: 0x7C
	[FieldOffset(Offset = "0x8C")]
	[Range(-180, 180)]
	[SerializeField]
	[Token(Token = "0x40009F4")]
	[Tooltip("Gradient rotation.")]
	private float m_Rotation; //Field offset: 0x8C
	[FieldOffset(Offset = "0x90")]
	[Range(-1, 1)]
	[SerializeField]
	[Token(Token = "0x40009F5")]
	[Tooltip("Gradient offset for Horizontal, Vertical or Angle.")]
	private float m_Offset1; //Field offset: 0x90
	[FieldOffset(Offset = "0x94")]
	[Range(-1, 1)]
	[SerializeField]
	[Token(Token = "0x40009F6")]
	[Tooltip("Gradient offset for Diagonal.")]
	private float m_Offset2; //Field offset: 0x94
	[FieldOffset(Offset = "0x98")]
	[SerializeField]
	[Token(Token = "0x40009F7")]
	[Tooltip("Gradient style for Text.")]
	private GradientStyle m_GradientStyle; //Field offset: 0x98
	[FieldOffset(Offset = "0x9C")]
	[SerializeField]
	[Token(Token = "0x40009F8")]
	[Tooltip("Color space to correct color.")]
	private ColorSpace m_ColorSpace; //Field offset: 0x9C
	[FieldOffset(Offset = "0xA0")]
	[SerializeField]
	[Token(Token = "0x40009F9")]
	[Tooltip("Ignore aspect ratio.")]
	private bool m_IgnoreAspectRatio; //Field offset: 0xA0

	[Token(Token = "0x17000271")]
	public Color color1
	{
		[Address(RVA = "0xE8BC88", Offset = "0xE8BC88", Length = "0xC")]
		[Token(Token = "0x6000D14")]
		 get { } //Length: 12
		[Address(RVA = "0xE8BC94", Offset = "0xE8BC94", Length = "0x60")]
		[Token(Token = "0x6000D15")]
		 set { } //Length: 96
	}

	[Token(Token = "0x17000272")]
	public Color color2
	{
		[Address(RVA = "0xE8BCF4", Offset = "0xE8BCF4", Length = "0xC")]
		[Token(Token = "0x6000D16")]
		 get { } //Length: 12
		[Address(RVA = "0xE8BD00", Offset = "0xE8BD00", Length = "0x60")]
		[Token(Token = "0x6000D17")]
		 set { } //Length: 96
	}

	[Token(Token = "0x17000273")]
	public Color color3
	{
		[Address(RVA = "0xE8BD60", Offset = "0xE8BD60", Length = "0xC")]
		[Token(Token = "0x6000D18")]
		 get { } //Length: 12
		[Address(RVA = "0xE8BD6C", Offset = "0xE8BD6C", Length = "0x60")]
		[Token(Token = "0x6000D19")]
		 set { } //Length: 96
	}

	[Token(Token = "0x17000274")]
	public Color color4
	{
		[Address(RVA = "0xE8BDCC", Offset = "0xE8BDCC", Length = "0xC")]
		[Token(Token = "0x6000D1A")]
		 get { } //Length: 12
		[Address(RVA = "0xE8BDD8", Offset = "0xE8BDD8", Length = "0x60")]
		[Token(Token = "0x6000D1B")]
		 set { } //Length: 96
	}

	[Token(Token = "0x17000279")]
	public ColorSpace colorSpace
	{
		[Address(RVA = "0xE8BFB0", Offset = "0xE8BFB0", Length = "0x8")]
		[Token(Token = "0x6000D24")]
		 get { } //Length: 8
		[Address(RVA = "0xE8BFB8", Offset = "0xE8BFB8", Length = "0x28")]
		[Token(Token = "0x6000D25")]
		 set { } //Length: 40
	}

	[Token(Token = "0x17000270")]
	public Direction direction
	{
		[Address(RVA = "0xE8BC58", Offset = "0xE8BC58", Length = "0x8")]
		[Token(Token = "0x6000D12")]
		 get { } //Length: 8
		[Address(RVA = "0xE8BC60", Offset = "0xE8BC60", Length = "0x28")]
		[Token(Token = "0x6000D13")]
		 set { } //Length: 40
	}

	[Token(Token = "0x17000278")]
	public GradientStyle gradientStyle
	{
		[Address(RVA = "0xE8BF80", Offset = "0xE8BF80", Length = "0x8")]
		[Token(Token = "0x6000D22")]
		 get { } //Length: 8
		[Address(RVA = "0xE8BF88", Offset = "0xE8BF88", Length = "0x28")]
		[Token(Token = "0x6000D23")]
		 set { } //Length: 40
	}

	[Token(Token = "0x1700027A")]
	public bool ignoreAspectRatio
	{
		[Address(RVA = "0xE8BFE0", Offset = "0xE8BFE0", Length = "0x8")]
		[Token(Token = "0x6000D26")]
		 get { } //Length: 8
		[Address(RVA = "0xE8BFE8", Offset = "0xE8BFE8", Length = "0x28")]
		[Token(Token = "0x6000D27")]
		 set { } //Length: 40
	}

	[Token(Token = "0x17000276")]
	public float offset
	{
		[Address(RVA = "0xE8BF1C", Offset = "0xE8BF1C", Length = "0x8")]
		[Token(Token = "0x6000D1E")]
		 get { } //Length: 8
		[Address(RVA = "0xE8BF24", Offset = "0xE8BF24", Length = "0x24")]
		[Token(Token = "0x6000D1F")]
		 set { } //Length: 36
	}

	[Token(Token = "0x17000277")]
	public Vector2 offset2
	{
		[Address(RVA = "0xE8BF48", Offset = "0xE8BF48", Length = "0x8")]
		[Token(Token = "0x6000D20")]
		 get { } //Length: 8
		[Address(RVA = "0xE8BF50", Offset = "0xE8BF50", Length = "0x30")]
		[Token(Token = "0x6000D21")]
		 set { } //Length: 48
	}

	[Token(Token = "0x17000275")]
	public float rotation
	{
		[Address(RVA = "0xE8BE38", Offset = "0xE8BE38", Length = "0x2C")]
		[Token(Token = "0x6000D1C")]
		 get { } //Length: 44
		[Address(RVA = "0xE8BE64", Offset = "0xE8BE64", Length = "0xB8")]
		[Token(Token = "0x6000D1D")]
		 set { } //Length: 184
	}

	[Token(Token = "0x1700026F")]
	public Graphic targetGraphic
	{
		[Address(RVA = "0xE8BC34", Offset = "0xE8BC34", Length = "0x24")]
		[Token(Token = "0x6000D11")]
		 get { } //Length: 36
	}

	[Address(RVA = "0xE8C714", Offset = "0xE8C714", Length = "0x16C")]
	[Token(Token = "0x6000D2A")]
	private static UIGradient() { }

	[Address(RVA = "0xE8C69C", Offset = "0xE8C69C", Length = "0x78")]
	[Token(Token = "0x6000D29")]
	public UIGradient() { }

	[Address(RVA = "0xE8BC88", Offset = "0xE8BC88", Length = "0xC")]
	[Token(Token = "0x6000D14")]
	public Color get_color1() { }

	[Address(RVA = "0xE8BCF4", Offset = "0xE8BCF4", Length = "0xC")]
	[Token(Token = "0x6000D16")]
	public Color get_color2() { }

	[Address(RVA = "0xE8BD60", Offset = "0xE8BD60", Length = "0xC")]
	[Token(Token = "0x6000D18")]
	public Color get_color3() { }

	[Address(RVA = "0xE8BDCC", Offset = "0xE8BDCC", Length = "0xC")]
	[Token(Token = "0x6000D1A")]
	public Color get_color4() { }

	[Address(RVA = "0xE8BFB0", Offset = "0xE8BFB0", Length = "0x8")]
	[Token(Token = "0x6000D24")]
	public ColorSpace get_colorSpace() { }

	[Address(RVA = "0xE8BC58", Offset = "0xE8BC58", Length = "0x8")]
	[Token(Token = "0x6000D12")]
	public Direction get_direction() { }

	[Address(RVA = "0xE8BF80", Offset = "0xE8BF80", Length = "0x8")]
	[Token(Token = "0x6000D22")]
	public GradientStyle get_gradientStyle() { }

	[Address(RVA = "0xE8BFE0", Offset = "0xE8BFE0", Length = "0x8")]
	[Token(Token = "0x6000D26")]
	public bool get_ignoreAspectRatio() { }

	[Address(RVA = "0xE8BF1C", Offset = "0xE8BF1C", Length = "0x8")]
	[Token(Token = "0x6000D1E")]
	public float get_offset() { }

	[Address(RVA = "0xE8BF48", Offset = "0xE8BF48", Length = "0x8")]
	[Token(Token = "0x6000D20")]
	public Vector2 get_offset2() { }

	[Address(RVA = "0xE8BE38", Offset = "0xE8BE38", Length = "0x2C")]
	[Token(Token = "0x6000D1C")]
	public float get_rotation() { }

	[Address(RVA = "0xE8BC34", Offset = "0xE8BC34", Length = "0x24")]
	[Token(Token = "0x6000D11")]
	public Graphic get_targetGraphic() { }

	[Address(RVA = "0xE8C010", Offset = "0xE8C010", Length = "0x5FC")]
	[Token(Token = "0x6000D28")]
	public virtual void ModifyMesh(VertexHelper vh) { }

	[Address(RVA = "0xE8BC94", Offset = "0xE8BC94", Length = "0x60")]
	[Token(Token = "0x6000D15")]
	public void set_color1(Color value) { }

	[Address(RVA = "0xE8BD00", Offset = "0xE8BD00", Length = "0x60")]
	[Token(Token = "0x6000D17")]
	public void set_color2(Color value) { }

	[Address(RVA = "0xE8BD6C", Offset = "0xE8BD6C", Length = "0x60")]
	[Token(Token = "0x6000D19")]
	public void set_color3(Color value) { }

	[Address(RVA = "0xE8BDD8", Offset = "0xE8BDD8", Length = "0x60")]
	[Token(Token = "0x6000D1B")]
	public void set_color4(Color value) { }

	[Address(RVA = "0xE8BFB8", Offset = "0xE8BFB8", Length = "0x28")]
	[Token(Token = "0x6000D25")]
	public void set_colorSpace(ColorSpace value) { }

	[Address(RVA = "0xE8BC60", Offset = "0xE8BC60", Length = "0x28")]
	[Token(Token = "0x6000D13")]
	public void set_direction(Direction value) { }

	[Address(RVA = "0xE8BF88", Offset = "0xE8BF88", Length = "0x28")]
	[Token(Token = "0x6000D23")]
	public void set_gradientStyle(GradientStyle value) { }

	[Address(RVA = "0xE8BFE8", Offset = "0xE8BFE8", Length = "0x28")]
	[Token(Token = "0x6000D27")]
	public void set_ignoreAspectRatio(bool value) { }

	[Address(RVA = "0xE8BF24", Offset = "0xE8BF24", Length = "0x24")]
	[Token(Token = "0x6000D1F")]
	public void set_offset(float value) { }

	[Address(RVA = "0xE8BF50", Offset = "0xE8BF50", Length = "0x30")]
	[Token(Token = "0x6000D21")]
	public void set_offset2(Vector2 value) { }

	[Address(RVA = "0xE8BE64", Offset = "0xE8BE64", Length = "0xB8")]
	[Token(Token = "0x6000D1D")]
	public void set_rotation(float value) { }

}

