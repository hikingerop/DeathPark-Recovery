namespace UnityEngine.Profiling;

[NativeHeader("Runtime/Profiler/ScriptBindings/Sampler.bindings.h")]
[NativeHeader("Runtime/Profiler/Marker.h")]
[Token(Token = "0x20001C3")]
[UsedByNativeCode]
public sealed class CustomSampler : Sampler
{
	[Token(Token = "0x20001C4")]
	public static class BindingsMarshaller
	{

		[Address(RVA = "0x1A421F8", Offset = "0x1A421F8", Length = "0x14")]
		[Token(Token = "0x6000CA5")]
		public static IntPtr ConvertToNative(CustomSampler customSampler) { }

	}

	[Token(Token = "0x4000675")]
	internal static CustomSampler s_InvalidCustomSampler; //Field offset: 0x0

	[Address(RVA = "0x1A421A0", Offset = "0x1A421A0", Length = "0x58")]
	[Token(Token = "0x6000CA4")]
	private static CustomSampler() { }

	[Address(RVA = "0x1A42030", Offset = "0x1A42030", Length = "0x58")]
	[Token(Token = "0x6000CA1")]
	internal CustomSampler() { }

	[Address(RVA = "0x1A42088", Offset = "0x1A42088", Length = "0x6C")]
	[Token(Token = "0x6000CA2")]
	private CustomSampler(IntPtr ptr) { }

	[Address(RVA = "0x1A420F4", Offset = "0x1A420F4", Length = "0xAC")]
	[Token(Token = "0x6000CA3")]
	public static CustomSampler Create(string name, bool collectGpuData = false) { }

}

