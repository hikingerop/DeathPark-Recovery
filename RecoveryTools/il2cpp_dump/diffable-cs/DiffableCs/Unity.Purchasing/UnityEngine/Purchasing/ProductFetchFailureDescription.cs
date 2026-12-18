namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x2000015")]
public class ProductFetchFailureDescription : IRetryableRequestFailureDescription
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000006")]
	public ProductFetchFailureReason reason; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000007")]
	public string message; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000008")]
	public bool isRetryable; //Field offset: 0x20

	[Token(Token = "0x17000004")]
	public override bool IsRetryable
	{
		[Address(RVA = "0x187F038", Offset = "0x187F038", Length = "0x8")]
		[Token(Token = "0x6000033")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000003")]
	public string Message
	{
		[Address(RVA = "0x187F030", Offset = "0x187F030", Length = "0x8")]
		[Token(Token = "0x6000032")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000002")]
	public ProductFetchFailureReason Reason
	{
		[Address(RVA = "0x187F028", Offset = "0x187F028", Length = "0x8")]
		[Token(Token = "0x6000031")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x187F040", Offset = "0x187F040", Length = "0x40")]
	[Token(Token = "0x6000034")]
	public ProductFetchFailureDescription(ProductFetchFailureReason reason, string message, bool isRetryable = false) { }

	[Address(RVA = "0x187F038", Offset = "0x187F038", Length = "0x8")]
	[Token(Token = "0x6000033")]
	public override bool get_IsRetryable() { }

	[Address(RVA = "0x187F030", Offset = "0x187F030", Length = "0x8")]
	[Token(Token = "0x6000032")]
	public string get_Message() { }

	[Address(RVA = "0x187F028", Offset = "0x187F028", Length = "0x8")]
	[Token(Token = "0x6000031")]
	public ProductFetchFailureReason get_Reason() { }

}

