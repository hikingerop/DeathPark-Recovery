namespace UnityEngine.Rendering.PostProcessing;

[Token(Token = "0x200005A")]
public sealed class TextureParameter : ParameterOverride<Texture>
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000160")]
	public TextureParameterDefault defaultState; //Field offset: 0x20

	[Address(RVA = "0x17C07A0", Offset = "0x17C07A0", Length = "0x50")]
	[Token(Token = "0x60000E5")]
	public TextureParameter() { }

	[Address(RVA = "0x17C006C", Offset = "0x17C006C", Length = "0x434")]
	[Token(Token = "0x60000E4")]
	public virtual void Interp(Texture from, Texture to, float t) { }

}

