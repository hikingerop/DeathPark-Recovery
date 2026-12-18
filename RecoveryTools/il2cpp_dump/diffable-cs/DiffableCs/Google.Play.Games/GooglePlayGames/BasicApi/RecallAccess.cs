namespace GooglePlayGames.BasicApi;

[Token(Token = "0x2000084")]
public class RecallAccess
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000180")]
	private string mSessionId; //Field offset: 0x10

	[Token(Token = "0x17000062")]
	public internal string sessionId
	{
		[Address(RVA = "0x10F2924", Offset = "0x10F2924", Length = "0x8")]
		[Token(Token = "0x60002AE")]
		 get { } //Length: 8
		[Address(RVA = "0x10F292C", Offset = "0x10F292C", Length = "0x8")]
		[Token(Token = "0x60002AF")]
		internal set { } //Length: 8
	}

	[Address(RVA = "0x10F28FC", Offset = "0x10F28FC", Length = "0x28")]
	[Token(Token = "0x60002AD")]
	internal RecallAccess(string sessionId) { }

	[Address(RVA = "0x10F2924", Offset = "0x10F2924", Length = "0x8")]
	[Token(Token = "0x60002AE")]
	public string get_sessionId() { }

	[Address(RVA = "0x10F292C", Offset = "0x10F292C", Length = "0x8")]
	[Token(Token = "0x60002AF")]
	internal void set_sessionId(string value) { }

}

