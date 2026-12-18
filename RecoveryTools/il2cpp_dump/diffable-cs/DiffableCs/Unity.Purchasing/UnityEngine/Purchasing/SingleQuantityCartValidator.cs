namespace UnityEngine.Purchasing;

[Token(Token = "0x2000033")]
public class SingleQuantityCartValidator : ICartValidator
{
	[CompilerGenerated]
	[Token(Token = "0x2000034")]
	private sealed class <>c
	{
		[Token(Token = "0x4000036")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x4000037")]
		public static Func<CartItem, Boolean> <>9__0_0; //Field offset: 0x8

		[Address(RVA = "0x188397C", Offset = "0x188397C", Length = "0x5C")]
		[Token(Token = "0x600008B")]
		private static <>c() { }

		[Address(RVA = "0x18839D8", Offset = "0x18839D8", Length = "0x8")]
		[Token(Token = "0x600008C")]
		public <>c() { }

		[Address(RVA = "0x18839E0", Offset = "0x18839E0", Length = "0x1C")]
		[Token(Token = "0x600008D")]
		internal bool <Validate>b__0_0(CartItem cartItem) { }

	}


	[Address(RVA = "0x18837B8", Offset = "0x18837B8", Length = "0x8")]
	[Token(Token = "0x600008A")]
	public SingleQuantityCartValidator() { }

	[Address(RVA = "0x18837C0", Offset = "0x18837C0", Length = "0x1BC")]
	[NullableContext(1)]
	[Token(Token = "0x6000089")]
	public override void Validate(ICart cart) { }

}

