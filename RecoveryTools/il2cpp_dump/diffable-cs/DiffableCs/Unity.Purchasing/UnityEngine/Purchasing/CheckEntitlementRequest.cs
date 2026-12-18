namespace UnityEngine.Purchasing;

[Token(Token = "0x200004C")]
internal class CheckEntitlementRequest
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400004A")]
	private readonly Product <ProductToCheck>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400004B")]
	private readonly Action<Entitlement> <OnChecked>k__BackingField; //Field offset: 0x18

	[Token(Token = "0x17000015")]
	internal Action<Entitlement> OnChecked
	{
		[Address(RVA = "0x1884278", Offset = "0x1884278", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000D5")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000014")]
	internal Product ProductToCheck
	{
		[Address(RVA = "0x1884270", Offset = "0x1884270", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000D4")]
		internal get { } //Length: 8
	}

	[Address(RVA = "0x1884278", Offset = "0x1884278", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000D5")]
	internal Action<Entitlement> get_OnChecked() { }

	[Address(RVA = "0x1884270", Offset = "0x1884270", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000D4")]
	internal Product get_ProductToCheck() { }

}

