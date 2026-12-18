namespace System.Collections.Generic;

[Token(Token = "0x20005F4")]
internal sealed class SByteEnumEqualityComparer : EnumEqualityComparer<T>, ISerializable
{

	[Address(RVA = "0x104870C", Offset = "0x104870C", Length = "0x10")]
	[Token(Token = "0x6002CD3")]
	public SByteEnumEqualityComparer`1() { }

	[Address(RVA = "0x104871C", Offset = "0x104871C", Length = "0x10")]
	[Token(Token = "0x6002CD4")]
	public SByteEnumEqualityComparer`1(SerializationInfo information, StreamingContext context) { }

	[Address(RVA = "0x104872C", Offset = "0x104872C", Length = "0x94")]
	[Token(Token = "0x6002CD5")]
	public virtual int GetHashCode(T obj) { }

}

