namespace RuStore.PayClient;

[Token(Token = "0x2000029")]
public class PurchaseAvailabilityResult
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000077")]
	public bool isAvailable; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000078")]
	public RuStoreError cause; //Field offset: 0x18

	[Address(RVA = "0x13A04AC", Offset = "0x13A04AC", Length = "0x8")]
	[Token(Token = "0x600007F")]
	public PurchaseAvailabilityResult() { }

}

