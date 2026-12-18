namespace UnityEngine.Rendering;

[DebuggerDisplay("{m_Value} ({m_OverrideState})")]
[Token(Token = "0x200020D")]
public class TextureParameter : VolumeParameter<Texture>
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400096A")]
	public TextureDimension dimension; //Field offset: 0x20

	[Address(RVA = "0x195A9C8", Offset = "0x195A9C8", Length = "0xC")]
	[Token(Token = "0x6000E6A")]
	public TextureParameter(Texture value, bool overrideState = false) { }

	[Address(RVA = "0x195A9D4", Offset = "0x195A9D4", Length = "0x74")]
	[Token(Token = "0x6000E6B")]
	public TextureParameter(Texture value, TextureDimension dimension, bool overrideState = false) { }

	[Address(RVA = "0x195AA48", Offset = "0x195AA48", Length = "0x104")]
	[Token(Token = "0x6000E6C")]
	public virtual int GetHashCode() { }

}

