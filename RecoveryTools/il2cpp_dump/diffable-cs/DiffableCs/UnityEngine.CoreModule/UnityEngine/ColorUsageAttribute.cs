namespace UnityEngine;

[AttributeUsage(384, Inherited = True, AllowMultiple = False)]
[Token(Token = "0x2000141")]
public sealed class ColorUsageAttribute : PropertyAttribute
{
	[FieldOffset(Offset = "0x11")]
	[Token(Token = "0x4000570")]
	public readonly bool showAlpha; //Field offset: 0x11
	[FieldOffset(Offset = "0x12")]
	[Token(Token = "0x4000571")]
	public readonly bool hdr; //Field offset: 0x12
	[FieldOffset(Offset = "0x14")]
	[Obsolete("This field is no longer used for anything.")]
	[Token(Token = "0x4000572")]
	public readonly float minBrightness; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Obsolete("This field is no longer used for anything.")]
	[Token(Token = "0x4000573")]
	public readonly float maxBrightness; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Obsolete("This field is no longer used for anything.")]
	[Token(Token = "0x4000574")]
	public readonly float minExposureValue; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Obsolete("This field is no longer used for anything.")]
	[Token(Token = "0x4000575")]
	public readonly float maxExposureValue; //Field offset: 0x20

	[Address(RVA = "0x1A2A428", Offset = "0x1A2A428", Length = "0x40")]
	[Token(Token = "0x6000957")]
	public ColorUsageAttribute(bool showAlpha) { }

	[Address(RVA = "0x1A2A468", Offset = "0x1A2A468", Length = "0x48")]
	[Token(Token = "0x6000958")]
	public ColorUsageAttribute(bool showAlpha, bool hdr) { }

}

