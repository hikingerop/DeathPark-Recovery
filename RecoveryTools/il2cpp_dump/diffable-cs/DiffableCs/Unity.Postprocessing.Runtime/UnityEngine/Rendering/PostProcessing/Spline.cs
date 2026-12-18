namespace UnityEngine.Rendering.PostProcessing;

[Token(Token = "0x200008A")]
public sealed class Spline
{
	[Token(Token = "0x40002F1")]
	public const int k_Precision = 128; //Field offset: 0x0
	[Token(Token = "0x40002F2")]
	public const float k_Step = 0.0078125; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40002F3")]
	public AnimationCurve curve; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	[Token(Token = "0x40002F4")]
	private bool m_Loop; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[SerializeField]
	[Token(Token = "0x40002F5")]
	private float m_ZeroValue; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	[Token(Token = "0x40002F6")]
	private float m_Range; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40002F7")]
	private AnimationCurve m_InternalLoopingCurve; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40002F8")]
	private int frameCount; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40002F9")]
	public Single[] cachedData; //Field offset: 0x38

	[Address(RVA = "0x17D4024", Offset = "0x17D4024", Length = "0xEC")]
	[Token(Token = "0x600024D")]
	public Spline(AnimationCurve curve, float zeroValue, bool loop, Vector2 bounds) { }

	[Address(RVA = "0x17D4110", Offset = "0x17D4110", Length = "0x210")]
	[Token(Token = "0x600024E")]
	public void Cache(int frame) { }

	[Address(RVA = "0x17D4320", Offset = "0x17D4320", Length = "0x44")]
	[Token(Token = "0x600024F")]
	public float Evaluate(float t, int length) { }

	[Address(RVA = "0x17D4364", Offset = "0x17D4364", Length = "0x3C")]
	[Token(Token = "0x6000250")]
	public float Evaluate(float t) { }

	[Address(RVA = "0x17D43A0", Offset = "0x17D43A0", Length = "0x28")]
	[Token(Token = "0x6000251")]
	public virtual int GetHashCode() { }

}

