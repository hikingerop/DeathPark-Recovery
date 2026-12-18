namespace Unity.Collections;

[Extension]
[Token(Token = "0x2000045")]
[VisibleToOtherModules]
internal static class CollectionExtensions
{
	[CompilerGenerated]
	[Token(Token = "0x2000046")]
	private sealed class <>c__DisplayClass3_0
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000DE")]
		public Func<T, String> serializeElement; //Field offset: 0x0

		[Address(RVA = "0xF6EFD0", Offset = "0xF6EFD0", Length = "0x8")]
		[Token(Token = "0x60000B3")]
		public <>c__DisplayClass3_0`1() { }

		[Address(RVA = "0xF6EFD8", Offset = "0xF6EFD8", Length = "0x158")]
		[Token(Token = "0x60000B4")]
		internal string <SerializedView>b__0(T t) { }

	}


	[Address(RVA = "0xF0534C", Offset = "0xF0534C", Length = "0x184")]
	[Extension]
	[Token(Token = "0x60000B2")]
	internal static string SerializedView(IEnumerable<T> collection, Func<T, String> serializeElement) { }

}

