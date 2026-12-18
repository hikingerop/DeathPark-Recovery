namespace UnityEngine.Purchasing.Models;

[Preserve]
[Token(Token = "0x2000087")]
internal class GooglePurchaseStateEnumProvider : IGooglePurchaseStateEnumProvider
{

	[Address(RVA = "0x18CE370", Offset = "0x18CE370", Length = "0x8")]
	[Token(Token = "0x6000251")]
	public GooglePurchaseStateEnumProvider() { }

	[Address(RVA = "0x18CE36C", Offset = "0x18CE36C", Length = "0x4")]
	[Token(Token = "0x6000250")]
	public override int Pending() { }

	[Address(RVA = "0x18CE368", Offset = "0x18CE368", Length = "0x4")]
	[Token(Token = "0x600024F")]
	public override int Purchased() { }

}

