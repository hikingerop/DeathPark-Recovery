namespace UnityEngine.UIElements;

[Token(Token = "0x20004DF")]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
internal class ObjectListPool
{
	[CompilerGenerated]
	[Token(Token = "0x20004E0")]
	private sealed class <>c
	{
		[Token(Token = "0x4001006")]
		public static readonly <>c<T> <>9; //Field offset: 0x0

		[Address(RVA = "0xF67A00", Offset = "0xF67A00", Length = "0xD8")]
		[Token(Token = "0x6002375")]
		private static <>c() { }

		[Address(RVA = "0xF67AD8", Offset = "0xF67AD8", Length = "0x8")]
		[Token(Token = "0x6002376")]
		public <>c() { }

		[Address(RVA = "0xF67AE0", Offset = "0xF67AE0", Length = "0x48")]
		[Token(Token = "0x6002377")]
		internal List<T> <.cctor>b__4_0() { }

	}

	[Token(Token = "0x4001005")]
	private static ObjectPool<List`1<T>> pool; //Field offset: 0x0

	[Address(RVA = "0x1025C54", Offset = "0x1025C54", Length = "0x1F8")]
	[Token(Token = "0x6002374")]
	private static ObjectListPool`1() { }

	[Address(RVA = "0x1025A80", Offset = "0x1025A80", Length = "0xB8")]
	[Token(Token = "0x6002372")]
	public static List<T> Get() { }

	[Address(RVA = "0x1025B38", Offset = "0x1025B38", Length = "0x11C")]
	[Token(Token = "0x6002373")]
	public static void Release(List<T> elements) { }

}

