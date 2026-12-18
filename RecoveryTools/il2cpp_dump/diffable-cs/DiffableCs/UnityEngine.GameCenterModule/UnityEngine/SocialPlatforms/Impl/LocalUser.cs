namespace UnityEngine.SocialPlatforms.Impl;

[Obsolete("LocalUser is deprecated and will be removed in a future release.", False)]
[Token(Token = "0x2000010")]
public class LocalUser : UserProfile, ILocalUser, IUserProfile
{
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000017")]
	private IUserProfile[] m_Friends; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000018")]
	private bool m_Authenticated; //Field offset: 0x40
	[FieldOffset(Offset = "0x41")]
	[Token(Token = "0x4000019")]
	private bool m_Underage; //Field offset: 0x41

	[Token(Token = "0x1700000A")]
	public override bool authenticated
	{
		[Address(RVA = "0x1A72E48", Offset = "0x1A72E48", Length = "0x8")]
		[Token(Token = "0x6000012")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1A7294C", Offset = "0x1A7294C", Length = "0x5C")]
	[Token(Token = "0x6000011")]
	public LocalUser() { }

	[Address(RVA = "0x1A72E48", Offset = "0x1A72E48", Length = "0x8")]
	[Token(Token = "0x6000012")]
	public override bool get_authenticated() { }

}

