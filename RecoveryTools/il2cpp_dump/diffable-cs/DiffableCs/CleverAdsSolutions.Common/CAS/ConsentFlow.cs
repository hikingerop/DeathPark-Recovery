namespace CAS;

[Token(Token = "0x2000009")]
public class ConsentFlow
{
	[Token(Token = "0x200000B")]
	internal enum DebugGeography
	{
		Disabled = 0,
		EEA = 1,
		NotEEA = 2,
		RegulatedUSState = 3,
		Other = 4,
	}

	[Token(Token = "0x200000A")]
	internal enum Status
	{
		Unknown = 0,
		Obtained = 3,
		NotRequired = 4,
		Unavailable = 5,
		InternalError = 10,
		InternetError = 11,
		ContextInvalid = 12,
		FlowStillShowing = 13,
	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000047")]
	public bool isEnabled; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000048")]
	public string privacyPolicyUrl; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000049")]
	public Action<Status> OnResult; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400004A")]
	public DebugGeography debugGeography; //Field offset: 0x28

	[Address(RVA = "0xEBE6F8", Offset = "0xEBE6F8", Length = "0x34")]
	[Token(Token = "0x600000E")]
	public ConsentFlow(bool isEnabled = true) { }

	[Address(RVA = "0xEBE734", Offset = "0xEBE734", Length = "0xA0")]
	[Token(Token = "0x6000010")]
	public ConsentFlow WithCompletionListener(Action<Status> result) { }

	[Address(RVA = "0xEBE7D4", Offset = "0xEBE7D4", Length = "0x8")]
	[Token(Token = "0x6000011")]
	public ConsentFlow WithDebugGeography(DebugGeography debugGeography) { }

	[Address(RVA = "0xEBE72C", Offset = "0xEBE72C", Length = "0x8")]
	[Token(Token = "0x600000F")]
	public ConsentFlow WithPrivacyPolicy(string url) { }

}

