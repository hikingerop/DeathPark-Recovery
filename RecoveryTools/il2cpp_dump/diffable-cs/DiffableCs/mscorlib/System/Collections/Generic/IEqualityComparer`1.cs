namespace System.Collections.Generic;

[Token(Token = "0x20005CA")]
public interface IEqualityComparer
{

	[Token(Token = "0x6002BA6")]
	public bool Equals(T x, T y) { }

	[Token(Token = "0x6002BA7")]
	public int GetHashCode(T obj) { }

}

