namespace GooglePlayGames.BasicApi.SavedGame;

[Token(Token = "0x2000090")]
public struct SavedGameMetadataUpdate
{
	[Token(Token = "0x2000091")]
	internal struct Builder
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40001AB")]
		internal bool mDescriptionUpdated; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40001AC")]
		internal string mNewDescription; //Field offset: 0x8
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40001AD")]
		internal bool mCoverImageUpdated; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40001AE")]
		internal Byte[] mNewPngCoverImage; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40001AF")]
		internal Nullable<TimeSpan> mNewPlayedTime; //Field offset: 0x20

		[Address(RVA = "0x10F2D9C", Offset = "0x10F2D9C", Length = "0x3C")]
		[Token(Token = "0x60002D3")]
		public SavedGameMetadataUpdate Build() { }

		[Address(RVA = "0x10F2BE4", Offset = "0x10F2BE4", Length = "0x88")]
		[Token(Token = "0x60002D0")]
		public Builder WithUpdatedDescription(string description) { }

		[Address(RVA = "0x10F2C8C", Offset = "0x10F2C8C", Length = "0x110")]
		[Token(Token = "0x60002D2")]
		public Builder WithUpdatedPlayedTime(TimeSpan newPlayedTime) { }

		[Address(RVA = "0x10F2C6C", Offset = "0x10F2C6C", Length = "0x20")]
		[Token(Token = "0x60002D1")]
		public Builder WithUpdatedPngCoverImage(Byte[] newPngCoverImage) { }

	}

	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40001A6")]
	private readonly bool mDescriptionUpdated; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x40001A7")]
	private readonly string mNewDescription; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40001A8")]
	private readonly bool mCoverImageUpdated; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40001A9")]
	private readonly Byte[] mNewPngCoverImage; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40001AA")]
	private readonly Nullable<TimeSpan> mNewPlayedTime; //Field offset: 0x20

	[Token(Token = "0x17000070")]
	public bool IsCoverImageUpdated
	{
		[Address(RVA = "0x10F2B58", Offset = "0x10F2B58", Length = "0x8")]
		[Token(Token = "0x60002CC")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700006E")]
	public bool IsDescriptionUpdated
	{
		[Address(RVA = "0x10F2B48", Offset = "0x10F2B48", Length = "0x8")]
		[Token(Token = "0x60002CA")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000072")]
	public bool IsPlayedTimeUpdated
	{
		[Address(RVA = "0x10F2B68", Offset = "0x10F2B68", Length = "0x70")]
		[Token(Token = "0x60002CE")]
		 get { } //Length: 112
	}

	[Token(Token = "0x1700006F")]
	public string UpdatedDescription
	{
		[Address(RVA = "0x10F2B50", Offset = "0x10F2B50", Length = "0x8")]
		[Token(Token = "0x60002CB")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000073")]
	public Nullable<TimeSpan> UpdatedPlayedTime
	{
		[Address(RVA = "0x10F2BD8", Offset = "0x10F2BD8", Length = "0xC")]
		[Token(Token = "0x60002CF")]
		 get { } //Length: 12
	}

	[Token(Token = "0x17000071")]
	public Byte[] UpdatedPngCoverImage
	{
		[Address(RVA = "0x10F2B60", Offset = "0x10F2B60", Length = "0x8")]
		[Token(Token = "0x60002CD")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x10F2B0C", Offset = "0x10F2B0C", Length = "0x3C")]
	[Token(Token = "0x60002C9")]
	private SavedGameMetadataUpdate(Builder builder) { }

	[Address(RVA = "0x10F2B58", Offset = "0x10F2B58", Length = "0x8")]
	[Token(Token = "0x60002CC")]
	public bool get_IsCoverImageUpdated() { }

	[Address(RVA = "0x10F2B48", Offset = "0x10F2B48", Length = "0x8")]
	[Token(Token = "0x60002CA")]
	public bool get_IsDescriptionUpdated() { }

	[Address(RVA = "0x10F2B68", Offset = "0x10F2B68", Length = "0x70")]
	[Token(Token = "0x60002CE")]
	public bool get_IsPlayedTimeUpdated() { }

	[Address(RVA = "0x10F2B50", Offset = "0x10F2B50", Length = "0x8")]
	[Token(Token = "0x60002CB")]
	public string get_UpdatedDescription() { }

	[Address(RVA = "0x10F2BD8", Offset = "0x10F2BD8", Length = "0xC")]
	[Token(Token = "0x60002CF")]
	public Nullable<TimeSpan> get_UpdatedPlayedTime() { }

	[Address(RVA = "0x10F2B60", Offset = "0x10F2B60", Length = "0x8")]
	[Token(Token = "0x60002CD")]
	public Byte[] get_UpdatedPngCoverImage() { }

}

