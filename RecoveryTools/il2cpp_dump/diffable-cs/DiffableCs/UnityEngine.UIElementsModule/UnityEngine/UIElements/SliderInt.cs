namespace UnityEngine.UIElements;

[Token(Token = "0x2000148")]
public class SliderInt : BaseSlider<Int32>
{
	[Obsolete("UxmlFactory is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x2000149")]
	internal class UxmlFactory : UxmlFactory<SliderInt, UxmlTraits>
	{

		[Address(RVA = "0x1C5E520", Offset = "0x1C5E520", Length = "0x48")]
		[Token(Token = "0x6000A11")]
		public UxmlFactory() { }

	}

	[Obsolete("UxmlTraits is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x200014A")]
	internal class UxmlTraits : UxmlTraits<Int32, UxmlIntAttributeDescription>
	{
		[FieldOffset(Offset = "0xA0")]
		[Token(Token = "0x400067D")]
		private UxmlIntAttributeDescription m_LowValue; //Field offset: 0xA0
		[FieldOffset(Offset = "0xA8")]
		[Token(Token = "0x400067E")]
		private UxmlIntAttributeDescription m_HighValue; //Field offset: 0xA8
		[FieldOffset(Offset = "0xB0")]
		[Token(Token = "0x400067F")]
		private UxmlIntAttributeDescription m_PageSize; //Field offset: 0xB0
		[FieldOffset(Offset = "0xB8")]
		[Token(Token = "0x4000680")]
		private UxmlBoolAttributeDescription m_ShowInputField; //Field offset: 0xB8
		[FieldOffset(Offset = "0xC0")]
		[Token(Token = "0x4000681")]
		private UxmlEnumAttributeDescription<SliderDirection> m_Direction; //Field offset: 0xC0
		[FieldOffset(Offset = "0xC8")]
		[Token(Token = "0x4000682")]
		private UxmlBoolAttributeDescription m_Inverted; //Field offset: 0xC8

		[Address(RVA = "0x1C5E868", Offset = "0x1C5E868", Length = "0x2AC")]
		[Token(Token = "0x6000A13")]
		public UxmlTraits() { }

		[Address(RVA = "0x1C5E568", Offset = "0x1C5E568", Length = "0x300")]
		[Token(Token = "0x6000A12")]
		public virtual void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc) { }

	}

	[Token(Token = "0x400067A")]
	public static readonly string ussClassName; //Field offset: 0x0
	[Token(Token = "0x400067B")]
	public static readonly string labelUssClassName; //Field offset: 0x8
	[Token(Token = "0x400067C")]
	public static readonly string inputUssClassName; //Field offset: 0x10

	[Token(Token = "0x170001B7")]
	public virtual float pageSize
	{
		[Address(RVA = "0x1C5D7C4", Offset = "0x1C5D7C4", Length = "0x48")]
		[Token(Token = "0x6000A07")]
		 get { } //Length: 72
		[Address(RVA = "0x1C5D80C", Offset = "0x1C5D80C", Length = "0x114")]
		[Token(Token = "0x6000A08")]
		 set { } //Length: 276
	}

	[Address(RVA = "0x1C5E44C", Offset = "0x1C5E44C", Length = "0xD4")]
	[Token(Token = "0x6000A10")]
	private static SliderInt() { }

	[Address(RVA = "0x1C5D620", Offset = "0x1C5D620", Length = "0x18")]
	[Token(Token = "0x6000A05")]
	public SliderInt() { }

	[Address(RVA = "0x1C5D638", Offset = "0x1C5D638", Length = "0x18C")]
	[Token(Token = "0x6000A06")]
	public SliderInt(string label, int start = 0, int end = 10, SliderDirection direction = 0, float pageSize = 0) { }

	[Address(RVA = "0x1C5D920", Offset = "0x1C5D920", Length = "0x1D4")]
	[Token(Token = "0x6000A09")]
	public virtual void ApplyInputDeviceDelta(Vector3 delta, DeltaSpeed speed, int startValue) { }

	[Address(RVA = "0x1C5DD74", Offset = "0x1C5DD74", Length = "0x408")]
	[Token(Token = "0x6000A0E")]
	internal virtual void ComputeValueAndDirectionFromClick(float sliderLength, float dragElementLength, float dragElementPos, float dragElementLastPos) { }

	[Address(RVA = "0x1C5E17C", Offset = "0x1C5E17C", Length = "0x2D0")]
	[Token(Token = "0x6000A0F")]
	internal virtual void ComputeValueFromKey(SliderKey<Int32> sliderKey, bool isShift) { }

	[Address(RVA = "0x1C5D7C4", Offset = "0x1C5D7C4", Length = "0x48")]
	[Token(Token = "0x6000A07")]
	public virtual float get_pageSize() { }

	[Address(RVA = "0x1C5DCC0", Offset = "0x1C5DCC0", Length = "0xB4")]
	[Token(Token = "0x6000A0D")]
	internal virtual int ParseStringToValue(string previousValue, string newValue) { }

	[Address(RVA = "0x1C5D80C", Offset = "0x1C5D80C", Length = "0x114")]
	[Token(Token = "0x6000A08")]
	public virtual void set_pageSize(float value) { }

	[Address(RVA = "0x1C5DAF4", Offset = "0x1C5DAF4", Length = "0xEC")]
	[Token(Token = "0x6000A0A")]
	internal virtual int SliderLerpUnclamped(int a, int b, float interpolant) { }

	[Address(RVA = "0x1C5DBE0", Offset = "0x1C5DBE0", Length = "0x28")]
	[Token(Token = "0x6000A0B")]
	internal virtual float SliderNormalizeValue(int currentValue, int lowerValue, int higherValue) { }

	[Address(RVA = "0x1C5DC08", Offset = "0x1C5DC08", Length = "0xB8")]
	[Token(Token = "0x6000A0C")]
	internal virtual int SliderRange() { }

}

