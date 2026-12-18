namespace UnityEngine;

[AttributeUsage(AttributeTargets::All (32767), Inherited = True, AllowMultiple = False)]
[Token(Token = "0x200013A")]
public class TooltipAttribute : PropertyAttribute
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000567")]
	public readonly string tooltip; //Field offset: 0x18

	[Address(RVA = "0x1A2A2C4", Offset = "0x1A2A2C4", Length = "0x2C")]
	[Token(Token = "0x600094F")]
	public TooltipAttribute(string tooltip) { }

}

