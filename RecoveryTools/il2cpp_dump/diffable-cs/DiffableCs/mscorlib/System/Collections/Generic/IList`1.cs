namespace System.Collections.Generic;

[DefaultMember("Item")]
[Token(Token = "0x20005CB")]
public interface IList : ICollection<T>, IEnumerable<T>, IEnumerable
{

	[Token(Token = "0x17000702")]
	public T Item
	{
		[Token(Token = "0x6002BA8")]
		 get { } //Length: 0
		[Token(Token = "0x6002BA9")]
		 set { } //Length: 0
	}

	[Token(Token = "0x6002BA8")]
	public T get_Item(int index) { }

	[Token(Token = "0x6002BAA")]
	public int IndexOf(T item) { }

	[Token(Token = "0x6002BAB")]
	public void Insert(int index, T item) { }

	[Token(Token = "0x6002BAC")]
	public void RemoveAt(int index) { }

	[Token(Token = "0x6002BA9")]
	public void set_Item(int index, T value) { }

}

