namespace UnityEngine.Rendering;

[Token(Token = "0x2000057")]
public static class HashSetPool
{
	[CompilerGenerated]
	[Token(Token = "0x2000058")]
	private sealed class <>c
	{
		[Token(Token = "0x4000133")]
		public static readonly <>c<T> <>9; //Field offset: 0x0

		[Address(RVA = "0xF67698", Offset = "0xF67698", Length = "0xD8")]
		[Token(Token = "0x60004AC")]
		private static <>c() { }

		[Address(RVA = "0xF67770", Offset = "0xF67770", Length = "0x8")]
		[Token(Token = "0x60004AD")]
		public <>c() { }

		[Address(RVA = "0xF67778", Offset = "0xF67778", Length = "0x24")]
		[Token(Token = "0x60004AE")]
		internal void <.cctor>b__4_0(HashSet<T> l) { }

	}

	[Token(Token = "0x4000132")]
	private static readonly ObjectPool<HashSet`1<T>> s_Pool; //Field offset: 0x0

	[Address(RVA = "0xFF44D4", Offset = "0xFF44D4", Length = "0x1FC")]
	[Token(Token = "0x60004AB")]
	private static HashSetPool`1() { }

	[Address(RVA = "0xFF4290", Offset = "0xFF4290", Length = "0xB8")]
	[Token(Token = "0x60004A8")]
	public static HashSet<T> Get() { }

	[Address(RVA = "0xFF4348", Offset = "0xFF4348", Length = "0xD0")]
	[Token(Token = "0x60004A9")]
	public static PooledObject<HashSet<T>> Get(out HashSet<T>& value) { }

	[Address(RVA = "0xFF4418", Offset = "0xFF4418", Length = "0xBC")]
	[Token(Token = "0x60004AA")]
	public static void Release(HashSet<T> toRelease) { }

}

