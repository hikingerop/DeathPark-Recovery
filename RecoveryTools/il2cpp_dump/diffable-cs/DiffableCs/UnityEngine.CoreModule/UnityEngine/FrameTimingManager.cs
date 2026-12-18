namespace UnityEngine;

[StaticAccessor("GetUncheckedRealGfxDevice().GetFrameTimingManager()", StaticAccessorType::Dot (0))]
[Token(Token = "0x20000C2")]
public static class FrameTimingManager
{

	[Address(RVA = "0x1A03D7C", Offset = "0x1A03D7C", Length = "0x28")]
	[Token(Token = "0x60003B8")]
	public static void CaptureFrameTimings() { }

	[Address(RVA = "0x1A03DA4", Offset = "0x1A03DA4", Length = "0xD8")]
	[Token(Token = "0x60003B9")]
	public static uint GetLatestTimings(uint numFrames, FrameTiming[] timings) { }

	[Address(RVA = "0x1A03E7C", Offset = "0x1A03E7C", Length = "0x44")]
	[Token(Token = "0x60003BA")]
	private static uint GetLatestTimings_Injected(uint numFrames, ref ManagedSpanWrapper timings) { }

}

