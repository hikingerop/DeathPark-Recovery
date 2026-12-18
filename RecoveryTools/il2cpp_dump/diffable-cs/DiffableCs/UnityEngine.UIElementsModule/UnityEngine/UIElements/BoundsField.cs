namespace UnityEngine.UIElements;

[MovedFrom(True, "UnityEditor.UIElements", "UnityEditor.UIElementsModule", null)]
[Token(Token = "0x2000091")]
public class BoundsField : BaseField<Bounds>
{
	[Obsolete("UxmlFactory is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x2000092")]
	internal class UxmlFactory : UxmlFactory<BoundsField, UxmlTraits>
	{

		[Address(RVA = "0x1C242F0", Offset = "0x1C242F0", Length = "0x48")]
		[Token(Token = "0x6000584")]
		public UxmlFactory() { }

	}

	[Obsolete("UxmlTraits is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x2000093")]
	internal class UxmlTraits : UxmlTraits<Bounds>
	{
		[FieldOffset(Offset = "0x98")]
		[Token(Token = "0x4000349")]
		private UxmlFloatAttributeDescription m_CenterXValue; //Field offset: 0x98
		[FieldOffset(Offset = "0xA0")]
		[Token(Token = "0x400034A")]
		private UxmlFloatAttributeDescription m_CenterYValue; //Field offset: 0xA0
		[FieldOffset(Offset = "0xA8")]
		[Token(Token = "0x400034B")]
		private UxmlFloatAttributeDescription m_CenterZValue; //Field offset: 0xA8
		[FieldOffset(Offset = "0xB0")]
		[Token(Token = "0x400034C")]
		private UxmlFloatAttributeDescription m_ExtentsXValue; //Field offset: 0xB0
		[FieldOffset(Offset = "0xB8")]
		[Token(Token = "0x400034D")]
		private UxmlFloatAttributeDescription m_ExtentsYValue; //Field offset: 0xB8
		[FieldOffset(Offset = "0xC0")]
		[Token(Token = "0x400034E")]
		private UxmlFloatAttributeDescription m_ExtentsZValue; //Field offset: 0xC0

		[Address(RVA = "0x1C245D4", Offset = "0x1C245D4", Length = "0x1B0")]
		[Token(Token = "0x6000586")]
		public UxmlTraits() { }

		[Address(RVA = "0x1C24338", Offset = "0x1C24338", Length = "0x29C")]
		[Token(Token = "0x6000585")]
		public virtual void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc) { }

	}

	[Token(Token = "0x4000342")]
	public static readonly string ussClassName; //Field offset: 0x0
	[Token(Token = "0x4000343")]
	public static readonly string labelUssClassName; //Field offset: 0x8
	[Token(Token = "0x4000344")]
	public static readonly string inputUssClassName; //Field offset: 0x10
	[Token(Token = "0x4000345")]
	public static readonly string centerFieldUssClassName; //Field offset: 0x18
	[Token(Token = "0x4000346")]
	public static readonly string extentsFieldUssClassName; //Field offset: 0x20
	[FieldOffset(Offset = "0x548")]
	[Token(Token = "0x4000347")]
	private Vector3Field m_CenterField; //Field offset: 0x548
	[FieldOffset(Offset = "0x550")]
	[Token(Token = "0x4000348")]
	private Vector3Field m_ExtentsField; //Field offset: 0x550

	[Address(RVA = "0x1C23FDC", Offset = "0x1C23FDC", Length = "0x144")]
	[Token(Token = "0x6000581")]
	private static BoundsField() { }

	[Address(RVA = "0x1C2391C", Offset = "0x1C2391C", Length = "0x8")]
	[Token(Token = "0x600057D")]
	public BoundsField() { }

	[Address(RVA = "0x1C23924", Offset = "0x1C23924", Length = "0x3B0")]
	[Token(Token = "0x600057E")]
	public BoundsField(string label) { }

	[Address(RVA = "0x1C24120", Offset = "0x1C24120", Length = "0xE8")]
	[CompilerGenerated]
	[Token(Token = "0x6000582")]
	private void <.ctor>b__11_0(ChangeEvent<Vector3> e) { }

	[Address(RVA = "0x1C24208", Offset = "0x1C24208", Length = "0xE8")]
	[CompilerGenerated]
	[Token(Token = "0x6000583")]
	private void <.ctor>b__11_1(ChangeEvent<Vector3> e) { }

	[Address(RVA = "0x1C23E1C", Offset = "0x1C23E1C", Length = "0xF4")]
	[Token(Token = "0x600057F")]
	public virtual void SetValueWithoutNotify(Bounds newValue) { }

	[Address(RVA = "0x1C23F10", Offset = "0x1C23F10", Length = "0xCC")]
	[Token(Token = "0x6000580")]
	protected virtual void UpdateMixedValueContent() { }

}

