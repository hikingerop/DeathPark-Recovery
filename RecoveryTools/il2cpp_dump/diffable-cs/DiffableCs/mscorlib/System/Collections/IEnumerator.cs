namespace System.Collections;

[Token(Token = "0x200057A")]
public interface IEnumerator
{

	[Token(Token = "0x17000614")]
	public object Current
	{
		[Token(Token = "0x6002875")]
		 get { } //Length: 0
	}

	[Token(Token = "0x6002875")]
	public object get_Current() { }

	[Token(Token = "0x6002874")]
	public bool MoveNext() { }

	[Token(Token = "0x6002876")]
	public void Reset() { }

}

