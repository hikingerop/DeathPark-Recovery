namespace UnityEngine.SocialPlatforms;

[Obsolete("ILocalUser is deprecated and will be removed in a future release.", False)]
[Token(Token = "0x2000006")]
public interface ILocalUser : IUserProfile
{

	[Token(Token = "0x17000004")]
	public bool authenticated
	{
		[Token(Token = "0x600000B")]
		 get { } //Length: 0
	}

	[Token(Token = "0x600000B")]
	public bool get_authenticated() { }

}

