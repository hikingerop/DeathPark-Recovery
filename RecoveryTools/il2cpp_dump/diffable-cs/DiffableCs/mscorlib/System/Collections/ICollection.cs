namespace System.Collections;

[Token(Token = "0x2000575")]
public interface ICollection : IEnumerable
{

	[Token(Token = "0x1700060A")]
	public int Count
	{
		[Token(Token = "0x6002862")]
		 get { } //Length: 0
	}

	[Token(Token = "0x1700060C")]
	public bool IsSynchronized
	{
		[Token(Token = "0x6002864")]
		 get { } //Length: 0
	}

	[Token(Token = "0x1700060B")]
	public object SyncRoot
	{
		[Token(Token = "0x6002863")]
		 get { } //Length: 0
	}

	[Token(Token = "0x6002861")]
	public void CopyTo(Array array, int index) { }

	[Token(Token = "0x6002862")]
	public int get_Count() { }

	[Token(Token = "0x6002864")]
	public bool get_IsSynchronized() { }

	[Token(Token = "0x6002863")]
	public object get_SyncRoot() { }

}

