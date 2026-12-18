namespace RuStore;

[Token(Token = "0x2000009")]
public class FeatureAvailabilityResult
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000011")]
	public bool isAvailable; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000012")]
	public RuStoreError cause; //Field offset: 0x18

	[Address(RVA = "0x139E9E0", Offset = "0x139E9E0", Length = "0x8")]
	[Token(Token = "0x6000014")]
	public FeatureAvailabilityResult() { }

}

