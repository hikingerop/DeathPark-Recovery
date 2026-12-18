namespace UnityEngine.Purchasing;

[Token(Token = "0x200002F")]
public class NonNullCartValidator : ICartValidator
{
	[CompilerGenerated]
	[Token(Token = "0x2000030")]
	private sealed class <>c
	{
		[Token(Token = "0x4000034")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x4000035")]
		public static Func<CartItem, Boolean> <>9__0_0; //Field offset: 0x8

		[Address(RVA = "0x1883620", Offset = "0x1883620", Length = "0x5C")]
		[Token(Token = "0x6000083")]
		private static <>c() { }

		[Address(RVA = "0x188367C", Offset = "0x188367C", Length = "0x8")]
		[Token(Token = "0x6000084")]
		public <>c() { }

		[Address(RVA = "0x1883684", Offset = "0x1883684", Length = "0x24")]
		[Token(Token = "0x6000085")]
		internal bool <Validate>b__0_0(CartItem cartItem) { }

	}


	[Address(RVA = "0x1883618", Offset = "0x1883618", Length = "0x8")]
	[Token(Token = "0x6000082")]
	public NonNullCartValidator() { }

	[Address(RVA = "0x18833AC", Offset = "0x18833AC", Length = "0x264")]
	[NullableContext(1)]
	[Token(Token = "0x6000081")]
	public override void Validate(ICart cart) { }

}

