namespace UnityEngine.UIElements;

[MovedFrom(True, "UnityEditor.UIElements", "UnityEditor.UIElementsModule", null)]
[Token(Token = "0x200009F")]
public class RectField : BaseCompositeField<Rect, FloatField, Single>
{
	[CompilerGenerated]
	[Token(Token = "0x20000A2")]
	private sealed class <>c
	{
		[Token(Token = "0x4000371")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x4000372")]
		public static Func<Rect, Single> <>9__0_0; //Field offset: 0x8
		[Token(Token = "0x4000373")]
		public static WriteDelegate<Rect, FloatField, Single> <>9__0_1; //Field offset: 0x10
		[Token(Token = "0x4000374")]
		public static Func<Rect, Single> <>9__0_2; //Field offset: 0x18
		[Token(Token = "0x4000375")]
		public static WriteDelegate<Rect, FloatField, Single> <>9__0_3; //Field offset: 0x20
		[Token(Token = "0x4000376")]
		public static Func<Rect, Single> <>9__0_4; //Field offset: 0x28
		[Token(Token = "0x4000377")]
		public static WriteDelegate<Rect, FloatField, Single> <>9__0_5; //Field offset: 0x30
		[Token(Token = "0x4000378")]
		public static Func<Rect, Single> <>9__0_6; //Field offset: 0x38
		[Token(Token = "0x4000379")]
		public static WriteDelegate<Rect, FloatField, Single> <>9__0_7; //Field offset: 0x40

		[Address(RVA = "0x1C273E8", Offset = "0x1C273E8", Length = "0x5C")]
		[Token(Token = "0x60005B1")]
		private static <>c() { }

		[Address(RVA = "0x1C27444", Offset = "0x1C27444", Length = "0x8")]
		[Token(Token = "0x60005B2")]
		public <>c() { }

		[Address(RVA = "0x1C2744C", Offset = "0x1C2744C", Length = "0x4")]
		[Token(Token = "0x60005B3")]
		internal float <DescribeFields>b__0_0(Rect r) { }

		[Address(RVA = "0x1C27450", Offset = "0x1C27450", Length = "0x8")]
		[Token(Token = "0x60005B4")]
		internal void <DescribeFields>b__0_1(ref Rect r, float v) { }

		[Address(RVA = "0x1C27458", Offset = "0x1C27458", Length = "0x8")]
		[Token(Token = "0x60005B5")]
		internal float <DescribeFields>b__0_2(Rect r) { }

		[Address(RVA = "0x1C27460", Offset = "0x1C27460", Length = "0x8")]
		[Token(Token = "0x60005B6")]
		internal void <DescribeFields>b__0_3(ref Rect r, float v) { }

		[Address(RVA = "0x1C27468", Offset = "0x1C27468", Length = "0x8")]
		[Token(Token = "0x60005B7")]
		internal float <DescribeFields>b__0_4(Rect r) { }

		[Address(RVA = "0x1C27470", Offset = "0x1C27470", Length = "0x8")]
		[Token(Token = "0x60005B8")]
		internal void <DescribeFields>b__0_5(ref Rect r, float v) { }

		[Address(RVA = "0x1C27478", Offset = "0x1C27478", Length = "0x8")]
		[Token(Token = "0x60005B9")]
		internal float <DescribeFields>b__0_6(Rect r) { }

		[Address(RVA = "0x1C27480", Offset = "0x1C27480", Length = "0x8")]
		[Token(Token = "0x60005BA")]
		internal void <DescribeFields>b__0_7(ref Rect r, float v) { }

	}

	[Obsolete("UxmlFactory is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x20000A0")]
	internal class UxmlFactory : UxmlFactory<RectField, UxmlTraits>
	{

		[Address(RVA = "0x1C27058", Offset = "0x1C27058", Length = "0x48")]
		[Token(Token = "0x60005AE")]
		public UxmlFactory() { }

	}

	[Obsolete("UxmlTraits is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x20000A1")]
	internal class UxmlTraits : UxmlTraits<Rect>
	{
		[FieldOffset(Offset = "0x98")]
		[Token(Token = "0x400036D")]
		private UxmlFloatAttributeDescription m_XValue; //Field offset: 0x98
		[FieldOffset(Offset = "0xA0")]
		[Token(Token = "0x400036E")]
		private UxmlFloatAttributeDescription m_YValue; //Field offset: 0xA0
		[FieldOffset(Offset = "0xA8")]
		[Token(Token = "0x400036F")]
		private UxmlFloatAttributeDescription m_WValue; //Field offset: 0xA8
		[FieldOffset(Offset = "0xB0")]
		[Token(Token = "0x4000370")]
		private UxmlFloatAttributeDescription m_HValue; //Field offset: 0xB0

		[Address(RVA = "0x1C272A8", Offset = "0x1C272A8", Length = "0x140")]
		[Token(Token = "0x60005B0")]
		public UxmlTraits() { }

		[Address(RVA = "0x1C270A0", Offset = "0x1C270A0", Length = "0x208")]
		[Token(Token = "0x60005AF")]
		public virtual void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc) { }

	}

	[Token(Token = "0x400036A")]
	public static readonly string ussClassName; //Field offset: 0x0
	[Token(Token = "0x400036B")]
	public static readonly string labelUssClassName; //Field offset: 0x8
	[Token(Token = "0x400036C")]
	public static readonly string inputUssClassName; //Field offset: 0x10

	[Address(RVA = "0x1C26F84", Offset = "0x1C26F84", Length = "0xD4")]
	[Token(Token = "0x60005AD")]
	private static RectField() { }

	[Address(RVA = "0x1C26E14", Offset = "0x1C26E14", Length = "0x8")]
	[Token(Token = "0x60005AB")]
	public RectField() { }

	[Address(RVA = "0x1C26E1C", Offset = "0x1C26E1C", Length = "0x168")]
	[Token(Token = "0x60005AC")]
	public RectField(string label) { }

	[Address(RVA = "0x1C267DC", Offset = "0x1C267DC", Length = "0x638")]
	[Token(Token = "0x60005AA")]
	internal virtual FieldDescription<Rect, FloatField, Single>[] DescribeFields() { }

}

