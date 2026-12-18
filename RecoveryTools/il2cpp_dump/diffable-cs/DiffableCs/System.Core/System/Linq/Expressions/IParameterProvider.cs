namespace System.Linq.Expressions;

[Token(Token = "0x2000083")]
internal interface IParameterProvider
{

	[Token(Token = "0x17000085")]
	public int ParameterCount
	{
		[Token(Token = "0x60003D5")]
		 get { } //Length: 0
	}

	[Token(Token = "0x60003D5")]
	public int get_ParameterCount() { }

	[Token(Token = "0x60003D4")]
	public ParameterExpression GetParameter(int index) { }

}

