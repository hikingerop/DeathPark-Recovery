namespace System.Collections;

[DefaultMember("Item")]
[Token(Token = "0x200057C")]
public interface IList : ICollection, IEnumerable
{

	[Token(Token = "0x17000617")]
	public bool IsFixedSize
	{
		[Token(Token = "0x600287F")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000616")]
	public bool IsReadOnly
	{
		[Token(Token = "0x600287E")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000615")]
	public object Item
	{
		[Token(Token = "0x6002879")]
		 get { } //Length: 0
		[Token(Token = "0x600287A")]
		 set { } //Length: 0
	}

	[Token(Token = "0x600287B")]
	public int Add(object value) { }

	[Token(Token = "0x600287D")]
	public void Clear() { }

	[Token(Token = "0x600287C")]
	public bool Contains(object value) { }

	[Token(Token = "0x600287F")]
	public bool get_IsFixedSize() { }

	[Token(Token = "0x600287E")]
	public bool get_IsReadOnly() { }

	[Token(Token = "0x6002879")]
	public object get_Item(int index) { }

	[Token(Token = "0x6002880")]
	public int IndexOf(object value) { }

	[Token(Token = "0x6002881")]
	public void Insert(int index, object value) { }

	[Token(Token = "0x6002882")]
	public void Remove(object value) { }

	[Token(Token = "0x6002883")]
	public void RemoveAt(int index) { }

	[Token(Token = "0x600287A")]
	public void set_Item(int index, object value) { }

}

