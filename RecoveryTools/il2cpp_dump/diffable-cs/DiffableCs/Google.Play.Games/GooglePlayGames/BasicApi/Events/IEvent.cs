namespace GooglePlayGames.BasicApi.Events;

[Token(Token = "0x200009F")]
public interface IEvent
{

	[Token(Token = "0x1700008C")]
	public ulong CurrentCount
	{
		[Token(Token = "0x600031E")]
		 get { } //Length: 0
	}

	[Token(Token = "0x1700008A")]
	public string Description
	{
		[Token(Token = "0x600031C")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000088")]
	public string Id
	{
		[Token(Token = "0x600031A")]
		 get { } //Length: 0
	}

	[Token(Token = "0x1700008B")]
	public string ImageUrl
	{
		[Token(Token = "0x600031D")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000089")]
	public string Name
	{
		[Token(Token = "0x600031B")]
		 get { } //Length: 0
	}

	[Token(Token = "0x1700008D")]
	public EventVisibility Visibility
	{
		[Token(Token = "0x600031F")]
		 get { } //Length: 0
	}

	[Token(Token = "0x600031E")]
	public ulong get_CurrentCount() { }

	[Token(Token = "0x600031C")]
	public string get_Description() { }

	[Token(Token = "0x600031A")]
	public string get_Id() { }

	[Token(Token = "0x600031D")]
	public string get_ImageUrl() { }

	[Token(Token = "0x600031B")]
	public string get_Name() { }

	[Token(Token = "0x600031F")]
	public EventVisibility get_Visibility() { }

}

