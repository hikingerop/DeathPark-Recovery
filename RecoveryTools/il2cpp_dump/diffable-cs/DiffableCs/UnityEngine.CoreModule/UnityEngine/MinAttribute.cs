namespace UnityEngine;

[AttributeUsage(384, Inherited = True, AllowMultiple = False)]
[Token(Token = "0x200013E")]
public sealed class MinAttribute : PropertyAttribute
{
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x400056C")]
	public readonly float min; //Field offset: 0x14

	[Address(RVA = "0x1A2A3A8", Offset = "0x1A2A3A8", Length = "0x2C")]
	[Token(Token = "0x6000954")]
	public MinAttribute(float min) { }

}

