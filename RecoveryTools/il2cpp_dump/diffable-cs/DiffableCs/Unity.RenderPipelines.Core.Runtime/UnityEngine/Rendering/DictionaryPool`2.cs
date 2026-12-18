namespace UnityEngine.Rendering;

[Token(Token = "0x2000059")]
public static class DictionaryPool
{
	[CompilerGenerated]
	[Token(Token = "0x200005A")]
	private sealed class <>c
	{
		[Token(Token = "0x4000135")]
		public static readonly <>c<TKey, TValue> <>9; //Field offset: 0x0

		[Address(RVA = "0xF68FF4", Offset = "0xF68FF4", Length = "0xD8")]
		[Token(Token = "0x60004B3")]
		private static <>c() { }

		[Address(RVA = "0xF690CC", Offset = "0xF690CC", Length = "0x8")]
		[Token(Token = "0x60004B4")]
		public <>c() { }

		[Address(RVA = "0xF690D4", Offset = "0xF690D4", Length = "0x24")]
		[Token(Token = "0x60004B5")]
		internal void <.cctor>b__4_0(Dictionary<TKey, TValue> l) { }

	}

	[Token(Token = "0x4000134")]
	private static readonly ObjectPool<Dictionary`2<TKey, TValue>> s_Pool; //Field offset: 0x0

	[Address(RVA = "0xFBE9A8", Offset = "0xFBE9A8", Length = "0x1FC")]
	[Token(Token = "0x60004B2")]
	private static DictionaryPool`2() { }

	[Address(RVA = "0xFBE764", Offset = "0xFBE764", Length = "0xB8")]
	[Token(Token = "0x60004AF")]
	public static Dictionary<TKey, TValue> Get() { }

	[Address(RVA = "0xFBE81C", Offset = "0xFBE81C", Length = "0xD0")]
	[Token(Token = "0x60004B0")]
	public static PooledObject<Dictionary<TKey, TValue>> Get(out Dictionary<TKey, TValue>& value) { }

	[Address(RVA = "0xFBE8EC", Offset = "0xFBE8EC", Length = "0xBC")]
	[Token(Token = "0x60004B1")]
	public static void Release(Dictionary<TKey, TValue> toRelease) { }

}

