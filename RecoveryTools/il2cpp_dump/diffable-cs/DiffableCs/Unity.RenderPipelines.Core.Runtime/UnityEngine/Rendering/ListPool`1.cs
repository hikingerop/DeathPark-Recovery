namespace UnityEngine.Rendering;

[Token(Token = "0x2000055")]
public static class ListPool
{
	[CompilerGenerated]
	[Token(Token = "0x2000056")]
	private sealed class <>c
	{
		[Token(Token = "0x4000131")]
		public static readonly <>c<T> <>9; //Field offset: 0x0

		[Address(RVA = "0xF678B4", Offset = "0xF678B4", Length = "0xD8")]
		[Token(Token = "0x60004A5")]
		private static <>c() { }

		[Address(RVA = "0xF6798C", Offset = "0xF6798C", Length = "0x8")]
		[Token(Token = "0x60004A6")]
		public <>c() { }

		[Address(RVA = "0xF67994", Offset = "0xF67994", Length = "0x6C")]
		[Token(Token = "0x60004A7")]
		internal void <.cctor>b__4_0(List<T> l) { }

	}

	[Token(Token = "0x4000130")]
	private static readonly ObjectPool<List`1<T>> s_Pool; //Field offset: 0x0

	[Address(RVA = "0x101194C", Offset = "0x101194C", Length = "0x1FC")]
	[Token(Token = "0x60004A4")]
	private static ListPool`1() { }

	[Address(RVA = "0x1011708", Offset = "0x1011708", Length = "0xB8")]
	[Token(Token = "0x60004A1")]
	public static List<T> Get() { }

	[Address(RVA = "0x10117C0", Offset = "0x10117C0", Length = "0xD0")]
	[Token(Token = "0x60004A2")]
	public static PooledObject<List<T>> Get(out List<T>& value) { }

	[Address(RVA = "0x1011890", Offset = "0x1011890", Length = "0xBC")]
	[Token(Token = "0x60004A3")]
	public static void Release(List<T> toRelease) { }

}

