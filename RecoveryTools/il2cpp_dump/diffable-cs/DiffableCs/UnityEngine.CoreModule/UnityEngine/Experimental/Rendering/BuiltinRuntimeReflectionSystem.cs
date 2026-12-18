namespace UnityEngine.Experimental.Rendering;

[NativeHeader("Runtime/Camera/ReflectionProbes.h")]
[Token(Token = "0x2000382")]
internal class BuiltinRuntimeReflectionSystem : IScriptableRuntimeReflectionSystem, IDisposable
{

	[Address(RVA = "0x1A6FAA0", Offset = "0x1A6FAA0", Length = "0x8")]
	[Token(Token = "0x60012E6")]
	public BuiltinRuntimeReflectionSystem() { }

	[Address(RVA = "0x1A6FA1C", Offset = "0x1A6FA1C", Length = "0x28")]
	[StaticAccessor("GetReflectionProbes()", Type = StaticAccessorType::Dot (0))]
	[Token(Token = "0x60012E4")]
	private static bool BuiltinUpdate() { }

	[Address(RVA = "0x1A6FA44", Offset = "0x1A6FA44", Length = "0x4")]
	[Token(Token = "0x60012E2")]
	public override void Dispose() { }

	[Address(RVA = "0x1A6FA48", Offset = "0x1A6FA48", Length = "0x4")]
	[Token(Token = "0x60012E3")]
	private void Dispose(bool disposing) { }

	[Address(RVA = "0x1A6FA4C", Offset = "0x1A6FA4C", Length = "0x54")]
	[RequiredByNativeCode]
	[Token(Token = "0x60012E5")]
	private static BuiltinRuntimeReflectionSystem Internal_BuiltinRuntimeReflectionSystem_New() { }

	[Address(RVA = "0x1A6F9F4", Offset = "0x1A6F9F4", Length = "0x28")]
	[Token(Token = "0x60012E1")]
	public override bool TickRealtimeProbes() { }

}

