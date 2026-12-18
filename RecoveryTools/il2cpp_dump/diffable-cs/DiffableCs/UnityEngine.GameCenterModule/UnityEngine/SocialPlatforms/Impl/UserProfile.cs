namespace UnityEngine.SocialPlatforms.Impl;

[Obsolete("UserProfile is deprecated and will be removed in a future release.", False)]
[Token(Token = "0x2000011")]
public class UserProfile : IUserProfile
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400001A")]
	protected string m_UserName; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400001B")]
	protected string m_ID; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400001C")]
	private string m_legacyID; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400001D")]
	protected bool m_IsFriend; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x400001E")]
	protected UserState m_State; //Field offset: 0x2C
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400001F")]
	protected Texture2D m_Image; //Field offset: 0x30

	[Token(Token = "0x1700000C")]
	public override string id
	{
		[Address(RVA = "0x1A72FA8", Offset = "0x1A72FA8", Length = "0x8")]
		[Token(Token = "0x6000016")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700000D")]
	public override bool isFriend
	{
		[Address(RVA = "0x1A72FB8", Offset = "0x1A72FB8", Length = "0x8")]
		[Token(Token = "0x6000017")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700000E")]
	public override UserState state
	{
		[Address(RVA = "0x1A72FC0", Offset = "0x1A72FC0", Length = "0x8")]
		[Token(Token = "0x6000018")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700000B")]
	public override string userName
	{
		[Address(RVA = "0x1A72FB0", Offset = "0x1A72FB0", Length = "0x8")]
		[Token(Token = "0x6000015")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1A72D90", Offset = "0x1A72D90", Length = "0xB8")]
	[Token(Token = "0x6000013")]
	public UserProfile() { }

	[Address(RVA = "0x1A72FA8", Offset = "0x1A72FA8", Length = "0x8")]
	[Token(Token = "0x6000016")]
	public override string get_id() { }

	[Address(RVA = "0x1A72FB8", Offset = "0x1A72FB8", Length = "0x8")]
	[Token(Token = "0x6000017")]
	public override bool get_isFriend() { }

	[Address(RVA = "0x1A72FC0", Offset = "0x1A72FC0", Length = "0x8")]
	[Token(Token = "0x6000018")]
	public override UserState get_state() { }

	[Address(RVA = "0x1A72FB0", Offset = "0x1A72FB0", Length = "0x8")]
	[Token(Token = "0x6000015")]
	public override string get_userName() { }

	[Address(RVA = "0x1A72E50", Offset = "0x1A72E50", Length = "0x158")]
	[Token(Token = "0x6000014")]
	public virtual string ToString() { }

}

