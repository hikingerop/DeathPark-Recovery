namespace UnityEngine.Profiling;

[NativeHeader("Runtime/Profiler/ScriptBindings/Sampler.bindings.h")]
[Token(Token = "0x20001C2")]
[UsedByNativeCode]
public class Sampler
{
	[Token(Token = "0x4000674")]
	internal static Sampler s_InvalidSampler; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000673")]
	internal IntPtr m_Ptr; //Field offset: 0x10

	[Token(Token = "0x1700022F")]
	public bool isValid
	{
		[Address(RVA = "0x1A41F40", Offset = "0x1A41F40", Length = "0x10")]
		[Token(Token = "0x6000C9E")]
		 get { } //Length: 16
	}

	[Address(RVA = "0x1A41FD4", Offset = "0x1A41FD4", Length = "0x5C")]
	[Token(Token = "0x6000CA0")]
	private static Sampler() { }

	[Address(RVA = "0x1A41F10", Offset = "0x1A41F10", Length = "0x8")]
	[Token(Token = "0x6000C9C")]
	internal Sampler() { }

	[Address(RVA = "0x1A41F18", Offset = "0x1A41F18", Length = "0x28")]
	[Token(Token = "0x6000C9D")]
	internal Sampler(IntPtr ptr) { }

	[Address(RVA = "0x1A41F40", Offset = "0x1A41F40", Length = "0x10")]
	[Token(Token = "0x6000C9E")]
	public bool get_isValid() { }

	[Address(RVA = "0x1A41F50", Offset = "0x1A41F50", Length = "0x84")]
	[Token(Token = "0x6000C9F")]
	public Recorder GetRecorder() { }

}

