namespace UnityEngine.UIElements.UIR;

[NativeHeader("Modules/UIElements/Core/Native/Renderer/UIRendererJobProcessor.h")]
[Token(Token = "0x2000510")]
internal static class JobProcessor
{

	[Address(RVA = "0x1BC3A4C", Offset = "0x1BC3A4C", Length = "0x5C")]
	[Token(Token = "0x6002467")]
	internal static JobHandle ScheduleConvertMeshJobs(IntPtr buffer, int jobCount) { }

	[Address(RVA = "0x1BC3AA8", Offset = "0x1BC3AA8", Length = "0x54")]
	[Token(Token = "0x600246A")]
	private static void ScheduleConvertMeshJobs_Injected(IntPtr buffer, int jobCount, out JobHandle ret) { }

	[Address(RVA = "0x1BC3AFC", Offset = "0x1BC3AFC", Length = "0x5C")]
	[Token(Token = "0x6002468")]
	internal static JobHandle ScheduleCopyMeshJobs(IntPtr buffer, int jobCount) { }

	[Address(RVA = "0x1BC3B58", Offset = "0x1BC3B58", Length = "0x54")]
	[Token(Token = "0x600246B")]
	private static void ScheduleCopyMeshJobs_Injected(IntPtr buffer, int jobCount, out JobHandle ret) { }

	[Address(RVA = "0x1BC399C", Offset = "0x1BC399C", Length = "0x5C")]
	[Token(Token = "0x6002466")]
	internal static JobHandle ScheduleNudgeJobs(IntPtr buffer, int jobCount) { }

	[Address(RVA = "0x1BC39F8", Offset = "0x1BC39F8", Length = "0x54")]
	[Token(Token = "0x6002469")]
	private static void ScheduleNudgeJobs_Injected(IntPtr buffer, int jobCount, out JobHandle ret) { }

}

