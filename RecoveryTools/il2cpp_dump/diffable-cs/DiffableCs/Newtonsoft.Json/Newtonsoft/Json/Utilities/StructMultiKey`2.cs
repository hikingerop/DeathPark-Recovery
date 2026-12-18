namespace Newtonsoft.Json.Utilities;

[IsReadOnly]
[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x2000095")]
internal struct StructMultiKey : IEquatable<StructMultiKey`2<T1, T2>>
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400024F")]
	public readonly T1 Value1; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000250")]
	public readonly T2 Value2; //Field offset: 0x0

	[Address(RVA = "0x105D794", Offset = "0x105D794", Length = "0x1F0")]
	[Token(Token = "0x60003D0")]
	public StructMultiKey`2(T1 v1, T2 v2) { }

	[Address(RVA = "0x105DD7C", Offset = "0x105DD7C", Length = "0x18C")]
	[NullableContext(2)]
	[Token(Token = "0x60003D2")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x105DF08", Offset = "0x105DF08", Length = "0x320")]
	[Token(Token = "0x60003D3")]
	public override bool Equals(StructMultiKey<T1, T2> other) { }

	[Address(RVA = "0x105D984", Offset = "0x105D984", Length = "0x3F8")]
	[Token(Token = "0x60003D1")]
	public virtual int GetHashCode() { }

}

