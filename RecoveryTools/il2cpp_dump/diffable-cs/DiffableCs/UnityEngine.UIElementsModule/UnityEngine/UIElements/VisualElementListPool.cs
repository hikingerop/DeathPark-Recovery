namespace UnityEngine.UIElements;

[Token(Token = "0x20004DD")]
internal static class VisualElementListPool
{
	[CompilerGenerated]
	[Token(Token = "0x20004DE")]
	private sealed class <>c
	{
		[Token(Token = "0x4001004")]
		public static readonly <>c <>9; //Field offset: 0x0

		[Address(RVA = "0x1BBA0F4", Offset = "0x1BBA0F4", Length = "0x5C")]
		[Token(Token = "0x600236F")]
		private static <>c() { }

		[Address(RVA = "0x1BBA150", Offset = "0x1BBA150", Length = "0x8")]
		[Token(Token = "0x6002370")]
		public <>c() { }

		[Address(RVA = "0x1BBA158", Offset = "0x1BBA158", Length = "0x68")]
		[Token(Token = "0x6002371")]
		internal List<VisualElement> <.cctor>b__4_0() { }

	}

	[Token(Token = "0x4001003")]
	private static ObjectPool<List`1<VisualElement>> pool; //Field offset: 0x0

	[Address(RVA = "0x1BB9FE4", Offset = "0x1BB9FE4", Length = "0x110")]
	[Token(Token = "0x600236E")]
	private static VisualElementListPool() { }

	[Address(RVA = "0x1BB9D58", Offset = "0x1BB9D58", Length = "0xBC")]
	[Token(Token = "0x600236B")]
	public static List<VisualElement> Copy(List<VisualElement> elements) { }

	[Address(RVA = "0x1BB9E14", Offset = "0x1BB9E14", Length = "0xEC")]
	[Token(Token = "0x600236C")]
	public static List<VisualElement> Get(int initialCapacity = 0) { }

	[Address(RVA = "0x1BB9F00", Offset = "0x1BB9F00", Length = "0xE4")]
	[Token(Token = "0x600236D")]
	public static void Release(List<VisualElement> elements) { }

}

