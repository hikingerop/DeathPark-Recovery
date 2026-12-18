namespace UnityEngine.Rendering.PostProcessing;

[Token(Token = "0x2000080")]
internal sealed class LogHistogram
{
	[Token(Token = "0x400024C")]
	public const int rangeMin = -9; //Field offset: 0x0
	[Token(Token = "0x400024D")]
	public const int rangeMax = 9; //Field offset: 0x0
	[Token(Token = "0x400024E")]
	private const int k_Bins = 128; //Field offset: 0x0
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400024F")]
	private ComputeBuffer <data>k__BackingField; //Field offset: 0x10

	[Token(Token = "0x17000032")]
	public private ComputeBuffer data
	{
		[Address(RVA = "0x17CFD58", Offset = "0x17CFD58", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60001E7")]
		 get { } //Length: 8
		[Address(RVA = "0x17CFD60", Offset = "0x17CFD60", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60001E8")]
		private set { } //Length: 8
	}

	[Address(RVA = "0x17C3C58", Offset = "0x17C3C58", Length = "0x8")]
	[Token(Token = "0x60001EC")]
	public LogHistogram() { }

	[Address(RVA = "0x17CA2CC", Offset = "0x17CA2CC", Length = "0x3B4")]
	[Token(Token = "0x60001E9")]
	public void Generate(PostProcessRenderContext context) { }

	[Address(RVA = "0x17CFD58", Offset = "0x17CFD58", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60001E7")]
	public ComputeBuffer get_data() { }

	[Address(RVA = "0x17BE78C", Offset = "0x17BE78C", Length = "0x28")]
	[Token(Token = "0x60001EA")]
	public Vector4 GetHistogramScaleOffsetRes(PostProcessRenderContext context) { }

	[Address(RVA = "0x17C4C80", Offset = "0x17C4C80", Length = "0x24")]
	[Token(Token = "0x60001EB")]
	public void Release() { }

	[Address(RVA = "0x17CFD60", Offset = "0x17CFD60", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60001E8")]
	private void set_data(ComputeBuffer value) { }

}

