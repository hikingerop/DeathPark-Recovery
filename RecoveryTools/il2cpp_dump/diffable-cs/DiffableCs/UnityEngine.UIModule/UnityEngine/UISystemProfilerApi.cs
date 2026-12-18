namespace UnityEngine;

[IgnoredByDeepProfiler]
[NativeHeader("Modules/UI/Canvas.h")]
[StaticAccessor("UI::SystemProfilerApi", StaticAccessorType::DoubleColon (2))]
[Token(Token = "0x200000A")]
public static class UISystemProfilerApi
{
	[Token(Token = "0x200000B")]
	internal enum SampleType
	{
		Layout = 0,
		Render = 1,
	}


	[Address(RVA = "0x1CD9618", Offset = "0x1CD9618", Length = "0x19C")]
	[Token(Token = "0x6000091")]
	public static void AddMarker(string name, object obj) { }

	[Address(RVA = "0x1CD97B4", Offset = "0x1CD97B4", Length = "0x44")]
	[Token(Token = "0x6000092")]
	private static void AddMarker_Injected(ref ManagedSpanWrapper name, IntPtr obj) { }

	[Address(RVA = "0x1CD95A0", Offset = "0x1CD95A0", Length = "0x3C")]
	[Token(Token = "0x600008F")]
	public static void BeginSample(SampleType type) { }

	[Address(RVA = "0x1CD95DC", Offset = "0x1CD95DC", Length = "0x3C")]
	[Token(Token = "0x6000090")]
	public static void EndSample(SampleType type) { }

}

