namespace System.Collections.Generic;

[Token(Token = "0x20005F2")]
internal class ByteEqualityComparer : EqualityComparer<Byte>
{

	[Address(RVA = "0x125506C", Offset = "0x125506C", Length = "0x48")]
	[Token(Token = "0x6002CCB")]
	public ByteEqualityComparer() { }

	[Address(RVA = "0x1254DA8", Offset = "0x1254DA8", Length = "0x10")]
	[Token(Token = "0x6002CC5")]
	public virtual bool Equals(byte x, byte y) { }

	[Address(RVA = "0x1254FC0", Offset = "0x1254FC0", Length = "0x78")]
	[Token(Token = "0x6002CC9")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1254DB8", Offset = "0x1254DB8", Length = "0x1C")]
	[Token(Token = "0x6002CC6")]
	public virtual int GetHashCode(byte b) { }

	[Address(RVA = "0x1255038", Offset = "0x1255038", Length = "0x34")]
	[Token(Token = "0x6002CCA")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1254DD4", Offset = "0x1254DD4", Length = "0x190")]
	[Token(Token = "0x6002CC7")]
	internal virtual int IndexOf(Byte[] array, byte value, int startIndex, int count) { }

	[Address(RVA = "0x1254F64", Offset = "0x1254F64", Length = "0x5C")]
	[Token(Token = "0x6002CC8")]
	internal virtual int LastIndexOf(Byte[] array, byte value, int startIndex, int count) { }

}

