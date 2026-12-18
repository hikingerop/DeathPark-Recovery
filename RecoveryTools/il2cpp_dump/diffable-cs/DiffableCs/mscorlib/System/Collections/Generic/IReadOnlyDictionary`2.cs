namespace System.Collections.Generic;

[DefaultMember("Item")]
[Token(Token = "0x20005CD")]
public interface IReadOnlyDictionary : IReadOnlyCollection<KeyValuePair`2<TKey, TValue>>, IEnumerable<KeyValuePair`2<TKey, TValue>>, IEnumerable
{

	[Token(Token = "0x17000704")]
	public TValue Item
	{
		[Token(Token = "0x6002BB0")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000705")]
	public IEnumerable<TKey> Keys
	{
		[Token(Token = "0x6002BB1")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000706")]
	public IEnumerable<TValue> Values
	{
		[Token(Token = "0x6002BB2")]
		 get { } //Length: 0
	}

	[Token(Token = "0x6002BAE")]
	public bool ContainsKey(TKey key) { }

	[Token(Token = "0x6002BB0")]
	public TValue get_Item(TKey key) { }

	[Token(Token = "0x6002BB1")]
	public IEnumerable<TKey> get_Keys() { }

	[Token(Token = "0x6002BB2")]
	public IEnumerable<TValue> get_Values() { }

	[Token(Token = "0x6002BAF")]
	public bool TryGetValue(TKey key, out TValue value) { }

}

