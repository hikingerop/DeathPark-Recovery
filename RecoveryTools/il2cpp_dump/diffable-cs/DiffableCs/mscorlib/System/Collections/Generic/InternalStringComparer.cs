namespace System.Collections.Generic;

[Token(Token = "0x20005F7")]
internal sealed class InternalStringComparer : EqualityComparer<String>
{

	[Address(RVA = "0x125516C", Offset = "0x125516C", Length = "0x48")]
	[Token(Token = "0x6002CE3")]
	public InternalStringComparer() { }

	[Address(RVA = "0x12550D4", Offset = "0x12550D4", Length = "0x30")]
	[Token(Token = "0x6002CE1")]
	public virtual bool Equals(string x, string y) { }

	[Address(RVA = "0x12550B4", Offset = "0x12550B4", Length = "0x20")]
	[Token(Token = "0x6002CE0")]
	public virtual int GetHashCode(string obj) { }

	[Address(RVA = "0x1255104", Offset = "0x1255104", Length = "0x68")]
	[Token(Token = "0x6002CE2")]
	internal virtual int IndexOf(String[] array, string value, int startIndex, int count) { }

}

