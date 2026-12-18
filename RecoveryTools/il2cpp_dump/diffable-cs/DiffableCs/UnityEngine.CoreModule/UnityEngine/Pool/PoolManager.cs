namespace UnityEngine.Pool;

[Token(Token = "0x2000294")]
internal static class PoolManager
{
	[Token(Token = "0x40006E9")]
	private static readonly List<WeakReference`1<IPool>> s_WeakPoolReferences; //Field offset: 0x0

	[Address(RVA = "0x1A4712C", Offset = "0x1A4712C", Length = "0x8C")]
	[Token(Token = "0x6000D9A")]
	private static PoolManager() { }

	[Address(RVA = "0x1A47060", Offset = "0x1A47060", Length = "0xCC")]
	[Token(Token = "0x6000D99")]
	public static void Register(IPool pool) { }

}

