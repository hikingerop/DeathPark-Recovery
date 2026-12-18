//Type is in global namespace

[AttributeUsage(AttributeTargets::Field (256))]
[Token(Token = "0x200013E")]
public class EnumPurchaseIdAttribute : Attribute
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400057B")]
	public readonly string Description; //Field offset: 0x10

	[Address(RVA = "0xE43A58", Offset = "0xE43A58", Length = "0x28")]
	[Token(Token = "0x6000604")]
	public EnumPurchaseIdAttribute(string description) { }

}

