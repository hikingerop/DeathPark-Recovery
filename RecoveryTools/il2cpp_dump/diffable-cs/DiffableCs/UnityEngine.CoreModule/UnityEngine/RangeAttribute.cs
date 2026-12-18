namespace UnityEngine;

[AttributeUsage(384, Inherited = True, AllowMultiple = False)]
[Token(Token = "0x200013D")]
public sealed class RangeAttribute : PropertyAttribute
{
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x400056A")]
	public readonly float min; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400056B")]
	public readonly float max; //Field offset: 0x18

	[Address(RVA = "0x1A2A378", Offset = "0x1A2A378", Length = "0x30")]
	[Token(Token = "0x6000953")]
	public RangeAttribute(float min, float max) { }

}

