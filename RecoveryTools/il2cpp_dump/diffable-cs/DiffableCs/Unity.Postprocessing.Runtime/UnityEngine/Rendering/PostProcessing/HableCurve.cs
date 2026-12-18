namespace UnityEngine.Rendering.PostProcessing;

[Token(Token = "0x200007B")]
public class HableCurve
{
	[Token(Token = "0x200007D")]
	private struct DirectParams
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000243")]
		internal float x0; //Field offset: 0x0
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000244")]
		internal float y0; //Field offset: 0x4
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000245")]
		internal float x1; //Field offset: 0x8
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000246")]
		internal float y1; //Field offset: 0xC
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000247")]
		internal float W; //Field offset: 0x10
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000248")]
		internal float overshootX; //Field offset: 0x14
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000249")]
		internal float overshootY; //Field offset: 0x18
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x400024A")]
		internal float gamma; //Field offset: 0x1C

	}

	[Token(Token = "0x200007C")]
	private class Segment
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400023D")]
		public float offsetX; //Field offset: 0x10
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400023E")]
		public float offsetY; //Field offset: 0x14
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400023F")]
		public float scaleX; //Field offset: 0x18
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000240")]
		public float scaleY; //Field offset: 0x1C
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000241")]
		public float lnA; //Field offset: 0x20
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000242")]
		public float B; //Field offset: 0x24

		[Address(RVA = "0x17CF534", Offset = "0x17CF534", Length = "0x8")]
		[Token(Token = "0x60001DD")]
		public Segment() { }

		[Address(RVA = "0x17CF614", Offset = "0x17CF614", Length = "0x60")]
		[Token(Token = "0x60001DC")]
		public float Eval(float x) { }

	}

	[Token(Token = "0x200007E")]
	internal class Uniforms
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400024B")]
		private HableCurve parent; //Field offset: 0x10

		[Token(Token = "0x1700002B")]
		public Vector4 curve
		{
			[Address(RVA = "0x17CFB70", Offset = "0x17CFB70", Length = "0x20")]
			[Token(Token = "0x60001DF")]
			 get { } //Length: 32
		}

		[Token(Token = "0x1700002E")]
		public Vector4 midSegmentA
		{
			[Address(RVA = "0x17CFC0C", Offset = "0x17CFC0C", Length = "0x40")]
			[Token(Token = "0x60001E2")]
			 get { } //Length: 64
		}

		[Token(Token = "0x1700002F")]
		public Vector4 midSegmentB
		{
			[Address(RVA = "0x17CFC4C", Offset = "0x17CFC4C", Length = "0x44")]
			[Token(Token = "0x60001E3")]
			 get { } //Length: 68
		}

		[Token(Token = "0x17000030")]
		public Vector4 shoSegmentA
		{
			[Address(RVA = "0x17CFC90", Offset = "0x17CFC90", Length = "0x40")]
			[Token(Token = "0x60001E4")]
			 get { } //Length: 64
		}

		[Token(Token = "0x17000031")]
		public Vector4 shoSegmentB
		{
			[Address(RVA = "0x17CFCD0", Offset = "0x17CFCD0", Length = "0x44")]
			[Token(Token = "0x60001E5")]
			 get { } //Length: 68
		}

		[Token(Token = "0x1700002C")]
		public Vector4 toeSegmentA
		{
			[Address(RVA = "0x17CFB90", Offset = "0x17CFB90", Length = "0x3C")]
			[Token(Token = "0x60001E0")]
			 get { } //Length: 60
		}

		[Token(Token = "0x1700002D")]
		public Vector4 toeSegmentB
		{
			[Address(RVA = "0x17CFBCC", Offset = "0x17CFBCC", Length = "0x40")]
			[Token(Token = "0x60001E1")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x17CF53C", Offset = "0x17CF53C", Length = "0x28")]
		[Token(Token = "0x60001DE")]
		internal Uniforms(HableCurve parent) { }

		[Address(RVA = "0x17CFB70", Offset = "0x17CFB70", Length = "0x20")]
		[Token(Token = "0x60001DF")]
		public Vector4 get_curve() { }

		[Address(RVA = "0x17CFC0C", Offset = "0x17CFC0C", Length = "0x40")]
		[Token(Token = "0x60001E2")]
		public Vector4 get_midSegmentA() { }

		[Address(RVA = "0x17CFC4C", Offset = "0x17CFC4C", Length = "0x44")]
		[Token(Token = "0x60001E3")]
		public Vector4 get_midSegmentB() { }

		[Address(RVA = "0x17CFC90", Offset = "0x17CFC90", Length = "0x40")]
		[Token(Token = "0x60001E4")]
		public Vector4 get_shoSegmentA() { }

		[Address(RVA = "0x17CFCD0", Offset = "0x17CFCD0", Length = "0x44")]
		[Token(Token = "0x60001E5")]
		public Vector4 get_shoSegmentB() { }

		[Address(RVA = "0x17CFB90", Offset = "0x17CFB90", Length = "0x3C")]
		[Token(Token = "0x60001E0")]
		public Vector4 get_toeSegmentA() { }

		[Address(RVA = "0x17CFBCC", Offset = "0x17CFBCC", Length = "0x40")]
		[Token(Token = "0x60001E1")]
		public Vector4 get_toeSegmentB() { }

	}

	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000237")]
	private float <whitePoint>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000238")]
	private float <inverseWhitePoint>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000239")]
	private float <x0>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x400023A")]
	private float <x1>k__BackingField; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400023B")]
	private readonly Segment[] m_Segments; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400023C")]
	public readonly Uniforms uniforms; //Field offset: 0x28

	[Token(Token = "0x17000028")]
	public private float inverseWhitePoint
	{
		[Address(RVA = "0x17CF3E8", Offset = "0x17CF3E8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60001CF")]
		 get { } //Length: 8
		[Address(RVA = "0x17CF3F0", Offset = "0x17CF3F0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60001D0")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000027")]
	public private float whitePoint
	{
		[Address(RVA = "0x17CF3D8", Offset = "0x17CF3D8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60001CD")]
		 get { } //Length: 8
		[Address(RVA = "0x17CF3E0", Offset = "0x17CF3E0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60001CE")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000029")]
	internal float x0
	{
		[Address(RVA = "0x17CF3F8", Offset = "0x17CF3F8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60001D1")]
		internal get { } //Length: 8
		[Address(RVA = "0x17CF400", Offset = "0x17CF400", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60001D2")]
		private set { } //Length: 8
	}

	[Token(Token = "0x1700002A")]
	internal float x1
	{
		[Address(RVA = "0x17CF408", Offset = "0x17CF408", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60001D3")]
		internal get { } //Length: 8
		[Address(RVA = "0x17CF410", Offset = "0x17CF410", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60001D4")]
		private set { } //Length: 8
	}

	[Address(RVA = "0x17CF418", Offset = "0x17CF418", Length = "0x11C")]
	[Token(Token = "0x60001D5")]
	public HableCurve() { }

	[Address(RVA = "0x17CFAB8", Offset = "0x17CFAB8", Length = "0x2C")]
	[Token(Token = "0x60001DA")]
	private void AsSlopeIntercept(out float m, out float b, float x0, float x1, float y0, float y1) { }

	[Address(RVA = "0x17CF564", Offset = "0x17CF564", Length = "0xB0")]
	[Token(Token = "0x60001D6")]
	public float Eval(float x) { }

	[Address(RVA = "0x17CFAE4", Offset = "0x17CFAE4", Length = "0x3C")]
	[Token(Token = "0x60001DB")]
	private float EvalDerivativeLinearGamma(float m, float b, float g, float x) { }

	[Address(RVA = "0x17CF3E8", Offset = "0x17CF3E8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60001CF")]
	public float get_inverseWhitePoint() { }

	[Address(RVA = "0x17CF3D8", Offset = "0x17CF3D8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60001CD")]
	public float get_whitePoint() { }

	[Address(RVA = "0x17CF3F8", Offset = "0x17CF3F8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60001D1")]
	internal float get_x0() { }

	[Address(RVA = "0x17CF408", Offset = "0x17CF408", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60001D3")]
	internal float get_x1() { }

	[Address(RVA = "0x17CF674", Offset = "0x17CF674", Length = "0x188")]
	[Token(Token = "0x60001D7")]
	public void Init(float toeStrength, float toeLength, float shoulderStrength, float shoulderLength, float shoulderAngle, float gamma) { }

	[Address(RVA = "0x17CF7FC", Offset = "0x17CF7FC", Length = "0x2BC")]
	[Token(Token = "0x60001D8")]
	private void InitSegments(DirectParams srcParams) { }

	[Address(RVA = "0x17CF3F0", Offset = "0x17CF3F0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60001D0")]
	private void set_inverseWhitePoint(float value) { }

	[Address(RVA = "0x17CF3E0", Offset = "0x17CF3E0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60001CE")]
	private void set_whitePoint(float value) { }

	[Address(RVA = "0x17CF400", Offset = "0x17CF400", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60001D2")]
	private void set_x0(float value) { }

	[Address(RVA = "0x17CF410", Offset = "0x17CF410", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60001D4")]
	private void set_x1(float value) { }

	[Address(RVA = "0x17CFB20", Offset = "0x17CFB20", Length = "0x50")]
	[Token(Token = "0x60001D9")]
	private void SolveAB(out float lnA, out float B, float x0, float y0, float m) { }

}

