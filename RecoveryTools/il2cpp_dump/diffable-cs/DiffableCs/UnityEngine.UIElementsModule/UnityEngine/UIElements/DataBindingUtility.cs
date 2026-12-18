namespace UnityEngine.UIElements;

[Token(Token = "0x200003E")]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
internal static class DataBindingUtility
{
	[CompilerGenerated]
	[Token(Token = "0x200003F")]
	private sealed class <>c
	{
		[Token(Token = "0x400013F")]
		public static readonly <>c <>9; //Field offset: 0x0

		[Address(RVA = "0x1B36E88", Offset = "0x1B36E88", Length = "0x5C")]
		[Token(Token = "0x60001F3")]
		private static <>c() { }

		[Address(RVA = "0x1B36EE4", Offset = "0x1B36EE4", Length = "0x8")]
		[Token(Token = "0x60001F4")]
		public <>c() { }

		[Address(RVA = "0x1B36EEC", Offset = "0x1B36EEC", Length = "0x54")]
		[Token(Token = "0x60001F5")]
		internal TypePathVisitor <.cctor>b__23_0() { }

		[Address(RVA = "0x1B36F40", Offset = "0x1B36F40", Length = "0x18")]
		[Token(Token = "0x60001F6")]
		internal void <.cctor>b__23_1(TypePathVisitor v) { }

		[Address(RVA = "0x1B36F58", Offset = "0x1B36F58", Length = "0x54")]
		[Token(Token = "0x60001F7")]
		internal AutoCompletePathVisitor <.cctor>b__23_2() { }

		[Address(RVA = "0x1B36FAC", Offset = "0x1B36FAC", Length = "0x18")]
		[Token(Token = "0x60001F8")]
		internal void <.cctor>b__23_3(AutoCompletePathVisitor v) { }

	}

	[Token(Token = "0x400013C")]
	private static readonly ObjectPool<TypePathVisitor> k_TypeVisitors; //Field offset: 0x0
	[Token(Token = "0x400013D")]
	private static readonly ObjectPool<AutoCompletePathVisitor> k_AutoCompleteVisitors; //Field offset: 0x8
	[Token(Token = "0x400013E")]
	private static readonly Regex s_ReplaceIndices; //Field offset: 0x10

	[Address(RVA = "0x1B36BA0", Offset = "0x1B36BA0", Length = "0x2E8")]
	[Token(Token = "0x60001F2")]
	private static DataBindingUtility() { }

	[Address(RVA = "0x1B36A04", Offset = "0x1B36A04", Length = "0x19C")]
	[Token(Token = "0x60001F1")]
	public static bool TryGetBinding(VisualElement element, in BindingId bindingId, out BindingInfo bindingInfo) { }

}

