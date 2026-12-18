namespace UnityEngine.SocialPlatforms;

[Obsolete("Local is deprecated and will be removed in a future release.", False)]
[Token(Token = "0x2000003")]
public class Local : ISocialPlatform
{
	[Token(Token = "0x4000001")]
	private static LocalUser m_LocalUser; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000002")]
	private List<UserProfile> m_Friends; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000003")]
	private List<UserProfile> m_Users; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000004")]
	private List<AchievementDescription> m_AchievementDescriptions; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000005")]
	private List<Achievement> m_Achievements; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000006")]
	private List<Leaderboard> m_Leaderboards; //Field offset: 0x30

	[Token(Token = "0x17000002")]
	public override ILocalUser localUser
	{
		[Address(RVA = "0x1A728C4", Offset = "0x1A728C4", Length = "0x88")]
		[Token(Token = "0x6000003")]
		 get { } //Length: 136
	}

	[Address(RVA = "0x1A72BD4", Offset = "0x1A72BD4", Length = "0x16C")]
	[Token(Token = "0x6000006")]
	public Local() { }

	[Address(RVA = "0x1A728C4", Offset = "0x1A728C4", Length = "0x88")]
	[Token(Token = "0x6000003")]
	public override ILocalUser get_localUser() { }

	[Address(RVA = "0x1A729A8", Offset = "0x1A729A8", Length = "0x98")]
	[Token(Token = "0x6000004")]
	private override bool UnityEngine.SocialPlatforms.ISocialPlatform.GetLoading(ILeaderboard board) { }

	[Address(RVA = "0x1A72A40", Offset = "0x1A72A40", Length = "0xEC")]
	[Token(Token = "0x6000005")]
	private bool VerifyUser() { }

}

