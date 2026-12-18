namespace UnityEngine;

[NativeHeader("Runtime/Camera/ReflectionProbes.h")]
[Token(Token = "0x200009D")]
public sealed class ReflectionProbe : Behaviour
{
	[Token(Token = "0x200009E")]
	internal enum ReflectionProbeEvent
	{
		ReflectionProbeAdded = 0,
		ReflectionProbeRemoved = 1,
	}

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[Token(Token = "0x40001DC")]
	private static Action<ReflectionProbe, ReflectionProbeEvent> reflectionProbeChanged; //Field offset: 0x0
	[Token(Token = "0x40001DD")]
	private static Dictionary<Int32, Action`1<Texture>> registeredDefaultReflectionSetActions; //Field offset: 0x8
	[Token(Token = "0x40001DE")]
	private static List<Action`1<Texture>> registeredDefaultReflectionTextureActions; //Field offset: 0x10

	[StaticAccessor("GetReflectionProbes()")]
	[Token(Token = "0x17000079")]
	public static Vector4 defaultTextureHDRDecodeValues
	{
		[Address(RVA = "0x19F902C", Offset = "0x19F902C", Length = "0x88")]
		[Token(Token = "0x600026C")]
		 get { } //Length: 136
	}

	[Address(RVA = "0x19F9360", Offset = "0x19F9360", Length = "0xDC")]
	[Token(Token = "0x600026F")]
	private static ReflectionProbe() { }

	[Address(RVA = "0x19F90F0", Offset = "0x19F90F0", Length = "0x88")]
	[RequiredByNativeCode]
	[Token(Token = "0x600026D")]
	private static void CallReflectionProbeEvent(ReflectionProbe probe, ReflectionProbeEvent probeEvent) { }

	[Address(RVA = "0x19F9178", Offset = "0x19F9178", Length = "0x1E8")]
	[RequiredByNativeCode]
	[Token(Token = "0x600026E")]
	private static void CallSetDefaultReflection(Texture defaultReflectionCubemap) { }

	[Address(RVA = "0x19F902C", Offset = "0x19F902C", Length = "0x88")]
	[Token(Token = "0x600026C")]
	public static Vector4 get_defaultTextureHDRDecodeValues() { }

	[Address(RVA = "0x19F90B4", Offset = "0x19F90B4", Length = "0x3C")]
	[Token(Token = "0x6000270")]
	private static void get_defaultTextureHDRDecodeValues_Injected(out Vector4 ret) { }

}

