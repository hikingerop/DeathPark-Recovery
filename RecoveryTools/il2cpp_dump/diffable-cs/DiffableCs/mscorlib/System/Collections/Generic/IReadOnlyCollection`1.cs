namespace System.Collections.Generic;

[Token(Token = "0x20005CC")]
public interface IReadOnlyCollection : IEnumerable<T>, IEnumerable
{

	[Token(Token = "0x17000703")]
	public int Count
	{
		[Token(Token = "0x6002BAD")]
		 get { } //Length: 0
	}

	[Token(Token = "0x6002BAD")]
	public int get_Count() { }

}

