namespace Newtonsoft.Json.Utilities;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x200003F")]
internal class BidirectionalDictionary
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000147")]
	private readonly IDictionary<TFirst, TSecond> _firstToSecond; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000148")]
	private readonly IDictionary<TSecond, TFirst> _secondToFirst; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000149")]
	private readonly string _duplicateFirstErrorMessage; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400014A")]
	private readonly string _duplicateSecondErrorMessage; //Field offset: 0x0

	[Address(RVA = "0xF9FB24", Offset = "0xF9FB24", Length = "0xC0")]
	[Token(Token = "0x60001DB")]
	public BidirectionalDictionary`2(IEqualityComparer<TFirst> firstEqualityComparer, IEqualityComparer<TSecond> secondEqualityComparer, string duplicateFirstErrorMessage, string duplicateSecondErrorMessage) { }

	[Address(RVA = "0xF9FBE4", Offset = "0xF9FBE4", Length = "0x7B0")]
	[Token(Token = "0x60001DC")]
	public void Set(TFirst first, TSecond second) { }

	[Address(RVA = "0xFA0394", Offset = "0xFA0394", Length = "0x164")]
	[Token(Token = "0x60001DD")]
	public bool TryGetByFirst(TFirst first, out TSecond second) { }

	[Address(RVA = "0xFA04F8", Offset = "0xFA04F8", Length = "0x164")]
	[Token(Token = "0x60001DE")]
	public bool TryGetBySecond(TSecond second, out TFirst first) { }

}

