namespace UnityEngine;

[NativeHeader("Modules/ScreenCapture/Public/CaptureScreenshot.h")]
[Token(Token = "0x2000002")]
public static class ScreenCapture
{
	[Token(Token = "0x2000003")]
	internal enum StereoScreenCaptureMode
	{
		LeftEye = 1,
		RightEye = 2,
		BothEyes = 3,
		MotionVectors = 4,
	}


	[Address(RVA = "0x1AC3854", Offset = "0x1AC3854", Length = "0xC")]
	[Token(Token = "0x6000001")]
	public static void CaptureScreenshot(string filename) { }

	[Address(RVA = "0x1AC3860", Offset = "0x1AC3860", Length = "0x180")]
	[Token(Token = "0x6000002")]
	private static void CaptureScreenshot(string filename, int superSize, StereoScreenCaptureMode CaptureMode) { }

	[Address(RVA = "0x1AC39E0", Offset = "0x1AC39E0", Length = "0x54")]
	[Token(Token = "0x6000003")]
	private static void CaptureScreenshot_Injected(ref ManagedSpanWrapper filename, int superSize, StereoScreenCaptureMode CaptureMode) { }

}

