namespace UnityEngine.Rendering.PostProcessing;

[Token(Token = "0x2000052")]
public sealed class IntParameter : ParameterOverride<Int32>
{

	[Address(RVA = "0x17BFB44", Offset = "0x17BFB44", Length = "0x48")]
	[Token(Token = "0x60000CF")]
	public IntParameter() { }

	[Address(RVA = "0x17BFB10", Offset = "0x17BFB10", Length = "0x34")]
	[Token(Token = "0x60000CE")]
	public virtual void Interp(int from, int to, float t) { }

}

