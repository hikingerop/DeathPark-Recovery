namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x20000A5")]
public class StoreConnectionFailureDescription : IRetryableRequestFailureDescription
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000103")]
	public string message; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000104")]
	public bool isRetryable; //Field offset: 0x18

	[Token(Token = "0x17000048")]
	public override bool IsRetryable
	{
		[Address(RVA = "0x188FA54", Offset = "0x188FA54", Length = "0x8")]
		[Token(Token = "0x60001EE")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x188FA5C", Offset = "0x188FA5C", Length = "0x30")]
	[Token(Token = "0x60001EF")]
	public StoreConnectionFailureDescription(string message, bool isRetryable = false) { }

	[Address(RVA = "0x188FA54", Offset = "0x188FA54", Length = "0x8")]
	[Token(Token = "0x60001EE")]
	public override bool get_IsRetryable() { }

}

