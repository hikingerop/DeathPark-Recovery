namespace UnityEngine.Purchasing.Exceptions;

[Token(Token = "0x2000113")]
internal class GoogleFetchProductException : FetchProductsException
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x4000274")]
	private readonly GoogleFetchProductsFailureReason <FailureReason>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	[FieldOffset(Offset = "0x9C")]
	[Token(Token = "0x4000275")]
	private readonly GoogleBillingResponseCode <ResponseCode>k__BackingField; //Field offset: 0x9C

	[Address(RVA = "0x189C794", Offset = "0x189C794", Length = "0x2C")]
	[NullableContext(1)]
	[Token(Token = "0x6000344")]
	public GoogleFetchProductException(GoogleFetchProductsFailureReason failureReason, GoogleBillingResponseCode responseCode, ProductFetchFailureDescription failureDescription) { }

}

