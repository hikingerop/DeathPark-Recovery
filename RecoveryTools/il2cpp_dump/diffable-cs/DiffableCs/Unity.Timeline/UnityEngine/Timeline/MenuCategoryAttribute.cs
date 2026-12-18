namespace UnityEngine.Timeline;

[AttributeUsage(AttributeTargets::Class (4))]
[Token(Token = "0x200006E")]
internal class MenuCategoryAttribute : Attribute
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000172")]
	public readonly string category; //Field offset: 0x10

	[Address(RVA = "0x19C37B8", Offset = "0x19C37B8", Length = "0x48")]
	[Token(Token = "0x6000331")]
	public MenuCategoryAttribute(string category) { }

}

