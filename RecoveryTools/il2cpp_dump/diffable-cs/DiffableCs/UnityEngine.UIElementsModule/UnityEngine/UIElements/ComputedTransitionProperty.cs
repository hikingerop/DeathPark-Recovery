namespace UnityEngine.UIElements;

[Token(Token = "0x20002CD")]
internal struct ComputedTransitionProperty
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000B3C")]
	public StylePropertyId id; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x4000B3D")]
	public int durationMs; //Field offset: 0x4
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000B3E")]
	public int delayMs; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000B3F")]
	public Func<Single, Single> easingCurve; //Field offset: 0x10

}

