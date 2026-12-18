namespace UnityEngine;

[AttributeUsage(384, Inherited = True, AllowMultiple = False)]
[Token(Token = "0x2000140")]
public sealed class TextAreaAttribute : PropertyAttribute
{
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x400056E")]
	public readonly int minLines; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400056F")]
	public readonly int maxLines; //Field offset: 0x18

	[Address(RVA = "0x1A2A3F8", Offset = "0x1A2A3F8", Length = "0x30")]
	[Token(Token = "0x6000956")]
	public TextAreaAttribute(int minLines, int maxLines) { }

}

