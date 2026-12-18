namespace RuStore.PayClient;

[Token(Token = "0x2000043")]
public enum SubscriptionPurchaseStatus
{
	INVOICE_CREATED = 0,
	CANCELLED = 1,
	EXPIRED = 2,
	PROCESSING = 3,
	REJECTED = 4,
	ACTIVE = 5,
	PAUSED = 6,
	TERMINATED = 7,
	CLOSED = 8,
}

