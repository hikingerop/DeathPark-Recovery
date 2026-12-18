namespace UnityEngine.Analytics;

[ExcludeFromDocs]
[RequiredByNativeCode(GenerateProxy = True)]
[Token(Token = "0x2000009")]
public class VRDeviceUserAnalytic : VRDeviceAnalyticBase
{
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4000008")]
	public int vr_user_presence; //Field offset: 0x2C

	[Address(RVA = "0x1D0FB80", Offset = "0x1D0FB80", Length = "0x4")]
	[Token(Token = "0x600000E")]
	public VRDeviceUserAnalytic() { }

	[Address(RVA = "0x1D0FB30", Offset = "0x1D0FB30", Length = "0x50")]
	[RequiredByNativeCode]
	[Token(Token = "0x600000D")]
	internal static VRDeviceUserAnalytic CreateVRDeviceUserAnalytic() { }

}

