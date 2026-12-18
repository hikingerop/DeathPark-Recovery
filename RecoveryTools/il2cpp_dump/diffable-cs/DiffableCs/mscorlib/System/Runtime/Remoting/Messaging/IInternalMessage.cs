namespace System.Runtime.Remoting.Messaging;

[Token(Token = "0x200038E")]
internal interface IInternalMessage
{

	[Token(Token = "0x17000349")]
	public Identity TargetIdentity
	{
		[Token(Token = "0x6001C1D")]
		 get { } //Length: 0
		[Token(Token = "0x6001C1E")]
		 set { } //Length: 0
	}

	[Token(Token = "0x1700034A")]
	public string Uri
	{
		[Token(Token = "0x6001C1F")]
		 get { } //Length: 0
		[Token(Token = "0x6001C20")]
		 set { } //Length: 0
	}

	[Token(Token = "0x6001C1D")]
	public Identity get_TargetIdentity() { }

	[Token(Token = "0x6001C1F")]
	public string get_Uri() { }

	[Token(Token = "0x6001C1E")]
	public void set_TargetIdentity(Identity value) { }

	[Token(Token = "0x6001C20")]
	public void set_Uri(string value) { }

}

