namespace UnityEngine.Pool;

[Token(Token = "0x200028D")]
public class CollectionPool
{
	[CompilerGenerated]
	[Token(Token = "0x200028E")]
	private sealed class <>c
	{
		[Token(Token = "0x40006DD")]
		public static readonly <>c<TCollection, TItem> <>9; //Field offset: 0x0

		[Address(RVA = "0xF68D24", Offset = "0xF68D24", Length = "0xD8")]
		[Token(Token = "0x6000D84")]
		private static <>c() { }

		[Address(RVA = "0xF68DFC", Offset = "0xF68DFC", Length = "0x8")]
		[Token(Token = "0x6000D85")]
		public <>c() { }

		[Address(RVA = "0xF68E04", Offset = "0xF68E04", Length = "0x24")]
		[Token(Token = "0x6000D86")]
		internal TCollection <.cctor>b__5_0() { }

		[Address(RVA = "0xF68E28", Offset = "0xF68E28", Length = "0x90")]
		[Token(Token = "0x6000D87")]
		internal void <.cctor>b__5_1(TCollection l) { }

	}

	[Token(Token = "0x40006DC")]
	internal static readonly ObjectPool<TCollection> s_Pool; //Field offset: 0x0

	[Address(RVA = "0xFA4C58", Offset = "0xFA4C58", Length = "0x2E8")]
	[Token(Token = "0x6000D83")]
	private static CollectionPool`2() { }

	[Address(RVA = "0xFA499C", Offset = "0xFA499C", Length = "0xAC")]
	[Token(Token = "0x6000D80")]
	public static TCollection Get() { }

	[Address(RVA = "0xFA4A48", Offset = "0xFA4A48", Length = "0xBC")]
	[Token(Token = "0x6000D81")]
	public static PooledObject<TCollection> Get(out TCollection value) { }

	[Address(RVA = "0xFA4B04", Offset = "0xFA4B04", Length = "0x154")]
	[Token(Token = "0x6000D82")]
	public static void Release(TCollection toRelease) { }

}

