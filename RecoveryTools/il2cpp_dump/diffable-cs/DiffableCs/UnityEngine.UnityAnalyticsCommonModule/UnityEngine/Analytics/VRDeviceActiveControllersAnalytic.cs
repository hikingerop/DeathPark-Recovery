namespace UnityEngine.Analytics;

[ExcludeFromDocs]
[RequiredByNativeCode(GenerateProxy = True)]
[Token(Token = "0x200000A")]
public class VRDeviceActiveControllersAnalytic : VRDeviceAnalyticBase
{
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000009")]
	public String[] vr_active_controllers; //Field offset: 0x30

	[Address(RVA = "0x1D0FBD4", Offset = "0x1D0FBD4", Length = "0x4")]
	[Token(Token = "0x6000010")]
	public VRDeviceActiveControllersAnalytic() { }

	[Address(RVA = "0x1D0FB84", Offset = "0x1D0FB84", Length = "0x50")]
	[RequiredByNativeCode]
	[Token(Token = "0x600000F")]
	internal static VRDeviceActiveControllersAnalytic CreateVRDeviceActiveControllersAnalytic() { }

}

