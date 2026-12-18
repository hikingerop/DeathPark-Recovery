namespace UnityEngine.Purchasing.Exceptions;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x2000114")]
internal class FetchProductsException : IapException
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x4000276")]
	private readonly ProductFetchFailureDescription <FailureDescription>k__BackingField; //Field offset: 0x90

	[Token(Token = "0x1700006E")]
	internal ProductFetchFailureDescription FailureDescription
	{
		[Address(RVA = "0x189C7C0", Offset = "0x189C7C0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000345")]
		internal get { } //Length: 8
	}

	[Address(RVA = "0x1896DC0", Offset = "0x1896DC0", Length = "0x30")]
	[Token(Token = "0x6000346")]
	public FetchProductsException(ProductFetchFailureDescription failureDescription) { }

	[Address(RVA = "0x189C7C0", Offset = "0x189C7C0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000345")]
	internal ProductFetchFailureDescription get_FailureDescription() { }

}

