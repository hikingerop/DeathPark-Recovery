namespace Unity.Services.Core.Environments.Internal;

[Token(Token = "0x200000B")]
public interface IEnvironments : IServiceComponent
{

	[Token(Token = "0x17000001")]
	public string Current
	{
		[Token(Token = "0x6000007")]
		 get { } //Length: 0
	}

	[Token(Token = "0x6000007")]
	public string get_Current() { }

}

