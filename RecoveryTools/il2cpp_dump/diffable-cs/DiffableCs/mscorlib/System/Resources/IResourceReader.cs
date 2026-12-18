namespace System.Resources;

[Token(Token = "0x2000488")]
public interface IResourceReader : IEnumerable, IDisposable
{

	[Token(Token = "0x60020C6")]
	public void Close() { }

	[Token(Token = "0x60020C7")]
	public IDictionaryEnumerator GetEnumerator() { }

}

