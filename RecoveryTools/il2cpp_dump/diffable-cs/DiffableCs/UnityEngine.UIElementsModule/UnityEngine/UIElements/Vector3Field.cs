namespace UnityEngine.UIElements;

[MovedFrom(True, "UnityEditor.UIElements", "UnityEditor.UIElementsModule", null)]
[Token(Token = "0x20000AB")]
public class Vector3Field : BaseCompositeField<Vector3, FloatField, Single>
{
	[CompilerGenerated]
	[Token(Token = "0x20000AE")]
	private sealed class <>c
	{
		[Token(Token = "0x400039A")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x400039B")]
		public static Func<Vector3, Single> <>9__0_0; //Field offset: 0x8
		[Token(Token = "0x400039C")]
		public static WriteDelegate<Vector3, FloatField, Single> <>9__0_1; //Field offset: 0x10
		[Token(Token = "0x400039D")]
		public static Func<Vector3, Single> <>9__0_2; //Field offset: 0x18
		[Token(Token = "0x400039E")]
		public static WriteDelegate<Vector3, FloatField, Single> <>9__0_3; //Field offset: 0x20
		[Token(Token = "0x400039F")]
		public static Func<Vector3, Single> <>9__0_4; //Field offset: 0x28
		[Token(Token = "0x40003A0")]
		public static WriteDelegate<Vector3, FloatField, Single> <>9__0_5; //Field offset: 0x30

		[Address(RVA = "0x1C292B8", Offset = "0x1C292B8", Length = "0x5C")]
		[Token(Token = "0x60005E0")]
		private static <>c() { }

		[Address(RVA = "0x1C29314", Offset = "0x1C29314", Length = "0x8")]
		[Token(Token = "0x60005E1")]
		public <>c() { }

		[Address(RVA = "0x1C2931C", Offset = "0x1C2931C", Length = "0x4")]
		[Token(Token = "0x60005E2")]
		internal float <DescribeFields>b__0_0(Vector3 r) { }

		[Address(RVA = "0x1C29320", Offset = "0x1C29320", Length = "0x8")]
		[Token(Token = "0x60005E3")]
		internal void <DescribeFields>b__0_1(ref Vector3 r, float v) { }

		[Address(RVA = "0x1C29328", Offset = "0x1C29328", Length = "0x8")]
		[Token(Token = "0x60005E4")]
		internal float <DescribeFields>b__0_2(Vector3 r) { }

		[Address(RVA = "0x1C29330", Offset = "0x1C29330", Length = "0x8")]
		[Token(Token = "0x60005E5")]
		internal void <DescribeFields>b__0_3(ref Vector3 r, float v) { }

		[Address(RVA = "0x1C29338", Offset = "0x1C29338", Length = "0x8")]
		[Token(Token = "0x60005E6")]
		internal float <DescribeFields>b__0_4(Vector3 r) { }

		[Address(RVA = "0x1C29340", Offset = "0x1C29340", Length = "0x8")]
		[Token(Token = "0x60005E7")]
		internal void <DescribeFields>b__0_5(ref Vector3 r, float v) { }

	}

	[Obsolete("UxmlFactory is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x20000AC")]
	internal class UxmlFactory : UxmlFactory<Vector3Field, UxmlTraits>
	{

		[Address(RVA = "0x1C28FA8", Offset = "0x1C28FA8", Length = "0x48")]
		[Token(Token = "0x60005DD")]
		public UxmlFactory() { }

	}

	[Obsolete("UxmlTraits is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x20000AD")]
	internal class UxmlTraits : UxmlTraits<Vector3>
	{
		[FieldOffset(Offset = "0x98")]
		[Token(Token = "0x4000397")]
		private UxmlFloatAttributeDescription m_XValue; //Field offset: 0x98
		[FieldOffset(Offset = "0xA0")]
		[Token(Token = "0x4000398")]
		private UxmlFloatAttributeDescription m_YValue; //Field offset: 0xA0
		[FieldOffset(Offset = "0xA8")]
		[Token(Token = "0x4000399")]
		private UxmlFloatAttributeDescription m_ZValue; //Field offset: 0xA8

		[Address(RVA = "0x1C291B0", Offset = "0x1C291B0", Length = "0x108")]
		[Token(Token = "0x60005DF")]
		public UxmlTraits() { }

		[Address(RVA = "0x1C28FF0", Offset = "0x1C28FF0", Length = "0x1C0")]
		[Token(Token = "0x60005DE")]
		public virtual void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc) { }

	}

	[Token(Token = "0x4000394")]
	public static readonly string ussClassName; //Field offset: 0x0
	[Token(Token = "0x4000395")]
	public static readonly string labelUssClassName; //Field offset: 0x8
	[Token(Token = "0x4000396")]
	public static readonly string inputUssClassName; //Field offset: 0x10

	[Address(RVA = "0x1C28ED4", Offset = "0x1C28ED4", Length = "0xD4")]
	[Token(Token = "0x60005DC")]
	private static Vector3Field() { }

	[Address(RVA = "0x1C28ECC", Offset = "0x1C28ECC", Length = "0x8")]
	[Token(Token = "0x60005DA")]
	public Vector3Field() { }

	[Address(RVA = "0x1C23CD4", Offset = "0x1C23CD4", Length = "0x148")]
	[Token(Token = "0x60005DB")]
	public Vector3Field(string label) { }

	[Address(RVA = "0x1C289F0", Offset = "0x1C289F0", Length = "0x4DC")]
	[Token(Token = "0x60005D9")]
	internal virtual FieldDescription<Vector3, FloatField, Single>[] DescribeFields() { }

}

