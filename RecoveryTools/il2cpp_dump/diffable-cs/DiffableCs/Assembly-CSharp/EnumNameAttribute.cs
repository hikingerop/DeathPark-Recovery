//Type is in global namespace

[AttributeUsage(AttributeTargets::Field (256))]
[Token(Token = "0x200013D")]
public class EnumNameAttribute : Attribute
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400057A")]
	public readonly string Description; //Field offset: 0x10

	[Address(RVA = "0xE43A30", Offset = "0xE43A30", Length = "0x28")]
	[Token(Token = "0x6000603")]
	public EnumNameAttribute(string description) { }

}

