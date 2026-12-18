namespace System.Collections.Generic;

[Token(Token = "0x20005F5")]
internal sealed class ShortEnumEqualityComparer : EnumEqualityComparer<T>, ISerializable
{

	[Address(RVA = "0x104D980", Offset = "0x104D980", Length = "0x10")]
	[Token(Token = "0x6002CD6")]
	public ShortEnumEqualityComparer`1() { }

	[Address(RVA = "0x104D990", Offset = "0x104D990", Length = "0x10")]
	[Token(Token = "0x6002CD7")]
	public ShortEnumEqualityComparer`1(SerializationInfo information, StreamingContext context) { }

	[Address(RVA = "0x104D9A0", Offset = "0x104D9A0", Length = "0x94")]
	[Token(Token = "0x6002CD8")]
	public virtual int GetHashCode(T obj) { }

}

