namespace System.Runtime.Remoting.Contexts;

[ComVisible(True)]
[Token(Token = "0x2000351")]
public interface IContextProperty
{

	[Token(Token = "0x170002F9")]
	public string Name
	{
		[Token(Token = "0x6001B2A")]
		 get { } //Length: 0
	}

	[Token(Token = "0x6001B2B")]
	public void Freeze(Context newContext) { }

	[Token(Token = "0x6001B2A")]
	public string get_Name() { }

	[Token(Token = "0x6001B2C")]
	public bool IsNewContextOK(Context newCtx) { }

}

