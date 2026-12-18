namespace UnityEngine.Analytics;

[ExcludeFromDocs]
[RequiredByNativeCode(GenerateProxy = True)]
[Token(Token = "0x2000007")]
public class VRDeviceAnalyticAspect : VRDeviceAnalyticBase
{
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4000006")]
	public float vr_aspect_ratio; //Field offset: 0x2C

	[Address(RVA = "0x1D0FAD8", Offset = "0x1D0FAD8", Length = "0x4")]
	[Token(Token = "0x600000A")]
	public VRDeviceAnalyticAspect() { }

	[Address(RVA = "0x1D0FA88", Offset = "0x1D0FA88", Length = "0x50")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000009")]
	internal static VRDeviceAnalyticAspect CreateVRDeviceAnalyticAspect() { }

}

