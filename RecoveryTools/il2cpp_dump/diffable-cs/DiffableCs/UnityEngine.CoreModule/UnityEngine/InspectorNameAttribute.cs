namespace UnityEngine;

[AttributeUsage(AttributeTargets::Field (256), Inherited = True, AllowMultiple = False)]
[Token(Token = "0x2000139")]
[UsedByNativeCode]
public class InspectorNameAttribute : PropertyAttribute
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000566")]
	public readonly string displayName; //Field offset: 0x18

	[Address(RVA = "0x1A2A294", Offset = "0x1A2A294", Length = "0x30")]
	[Token(Token = "0x600094E")]
	public InspectorNameAttribute(string displayName) { }

}

