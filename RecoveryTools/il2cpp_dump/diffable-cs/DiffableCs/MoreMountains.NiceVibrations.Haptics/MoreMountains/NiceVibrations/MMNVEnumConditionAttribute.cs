namespace MoreMountains.NiceVibrations;

[AttributeUsage(396, Inherited = True)]
[Token(Token = "0x2000010")]
public class MMNVEnumConditionAttribute : PropertyAttribute
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000030")]
	public string ConditionEnum; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000031")]
	public bool Hidden; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000032")]
	private BitArray bitArray; //Field offset: 0x28

	[Address(RVA = "0x11250D0", Offset = "0x11250D0", Length = "0xFC")]
	[Token(Token = "0x6000022")]
	public MMNVEnumConditionAttribute(string conditionBoolean, Int32[] enumValues) { }

	[Address(RVA = "0x11250B8", Offset = "0x11250B8", Length = "0x18")]
	[Token(Token = "0x6000021")]
	public bool ContainsBitFlag(int enumValue) { }

}

