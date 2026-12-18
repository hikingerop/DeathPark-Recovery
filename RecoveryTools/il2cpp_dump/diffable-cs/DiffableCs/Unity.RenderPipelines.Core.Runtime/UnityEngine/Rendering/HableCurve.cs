namespace UnityEngine.Rendering;

[Token(Token = "0x20001CB")]
public class HableCurve
{
	[Token(Token = "0x20001CD")]
	private struct DirectParams
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40008F0")]
		internal float x0; //Field offset: 0x0
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x40008F1")]
		internal float y0; //Field offset: 0x4
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40008F2")]
		internal float x1; //Field offset: 0x8
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40008F3")]
		internal float y1; //Field offset: 0xC
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40008F4")]
		internal float W; //Field offset: 0x10
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40008F5")]
		internal float overshootX; //Field offset: 0x14
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40008F6")]
		internal float overshootY; //Field offset: 0x18
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40008F7")]
		internal float gamma; //Field offset: 0x1C

	}

	[Token(Token = "0x20001CC")]
	internal class Segment
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40008EA")]
		public float offsetX; //Field offset: 0x10
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40008EB")]
		public float offsetY; //Field offset: 0x14
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40008EC")]
		public float scaleX; //Field offset: 0x18
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40008ED")]
		public float scaleY; //Field offset: 0x1C
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40008EE")]
		public float lnA; //Field offset: 0x20
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x40008EF")]
		public float B; //Field offset: 0x24

		[Address(RVA = "0x19514F4", Offset = "0x19514F4", Length = "0x8")]
		[Token(Token = "0x6000D63")]
		public Segment() { }

		[Address(RVA = "0x19515D4", Offset = "0x19515D4", Length = "0x60")]
		[Token(Token = "0x6000D62")]
		public float Eval(float x) { }

	}

	[Token(Token = "0x20001CE")]
	internal class Uniforms
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40008F8")]
		private HableCurve parent; //Field offset: 0x10

		[Token(Token = "0x170001B6")]
		public Vector4 curve
		{
			[Address(RVA = "0x1951AE4", Offset = "0x1951AE4", Length = "0x20")]
			[Token(Token = "0x6000D65")]
			 get { } //Length: 32
		}

		[Token(Token = "0x170001B9")]
		public Vector4 midSegmentA
		{
			[Address(RVA = "0x1951B80", Offset = "0x1951B80", Length = "0x40")]
			[Token(Token = "0x6000D68")]
			 get { } //Length: 64
		}

		[Token(Token = "0x170001BA")]
		public Vector4 midSegmentB
		{
			[Address(RVA = "0x1951BC0", Offset = "0x1951BC0", Length = "0x44")]
			[Token(Token = "0x6000D69")]
			 get { } //Length: 68
		}

		[Token(Token = "0x170001BB")]
		public Vector4 shoSegmentA
		{
			[Address(RVA = "0x1951C04", Offset = "0x1951C04", Length = "0x40")]
			[Token(Token = "0x6000D6A")]
			 get { } //Length: 64
		}

		[Token(Token = "0x170001BC")]
		public Vector4 shoSegmentB
		{
			[Address(RVA = "0x1951C44", Offset = "0x1951C44", Length = "0x44")]
			[Token(Token = "0x6000D6B")]
			 get { } //Length: 68
		}

		[Token(Token = "0x170001B7")]
		public Vector4 toeSegmentA
		{
			[Address(RVA = "0x1951B04", Offset = "0x1951B04", Length = "0x3C")]
			[Token(Token = "0x6000D66")]
			 get { } //Length: 60
		}

		[Token(Token = "0x170001B8")]
		public Vector4 toeSegmentB
		{
			[Address(RVA = "0x1951B40", Offset = "0x1951B40", Length = "0x40")]
			[Token(Token = "0x6000D67")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x19514FC", Offset = "0x19514FC", Length = "0x28")]
		[Token(Token = "0x6000D64")]
		internal Uniforms(HableCurve parent) { }

		[Address(RVA = "0x1951AE4", Offset = "0x1951AE4", Length = "0x20")]
		[Token(Token = "0x6000D65")]
		public Vector4 get_curve() { }

		[Address(RVA = "0x1951B80", Offset = "0x1951B80", Length = "0x40")]
		[Token(Token = "0x6000D68")]
		public Vector4 get_midSegmentA() { }

		[Address(RVA = "0x1951BC0", Offset = "0x1951BC0", Length = "0x44")]
		[Token(Token = "0x6000D69")]
		public Vector4 get_midSegmentB() { }

		[Address(RVA = "0x1951C04", Offset = "0x1951C04", Length = "0x40")]
		[Token(Token = "0x6000D6A")]
		public Vector4 get_shoSegmentA() { }

		[Address(RVA = "0x1951C44", Offset = "0x1951C44", Length = "0x44")]
		[Token(Token = "0x6000D6B")]
		public Vector4 get_shoSegmentB() { }

		[Address(RVA = "0x1951B04", Offset = "0x1951B04", Length = "0x3C")]
		[Token(Token = "0x6000D66")]
		public Vector4 get_toeSegmentA() { }

		[Address(RVA = "0x1951B40", Offset = "0x1951B40", Length = "0x40")]
		[Token(Token = "0x6000D67")]
		public Vector4 get_toeSegmentB() { }

	}

	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40008E4")]
	private float <whitePoint>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x40008E5")]
	private float <inverseWhitePoint>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40008E6")]
	private float <x0>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x40008E7")]
	private float <x1>k__BackingField; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40008E8")]
	public readonly Segment[] segments; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40008E9")]
	public readonly Uniforms uniforms; //Field offset: 0x28

	[Token(Token = "0x170001B3")]
	public private float inverseWhitePoint
	{
		[Address(RVA = "0x19513A8", Offset = "0x19513A8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000D55")]
		 get { } //Length: 8
		[Address(RVA = "0x19513B0", Offset = "0x19513B0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000D56")]
		private set { } //Length: 8
	}

	[Token(Token = "0x170001B2")]
	public private float whitePoint
	{
		[Address(RVA = "0x1951398", Offset = "0x1951398", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000D53")]
		 get { } //Length: 8
		[Address(RVA = "0x19513A0", Offset = "0x19513A0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000D54")]
		private set { } //Length: 8
	}

	[Token(Token = "0x170001B4")]
	public private float x0
	{
		[Address(RVA = "0x19513B8", Offset = "0x19513B8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000D57")]
		 get { } //Length: 8
		[Address(RVA = "0x19513C0", Offset = "0x19513C0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000D58")]
		private set { } //Length: 8
	}

	[Token(Token = "0x170001B5")]
	public private float x1
	{
		[Address(RVA = "0x19513C8", Offset = "0x19513C8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000D59")]
		 get { } //Length: 8
		[Address(RVA = "0x19513D0", Offset = "0x19513D0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000D5A")]
		private set { } //Length: 8
	}

	[Address(RVA = "0x19513D8", Offset = "0x19513D8", Length = "0x11C")]
	[Token(Token = "0x6000D5B")]
	public HableCurve() { }

	[Address(RVA = "0x1951A2C", Offset = "0x1951A2C", Length = "0x2C")]
	[Token(Token = "0x6000D60")]
	private void AsSlopeIntercept(out float m, out float b, float x0, float x1, float y0, float y1) { }

	[Address(RVA = "0x1951524", Offset = "0x1951524", Length = "0xB0")]
	[Token(Token = "0x6000D5C")]
	public float Eval(float x) { }

	[Address(RVA = "0x1951A58", Offset = "0x1951A58", Length = "0x3C")]
	[Token(Token = "0x6000D61")]
	private float EvalDerivativeLinearGamma(float m, float b, float g, float x) { }

	[Address(RVA = "0x19513A8", Offset = "0x19513A8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000D55")]
	public float get_inverseWhitePoint() { }

	[Address(RVA = "0x1951398", Offset = "0x1951398", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000D53")]
	public float get_whitePoint() { }

	[Address(RVA = "0x19513B8", Offset = "0x19513B8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000D57")]
	public float get_x0() { }

	[Address(RVA = "0x19513C8", Offset = "0x19513C8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000D59")]
	public float get_x1() { }

	[Address(RVA = "0x1951634", Offset = "0x1951634", Length = "0x13C")]
	[Token(Token = "0x6000D5D")]
	public void Init(float toeStrength, float toeLength, float shoulderStrength, float shoulderLength, float shoulderAngle, float gamma) { }

	[Address(RVA = "0x1951770", Offset = "0x1951770", Length = "0x2BC")]
	[Token(Token = "0x6000D5E")]
	private void InitSegments(DirectParams srcParams) { }

	[Address(RVA = "0x19513B0", Offset = "0x19513B0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000D56")]
	private void set_inverseWhitePoint(float value) { }

	[Address(RVA = "0x19513A0", Offset = "0x19513A0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000D54")]
	private void set_whitePoint(float value) { }

	[Address(RVA = "0x19513C0", Offset = "0x19513C0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000D58")]
	private void set_x0(float value) { }

	[Address(RVA = "0x19513D0", Offset = "0x19513D0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000D5A")]
	private void set_x1(float value) { }

	[Address(RVA = "0x1951A94", Offset = "0x1951A94", Length = "0x50")]
	[Token(Token = "0x6000D5F")]
	private void SolveAB(out float lnA, out float B, float x0, float y0, float m) { }

}

