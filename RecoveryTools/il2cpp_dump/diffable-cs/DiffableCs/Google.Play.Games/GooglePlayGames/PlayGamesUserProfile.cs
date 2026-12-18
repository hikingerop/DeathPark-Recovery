namespace GooglePlayGames;

[Token(Token = "0x200001B")]
public class PlayGamesUserProfile : IUserProfile
{
	[CompilerGenerated]
	[Token(Token = "0x200001C")]
	private sealed class <LoadImage>d__23 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000058")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000059")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400005A")]
		public PlayGamesUserProfile <>4__this; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400005B")]
		private UnityWebRequest <www>5__2; //Field offset: 0x28

		[Token(Token = "0x17000034")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0x10D2ED0", Offset = "0x10D2ED0", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x60000BF")]
			private get { } //Length: 8
		}

		[Token(Token = "0x17000035")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0x10D2F10", Offset = "0x10D2F10", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x60000C1")]
			private get { } //Length: 8
		}

		[Address(RVA = "0x10D2AE4", Offset = "0x10D2AE4", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x60000BC")]
		public <LoadImage>d__23(int <>1__state) { }

		[Address(RVA = "0x10D2D10", Offset = "0x10D2D10", Length = "0x1C0")]
		[Token(Token = "0x60000BE")]
		private override bool MoveNext() { }

		[Address(RVA = "0x10D2ED0", Offset = "0x10D2ED0", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x60000BF")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0x10D2F10", Offset = "0x10D2F10", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x60000C1")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0x10D2ED8", Offset = "0x10D2ED8", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x60000C0")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0x10D2D0C", Offset = "0x10D2D0C", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x60000BD")]
		private override void System.IDisposable.Dispose() { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000052")]
	private string mDisplayName; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000053")]
	private string mPlayerId; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000054")]
	private string mAvatarUrl; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000055")]
	private bool mIsFriend; //Field offset: 0x28
	[FieldOffset(Offset = "0x29")]
	[Token(Token = "0x4000056")]
	private bool mImageLoading; //Field offset: 0x29
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000057")]
	private Texture2D mImage; //Field offset: 0x30

	[Token(Token = "0x17000033")]
	public string AvatarURL
	{
		[Address(RVA = "0x10D2ADC", Offset = "0x10D2ADC", Length = "0x8")]
		[Token(Token = "0x60000B6")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700002F")]
	public string gameId
	{
		[Address(RVA = "0x10D2800", Offset = "0x10D2800", Length = "0x8")]
		[Token(Token = "0x60000B2")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700002E")]
	public override string id
	{
		[Address(RVA = "0x10D27F8", Offset = "0x10D27F8", Length = "0x8")]
		[Token(Token = "0x60000B1")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000032")]
	public override Texture2D image
	{
		[Address(RVA = "0x10D2818", Offset = "0x10D2818", Length = "0x128")]
		[Token(Token = "0x60000B5")]
		 get { } //Length: 296
	}

	[Token(Token = "0x17000030")]
	public override bool isFriend
	{
		[Address(RVA = "0x10D2808", Offset = "0x10D2808", Length = "0x8")]
		[Token(Token = "0x60000B3")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000031")]
	public override UserState state
	{
		[Address(RVA = "0x10D2810", Offset = "0x10D2810", Length = "0x8")]
		[Token(Token = "0x60000B4")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700002D")]
	public override string userName
	{
		[Address(RVA = "0x10D27F0", Offset = "0x10D27F0", Length = "0x8")]
		[Token(Token = "0x60000B0")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x10CD318", Offset = "0x10CD318", Length = "0x4C")]
	[Token(Token = "0x60000AD")]
	internal PlayGamesUserProfile(string displayName, string playerId, string avatarUrl) { }

	[Address(RVA = "0x10D27A4", Offset = "0x10D27A4", Length = "0x4C")]
	[Token(Token = "0x60000AE")]
	internal PlayGamesUserProfile(string displayName, string playerId, string avatarUrl, bool isFriend) { }

	[Address(RVA = "0x10D2B0C", Offset = "0x10D2B0C", Length = "0x118")]
	[Token(Token = "0x60000B8")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x10D2ADC", Offset = "0x10D2ADC", Length = "0x8")]
	[Token(Token = "0x60000B6")]
	public string get_AvatarURL() { }

	[Address(RVA = "0x10D2800", Offset = "0x10D2800", Length = "0x8")]
	[Token(Token = "0x60000B2")]
	public string get_gameId() { }

	[Address(RVA = "0x10D27F8", Offset = "0x10D27F8", Length = "0x8")]
	[Token(Token = "0x60000B1")]
	public override string get_id() { }

	[Address(RVA = "0x10D2818", Offset = "0x10D2818", Length = "0x128")]
	[Token(Token = "0x60000B5")]
	public override Texture2D get_image() { }

	[Address(RVA = "0x10D2808", Offset = "0x10D2808", Length = "0x8")]
	[Token(Token = "0x60000B3")]
	public override bool get_isFriend() { }

	[Address(RVA = "0x10D2810", Offset = "0x10D2810", Length = "0x8")]
	[Token(Token = "0x60000B4")]
	public override UserState get_state() { }

	[Address(RVA = "0x10D27F0", Offset = "0x10D27F0", Length = "0x8")]
	[Token(Token = "0x60000B0")]
	public override string get_userName() { }

	[Address(RVA = "0x10D2C24", Offset = "0x10D2C24", Length = "0x9C")]
	[Token(Token = "0x60000B9")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x10D2940", Offset = "0x10D2940", Length = "0x60")]
	[IteratorStateMachine(typeof(<LoadImage>d__23))]
	[Token(Token = "0x60000B7")]
	internal IEnumerator LoadImage() { }

	[Address(RVA = "0x10CDCA0", Offset = "0x10CDCA0", Length = "0x50")]
	[Token(Token = "0x60000AF")]
	protected void ResetIdentity(string displayName, string playerId, string avatarUrl) { }

	[Address(RVA = "0x10D26EC", Offset = "0x10D26EC", Length = "0xB8")]
	[Token(Token = "0x60000BB")]
	private void setAvatarUrl(string avatarUrl) { }

	[Address(RVA = "0x10D2CC0", Offset = "0x10D2CC0", Length = "0x4C")]
	[Token(Token = "0x60000BA")]
	public virtual string ToString() { }

}

