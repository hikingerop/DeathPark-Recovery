namespace EuphoriaGames.DeathPark.RuStore;

[Token(Token = "0x2000319")]
public enum RuStorePayErrorCode
{
	Unknown = 0,
	NotInitialized = 1,
	NotInstalled = 2,
	AuthorizationRequired = 3,
	ProductNotFound = 4000014,
	ProductAlreadyPurchased = 4000020,
	IncompletePurchase = 4000021,
	SubscriptionAlreadyActive = 4000041,
	Unauthorized = 4010001,
	TokenExpired = 4010002,
	InvalidPaymentToken = 4010003,
}

