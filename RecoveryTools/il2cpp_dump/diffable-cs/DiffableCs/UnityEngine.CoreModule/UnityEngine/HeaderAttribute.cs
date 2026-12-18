namespace UnityEngine;

[AttributeUsage(384, Inherited = True, AllowMultiple = True)]
[Token(Token = "0x200013C")]
public class HeaderAttribute : PropertyAttribute
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000569")]
	public readonly string header; //Field offset: 0x18

	[Address(RVA = "0x1A2A348", Offset = "0x1A2A348", Length = "0x30")]
	[Token(Token = "0x6000952")]
	public HeaderAttribute(string header) { }

}

