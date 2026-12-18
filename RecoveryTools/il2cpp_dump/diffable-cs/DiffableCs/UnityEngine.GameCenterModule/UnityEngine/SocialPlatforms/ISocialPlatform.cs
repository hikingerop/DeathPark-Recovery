namespace UnityEngine.SocialPlatforms;

[Obsolete("ISocialPlatform is deprecated and will be removed in a future release.", False)]
[Token(Token = "0x2000005")]
public interface ISocialPlatform
{

	[Token(Token = "0x600000A")]
	public bool GetLoading(ILeaderboard board) { }

}

