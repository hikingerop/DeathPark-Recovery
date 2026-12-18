namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x2000017")]
internal class ProductFetchRequest
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400000D")]
	private readonly ReadOnlyCollection<ProductDefinition> <RequestedProducts>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400000E")]
	private readonly Action<List`1<Product>> <SuccessAction>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400000F")]
	private readonly Action<List`1<ProductDefinition>, String> <FailureAction>k__BackingField; //Field offset: 0x20

	[Token(Token = "0x17000007")]
	internal Action<List`1<ProductDefinition>, String> FailureAction
	{
		[Address(RVA = "0x187F090", Offset = "0x187F090", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000037")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000005")]
	internal ReadOnlyCollection<ProductDefinition> RequestedProducts
	{
		[Address(RVA = "0x187F080", Offset = "0x187F080", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000035")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000006")]
	internal Action<List`1<Product>> SuccessAction
	{
		[Address(RVA = "0x187F088", Offset = "0x187F088", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000036")]
		internal get { } //Length: 8
	}

	[Address(RVA = "0x187F098", Offset = "0x187F098", Length = "0x3C")]
	[Token(Token = "0x6000038")]
	internal ProductFetchRequest(ReadOnlyCollection<ProductDefinition> products, Action<List`1<Product>> fetchSuccessAction, Action<List`1<ProductDefinition>, String> fetchFailureAction) { }

	[Address(RVA = "0x187F090", Offset = "0x187F090", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000037")]
	internal Action<List`1<ProductDefinition>, String> get_FailureAction() { }

	[Address(RVA = "0x187F080", Offset = "0x187F080", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000035")]
	internal ReadOnlyCollection<ProductDefinition> get_RequestedProducts() { }

	[Address(RVA = "0x187F088", Offset = "0x187F088", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000036")]
	internal Action<List`1<Product>> get_SuccessAction() { }

}

