namespace UnityEngine.Rendering;

[Token(Token = "0x2000217")]
public class AnimationCurveParameter : VolumeParameter<AnimationCurve>
{

	[Address(RVA = "0x195B508", Offset = "0x195B508", Length = "0x60")]
	[Token(Token = "0x6000E88")]
	public AnimationCurveParameter(AnimationCurve value, bool overrideState = false) { }

	[Address(RVA = "0x195B604", Offset = "0x195B604", Length = "0xE8")]
	[Token(Token = "0x6000E8B")]
	public virtual object Clone() { }

	[Address(RVA = "0x195B6EC", Offset = "0x195B6EC", Length = "0x8C")]
	[Token(Token = "0x6000E8C")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x195B568", Offset = "0x195B568", Length = "0xC")]
	[Token(Token = "0x6000E89")]
	public virtual void Interp(AnimationCurve lhsCurve, AnimationCurve rhsCurve, float t) { }

	[Address(RVA = "0x195B574", Offset = "0x195B574", Length = "0x90")]
	[Token(Token = "0x6000E8A")]
	public virtual void SetValue(VolumeParameter parameter) { }

}

