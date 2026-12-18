namespace UnityEngine.UIElements;

[Token(Token = "0x2000145")]
public class Slider : BaseSlider<Single>
{
	[Obsolete("UxmlFactory is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x2000146")]
	internal class UxmlFactory : UxmlFactory<Slider, UxmlTraits>
	{

		[Address(RVA = "0x1C5D030", Offset = "0x1C5D030", Length = "0x48")]
		[Token(Token = "0x6000A02")]
		public UxmlFactory() { }

	}

	[Obsolete("UxmlTraits is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x2000147")]
	internal class UxmlTraits : UxmlTraits<Single, UxmlFloatAttributeDescription>
	{
		[FieldOffset(Offset = "0xA0")]
		[Token(Token = "0x4000674")]
		private UxmlFloatAttributeDescription m_LowValue; //Field offset: 0xA0
		[FieldOffset(Offset = "0xA8")]
		[Token(Token = "0x4000675")]
		private UxmlFloatAttributeDescription m_HighValue; //Field offset: 0xA8
		[FieldOffset(Offset = "0xB0")]
		[Token(Token = "0x4000676")]
		private UxmlFloatAttributeDescription m_PageSize; //Field offset: 0xB0
		[FieldOffset(Offset = "0xB8")]
		[Token(Token = "0x4000677")]
		private UxmlBoolAttributeDescription m_ShowInputField; //Field offset: 0xB8
		[FieldOffset(Offset = "0xC0")]
		[Token(Token = "0x4000678")]
		private UxmlEnumAttributeDescription<SliderDirection> m_Direction; //Field offset: 0xC0
		[FieldOffset(Offset = "0xC8")]
		[Token(Token = "0x4000679")]
		private UxmlBoolAttributeDescription m_Inverted; //Field offset: 0xC8

		[Address(RVA = "0x1C5D374", Offset = "0x1C5D374", Length = "0x2AC")]
		[Token(Token = "0x6000A04")]
		public UxmlTraits() { }

		[Address(RVA = "0x1C5D078", Offset = "0x1C5D078", Length = "0x2FC")]
		[Token(Token = "0x6000A03")]
		public virtual void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc) { }

	}

	[Token(Token = "0x4000671")]
	public static readonly string ussClassName; //Field offset: 0x0
	[Token(Token = "0x4000672")]
	public static readonly string labelUssClassName; //Field offset: 0x8
	[Token(Token = "0x4000673")]
	public static readonly string inputUssClassName; //Field offset: 0x10

	[Address(RVA = "0x1C5CF5C", Offset = "0x1C5CF5C", Length = "0xD4")]
	[Token(Token = "0x6000A01")]
	private static Slider() { }

	[Address(RVA = "0x1C5C5F0", Offset = "0x1C5C5F0", Length = "0x18")]
	[Token(Token = "0x60009F8")]
	public Slider() { }

	[Address(RVA = "0x1C5C088", Offset = "0x1C5C088", Length = "0xC")]
	[Token(Token = "0x60009F9")]
	public Slider(float start, float end, SliderDirection direction = 0, float pageSize = 0) { }

	[Address(RVA = "0x1C5C608", Offset = "0x1C5C608", Length = "0x18C")]
	[Token(Token = "0x60009FA")]
	public Slider(string label, float start = 0, float end = 10, SliderDirection direction = 0, float pageSize = 0) { }

	[Address(RVA = "0x1C5C794", Offset = "0x1C5C794", Length = "0x130")]
	[Token(Token = "0x60009FB")]
	public virtual void ApplyInputDeviceDelta(Vector3 delta, DeltaSpeed speed, float startValue) { }

	[Address(RVA = "0x1C5CD50", Offset = "0x1C5CD50", Length = "0x20C")]
	[Token(Token = "0x6000A00")]
	internal virtual void ComputeValueFromKey(SliderKey<Single> sliderKey, bool isShift) { }

	[Address(RVA = "0x1C5CC98", Offset = "0x1C5CC98", Length = "0xB8")]
	[Token(Token = "0x60009FF")]
	internal virtual float ParseStringToValue(string previousValue, string newValue) { }

	[Address(RVA = "0x1C5C8C4", Offset = "0x1C5C8C4", Length = "0x318")]
	[Token(Token = "0x60009FC")]
	internal virtual float SliderLerpUnclamped(float a, float b, float interpolant) { }

	[Address(RVA = "0x1C5C0BC", Offset = "0x1C5C0BC", Length = "0x9C")]
	[Token(Token = "0x60009FD")]
	internal virtual float SliderNormalizeValue(float currentValue, float lowerValue, float higherValue) { }

	[Address(RVA = "0x1C5CBDC", Offset = "0x1C5CBDC", Length = "0xBC")]
	[Token(Token = "0x60009FE")]
	internal virtual float SliderRange() { }

}

