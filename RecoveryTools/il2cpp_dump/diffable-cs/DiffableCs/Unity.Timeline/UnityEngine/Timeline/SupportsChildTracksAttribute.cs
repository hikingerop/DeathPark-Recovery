namespace UnityEngine.Timeline;

[AttributeUsage(AttributeTargets::Class (4), Inherited = False)]
[Token(Token = "0x2000067")]
internal class SupportsChildTracksAttribute : Attribute
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400016B")]
	public readonly Type childType; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400016C")]
	public readonly int levels; //Field offset: 0x18

	[Address(RVA = "0x19C3718", Offset = "0x19C3718", Length = "0x30")]
	[Token(Token = "0x600032A")]
	public SupportsChildTracksAttribute(Type childType = null, int levels = 2147483647) { }

}

