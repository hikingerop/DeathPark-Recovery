namespace System.Collections.Generic;

[DefaultMember("Item")]
[Token(Token = "0x20005CE")]
public interface IReadOnlyList : IReadOnlyCollection<T>, IEnumerable<T>, IEnumerable
{

	[Token(Token = "0x17000707")]
	public T Item
	{
		[Token(Token = "0x6002BB3")]
		 get { } //Length: 0
	}

	[Token(Token = "0x6002BB3")]
	public T get_Item(int index) { }

}

