namespace Coffee.UIExtensions;

[Token(Token = "0x2000267")]
public interface IParameterTexture
{

	[Token(Token = "0x17000232")]
	public int parameterIndex
	{
		[Token(Token = "0x6000C76")]
		 get { } //Length: 0
		[Token(Token = "0x6000C77")]
		 set { } //Length: 0
	}

	[Token(Token = "0x17000233")]
	public ParameterTexture ptex
	{
		[Token(Token = "0x6000C78")]
		 get { } //Length: 0
	}

	[Token(Token = "0x6000C76")]
	public int get_parameterIndex() { }

	[Token(Token = "0x6000C78")]
	public ParameterTexture get_ptex() { }

	[Token(Token = "0x6000C77")]
	public void set_parameterIndex(int value) { }

}

