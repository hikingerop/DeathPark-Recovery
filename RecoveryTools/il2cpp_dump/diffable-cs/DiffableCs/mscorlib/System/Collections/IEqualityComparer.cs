namespace System.Collections;

[Token(Token = "0x200057B")]
public interface IEqualityComparer
{

	[Token(Token = "0x6002877")]
	public bool Equals(object x, object y) { }

	[Token(Token = "0x6002878")]
	public int GetHashCode(object obj) { }

}

