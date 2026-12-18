namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x200005F")]
public class PurchasesFetchFailureDescription
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000072")]
	public PurchasesFetchFailureReason failureReason; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000073")]
	public string message; //Field offset: 0x18

	[Token(Token = "0x1700002F")]
	public PurchasesFetchFailureReason FailureReason
	{
		[Address(RVA = "0x1885A9C", Offset = "0x1885A9C", Length = "0x8")]
		[Token(Token = "0x600010A")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000030")]
	public string Message
	{
		[Address(RVA = "0x1885AA4", Offset = "0x1885AA4", Length = "0x8")]
		[Token(Token = "0x600010B")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1885AAC", Offset = "0x1885AAC", Length = "0x30")]
	[Token(Token = "0x600010C")]
	public PurchasesFetchFailureDescription(PurchasesFetchFailureReason reason, string message) { }

	[Address(RVA = "0x1885A9C", Offset = "0x1885A9C", Length = "0x8")]
	[Token(Token = "0x600010A")]
	public PurchasesFetchFailureReason get_FailureReason() { }

	[Address(RVA = "0x1885AA4", Offset = "0x1885AA4", Length = "0x8")]
	[Token(Token = "0x600010B")]
	public string get_Message() { }

}

