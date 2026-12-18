namespace GooglePlayGames.BasicApi.Events;

[Token(Token = "0x200009D")]
internal class Event : IEvent
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40001CB")]
	private string mId; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40001CC")]
	private string mName; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40001CD")]
	private string mDescription; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40001CE")]
	private string mImageUrl; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40001CF")]
	private ulong mCurrentCount; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40001D0")]
	private EventVisibility mVisibility; //Field offset: 0x38

	[Token(Token = "0x17000086")]
	public override ulong CurrentCount
	{
		[Address(RVA = "0x10F3AFC", Offset = "0x10F3AFC", Length = "0x8")]
		[Token(Token = "0x6000318")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000084")]
	public override string Description
	{
		[Address(RVA = "0x10F3AEC", Offset = "0x10F3AEC", Length = "0x8")]
		[Token(Token = "0x6000316")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000082")]
	public override string Id
	{
		[Address(RVA = "0x10F3ADC", Offset = "0x10F3ADC", Length = "0x8")]
		[Token(Token = "0x6000314")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000085")]
	public override string ImageUrl
	{
		[Address(RVA = "0x10F3AF4", Offset = "0x10F3AF4", Length = "0x8")]
		[Token(Token = "0x6000317")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000083")]
	public override string Name
	{
		[Address(RVA = "0x10F3AE4", Offset = "0x10F3AE4", Length = "0x8")]
		[Token(Token = "0x6000315")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000087")]
	public override EventVisibility Visibility
	{
		[Address(RVA = "0x10F3B04", Offset = "0x10F3B04", Length = "0x8")]
		[Token(Token = "0x6000319")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x10F3A84", Offset = "0x10F3A84", Length = "0x58")]
	[Token(Token = "0x6000313")]
	internal Event(string id, string name, string description, string imageUrl, ulong currentCount, EventVisibility visibility) { }

	[Address(RVA = "0x10F3AFC", Offset = "0x10F3AFC", Length = "0x8")]
	[Token(Token = "0x6000318")]
	public override ulong get_CurrentCount() { }

	[Address(RVA = "0x10F3AEC", Offset = "0x10F3AEC", Length = "0x8")]
	[Token(Token = "0x6000316")]
	public override string get_Description() { }

	[Address(RVA = "0x10F3ADC", Offset = "0x10F3ADC", Length = "0x8")]
	[Token(Token = "0x6000314")]
	public override string get_Id() { }

	[Address(RVA = "0x10F3AF4", Offset = "0x10F3AF4", Length = "0x8")]
	[Token(Token = "0x6000317")]
	public override string get_ImageUrl() { }

	[Address(RVA = "0x10F3AE4", Offset = "0x10F3AE4", Length = "0x8")]
	[Token(Token = "0x6000315")]
	public override string get_Name() { }

	[Address(RVA = "0x10F3B04", Offset = "0x10F3B04", Length = "0x8")]
	[Token(Token = "0x6000319")]
	public override EventVisibility get_Visibility() { }

}

