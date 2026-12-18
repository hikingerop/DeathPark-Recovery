namespace System.Collections.Generic;

[Token(Token = "0x20005C1")]
public interface ICollection : IEnumerable<T>, IEnumerable
{

	[Token(Token = "0x170006FC")]
	public int Count
	{
		[Token(Token = "0x6002B94")]
		 get { } //Length: 0
	}

	[Token(Token = "0x170006FD")]
	public bool IsReadOnly
	{
		[Token(Token = "0x6002B95")]
		 get { } //Length: 0
	}

	[Token(Token = "0x6002B96")]
	public void Add(T item) { }

	[Token(Token = "0x6002B97")]
	public void Clear() { }

	[Token(Token = "0x6002B98")]
	public bool Contains(T item) { }

	[Token(Token = "0x6002B99")]
	public void CopyTo(T[] array, int arrayIndex) { }

	[Token(Token = "0x6002B94")]
	public int get_Count() { }

	[Token(Token = "0x6002B95")]
	public bool get_IsReadOnly() { }

	[Token(Token = "0x6002B9A")]
	public bool Remove(T item) { }

}

