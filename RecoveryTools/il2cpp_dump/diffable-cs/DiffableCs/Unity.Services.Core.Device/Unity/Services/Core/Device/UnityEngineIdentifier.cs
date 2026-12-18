namespace Unity.Services.Core.Device;

[Token(Token = "0x2000007")]
internal class UnityEngineIdentifier : IUserIdentifierProvider
{

	[Token(Token = "0x17000005")]
	public override string UserId
	{
		[Address(RVA = "0x199B350", Offset = "0x199B350", Length = "0x8")]
		[Token(Token = "0x6000017")]
		 get { } //Length: 8
		[Address(RVA = "0x199B358", Offset = "0x199B358", Length = "0x4")]
		[Token(Token = "0x6000018")]
		 set { } //Length: 4
	}

	[Address(RVA = "0x199A27C", Offset = "0x199A27C", Length = "0x8")]
	[Token(Token = "0x6000019")]
	public UnityEngineIdentifier() { }

	[Address(RVA = "0x199B350", Offset = "0x199B350", Length = "0x8")]
	[Token(Token = "0x6000017")]
	public override string get_UserId() { }

	[Address(RVA = "0x199B358", Offset = "0x199B358", Length = "0x4")]
	[Token(Token = "0x6000018")]
	public override void set_UserId(string value) { }

}

