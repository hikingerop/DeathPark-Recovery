namespace UnityEngine.UIElements;

[Token(Token = "0x2000141")]
public class Scroller : VisualElement
{
	[Token(Token = "0x2000142")]
	private class ScrollerSlider : Slider
	{

		[Address(RVA = "0x1C5BA9C", Offset = "0x1C5BA9C", Length = "0x90")]
		[Token(Token = "0x60009F3")]
		public ScrollerSlider(float start, float end, SliderDirection direction, float pageSize) { }

		[Address(RVA = "0x1C5C094", Offset = "0x1C5C094", Length = "0x28")]
		[Token(Token = "0x60009F4")]
		internal virtual float SliderNormalizeValue(float currentValue, float lowerValue, float higherValue) { }

	}

	[Obsolete("UxmlFactory is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x2000143")]
	internal class UxmlFactory : UxmlFactory<Scroller, UxmlTraits>
	{

		[Address(RVA = "0x1C5C158", Offset = "0x1C5C158", Length = "0x48")]
		[Token(Token = "0x60009F5")]
		public UxmlFactory() { }

	}

	[Obsolete("UxmlTraits is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x2000144")]
	internal class UxmlTraits : UxmlTraits
	{
		[FieldOffset(Offset = "0x88")]
		[Token(Token = "0x400066D")]
		private UxmlFloatAttributeDescription m_LowValue; //Field offset: 0x88
		[FieldOffset(Offset = "0x90")]
		[Token(Token = "0x400066E")]
		private UxmlFloatAttributeDescription m_HighValue; //Field offset: 0x90
		[FieldOffset(Offset = "0x98")]
		[Token(Token = "0x400066F")]
		private UxmlEnumAttributeDescription<SliderDirection> m_Direction; //Field offset: 0x98
		[FieldOffset(Offset = "0xA0")]
		[Token(Token = "0x4000670")]
		private UxmlFloatAttributeDescription m_Value; //Field offset: 0xA0

		[Address(RVA = "0x1C5C3BC", Offset = "0x1C5C3BC", Length = "0x234")]
		[Token(Token = "0x60009F7")]
		public UxmlTraits() { }

		[Address(RVA = "0x1C5C1A0", Offset = "0x1C5C1A0", Length = "0x21C")]
		[Token(Token = "0x60009F6")]
		public virtual void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc) { }

	}

	[Token(Token = "0x400065F")]
	internal static readonly BindingId valueProperty; //Field offset: 0x0
	[Token(Token = "0x4000660")]
	internal static readonly BindingId lowValueProperty; //Field offset: 0x98
	[Token(Token = "0x4000661")]
	internal static readonly BindingId highValueProperty; //Field offset: 0x130
	[Token(Token = "0x4000662")]
	internal static readonly BindingId directionProperty; //Field offset: 0x1C8
	[Token(Token = "0x4000667")]
	public static readonly string ussClassName; //Field offset: 0x260
	[Token(Token = "0x4000668")]
	public static readonly string horizontalVariantUssClassName; //Field offset: 0x268
	[Token(Token = "0x4000669")]
	public static readonly string verticalVariantUssClassName; //Field offset: 0x270
	[Token(Token = "0x400066A")]
	public static readonly string sliderUssClassName; //Field offset: 0x278
	[Token(Token = "0x400066B")]
	public static readonly string lowButtonUssClassName; //Field offset: 0x280
	[Token(Token = "0x400066C")]
	public static readonly string highButtonUssClassName; //Field offset: 0x288
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x4A8")]
	[Token(Token = "0x4000663")]
	private Action<Single> valueChanged; //Field offset: 0x4A8
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x4B0")]
	[Token(Token = "0x4000664")]
	private readonly Slider <slider>k__BackingField; //Field offset: 0x4B0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x4B8")]
	[Token(Token = "0x4000665")]
	private readonly RepeatButton <lowButton>k__BackingField; //Field offset: 0x4B8
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x4C0")]
	[Token(Token = "0x4000666")]
	private readonly RepeatButton <highButton>k__BackingField; //Field offset: 0x4C0

	[Token(Token = "0x14000024")]
	public event Action<Single> valueChanged
	{
		[Address(RVA = "0x1C5B584", Offset = "0x1C5B584", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x60009DD")]
		 add { } //Length: 176
		[Address(RVA = "0x1C5B634", Offset = "0x1C5B634", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x60009DE")]
		 remove { } //Length: 176
	}

	[CreateProperty]
	[Token(Token = "0x170001B6")]
	public SliderDirection direction
	{
		[Address(RVA = "0x1C5B6FC", Offset = "0x1C5B6FC", Length = "0xBC")]
		[Token(Token = "0x60009E8")]
		 get { } //Length: 188
		[Address(RVA = "0x1C5B7B8", Offset = "0x1C5B7B8", Length = "0x2D0")]
		[Token(Token = "0x60009E9")]
		 set { } //Length: 720
	}

	[Token(Token = "0x170001B2")]
	public RepeatButton highButton
	{
		[Address(RVA = "0x1C5B6F4", Offset = "0x1C5B6F4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60009E1")]
		 get { } //Length: 8
	}

	[CreateProperty]
	[Token(Token = "0x170001B5")]
	public float highValue
	{
		[Address(RVA = "0x1C55900", Offset = "0x1C55900", Length = "0x5C")]
		[Token(Token = "0x60009E6")]
		 get { } //Length: 92
		[Address(RVA = "0x1C5808C", Offset = "0x1C5808C", Length = "0x15C")]
		[Token(Token = "0x60009E7")]
		 set { } //Length: 348
	}

	[Token(Token = "0x170001B1")]
	public RepeatButton lowButton
	{
		[Address(RVA = "0x1C5B6EC", Offset = "0x1C5B6EC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60009E0")]
		 get { } //Length: 8
	}

	[CreateProperty]
	[Token(Token = "0x170001B4")]
	public float lowValue
	{
		[Address(RVA = "0x1C59320", Offset = "0x1C59320", Length = "0x5C")]
		[Token(Token = "0x60009E4")]
		 get { } //Length: 92
		[Address(RVA = "0x1C59904", Offset = "0x1C59904", Length = "0x15C")]
		[Token(Token = "0x60009E5")]
		 set { } //Length: 348
	}

	[Token(Token = "0x170001B0")]
	public Slider slider
	{
		[Address(RVA = "0x1C5B6E4", Offset = "0x1C5B6E4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60009DF")]
		 get { } //Length: 8
	}

	[CreateProperty]
	[Token(Token = "0x170001B3")]
	public float value
	{
		[Address(RVA = "0x1C544B4", Offset = "0x1C544B4", Length = "0x20")]
		[Token(Token = "0x60009E2")]
		 get { } //Length: 32
		[Address(RVA = "0x1C54374", Offset = "0x1C54374", Length = "0x140")]
		[Token(Token = "0x60009E3")]
		 set { } //Length: 320
	}

	[Address(RVA = "0x1C5BDF8", Offset = "0x1C5BDF8", Length = "0x290")]
	[Token(Token = "0x60009F2")]
	private static Scroller() { }

	[Address(RVA = "0x1C56A94", Offset = "0x1C56A94", Length = "0x380")]
	[Token(Token = "0x60009EB")]
	public Scroller(float lowValue, float highValue, Action<Single> valueChanged, SliderDirection direction = 1) { }

	[Address(RVA = "0x1C5BA88", Offset = "0x1C5BA88", Length = "0x14")]
	[Token(Token = "0x60009EA")]
	public Scroller() { }

	[Address(RVA = "0x1C5B584", Offset = "0x1C5B584", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x60009DD")]
	public void add_valueChanged(Action<Single> value) { }

	[Address(RVA = "0x1C5988C", Offset = "0x1C5988C", Length = "0x78")]
	[Token(Token = "0x60009EC")]
	public void Adjust(float factor) { }

	[Address(RVA = "0x1C5B6FC", Offset = "0x1C5B6FC", Length = "0xBC")]
	[Token(Token = "0x60009E8")]
	public SliderDirection get_direction() { }

	[Address(RVA = "0x1C5B6F4", Offset = "0x1C5B6F4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60009E1")]
	public RepeatButton get_highButton() { }

	[Address(RVA = "0x1C55900", Offset = "0x1C55900", Length = "0x5C")]
	[Token(Token = "0x60009E6")]
	public float get_highValue() { }

	[Address(RVA = "0x1C5B6EC", Offset = "0x1C5B6EC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60009E0")]
	public RepeatButton get_lowButton() { }

	[Address(RVA = "0x1C59320", Offset = "0x1C59320", Length = "0x5C")]
	[Token(Token = "0x60009E4")]
	public float get_lowValue() { }

	[Address(RVA = "0x1C5B6E4", Offset = "0x1C5B6E4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60009DF")]
	public Slider get_slider() { }

	[Address(RVA = "0x1C544B4", Offset = "0x1C544B4", Length = "0x20")]
	[Token(Token = "0x60009E2")]
	public float get_value() { }

	[Address(RVA = "0x1C5BB2C", Offset = "0x1C5BB2C", Length = "0xDC")]
	[Token(Token = "0x60009ED")]
	private void OnSliderValueChange(ChangeEvent<Single> evt) { }

	[Address(RVA = "0x1C5B634", Offset = "0x1C5B634", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x60009DE")]
	public void remove_valueChanged(Action<Single> value) { }

	[Address(RVA = "0x1C5BD00", Offset = "0x1C5BD00", Length = "0x8")]
	[Token(Token = "0x60009EF")]
	public void ScrollPageDown() { }

	[Address(RVA = "0x1C5BD08", Offset = "0x1C5BD08", Length = "0xF0")]
	[Token(Token = "0x60009F1")]
	public void ScrollPageDown(float factor) { }

	[Address(RVA = "0x1C5BC10", Offset = "0x1C5BC10", Length = "0xF0")]
	[Token(Token = "0x60009F0")]
	public void ScrollPageUp(float factor) { }

	[Address(RVA = "0x1C5BC08", Offset = "0x1C5BC08", Length = "0x8")]
	[Token(Token = "0x60009EE")]
	public void ScrollPageUp() { }

	[Address(RVA = "0x1C5B7B8", Offset = "0x1C5B7B8", Length = "0x2D0")]
	[Token(Token = "0x60009E9")]
	public void set_direction(SliderDirection value) { }

	[Address(RVA = "0x1C5808C", Offset = "0x1C5808C", Length = "0x15C")]
	[Token(Token = "0x60009E7")]
	public void set_highValue(float value) { }

	[Address(RVA = "0x1C59904", Offset = "0x1C59904", Length = "0x15C")]
	[Token(Token = "0x60009E5")]
	public void set_lowValue(float value) { }

	[Address(RVA = "0x1C54374", Offset = "0x1C54374", Length = "0x140")]
	[Token(Token = "0x60009E3")]
	public void set_value(float value) { }

}

