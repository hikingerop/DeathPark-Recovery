namespace Unity.Services.Core.Device;

[Token(Token = "0x2000006")]
internal class UnityAnalyticsIdentifier : IUserIdentifierProvider
{

	[Token(Token = "0x17000004")]
	public override string UserId
	{
		[Address(RVA = "0x199B240", Offset = "0x199B240", Length = "0x44")]
		[Token(Token = "0x6000014")]
		 get { } //Length: 68
		[Address(RVA = "0x199B284", Offset = "0x199B284", Length = "0xCC")]
		[Token(Token = "0x6000015")]
		 set { } //Length: 204
	}

	[Address(RVA = "0x199A274", Offset = "0x199A274", Length = "0x8")]
	[Token(Token = "0x6000016")]
	public UnityAnalyticsIdentifier() { }

	[Address(RVA = "0x199B240", Offset = "0x199B240", Length = "0x44")]
	[Token(Token = "0x6000014")]
	public override string get_UserId() { }

	[Address(RVA = "0x199B284", Offset = "0x199B284", Length = "0xCC")]
	[Token(Token = "0x6000015")]
	public override void set_UserId(string value) { }

}

