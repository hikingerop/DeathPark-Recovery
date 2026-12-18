namespace GooglePlayGames;

[Token(Token = "0x2000008")]
public class PlayGamesLocalUser : PlayGamesUserProfile, ILocalUser, IUserProfile
{
	[CompilerGenerated]
	[Token(Token = "0x2000009")]
	private sealed class <>c__DisplayClass22_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400002A")]
		public PlayGamesLocalUser <>4__this; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400002B")]
		public Action<CommonStatusCodes, PlayerStats> callback; //Field offset: 0x18

		[Address(RVA = "0x10CDF44", Offset = "0x10CDF44", Length = "0x8")]
		[Token(Token = "0x6000045")]
		public <>c__DisplayClass22_0() { }

		[Address(RVA = "0x10CE108", Offset = "0x10CE108", Length = "0x3C")]
		[Token(Token = "0x6000046")]
		internal void <GetStats>b__0(CommonStatusCodes rc, PlayerStats stats) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200000A")]
	private sealed class <>c__DisplayClass3_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400002C")]
		public Action<Boolean> callback; //Field offset: 0x10

		[Address(RVA = "0x10CD424", Offset = "0x10CD424", Length = "0x8")]
		[Token(Token = "0x6000047")]
		public <>c__DisplayClass3_0() { }

		[Address(RVA = "0x10CE144", Offset = "0x10CE144", Length = "0x38")]
		[Token(Token = "0x6000048")]
		internal void <Authenticate>b__0(SignInStatus status) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200000B")]
	private sealed class <>c__DisplayClass4_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400002D")]
		public Action<Boolean, String> callback; //Field offset: 0x10

		[Address(RVA = "0x10CD594", Offset = "0x10CD594", Length = "0x8")]
		[Token(Token = "0x6000049")]
		public <>c__DisplayClass4_0() { }

		[Address(RVA = "0x10CE17C", Offset = "0x10CE17C", Length = "0xA0")]
		[Token(Token = "0x600004A")]
		internal void <Authenticate>b__0(SignInStatus status) { }

	}

	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000028")]
	internal PlayGamesPlatform mPlatform; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000029")]
	private PlayerStats mStats; //Field offset: 0x40

	[Token(Token = "0x17000019")]
	public override bool authenticated
	{
		[Address(RVA = "0x10CD80C", Offset = "0x10CD80C", Length = "0x14")]
		[Token(Token = "0x600003D")]
		 get { } //Length: 20
	}

	[Token(Token = "0x1700001F")]
	public string AvatarURL
	{
		[Address(RVA = "0x10CDDA4", Offset = "0x10CDDA4", Length = "0xA4")]
		[Token(Token = "0x6000043")]
		 get { } //Length: 164
	}

	[Token(Token = "0x17000018")]
	public override IUserProfile[] friends
	{
		[Address(RVA = "0x10CD6E0", Offset = "0x10CD6E0", Length = "0x14")]
		[Token(Token = "0x600003C")]
		 get { } //Length: 20
	}

	[Token(Token = "0x1700001C")]
	public override string id
	{
		[Address(RVA = "0x10CDCF0", Offset = "0x10CDCF0", Length = "0xA4")]
		[Token(Token = "0x6000040")]
		 get { } //Length: 164
	}

	[Token(Token = "0x1700001D")]
	public override bool isFriend
	{
		[Address(RVA = "0x10CDD94", Offset = "0x10CDD94", Length = "0x8")]
		[Token(Token = "0x6000041")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700001E")]
	public override UserState state
	{
		[Address(RVA = "0x10CDD9C", Offset = "0x10CDD9C", Length = "0x8")]
		[Token(Token = "0x6000042")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700001A")]
	public override bool underage
	{
		[Address(RVA = "0x10CD8D0", Offset = "0x10CD8D0", Length = "0x8")]
		[Token(Token = "0x600003E")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700001B")]
	public override string userName
	{
		[Address(RVA = "0x10CD8D8", Offset = "0x10CD8D8", Length = "0xA4")]
		[Token(Token = "0x600003F")]
		 get { } //Length: 164
	}

	[Address(RVA = "0x10CD2A4", Offset = "0x10CD2A4", Length = "0x74")]
	[Token(Token = "0x6000038")]
	internal PlayGamesLocalUser(PlayGamesPlatform plaf) { }

	[Address(RVA = "0x10CD364", Offset = "0x10CD364", Length = "0xC0")]
	[Token(Token = "0x6000039")]
	public override void Authenticate(Action<Boolean> callback) { }

	[Address(RVA = "0x10CD4D4", Offset = "0x10CD4D4", Length = "0xC0")]
	[Token(Token = "0x600003A")]
	public override void Authenticate(Action<Boolean, String> callback) { }

	[Address(RVA = "0x10CD80C", Offset = "0x10CD80C", Length = "0x14")]
	[Token(Token = "0x600003D")]
	public override bool get_authenticated() { }

	[Address(RVA = "0x10CDDA4", Offset = "0x10CDDA4", Length = "0xA4")]
	[Token(Token = "0x6000043")]
	public string get_AvatarURL() { }

	[Address(RVA = "0x10CD6E0", Offset = "0x10CD6E0", Length = "0x14")]
	[Token(Token = "0x600003C")]
	public override IUserProfile[] get_friends() { }

	[Address(RVA = "0x10CDCF0", Offset = "0x10CDCF0", Length = "0xA4")]
	[Token(Token = "0x6000040")]
	public override string get_id() { }

	[Address(RVA = "0x10CDD94", Offset = "0x10CDD94", Length = "0x8")]
	[Token(Token = "0x6000041")]
	public override bool get_isFriend() { }

	[Address(RVA = "0x10CDD9C", Offset = "0x10CDD9C", Length = "0x8")]
	[Token(Token = "0x6000042")]
	public override UserState get_state() { }

	[Address(RVA = "0x10CD8D0", Offset = "0x10CD8D0", Length = "0x8")]
	[Token(Token = "0x600003E")]
	public override bool get_underage() { }

	[Address(RVA = "0x10CD8D8", Offset = "0x10CD8D8", Length = "0xA4")]
	[Token(Token = "0x600003F")]
	public override string get_userName() { }

	[Address(RVA = "0x10CDE48", Offset = "0x10CDE48", Length = "0xFC")]
	[Token(Token = "0x6000044")]
	public void GetStats(Action<CommonStatusCodes, PlayerStats> callback) { }

	[Address(RVA = "0x10CD59C", Offset = "0x10CD59C", Length = "0x18")]
	[Token(Token = "0x600003B")]
	public override void LoadFriends(Action<Boolean> callback) { }

}

