namespace UnityEngine.Rendering.PostProcessing;

[Preserve]
[Token(Token = "0x200003F")]
public sealed class SubpixelMorphologicalAntialiasing
{
	[Token(Token = "0x2000040")]
	private enum Pass
	{
		EdgeDetection = 0,
		BlendWeights = 3,
		NeighborhoodBlending = 6,
	}

	[Token(Token = "0x2000041")]
	internal enum Quality
	{
		Low = 0,
		Medium = 1,
		High = 2,
	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000111")]
	[Tooltip("Lower quality is faster at the expense of visual quality (Low = ~60%, Medium = ~80%).")]
	public Quality quality; //Field offset: 0x10

	[Address(RVA = "0x17BC31C", Offset = "0x17BC31C", Length = "0x10")]
	[Token(Token = "0x600008A")]
	public SubpixelMorphologicalAntialiasing() { }

	[Address(RVA = "0x17BBEB0", Offset = "0x17BBEB0", Length = "0x5C")]
	[Token(Token = "0x6000088")]
	public bool IsSupported() { }

	[Address(RVA = "0x17BBF0C", Offset = "0x17BBF0C", Length = "0x410")]
	[Token(Token = "0x6000089")]
	internal void Render(PostProcessRenderContext context) { }

}

