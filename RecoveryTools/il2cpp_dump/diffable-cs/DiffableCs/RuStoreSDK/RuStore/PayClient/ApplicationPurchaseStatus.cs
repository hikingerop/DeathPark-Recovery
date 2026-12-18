namespace RuStore.PayClient;

[Token(Token = "0x2000014")]
public enum ApplicationPurchaseStatus
{
	INVOICE_CREATED = 0,
	CANCELLED = 1,
	PROCESSING = 2,
	REJECTED = 3,
	CONFIRMED = 4,
	CONSUMED = 5,
	REFUNDED = 6,
	EXECUTING = 7,
	EXPIRED = 8,
	PAID = 9,
	REVERSED = 10,
}

