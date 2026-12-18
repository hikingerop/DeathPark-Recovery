namespace System.Collections;

[Token(Token = "0x2000578")]
public interface IDictionaryEnumerator : IEnumerator
{

	[Token(Token = "0x17000613")]
	public DictionaryEntry Entry
	{
		[Token(Token = "0x6002872")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000611")]
	public object Key
	{
		[Token(Token = "0x6002870")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000612")]
	public object Value
	{
		[Token(Token = "0x6002871")]
		 get { } //Length: 0
	}

	[Token(Token = "0x6002872")]
	public DictionaryEntry get_Entry() { }

	[Token(Token = "0x6002870")]
	public object get_Key() { }

	[Token(Token = "0x6002871")]
	public object get_Value() { }

}

