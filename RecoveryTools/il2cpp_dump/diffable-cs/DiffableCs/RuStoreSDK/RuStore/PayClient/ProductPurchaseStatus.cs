namespace RuStore.PayClient;

[Token(Token = "0x2000027")]
public enum ProductPurchaseStatus
{
	INVOICE_CREATED = 0,
	CANCELLED = 1,
	PROCESSING = 2,
	REJECTED = 3,
	CONFIRMED = 4,
	REFUNDED = 5,
	REFUNDING = 6,
	EXECUTING = 7,
	EXPIRED = 8,
	PAID = 9,
	REVERSED = 10,
}

