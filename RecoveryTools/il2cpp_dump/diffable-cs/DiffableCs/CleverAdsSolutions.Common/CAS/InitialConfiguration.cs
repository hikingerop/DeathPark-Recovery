namespace CAS;

[Token(Token = "0x200001C")]
public class InitialConfiguration
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000066")]
	public readonly string error; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000067")]
	public readonly IMediationManager manager; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000068")]
	public readonly string countryCode; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000069")]
	public readonly bool isConsentRequired; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x400006A")]
	public readonly Status consentFlowStatus; //Field offset: 0x2C

	[Address(RVA = "0xEBEEA0", Offset = "0xEBEEA0", Length = "0x54")]
	[Token(Token = "0x6000077")]
	public InitialConfiguration(string error, IMediationManager manager, string countryCode, bool isConsentRequired, Status consentFlowStatus) { }

}

