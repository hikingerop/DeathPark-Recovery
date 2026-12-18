namespace UnityEngine.Purchasing;

[NullableContext(1)]
[Token(Token = "0x20000A2")]
public interface IStoreWrapper
{

	[Token(Token = "0x17000046")]
	public Store instance
	{
		[Token(Token = "0x60001E6")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000047")]
	public string name
	{
		[Token(Token = "0x60001E7")]
		 get { } //Length: 0
	}

	[Token(Token = "0x60001E6")]
	public Store get_instance() { }

	[Token(Token = "0x60001E7")]
	public string get_name() { }

	[Token(Token = "0x60001E8")]
	public ConnectionState GetStoreConnectionState() { }

}

