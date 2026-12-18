namespace UnityEngine.Timeline;

[AttributeUsage(AttributeTargets::Class (4))]
[Token(Token = "0x200006D")]
public class CustomStyleAttribute : Attribute
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000171")]
	public readonly string ussStyle; //Field offset: 0x10

	[Address(RVA = "0x19C3790", Offset = "0x19C3790", Length = "0x28")]
	[Token(Token = "0x6000330")]
	public CustomStyleAttribute(string ussStyle) { }

}

