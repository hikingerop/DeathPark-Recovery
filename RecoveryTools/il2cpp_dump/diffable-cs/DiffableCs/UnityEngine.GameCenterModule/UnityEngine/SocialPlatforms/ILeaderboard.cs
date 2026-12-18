namespace UnityEngine.SocialPlatforms;

[Obsolete("ILeaderboard is deprecated and will be removed in a future release.", False)]
[Token(Token = "0x200000F")]
public interface ILeaderboard
{

	[Token(Token = "0x17000006")]
	public string id
	{
		[Token(Token = "0x600000D")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000005")]
	public bool loading
	{
		[Token(Token = "0x600000C")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000008")]
	public Range range
	{
		[Token(Token = "0x600000F")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000009")]
	public TimeScope timeScope
	{
		[Token(Token = "0x6000010")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000007")]
	public UserScope userScope
	{
		[Token(Token = "0x600000E")]
		 get { } //Length: 0
	}

	[Token(Token = "0x600000D")]
	public string get_id() { }

	[Token(Token = "0x600000C")]
	public bool get_loading() { }

	[Token(Token = "0x600000F")]
	public Range get_range() { }

	[Token(Token = "0x6000010")]
	public TimeScope get_timeScope() { }

	[Token(Token = "0x600000E")]
	public UserScope get_userScope() { }

}

