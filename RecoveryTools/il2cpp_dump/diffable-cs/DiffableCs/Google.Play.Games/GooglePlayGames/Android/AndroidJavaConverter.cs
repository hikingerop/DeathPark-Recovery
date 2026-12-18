namespace GooglePlayGames.Android;

[Token(Token = "0x2000048")]
internal class AndroidJavaConverter
{

	[Address(RVA = "0x10E4F24", Offset = "0x10E4F24", Length = "0x8")]
	[Token(Token = "0x6000171")]
	public AndroidJavaConverter() { }

	[Address(RVA = "0x10DD650", Offset = "0x10DD650", Length = "0x3BC")]
	[Token(Token = "0x6000170")]
	internal static IUserProfile[] playersBufferToArray(AndroidJavaObject playersBuffer) { }

	[Address(RVA = "0x10DB260", Offset = "0x10DB260", Length = "0x94")]
	[Token(Token = "0x6000167")]
	internal static DateTime ToDateTime(long milliseconds) { }

	[Address(RVA = "0x10DE890", Offset = "0x10DE890", Length = "0x10")]
	[Token(Token = "0x600016F")]
	internal static FriendsListVisibilityStatus ToFriendsListVisibilityStatus(int playerListVisibility) { }

	[Address(RVA = "0x10E4D24", Offset = "0x10E4D24", Length = "0x200")]
	[Token(Token = "0x600016E")]
	internal static AndroidJavaObject ToJavaStringList(List<String> list) { }

	[Address(RVA = "0x10D9C38", Offset = "0x10D9C38", Length = "0x10")]
	[Token(Token = "0x6000169")]
	internal static int ToLeaderboardVariantCollection(LeaderboardCollection collection) { }

	[Address(RVA = "0x10D9C24", Offset = "0x10D9C24", Length = "0x14")]
	[Token(Token = "0x6000168")]
	internal static int ToLeaderboardVariantTimeSpan(LeaderboardTimeSpan span) { }

	[Address(RVA = "0x10DA0C0", Offset = "0x10DA0C0", Length = "0x18")]
	[Token(Token = "0x600016A")]
	internal static int ToPageDirection(ScorePageDirection direction) { }

	[Address(RVA = "0x10DC634", Offset = "0x10DC634", Length = "0x228")]
	[Token(Token = "0x600016B")]
	internal static Player ToPlayer(AndroidJavaObject player) { }

	[Address(RVA = "0x10E46EC", Offset = "0x10E46EC", Length = "0x37C")]
	[Token(Token = "0x600016C")]
	internal static PlayerProfile ToPlayerProfile(AndroidJavaObject player) { }

	[Address(RVA = "0x10E4AB4", Offset = "0x10E4AB4", Length = "0x270")]
	[Token(Token = "0x600016D")]
	internal static List<String> ToStringList(AndroidJavaObject stringList) { }

}

