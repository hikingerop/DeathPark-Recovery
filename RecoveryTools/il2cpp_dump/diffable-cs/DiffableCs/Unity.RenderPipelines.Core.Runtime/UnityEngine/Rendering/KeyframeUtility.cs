namespace UnityEngine.Rendering;

[Token(Token = "0x20001E2")]
public class KeyframeUtility
{

	[Address(RVA = "0x195691C", Offset = "0x195691C", Length = "0x8")]
	[Token(Token = "0x6000DDB")]
	public KeyframeUtility() { }

	[Address(RVA = "0x1956028", Offset = "0x1956028", Length = "0x18C")]
	[Token(Token = "0x6000DD8")]
	private static void EvalCurveSegmentAndDeriv(out float dstValue, out float dstDeriv, Keyframe lhsKey, Keyframe rhsKey, float desiredTime) { }

	[Address(RVA = "0x19561B4", Offset = "0x19561B4", Length = "0xC4")]
	[Token(Token = "0x6000DD9")]
	private static Keyframe EvalKeyAtTime(NativeArray<Keyframe> keys, int lhsIndex, int rhsIndex, float startTime, float endTime, float currTime) { }

	[Address(RVA = "0x1955EAC", Offset = "0x1955EAC", Length = "0x17C")]
	[Token(Token = "0x6000DD7")]
	private static Keyframe FetchKeyFromIndexClampEdge(NativeArray<Keyframe> keys, int index, float segmentStartTime, float segmentEndTime) { }

	[Address(RVA = "0x1955D98", Offset = "0x1955D98", Length = "0x114")]
	[Token(Token = "0x6000DD6")]
	private static Keyframe GetKeyframeAndClampEdge(NativeArray<Keyframe> keys, int index) { }

	[Address(RVA = "0x1956278", Offset = "0x1956278", Length = "0x6A4")]
	[Token(Token = "0x6000DDA")]
	public static void InterpAnimationCurve(ref AnimationCurve lhsAndResultCurve, AnimationCurve rhsCurve, float t) { }

	[Address(RVA = "0x1955BD8", Offset = "0x1955BD8", Length = "0x1C0")]
	[Token(Token = "0x6000DD5")]
	private static Keyframe LerpSingleKeyframe(Keyframe lhs, Keyframe rhs, float t) { }

	[Address(RVA = "0x1955BC4", Offset = "0x1955BC4", Length = "0x14")]
	[Token(Token = "0x6000DD4")]
	public static void ResetAnimationCurve(AnimationCurve curve) { }

}

