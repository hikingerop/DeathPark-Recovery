namespace System.Collections.Generic;

[DefaultMember("Item")]
[Token(Token = "0x20005C4")]
public interface IDictionary : ICollection<KeyValuePair`2<TKey, TValue>>, IEnumerable<KeyValuePair`2<TKey, TValue>>, IEnumerable
{

	[Token(Token = "0x170006FE")]
	public TValue Item
	{
		[Token(Token = "0x6002B9C")]
		 get { } //Length: 0
		[Token(Token = "0x6002B9D")]
		 set { } //Length: 0
	}

	[Token(Token = "0x170006FF")]
	public ICollection<TKey> Keys
	{
		[Token(Token = "0x6002B9E")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000700")]
	public ICollection<TValue> Values
	{
		[Token(Token = "0x6002B9F")]
		 get { } //Length: 0
	}

	[Token(Token = "0x6002BA1")]
	public void Add(TKey key, TValue value) { }

	[Token(Token = "0x6002BA0")]
	public bool ContainsKey(TKey key) { }

	[Token(Token = "0x6002B9C")]
	public TValue get_Item(TKey key) { }

	[Token(Token = "0x6002B9E")]
	public ICollection<TKey> get_Keys() { }

	[Token(Token = "0x6002B9F")]
	public ICollection<TValue> get_Values() { }

	[Token(Token = "0x6002BA2")]
	public bool Remove(TKey key) { }

	[Token(Token = "0x6002B9D")]
	public void set_Item(TKey key, TValue value) { }

	[Token(Token = "0x6002BA3")]
	public bool TryGetValue(TKey key, out TValue value) { }

}

