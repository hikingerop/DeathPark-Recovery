namespace System.Collections.Generic;

[Token(Token = "0x20005F3")]
internal class EnumEqualityComparer : EqualityComparer<T>, ISerializable
{

	[Address(RVA = "0xFD39FC", Offset = "0xFD39FC", Length = "0x10")]
	[Token(Token = "0x6002CCE")]
	public EnumEqualityComparer`1() { }

	[Address(RVA = "0xFD3A0C", Offset = "0xFD3A0C", Length = "0x10")]
	[Token(Token = "0x6002CCF")]
	protected EnumEqualityComparer`1(SerializationInfo information, StreamingContext context) { }

	[Address(RVA = "0xFD3890", Offset = "0xFD3890", Length = "0xD8")]
	[Token(Token = "0x6002CCC")]
	public virtual bool Equals(T x, T y) { }

	[Address(RVA = "0xFD3AF0", Offset = "0xFD3AF0", Length = "0x60")]
	[Token(Token = "0x6002CD1")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0xFD3968", Offset = "0xFD3968", Length = "0x94")]
	[Token(Token = "0x6002CCD")]
	public virtual int GetHashCode(T obj) { }

	[Address(RVA = "0xFD3B50", Offset = "0xFD3B50", Length = "0x38")]
	[Token(Token = "0x6002CD2")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0xFD3A1C", Offset = "0xFD3A1C", Length = "0xD4")]
	[Token(Token = "0x6002CD0")]
	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }

}

