namespace UnityEngine.UI;

[Token(Token = "0x200000B")]
public struct ColorBlock : IEquatable<ColorBlock>
{
	[Token(Token = "0x400002C")]
	public static ColorBlock defaultColorBlock; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[FormerlySerializedAs("normalColor")]
	[SerializeField]
	[Token(Token = "0x4000025")]
	private Color m_NormalColor; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[FormerlySerializedAs("highlightedColor")]
	[SerializeField]
	[Token(Token = "0x4000026")]
	private Color m_HighlightedColor; //Field offset: 0x10
	[FieldOffset(Offset = "0x20")]
	[FormerlySerializedAs("pressedColor")]
	[SerializeField]
	[Token(Token = "0x4000027")]
	private Color m_PressedColor; //Field offset: 0x20
	[FieldOffset(Offset = "0x30")]
	[FormerlySerializedAs("m_HighlightedColor")]
	[SerializeField]
	[Token(Token = "0x4000028")]
	private Color m_SelectedColor; //Field offset: 0x30
	[FieldOffset(Offset = "0x40")]
	[FormerlySerializedAs("disabledColor")]
	[SerializeField]
	[Token(Token = "0x4000029")]
	private Color m_DisabledColor; //Field offset: 0x40
	[FieldOffset(Offset = "0x50")]
	[Range(1, 5)]
	[SerializeField]
	[Token(Token = "0x400002A")]
	private float m_ColorMultiplier; //Field offset: 0x50
	[FieldOffset(Offset = "0x54")]
	[FormerlySerializedAs("fadeDuration")]
	[SerializeField]
	[Token(Token = "0x400002B")]
	private float m_FadeDuration; //Field offset: 0x54

	[Token(Token = "0x17000010")]
	public float colorMultiplier
	{
		[Address(RVA = "0x1B0D318", Offset = "0x1B0D318", Length = "0x8")]
		[Token(Token = "0x6000041")]
		 get { } //Length: 8
		[Address(RVA = "0x1B0D320", Offset = "0x1B0D320", Length = "0x8")]
		[Token(Token = "0x6000042")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700000F")]
	public Color disabledColor
	{
		[Address(RVA = "0x1B0D300", Offset = "0x1B0D300", Length = "0xC")]
		[Token(Token = "0x600003F")]
		 get { } //Length: 12
		[Address(RVA = "0x1B0D30C", Offset = "0x1B0D30C", Length = "0xC")]
		[Token(Token = "0x6000040")]
		 set { } //Length: 12
	}

	[Token(Token = "0x17000011")]
	public float fadeDuration
	{
		[Address(RVA = "0x1B0D328", Offset = "0x1B0D328", Length = "0x8")]
		[Token(Token = "0x6000043")]
		 get { } //Length: 8
		[Address(RVA = "0x1B0D330", Offset = "0x1B0D330", Length = "0x8")]
		[Token(Token = "0x6000044")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700000C")]
	public Color highlightedColor
	{
		[Address(RVA = "0x1B0D2B8", Offset = "0x1B0D2B8", Length = "0xC")]
		[Token(Token = "0x6000039")]
		 get { } //Length: 12
		[Address(RVA = "0x1B0D2C4", Offset = "0x1B0D2C4", Length = "0xC")]
		[Token(Token = "0x600003A")]
		 set { } //Length: 12
	}

	[Token(Token = "0x1700000B")]
	public Color normalColor
	{
		[Address(RVA = "0x1B0D2A0", Offset = "0x1B0D2A0", Length = "0xC")]
		[Token(Token = "0x6000037")]
		 get { } //Length: 12
		[Address(RVA = "0x1B0D2AC", Offset = "0x1B0D2AC", Length = "0xC")]
		[Token(Token = "0x6000038")]
		 set { } //Length: 12
	}

	[Token(Token = "0x1700000D")]
	public Color pressedColor
	{
		[Address(RVA = "0x1B0D2D0", Offset = "0x1B0D2D0", Length = "0xC")]
		[Token(Token = "0x600003B")]
		 get { } //Length: 12
		[Address(RVA = "0x1B0D2DC", Offset = "0x1B0D2DC", Length = "0xC")]
		[Token(Token = "0x600003C")]
		 set { } //Length: 12
	}

	[Token(Token = "0x1700000E")]
	public Color selectedColor
	{
		[Address(RVA = "0x1B0D2E8", Offset = "0x1B0D2E8", Length = "0xC")]
		[Token(Token = "0x600003D")]
		 get { } //Length: 12
		[Address(RVA = "0x1B0D2F4", Offset = "0x1B0D2F4", Length = "0xC")]
		[Token(Token = "0x600003E")]
		 set { } //Length: 12
	}

	[Address(RVA = "0x1B0D338", Offset = "0x1B0D338", Length = "0x78")]
	[Token(Token = "0x6000045")]
	private static ColorBlock() { }

	[Address(RVA = "0x1B0D470", Offset = "0x1B0D470", Length = "0x1F8")]
	[Token(Token = "0x6000047")]
	public override bool Equals(ColorBlock other) { }

	[Address(RVA = "0x1B0D3B0", Offset = "0x1B0D3B0", Length = "0xC0")]
	[Token(Token = "0x6000046")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1B0D318", Offset = "0x1B0D318", Length = "0x8")]
	[Token(Token = "0x6000041")]
	public float get_colorMultiplier() { }

	[Address(RVA = "0x1B0D300", Offset = "0x1B0D300", Length = "0xC")]
	[Token(Token = "0x600003F")]
	public Color get_disabledColor() { }

	[Address(RVA = "0x1B0D328", Offset = "0x1B0D328", Length = "0x8")]
	[Token(Token = "0x6000043")]
	public float get_fadeDuration() { }

	[Address(RVA = "0x1B0D2B8", Offset = "0x1B0D2B8", Length = "0xC")]
	[Token(Token = "0x6000039")]
	public Color get_highlightedColor() { }

	[Address(RVA = "0x1B0D2A0", Offset = "0x1B0D2A0", Length = "0xC")]
	[Token(Token = "0x6000037")]
	public Color get_normalColor() { }

	[Address(RVA = "0x1B0D2D0", Offset = "0x1B0D2D0", Length = "0xC")]
	[Token(Token = "0x600003B")]
	public Color get_pressedColor() { }

	[Address(RVA = "0x1B0D2E8", Offset = "0x1B0D2E8", Length = "0xC")]
	[Token(Token = "0x600003D")]
	public Color get_selectedColor() { }

	[Address(RVA = "0x1B0D774", Offset = "0x1B0D774", Length = "0x6C")]
	[Token(Token = "0x600004A")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1B0D668", Offset = "0x1B0D668", Length = "0x84")]
	[Token(Token = "0x6000048")]
	public static bool op_Equality(ColorBlock point1, ColorBlock point2) { }

	[Address(RVA = "0x1B0D6EC", Offset = "0x1B0D6EC", Length = "0x88")]
	[Token(Token = "0x6000049")]
	public static bool op_Inequality(ColorBlock point1, ColorBlock point2) { }

	[Address(RVA = "0x1B0D320", Offset = "0x1B0D320", Length = "0x8")]
	[Token(Token = "0x6000042")]
	public void set_colorMultiplier(float value) { }

	[Address(RVA = "0x1B0D30C", Offset = "0x1B0D30C", Length = "0xC")]
	[Token(Token = "0x6000040")]
	public void set_disabledColor(Color value) { }

	[Address(RVA = "0x1B0D330", Offset = "0x1B0D330", Length = "0x8")]
	[Token(Token = "0x6000044")]
	public void set_fadeDuration(float value) { }

	[Address(RVA = "0x1B0D2C4", Offset = "0x1B0D2C4", Length = "0xC")]
	[Token(Token = "0x600003A")]
	public void set_highlightedColor(Color value) { }

	[Address(RVA = "0x1B0D2AC", Offset = "0x1B0D2AC", Length = "0xC")]
	[Token(Token = "0x6000038")]
	public void set_normalColor(Color value) { }

	[Address(RVA = "0x1B0D2DC", Offset = "0x1B0D2DC", Length = "0xC")]
	[Token(Token = "0x600003C")]
	public void set_pressedColor(Color value) { }

	[Address(RVA = "0x1B0D2F4", Offset = "0x1B0D2F4", Length = "0xC")]
	[Token(Token = "0x600003E")]
	public void set_selectedColor(Color value) { }

}

