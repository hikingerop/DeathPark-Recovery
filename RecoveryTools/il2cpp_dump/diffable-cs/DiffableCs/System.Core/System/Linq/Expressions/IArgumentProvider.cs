namespace System.Linq.Expressions;

[Token(Token = "0x2000082")]
public interface IArgumentProvider
{

	[Token(Token = "0x17000084")]
	public int ArgumentCount
	{
		[Token(Token = "0x60003D3")]
		 get { } //Length: 0
	}

	[Token(Token = "0x60003D3")]
	public int get_ArgumentCount() { }

	[Token(Token = "0x60003D2")]
	public Expression GetArgument(int index) { }

}

