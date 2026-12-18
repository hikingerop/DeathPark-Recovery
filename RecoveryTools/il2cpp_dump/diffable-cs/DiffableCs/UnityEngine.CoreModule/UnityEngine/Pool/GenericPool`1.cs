namespace UnityEngine.Pool;

[Token(Token = "0x200028F")]
public class GenericPool
{
	[CompilerGenerated]
	[Token(Token = "0x2000290")]
	private sealed class <>c
	{
		[Token(Token = "0x40006DF")]
		public static readonly <>c<T> <>9; //Field offset: 0x0

		[Address(RVA = "0xF66790", Offset = "0xF66790", Length = "0xD8")]
		[Token(Token = "0x6000D8C")]
		private static <>c() { }

		[Address(RVA = "0xF66868", Offset = "0xF66868", Length = "0x8")]
		[Token(Token = "0x6000D8D")]
		public <>c() { }

		[Address(RVA = "0xF66870", Offset = "0xF66870", Length = "0x24")]
		[Token(Token = "0x6000D8E")]
		internal T <.cctor>b__5_0() { }

	}

	[Token(Token = "0x40006DE")]
	internal static readonly ObjectPool<T> s_Pool; //Field offset: 0x0

	[Address(RVA = "0xFF2A78", Offset = "0xFF2A78", Length = "0x210")]
	[Token(Token = "0x6000D8B")]
	private static GenericPool`1() { }

	[Address(RVA = "0xFF27BC", Offset = "0xFF27BC", Length = "0xAC")]
	[Token(Token = "0x6000D88")]
	public static T Get() { }

	[Address(RVA = "0xFF2868", Offset = "0xFF2868", Length = "0xBC")]
	[Token(Token = "0x6000D89")]
	public static PooledObject<T> Get(out T value) { }

	[Address(RVA = "0xFF2924", Offset = "0xFF2924", Length = "0x154")]
	[Token(Token = "0x6000D8A")]
	public static void Release(T toRelease) { }

}

