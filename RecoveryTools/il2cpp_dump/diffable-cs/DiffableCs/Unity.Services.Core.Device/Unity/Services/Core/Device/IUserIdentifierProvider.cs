namespace Unity.Services.Core.Device;

[Token(Token = "0x2000004")]
internal interface IUserIdentifierProvider
{

	[Token(Token = "0x17000001")]
	public string UserId
	{
		[Token(Token = "0x600000D")]
		 get { } //Length: 0
		[Token(Token = "0x600000E")]
		 set { } //Length: 0
	}

	[Token(Token = "0x600000D")]
	public string get_UserId() { }

	[Token(Token = "0x600000E")]
	public void set_UserId(string value) { }

}

