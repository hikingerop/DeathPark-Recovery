namespace UnityEngine.Analytics;

[ExcludeFromDocs]
[RequiredByNativeCode(GenerateProxy = True)]
[Token(Token = "0x2000008")]
public class VRDeviceMirrorAnalytic : VRDeviceAnalyticBase
{
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4000007")]
	public bool vr_device_mirror_mode; //Field offset: 0x2C

	[Address(RVA = "0x1D0FB2C", Offset = "0x1D0FB2C", Length = "0x4")]
	[Token(Token = "0x600000C")]
	public VRDeviceMirrorAnalytic() { }

	[Address(RVA = "0x1D0FADC", Offset = "0x1D0FADC", Length = "0x50")]
	[RequiredByNativeCode]
	[Token(Token = "0x600000B")]
	internal static VRDeviceMirrorAnalytic CreateVRDeviceMirrorAnalytic() { }

}

