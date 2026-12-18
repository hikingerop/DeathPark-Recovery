namespace UnityEngine.Rendering;

[Token(Token = "0x2000054")]
public static class UnsafeGenericPool
{
	[Token(Token = "0x400012F")]
	private static readonly ObjectPool<T> s_Pool; //Field offset: 0x0

	[Address(RVA = "0x107F70C", Offset = "0x107F70C", Length = "0xEC")]
	[Token(Token = "0x60004A0")]
	private static UnsafeGenericPool`1() { }

	[Address(RVA = "0x107F28C", Offset = "0x107F28C", Length = "0x15C")]
	[Token(Token = "0x600049D")]
	public static T Get() { }

	[Address(RVA = "0x107F3E8", Offset = "0x107F3E8", Length = "0x16C")]
	[Token(Token = "0x600049E")]
	public static PooledObject<T> Get(out T value) { }

	[Address(RVA = "0x107F554", Offset = "0x107F554", Length = "0x1B8")]
	[Token(Token = "0x600049F")]
	public static void Release(T toRelease) { }

}

