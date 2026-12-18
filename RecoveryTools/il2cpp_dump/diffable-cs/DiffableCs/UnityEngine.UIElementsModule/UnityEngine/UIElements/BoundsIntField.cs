namespace UnityEngine.UIElements;

[MovedFrom(True, "UnityEditor.UIElements", "UnityEditor.UIElementsModule", null)]
[Token(Token = "0x2000094")]
public class BoundsIntField : BaseField<BoundsInt>
{
	[Obsolete("UxmlFactory is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x2000095")]
	internal class UxmlFactory : UxmlFactory<BoundsIntField, UxmlTraits>
	{

		[Address(RVA = "0x1C25158", Offset = "0x1C25158", Length = "0x48")]
		[Token(Token = "0x600058E")]
		public UxmlFactory() { }

	}

	[Obsolete("UxmlTraits is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x2000096")]
	internal class UxmlTraits : UxmlTraits<BoundsInt>
	{
		[FieldOffset(Offset = "0x98")]
		[Token(Token = "0x4000356")]
		private UxmlIntAttributeDescription m_PositionXValue; //Field offset: 0x98
		[FieldOffset(Offset = "0xA0")]
		[Token(Token = "0x4000357")]
		private UxmlIntAttributeDescription m_PositionYValue; //Field offset: 0xA0
		[FieldOffset(Offset = "0xA8")]
		[Token(Token = "0x4000358")]
		private UxmlIntAttributeDescription m_PositionZValue; //Field offset: 0xA8
		[FieldOffset(Offset = "0xB0")]
		[Token(Token = "0x4000359")]
		private UxmlIntAttributeDescription m_SizeXValue; //Field offset: 0xB0
		[FieldOffset(Offset = "0xB8")]
		[Token(Token = "0x400035A")]
		private UxmlIntAttributeDescription m_SizeYValue; //Field offset: 0xB8
		[FieldOffset(Offset = "0xC0")]
		[Token(Token = "0x400035B")]
		private UxmlIntAttributeDescription m_SizeZValue; //Field offset: 0xC0

		[Address(RVA = "0x1C25440", Offset = "0x1C25440", Length = "0x1B0")]
		[Token(Token = "0x6000590")]
		public UxmlTraits() { }

		[Address(RVA = "0x1C251A0", Offset = "0x1C251A0", Length = "0x2A0")]
		[Token(Token = "0x600058F")]
		public virtual void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc) { }

	}

	[Token(Token = "0x4000351")]
	public static readonly string ussClassName; //Field offset: 0x0
	[Token(Token = "0x4000352")]
	public static readonly string labelUssClassName; //Field offset: 0x8
	[Token(Token = "0x4000353")]
	public static readonly string inputUssClassName; //Field offset: 0x10
	[Token(Token = "0x4000354")]
	public static readonly string positionUssClassName; //Field offset: 0x18
	[Token(Token = "0x4000355")]
	public static readonly string sizeUssClassName; //Field offset: 0x20
	[FieldOffset(Offset = "0x548")]
	[Token(Token = "0x400034F")]
	private Vector3IntField m_PositionField; //Field offset: 0x548
	[FieldOffset(Offset = "0x550")]
	[Token(Token = "0x4000350")]
	private Vector3IntField m_SizeField; //Field offset: 0x550

	[Address(RVA = "0x1C24E44", Offset = "0x1C24E44", Length = "0x144")]
	[Token(Token = "0x600058B")]
	private static BoundsIntField() { }

	[Address(RVA = "0x1C24784", Offset = "0x1C24784", Length = "0x8")]
	[Token(Token = "0x6000587")]
	public BoundsIntField() { }

	[Address(RVA = "0x1C2478C", Offset = "0x1C2478C", Length = "0x3B0")]
	[Token(Token = "0x6000588")]
	public BoundsIntField(string label) { }

	[Address(RVA = "0x1C24F88", Offset = "0x1C24F88", Length = "0xE8")]
	[CompilerGenerated]
	[Token(Token = "0x600058C")]
	private void <.ctor>b__11_0(ChangeEvent<Vector3Int> e) { }

	[Address(RVA = "0x1C25070", Offset = "0x1C25070", Length = "0xE8")]
	[CompilerGenerated]
	[Token(Token = "0x600058D")]
	private void <.ctor>b__11_1(ChangeEvent<Vector3Int> e) { }

	[Address(RVA = "0x1C24C84", Offset = "0x1C24C84", Length = "0xF4")]
	[Token(Token = "0x6000589")]
	public virtual void SetValueWithoutNotify(BoundsInt newValue) { }

	[Address(RVA = "0x1C24D78", Offset = "0x1C24D78", Length = "0xCC")]
	[Token(Token = "0x600058A")]
	protected virtual void UpdateMixedValueContent() { }

}

