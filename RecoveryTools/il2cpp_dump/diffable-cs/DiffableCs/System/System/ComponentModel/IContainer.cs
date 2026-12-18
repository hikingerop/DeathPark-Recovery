namespace System.ComponentModel;

[Token(Token = "0x2000103")]
public interface IContainer : IDisposable
{

	[Token(Token = "0x1700013A")]
	public ComponentCollection Components
	{
		[Token(Token = "0x6000638")]
		 get { } //Length: 0
	}

	[Token(Token = "0x6000638")]
	public ComponentCollection get_Components() { }

	[Token(Token = "0x6000639")]
	public void Remove(IComponent component) { }

}

