namespace GooglePlayGames.Android;

[Token(Token = "0x2000064")]
internal class AndroidSnapshotMetadata : ISavedGameMetadata
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40000FE")]
	private AndroidJavaObject mJavaSnapshot; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40000FF")]
	private AndroidJavaObject mJavaMetadata; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000100")]
	private AndroidJavaObject mJavaContents; //Field offset: 0x20

	[Token(Token = "0x1700003C")]
	public override string CoverImageURL
	{
		[Address(RVA = "0x10EF340", Offset = "0x10EF340", Length = "0xEC")]
		[Token(Token = "0x60001E2")]
		 get { } //Length: 236
	}

	[Token(Token = "0x1700003B")]
	public override string Description
	{
		[Address(RVA = "0x10EF254", Offset = "0x10EF254", Length = "0xEC")]
		[Token(Token = "0x60001E1")]
		 get { } //Length: 236
	}

	[Token(Token = "0x1700003A")]
	public override string Filename
	{
		[Address(RVA = "0x10EF168", Offset = "0x10EF168", Length = "0xEC")]
		[Token(Token = "0x60001E0")]
		 get { } //Length: 236
	}

	[Token(Token = "0x17000039")]
	public override bool IsOpen
	{
		[Address(RVA = "0x10EACE8", Offset = "0x10EACE8", Length = "0xF8")]
		[Token(Token = "0x60001DF")]
		 get { } //Length: 248
	}

	[Token(Token = "0x17000038")]
	public AndroidJavaObject JavaContents
	{
		[Address(RVA = "0x10EF160", Offset = "0x10EF160", Length = "0x8")]
		[Token(Token = "0x60001DE")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000037")]
	public AndroidJavaObject JavaMetadata
	{
		[Address(RVA = "0x10EF158", Offset = "0x10EF158", Length = "0x8")]
		[Token(Token = "0x60001DD")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000036")]
	public AndroidJavaObject JavaSnapshot
	{
		[Address(RVA = "0x10EF150", Offset = "0x10EF150", Length = "0x8")]
		[Token(Token = "0x60001DC")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700003E")]
	public override DateTime LastModifiedTimestamp
	{
		[Address(RVA = "0x10EF548", Offset = "0x10EF548", Length = "0xF0")]
		[Token(Token = "0x60001E4")]
		 get { } //Length: 240
	}

	[Token(Token = "0x1700003D")]
	public override TimeSpan TotalTimePlayed
	{
		[Address(RVA = "0x10EF42C", Offset = "0x10EF42C", Length = "0x11C")]
		[Token(Token = "0x60001E3")]
		 get { } //Length: 284
	}

	[Address(RVA = "0x10EEB9C", Offset = "0x10EEB9C", Length = "0x190")]
	[Token(Token = "0x60001DA")]
	public AndroidSnapshotMetadata(AndroidJavaObject javaSnapshot) { }

	[Address(RVA = "0x10E3F24", Offset = "0x10E3F24", Length = "0x30")]
	[Token(Token = "0x60001DB")]
	public AndroidSnapshotMetadata(AndroidJavaObject javaMetadata, AndroidJavaObject javaContents) { }

	[Address(RVA = "0x10EF340", Offset = "0x10EF340", Length = "0xEC")]
	[Token(Token = "0x60001E2")]
	public override string get_CoverImageURL() { }

	[Address(RVA = "0x10EF254", Offset = "0x10EF254", Length = "0xEC")]
	[Token(Token = "0x60001E1")]
	public override string get_Description() { }

	[Address(RVA = "0x10EF168", Offset = "0x10EF168", Length = "0xEC")]
	[Token(Token = "0x60001E0")]
	public override string get_Filename() { }

	[Address(RVA = "0x10EACE8", Offset = "0x10EACE8", Length = "0xF8")]
	[Token(Token = "0x60001DF")]
	public override bool get_IsOpen() { }

	[Address(RVA = "0x10EF160", Offset = "0x10EF160", Length = "0x8")]
	[Token(Token = "0x60001DE")]
	public AndroidJavaObject get_JavaContents() { }

	[Address(RVA = "0x10EF158", Offset = "0x10EF158", Length = "0x8")]
	[Token(Token = "0x60001DD")]
	public AndroidJavaObject get_JavaMetadata() { }

	[Address(RVA = "0x10EF150", Offset = "0x10EF150", Length = "0x8")]
	[Token(Token = "0x60001DC")]
	public AndroidJavaObject get_JavaSnapshot() { }

	[Address(RVA = "0x10EF548", Offset = "0x10EF548", Length = "0xF0")]
	[Token(Token = "0x60001E4")]
	public override DateTime get_LastModifiedTimestamp() { }

	[Address(RVA = "0x10EF42C", Offset = "0x10EF42C", Length = "0x11C")]
	[Token(Token = "0x60001E3")]
	public override TimeSpan get_TotalTimePlayed() { }

}

