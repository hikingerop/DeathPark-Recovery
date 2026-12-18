namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x2000014")]
public class ProductFetchFailed
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000004")]
	private readonly List<ProductDefinition> <FailedFetchProducts>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000005")]
	private readonly string <FailureReason>k__BackingField; //Field offset: 0x18

	[Token(Token = "0x17000001")]
	public string FailureReason
	{
		[Address(RVA = "0x187EFF4", Offset = "0x187EFF4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600002F")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x187EFFC", Offset = "0x187EFFC", Length = "0x2C")]
	[Token(Token = "0x6000030")]
	internal ProductFetchFailed(List<ProductDefinition> products, string reason) { }

	[Address(RVA = "0x187EFF4", Offset = "0x187EFF4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600002F")]
	public string get_FailureReason() { }

}

