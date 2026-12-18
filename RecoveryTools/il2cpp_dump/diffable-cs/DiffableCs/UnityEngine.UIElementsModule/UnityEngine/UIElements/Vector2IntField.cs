namespace UnityEngine.UIElements;

[MovedFrom(True, "UnityEditor.UIElements", "UnityEditor.UIElementsModule", null)]
[Token(Token = "0x20000B3")]
public class Vector2IntField : BaseCompositeField<Vector2Int, IntegerField, Int32>
{
	[CompilerGenerated]
	[Token(Token = "0x20000B6")]
	private sealed class <>c
	{
		[Token(Token = "0x40003B6")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x40003B7")]
		public static Func<Vector2Int, Int32> <>9__0_0; //Field offset: 0x8
		[Token(Token = "0x40003B8")]
		public static WriteDelegate<Vector2Int, IntegerField, Int32> <>9__0_1; //Field offset: 0x10
		[Token(Token = "0x40003B9")]
		public static Func<Vector2Int, Int32> <>9__0_2; //Field offset: 0x18
		[Token(Token = "0x40003BA")]
		public static WriteDelegate<Vector2Int, IntegerField, Int32> <>9__0_3; //Field offset: 0x20

		[Address(RVA = "0x1C2A80C", Offset = "0x1C2A80C", Length = "0x5C")]
		[Token(Token = "0x6000600")]
		private static <>c() { }

		[Address(RVA = "0x1C2A868", Offset = "0x1C2A868", Length = "0x8")]
		[Token(Token = "0x6000601")]
		public <>c() { }

		[Address(RVA = "0x1C2A870", Offset = "0x1C2A870", Length = "0x8")]
		[Token(Token = "0x6000602")]
		internal int <DescribeFields>b__0_0(Vector2Int r) { }

		[Address(RVA = "0x1C2A878", Offset = "0x1C2A878", Length = "0x8")]
		[Token(Token = "0x6000603")]
		internal void <DescribeFields>b__0_1(ref Vector2Int r, int v) { }

		[Address(RVA = "0x1C2A880", Offset = "0x1C2A880", Length = "0x8")]
		[Token(Token = "0x6000604")]
		internal int <DescribeFields>b__0_2(Vector2Int r) { }

		[Address(RVA = "0x1C2A888", Offset = "0x1C2A888", Length = "0x8")]
		[Token(Token = "0x6000605")]
		internal void <DescribeFields>b__0_3(ref Vector2Int r, int v) { }

	}

	[Obsolete("UxmlFactory is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x20000B4")]
	internal class UxmlFactory : UxmlFactory<Vector2IntField, UxmlTraits>
	{

		[Address(RVA = "0x1C2A578", Offset = "0x1C2A578", Length = "0x48")]
		[Token(Token = "0x60005FD")]
		public UxmlFactory() { }

	}

	[Obsolete("UxmlTraits is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x20000B5")]
	internal class UxmlTraits : UxmlTraits<Vector2Int>
	{
		[FieldOffset(Offset = "0x98")]
		[Token(Token = "0x40003B4")]
		private UxmlIntAttributeDescription m_XValue; //Field offset: 0x98
		[FieldOffset(Offset = "0xA0")]
		[Token(Token = "0x40003B5")]
		private UxmlIntAttributeDescription m_YValue; //Field offset: 0xA0

		[Address(RVA = "0x1C2A73C", Offset = "0x1C2A73C", Length = "0xD0")]
		[Token(Token = "0x60005FF")]
		public UxmlTraits() { }

		[Address(RVA = "0x1C2A5C0", Offset = "0x1C2A5C0", Length = "0x17C")]
		[Token(Token = "0x60005FE")]
		public virtual void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc) { }

	}

	[Token(Token = "0x40003B1")]
	public static readonly string ussClassName; //Field offset: 0x0
	[Token(Token = "0x40003B2")]
	public static readonly string labelUssClassName; //Field offset: 0x8
	[Token(Token = "0x40003B3")]
	public static readonly string inputUssClassName; //Field offset: 0x10

	[Address(RVA = "0x1C2A4A4", Offset = "0x1C2A4A4", Length = "0xD4")]
	[Token(Token = "0x60005FC")]
	private static Vector2IntField() { }

	[Address(RVA = "0x1C2A354", Offset = "0x1C2A354", Length = "0x8")]
	[Token(Token = "0x60005FA")]
	public Vector2IntField() { }

	[Address(RVA = "0x1C2A35C", Offset = "0x1C2A35C", Length = "0x148")]
	[Token(Token = "0x60005FB")]
	public Vector2IntField(string label) { }

	[Address(RVA = "0x1C29FD4", Offset = "0x1C29FD4", Length = "0x380")]
	[Token(Token = "0x60005F9")]
	internal virtual FieldDescription<Vector2Int, IntegerField, Int32>[] DescribeFields() { }

}

