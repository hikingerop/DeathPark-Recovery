namespace UnityEngine.Rendering;

[Token(Token = "0x20001DF")]
public class TextureGradientParameter : VolumeParameter<TextureGradient>
{

	[Address(RVA = "0x1955A04", Offset = "0x1955A04", Length = "0x60")]
	[Token(Token = "0x6000DCC")]
	public TextureGradientParameter(TextureGradient value, bool overrideState = false) { }

	[Address(RVA = "0x1955A64", Offset = "0x1955A64", Length = "0x14")]
	[Token(Token = "0x6000DCD")]
	public virtual void Release() { }

}

