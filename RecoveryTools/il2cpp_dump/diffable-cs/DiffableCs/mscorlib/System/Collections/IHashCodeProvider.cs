namespace System.Collections;

[Obsolete("Please use IEqualityComparer instead.")]
[Token(Token = "0x20005A3")]
public interface IHashCodeProvider
{

	[Token(Token = "0x6002A23")]
	public int GetHashCode(object obj) { }

}

