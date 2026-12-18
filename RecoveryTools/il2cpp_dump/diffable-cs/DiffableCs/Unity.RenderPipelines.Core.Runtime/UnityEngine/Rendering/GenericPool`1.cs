namespace UnityEngine.Rendering;

[Token(Token = "0x2000053")]
public static class GenericPool
{
	[Token(Token = "0x400012E")]
	private static readonly ObjectPool<T> s_Pool; //Field offset: 0x0

	[Address(RVA = "0xFF3108", Offset = "0xFF3108", Length = "0xEC")]
	[Token(Token = "0x600049C")]
	private static GenericPool`1() { }

	[Address(RVA = "0xFF2C88", Offset = "0xFF2C88", Length = "0x15C")]
	[Token(Token = "0x6000499")]
	public static T Get() { }

	[Address(RVA = "0xFF2DE4", Offset = "0xFF2DE4", Length = "0x16C")]
	[Token(Token = "0x600049A")]
	public static PooledObject<T> Get(out T value) { }

	[Address(RVA = "0xFF2F50", Offset = "0xFF2F50", Length = "0x1B8")]
	[Token(Token = "0x600049B")]
	public static void Release(T toRelease) { }

}

