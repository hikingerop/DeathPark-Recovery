//Type is in global namespace

[AttributeUsage(AttributeTargets::Field (256))]
[Token(Token = "0x200013F")]
public class EnumPurchaseTypeAttribute : Attribute
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400057C")]
	public readonly ProductType Type; //Field offset: 0x10

	[Address(RVA = "0xE43A80", Offset = "0xE43A80", Length = "0x28")]
	[Token(Token = "0x6000605")]
	public EnumPurchaseTypeAttribute(ProductType type) { }

}

