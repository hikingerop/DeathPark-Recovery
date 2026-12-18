namespace UnityEngine.TextCore.LowLevel;

[Token(Token = "0x200000E")]
[UsedByNativeCode]
internal struct GlyphMarshallingStruct
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400006B")]
	public uint index; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x400006C")]
	public GlyphMetrics metrics; //Field offset: 0x4
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400006D")]
	public GlyphRect glyphRect; //Field offset: 0x18
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400006E")]
	public float scale; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x400006F")]
	public int atlasIndex; //Field offset: 0x2C
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000070")]
	public GlyphClassDefinitionType classDefinitionType; //Field offset: 0x30

}

