namespace UnityEngine;

[AttributeUsage(384, Inherited = True, AllowMultiple = False)]
[Token(Token = "0x200013F")]
public sealed class MultilineAttribute : PropertyAttribute
{
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x400056D")]
	public readonly int lines; //Field offset: 0x14

	[Address(RVA = "0x1A2A3D4", Offset = "0x1A2A3D4", Length = "0x24")]
	[Token(Token = "0x6000955")]
	public MultilineAttribute() { }

}

