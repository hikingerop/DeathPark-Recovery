namespace Newtonsoft.Json.Utilities;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x2000096")]
internal class ThreadSafeStore
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000251")]
	private readonly ConcurrentDictionary<TKey, TValue> _concurrentStore; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000252")]
	private readonly Func<TKey, TValue> _creator; //Field offset: 0x0

	[Address(RVA = "0x1072F64", Offset = "0x1072F64", Length = "0xA8")]
	[Token(Token = "0x60003D4")]
	public ThreadSafeStore`2(Func<TKey, TValue> creator) { }

	[Address(RVA = "0x107300C", Offset = "0x107300C", Length = "0x110")]
	[Token(Token = "0x60003D5")]
	public TValue Get(TKey key) { }

}

