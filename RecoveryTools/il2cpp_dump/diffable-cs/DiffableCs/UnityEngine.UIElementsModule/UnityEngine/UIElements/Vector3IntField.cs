namespace UnityEngine.UIElements;

[MovedFrom(True, "UnityEditor.UIElements", "UnityEditor.UIElementsModule", null)]
[Token(Token = "0x20000B7")]
public class Vector3IntField : BaseCompositeField<Vector3Int, IntegerField, Int32>
{
	[CompilerGenerated]
	[Token(Token = "0x20000BA")]
	private sealed class <>c
	{
		[Token(Token = "0x40003C1")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x40003C2")]
		public static Func<Vector3Int, Int32> <>9__0_0; //Field offset: 0x8
		[Token(Token = "0x40003C3")]
		public static WriteDelegate<Vector3Int, IntegerField, Int32> <>9__0_1; //Field offset: 0x10
		[Token(Token = "0x40003C4")]
		public static Func<Vector3Int, Int32> <>9__0_2; //Field offset: 0x18
		[Token(Token = "0x40003C5")]
		public static WriteDelegate<Vector3Int, IntegerField, Int32> <>9__0_3; //Field offset: 0x20
		[Token(Token = "0x40003C6")]
		public static Func<Vector3Int, Int32> <>9__0_4; //Field offset: 0x28
		[Token(Token = "0x40003C7")]
		public static WriteDelegate<Vector3Int, IntegerField, Int32> <>9__0_5; //Field offset: 0x30

		[Address(RVA = "0x1C2B158", Offset = "0x1C2B158", Length = "0x5C")]
		[Token(Token = "0x600060D")]
		private static <>c() { }

		[Address(RVA = "0x1C2B1B4", Offset = "0x1C2B1B4", Length = "0x8")]
		[Token(Token = "0x600060E")]
		public <>c() { }

		[Address(RVA = "0x1C2B1BC", Offset = "0x1C2B1BC", Length = "0x8")]
		[Token(Token = "0x600060F")]
		internal int <DescribeFields>b__0_0(Vector3Int r) { }

		[Address(RVA = "0x1C2B1C4", Offset = "0x1C2B1C4", Length = "0x8")]
		[Token(Token = "0x6000610")]
		internal void <DescribeFields>b__0_1(ref Vector3Int r, int v) { }

		[Address(RVA = "0x1C2B1CC", Offset = "0x1C2B1CC", Length = "0x8")]
		[Token(Token = "0x6000611")]
		internal int <DescribeFields>b__0_2(Vector3Int r) { }

		[Address(RVA = "0x1C2B1D4", Offset = "0x1C2B1D4", Length = "0x8")]
		[Token(Token = "0x6000612")]
		internal void <DescribeFields>b__0_3(ref Vector3Int r, int v) { }

		[Address(RVA = "0x1C2B1DC", Offset = "0x1C2B1DC", Length = "0x8")]
		[Token(Token = "0x6000613")]
		internal int <DescribeFields>b__0_4(Vector3Int r) { }

		[Address(RVA = "0x1C2B1E4", Offset = "0x1C2B1E4", Length = "0x8")]
		[Token(Token = "0x6000614")]
		internal void <DescribeFields>b__0_5(ref Vector3Int r, int v) { }

	}

	[Obsolete("UxmlFactory is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x20000B8")]
	internal class UxmlFactory : UxmlFactory<Vector3IntField, UxmlTraits>
	{

		[Address(RVA = "0x1C2AE48", Offset = "0x1C2AE48", Length = "0x48")]
		[Token(Token = "0x600060A")]
		public UxmlFactory() { }

	}

	[Obsolete("UxmlTraits is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x20000B9")]
	internal class UxmlTraits : UxmlTraits<Vector3Int>
	{
		[FieldOffset(Offset = "0x98")]
		[Token(Token = "0x40003BE")]
		private UxmlIntAttributeDescription m_XValue; //Field offset: 0x98
		[FieldOffset(Offset = "0xA0")]
		[Token(Token = "0x40003BF")]
		private UxmlIntAttributeDescription m_YValue; //Field offset: 0xA0
		[FieldOffset(Offset = "0xA8")]
		[Token(Token = "0x40003C0")]
		private UxmlIntAttributeDescription m_ZValue; //Field offset: 0xA8

		[Address(RVA = "0x1C2B050", Offset = "0x1C2B050", Length = "0x108")]
		[Token(Token = "0x600060C")]
		public UxmlTraits() { }

		[Address(RVA = "0x1C2AE90", Offset = "0x1C2AE90", Length = "0x1C0")]
		[Token(Token = "0x600060B")]
		public virtual void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc) { }

	}

	[Token(Token = "0x40003BB")]
	public static readonly string ussClassName; //Field offset: 0x0
	[Token(Token = "0x40003BC")]
	public static readonly string labelUssClassName; //Field offset: 0x8
	[Token(Token = "0x40003BD")]
	public static readonly string inputUssClassName; //Field offset: 0x10

	[Address(RVA = "0x1C2AD74", Offset = "0x1C2AD74", Length = "0xD4")]
	[Token(Token = "0x6000609")]
	private static Vector3IntField() { }

	[Address(RVA = "0x1C2AD6C", Offset = "0x1C2AD6C", Length = "0x8")]
	[Token(Token = "0x6000607")]
	public Vector3IntField() { }

	[Address(RVA = "0x1C24B3C", Offset = "0x1C24B3C", Length = "0x148")]
	[Token(Token = "0x6000608")]
	public Vector3IntField(string label) { }

	[Address(RVA = "0x1C2A890", Offset = "0x1C2A890", Length = "0x4DC")]
	[Token(Token = "0x6000606")]
	internal virtual FieldDescription<Vector3Int, IntegerField, Int32>[] DescribeFields() { }

}

