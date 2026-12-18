namespace Purchasing.Utilities;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x2000006")]
internal class AppleDataConverter
{

	[Address(RVA = "0x187D434", Offset = "0x187D434", Length = "0x8")]
	[Token(Token = "0x600000A")]
	public AppleDataConverter() { }

	[Address(RVA = "0x187CA94", Offset = "0x187CA94", Length = "0x3BC")]
	[Token(Token = "0x6000008")]
	internal Dictionary<String, IAppleSubscriptionInfo> ConvertAppleProductDetailsResponseToSubscriptionInfoMap(AppleProductDetailsResponse appleProductDetailsResponse) { }

	[Address(RVA = "0x187CE50", Offset = "0x187CE50", Length = "0xB4")]
	[Token(Token = "0x6000009")]
	internal IAppleSubscriptionInfo ConvertAppleSubscriptionInfoResponseToSubscriptionInfo(AppleSubscriptionInfoResponse response) { }

}

