namespace CAS;

[Token(Token = "0x200000E")]
internal interface IAppStateEventClient
{

	[Token(Token = "0x14000025")]
	public event Action OnApplicationBackground
	{
		[CompilerGenerated]
		[Token(Token = "0x600009D")]
		 add { } //Length: 0
		[CompilerGenerated]
		[Token(Token = "0x600009E")]
		 remove { } //Length: 0
	}

	[Token(Token = "0x14000026")]
	public event Action OnApplicationForeground
	{
		[CompilerGenerated]
		[Token(Token = "0x600009F")]
		 add { } //Length: 0
		[CompilerGenerated]
		[Token(Token = "0x60000A0")]
		 remove { } //Length: 0
	}

	[CompilerGenerated]
	[Token(Token = "0x600009D")]
	public void add_OnApplicationBackground(Action value) { }

	[CompilerGenerated]
	[Token(Token = "0x600009F")]
	public void add_OnApplicationForeground(Action value) { }

	[CompilerGenerated]
	[Token(Token = "0x600009E")]
	public void remove_OnApplicationBackground(Action value) { }

	[CompilerGenerated]
	[Token(Token = "0x60000A0")]
	public void remove_OnApplicationForeground(Action value) { }

}

