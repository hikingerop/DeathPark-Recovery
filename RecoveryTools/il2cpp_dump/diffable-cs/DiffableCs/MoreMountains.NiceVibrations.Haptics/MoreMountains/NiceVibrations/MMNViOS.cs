namespace MoreMountains.NiceVibrations;

[Token(Token = "0x2000013")]
public static class MMNViOS
{
	[Token(Token = "0x400003F")]
	private static bool iOSHapticsInitialized; //Field offset: 0x0

	[Address(RVA = "0x1125294", Offset = "0x1125294", Length = "0x84")]
	[Token(Token = "0x6000033")]
	public static float ComputeiOSVersion() { }

	[Address(RVA = "0x1125284", Offset = "0x1125284", Length = "0x8")]
	[Token(Token = "0x6000034")]
	public static bool iOSHapticsSupported() { }

	[Address(RVA = "0x1125220", Offset = "0x1125220", Length = "0x2C")]
	[Token(Token = "0x600002F")]
	public static void iOSInitializeHaptics() { }

	[Address(RVA = "0x1125254", Offset = "0x1125254", Length = "0x4")]
	[Token(Token = "0x6000030")]
	public static void iOSReleaseHaptics() { }

	[Address(RVA = "0x112528C", Offset = "0x112528C", Length = "0x8")]
	[Token(Token = "0x6000032")]
	public static string iOSSDKVersion() { }

	[Address(RVA = "0x1125258", Offset = "0x1125258", Length = "0x2C")]
	[Token(Token = "0x6000031")]
	public static void iOSTriggerHaptics(HapticTypes type, bool defaultToRegularVibrate = false) { }

	[Address(RVA = "0x1125208", Offset = "0x1125208", Length = "0x4")]
	[Token(Token = "0x6000029")]
	private static void MMNViOS_FailureHaptic() { }

	[Address(RVA = "0x1125214", Offset = "0x1125214", Length = "0x4")]
	[Token(Token = "0x600002C")]
	private static void MMNViOS_HeavyImpactHaptic() { }

	[Address(RVA = "0x11251F4", Offset = "0x11251F4", Length = "0x4")]
	[Token(Token = "0x6000024")]
	private static void MMNViOS_InstantiateFeedbackGenerators() { }

	[Address(RVA = "0x112520C", Offset = "0x112520C", Length = "0x4")]
	[Token(Token = "0x600002A")]
	private static void MMNViOS_LightImpactHaptic() { }

	[Address(RVA = "0x1125210", Offset = "0x1125210", Length = "0x4")]
	[Token(Token = "0x600002B")]
	private static void MMNViOS_MediumImpactHaptic() { }

	[Address(RVA = "0x11251F8", Offset = "0x11251F8", Length = "0x4")]
	[Token(Token = "0x6000025")]
	private static void MMNViOS_ReleaseFeedbackGenerators() { }

	[Address(RVA = "0x1125218", Offset = "0x1125218", Length = "0x4")]
	[Token(Token = "0x600002D")]
	private static void MMNViOS_RigidImpactHaptic() { }

	[Address(RVA = "0x11251FC", Offset = "0x11251FC", Length = "0x4")]
	[Token(Token = "0x6000026")]
	private static void MMNViOS_SelectionHaptic() { }

	[Address(RVA = "0x112521C", Offset = "0x112521C", Length = "0x4")]
	[Token(Token = "0x600002E")]
	private static void MMNViOS_SoftImpactHaptic() { }

	[Address(RVA = "0x1125200", Offset = "0x1125200", Length = "0x4")]
	[Token(Token = "0x6000027")]
	private static void MMNViOS_SuccessHaptic() { }

	[Address(RVA = "0x1125204", Offset = "0x1125204", Length = "0x4")]
	[Token(Token = "0x6000028")]
	private static void MMNViOS_WarningHaptic() { }

}

