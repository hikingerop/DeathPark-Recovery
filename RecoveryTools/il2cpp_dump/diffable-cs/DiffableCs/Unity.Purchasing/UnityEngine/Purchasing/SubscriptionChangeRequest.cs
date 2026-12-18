namespace UnityEngine.Purchasing;

[Token(Token = "0x2000029")]
internal class SubscriptionChangeRequest
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400002D")]
	private readonly Order <CurrentOrder>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400002E")]
	private readonly Product <NewSubscription>k__BackingField; //Field offset: 0x18

	[Token(Token = "0x17000008")]
	internal Order CurrentOrder
	{
		[Address(RVA = "0x18824CC", Offset = "0x18824CC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000073")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000009")]
	internal Product NewSubscription
	{
		[Address(RVA = "0x18824D4", Offset = "0x18824D4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000074")]
		internal get { } //Length: 8
	}

	[Address(RVA = "0x18824CC", Offset = "0x18824CC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000073")]
	internal Order get_CurrentOrder() { }

	[Address(RVA = "0x18824D4", Offset = "0x18824D4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000074")]
	internal Product get_NewSubscription() { }

}

