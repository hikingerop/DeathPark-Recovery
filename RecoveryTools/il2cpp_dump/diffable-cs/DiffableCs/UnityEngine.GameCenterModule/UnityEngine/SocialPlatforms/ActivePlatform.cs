namespace UnityEngine.SocialPlatforms;

[Obsolete("ActivePlatform is deprecated and will be removed in a future release.", False)]
[Token(Token = "0x2000004")]
internal static class ActivePlatform
{
	[Token(Token = "0x4000007")]
	private static ISocialPlatform _active; //Field offset: 0x0

	[Token(Token = "0x17000003")]
	internal static ISocialPlatform Instance
	{
		[Address(RVA = "0x1A727C4", Offset = "0x1A727C4", Length = "0x68")]
		[Token(Token = "0x6000007")]
		internal get { } //Length: 104
		[Address(RVA = "0x1A72878", Offset = "0x1A72878", Length = "0x4C")]
		[Token(Token = "0x6000008")]
		internal set { } //Length: 76
	}

	[Address(RVA = "0x1A727C4", Offset = "0x1A727C4", Length = "0x68")]
	[Token(Token = "0x6000007")]
	internal static ISocialPlatform get_Instance() { }

	[Address(RVA = "0x1A72D40", Offset = "0x1A72D40", Length = "0x50")]
	[Token(Token = "0x6000009")]
	private static ISocialPlatform SelectSocialPlatform() { }

	[Address(RVA = "0x1A72878", Offset = "0x1A72878", Length = "0x4C")]
	[Token(Token = "0x6000008")]
	internal static void set_Instance(ISocialPlatform value) { }

}

