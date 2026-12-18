namespace System.ComponentModel.Design;

[Token(Token = "0x2000173")]
public interface IDictionaryService
{

	[Token(Token = "0x60008FF")]
	public object GetValue(object key) { }

	[Token(Token = "0x6000900")]
	public void SetValue(object key, object value) { }

}

