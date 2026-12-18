namespace System.Collections.Generic;

[Token(Token = "0x20005F6")]
internal sealed class LongEnumEqualityComparer : EqualityComparer<T>, ISerializable
{

	[Address(RVA = "0x1016094", Offset = "0x1016094", Length = "0x10")]
	[Token(Token = "0x6002CDD")]
	public LongEnumEqualityComparer`1() { }

	[Address(RVA = "0x10160A4", Offset = "0x10160A4", Length = "0x10")]
	[Token(Token = "0x6002CDE")]
	public LongEnumEqualityComparer`1(SerializationInfo information, StreamingContext context) { }

	[Address(RVA = "0x1015EAC", Offset = "0x1015EAC", Length = "0xD8")]
	[Token(Token = "0x6002CD9")]
	public virtual bool Equals(T x, T y) { }

	[Address(RVA = "0x1016018", Offset = "0x1016018", Length = "0x44")]
	[Token(Token = "0x6002CDB")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1015F84", Offset = "0x1015F84", Length = "0x94")]
	[Token(Token = "0x6002CDA")]
	public virtual int GetHashCode(T obj) { }

	[Address(RVA = "0x101605C", Offset = "0x101605C", Length = "0x38")]
	[Token(Token = "0x6002CDC")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x10160B4", Offset = "0x10160B4", Length = "0x5C")]
	[Token(Token = "0x6002CDF")]
	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }

}

