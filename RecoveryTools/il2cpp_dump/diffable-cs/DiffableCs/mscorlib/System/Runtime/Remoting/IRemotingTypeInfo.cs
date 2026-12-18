namespace System.Runtime.Remoting;

[ComVisible(True)]
[Token(Token = "0x2000322")]
public interface IRemotingTypeInfo
{

	[Token(Token = "0x170002BD")]
	public string TypeName
	{
		[Token(Token = "0x60019D5")]
		 get { } //Length: 0
	}

	[Token(Token = "0x60019D6")]
	public bool CanCastTo(Type fromType, object o) { }

	[Token(Token = "0x60019D5")]
	public string get_TypeName() { }

}

