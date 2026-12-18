namespace GooglePlayGames.BasicApi.SavedGame;

[Token(Token = "0x200008F")]
public interface ISavedGameMetadata
{

	[Token(Token = "0x1700006B")]
	public string CoverImageURL
	{
		[Token(Token = "0x60002C6")]
		 get { } //Length: 0
	}

	[Token(Token = "0x1700006A")]
	public string Description
	{
		[Token(Token = "0x60002C5")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000069")]
	public string Filename
	{
		[Token(Token = "0x60002C4")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000068")]
	public bool IsOpen
	{
		[Token(Token = "0x60002C3")]
		 get { } //Length: 0
	}

	[Token(Token = "0x1700006D")]
	public DateTime LastModifiedTimestamp
	{
		[Token(Token = "0x60002C8")]
		 get { } //Length: 0
	}

	[Token(Token = "0x1700006C")]
	public TimeSpan TotalTimePlayed
	{
		[Token(Token = "0x60002C7")]
		 get { } //Length: 0
	}

	[Token(Token = "0x60002C6")]
	public string get_CoverImageURL() { }

	[Token(Token = "0x60002C5")]
	public string get_Description() { }

	[Token(Token = "0x60002C4")]
	public string get_Filename() { }

	[Token(Token = "0x60002C3")]
	public bool get_IsOpen() { }

	[Token(Token = "0x60002C8")]
	public DateTime get_LastModifiedTimestamp() { }

	[Token(Token = "0x60002C7")]
	public TimeSpan get_TotalTimePlayed() { }

}

