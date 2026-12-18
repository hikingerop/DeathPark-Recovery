namespace System.ComponentModel;

[Token(Token = "0x2000104")]
public interface ISite : IServiceProvider
{

	[Token(Token = "0x1700013B")]
	public IContainer Container
	{
		[Token(Token = "0x600063A")]
		 get { } //Length: 0
	}

	[Token(Token = "0x1700013C")]
	public bool DesignMode
	{
		[Token(Token = "0x600063B")]
		 get { } //Length: 0
	}

	[Token(Token = "0x1700013D")]
	public string Name
	{
		[Token(Token = "0x600063C")]
		 get { } //Length: 0
	}

	[Token(Token = "0x600063A")]
	public IContainer get_Container() { }

	[Token(Token = "0x600063B")]
	public bool get_DesignMode() { }

	[Token(Token = "0x600063C")]
	public string get_Name() { }

}

