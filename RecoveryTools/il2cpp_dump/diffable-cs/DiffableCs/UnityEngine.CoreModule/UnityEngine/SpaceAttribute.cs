namespace UnityEngine;

[AttributeUsage(AttributeTargets::Field (256), Inherited = True, AllowMultiple = True)]
[Token(Token = "0x200013B")]
public class SpaceAttribute : PropertyAttribute
{
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000568")]
	public readonly float height; //Field offset: 0x14

	[Address(RVA = "0x1A2A2F0", Offset = "0x1A2A2F0", Length = "0x28")]
	[Token(Token = "0x6000950")]
	public SpaceAttribute() { }

	[Address(RVA = "0x1A2A318", Offset = "0x1A2A318", Length = "0x30")]
	[Token(Token = "0x6000951")]
	public SpaceAttribute(float height) { }

}

