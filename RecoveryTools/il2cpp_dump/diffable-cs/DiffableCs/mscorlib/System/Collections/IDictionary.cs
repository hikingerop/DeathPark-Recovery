namespace System.Collections;

[DefaultMember("Item")]
[Token(Token = "0x2000577")]
public interface IDictionary : ICollection, IEnumerable
{

	[Token(Token = "0x17000610")]
	public bool IsReadOnly
	{
		[Token(Token = "0x600286D")]
		 get { } //Length: 0
	}

	[Token(Token = "0x1700060D")]
	public object Item
	{
		[Token(Token = "0x6002866")]
		 get { } //Length: 0
		[Token(Token = "0x6002867")]
		 set { } //Length: 0
	}

	[Token(Token = "0x1700060E")]
	public ICollection Keys
	{
		[Token(Token = "0x6002868")]
		 get { } //Length: 0
	}

	[Token(Token = "0x1700060F")]
	public ICollection Values
	{
		[Token(Token = "0x6002869")]
		 get { } //Length: 0
	}

	[Token(Token = "0x600286B")]
	public void Add(object key, object value) { }

	[Token(Token = "0x600286C")]
	public void Clear() { }

	[Token(Token = "0x600286A")]
	public bool Contains(object key) { }

	[Token(Token = "0x600286D")]
	public bool get_IsReadOnly() { }

	[Token(Token = "0x6002866")]
	public object get_Item(object key) { }

	[Token(Token = "0x6002868")]
	public ICollection get_Keys() { }

	[Token(Token = "0x6002869")]
	public ICollection get_Values() { }

	[Token(Token = "0x600286E")]
	public IDictionaryEnumerator GetEnumerator() { }

	[Token(Token = "0x600286F")]
	public void Remove(object key) { }

	[Token(Token = "0x6002867")]
	public void set_Item(object key, object value) { }

}

