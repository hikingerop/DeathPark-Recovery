namespace UnityEngine.UIElements;

[MovedFrom(True, "UnityEditor.UIElements", "UnityEditor.UIElementsModule", null)]
[Token(Token = "0x20000A7")]
public class Vector2Field : BaseCompositeField<Vector2, FloatField, Single>
{
	[CompilerGenerated]
	[Token(Token = "0x20000AA")]
	private sealed class <>c
	{
		[Token(Token = "0x400038F")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x4000390")]
		public static Func<Vector2, Single> <>9__0_0; //Field offset: 0x8
		[Token(Token = "0x4000391")]
		public static WriteDelegate<Vector2, FloatField, Single> <>9__0_1; //Field offset: 0x10
		[Token(Token = "0x4000392")]
		public static Func<Vector2, Single> <>9__0_2; //Field offset: 0x18
		[Token(Token = "0x4000393")]
		public static WriteDelegate<Vector2, FloatField, Single> <>9__0_3; //Field offset: 0x20

		[Address(RVA = "0x1C28970", Offset = "0x1C28970", Length = "0x5C")]
		[Token(Token = "0x60005D3")]
		private static <>c() { }

		[Address(RVA = "0x1C289CC", Offset = "0x1C289CC", Length = "0x8")]
		[Token(Token = "0x60005D4")]
		public <>c() { }

		[Address(RVA = "0x1C289D4", Offset = "0x1C289D4", Length = "0x4")]
		[Token(Token = "0x60005D5")]
		internal float <DescribeFields>b__0_0(Vector2 r) { }

		[Address(RVA = "0x1C289D8", Offset = "0x1C289D8", Length = "0x8")]
		[Token(Token = "0x60005D6")]
		internal void <DescribeFields>b__0_1(ref Vector2 r, float v) { }

		[Address(RVA = "0x1C289E0", Offset = "0x1C289E0", Length = "0x8")]
		[Token(Token = "0x60005D7")]
		internal float <DescribeFields>b__0_2(Vector2 r) { }

		[Address(RVA = "0x1C289E8", Offset = "0x1C289E8", Length = "0x8")]
		[Token(Token = "0x60005D8")]
		internal void <DescribeFields>b__0_3(ref Vector2 r, float v) { }

	}

	[Obsolete("UxmlFactory is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x20000A8")]
	internal class UxmlFactory : UxmlFactory<Vector2Field, UxmlTraits>
	{

		[Address(RVA = "0x1C286D8", Offset = "0x1C286D8", Length = "0x48")]
		[Token(Token = "0x60005D0")]
		public UxmlFactory() { }

	}

	[Obsolete("UxmlTraits is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x20000A9")]
	internal class UxmlTraits : UxmlTraits<Vector2>
	{
		[FieldOffset(Offset = "0x98")]
		[Token(Token = "0x400038D")]
		private UxmlFloatAttributeDescription m_XValue; //Field offset: 0x98
		[FieldOffset(Offset = "0xA0")]
		[Token(Token = "0x400038E")]
		private UxmlFloatAttributeDescription m_YValue; //Field offset: 0xA0

		[Address(RVA = "0x1C288A0", Offset = "0x1C288A0", Length = "0xD0")]
		[Token(Token = "0x60005D2")]
		public UxmlTraits() { }

		[Address(RVA = "0x1C28720", Offset = "0x1C28720", Length = "0x180")]
		[Token(Token = "0x60005D1")]
		public virtual void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc) { }

	}

	[Token(Token = "0x400038A")]
	public static readonly string ussClassName; //Field offset: 0x0
	[Token(Token = "0x400038B")]
	public static readonly string labelUssClassName; //Field offset: 0x8
	[Token(Token = "0x400038C")]
	public static readonly string inputUssClassName; //Field offset: 0x10

	[Address(RVA = "0x1C28604", Offset = "0x1C28604", Length = "0xD4")]
	[Token(Token = "0x60005CF")]
	private static Vector2Field() { }

	[Address(RVA = "0x1C284B4", Offset = "0x1C284B4", Length = "0x8")]
	[Token(Token = "0x60005CD")]
	public Vector2Field() { }

	[Address(RVA = "0x1C284BC", Offset = "0x1C284BC", Length = "0x148")]
	[Token(Token = "0x60005CE")]
	public Vector2Field(string label) { }

	[Address(RVA = "0x1C28134", Offset = "0x1C28134", Length = "0x380")]
	[Token(Token = "0x60005CC")]
	internal virtual FieldDescription<Vector2, FloatField, Single>[] DescribeFields() { }

}

