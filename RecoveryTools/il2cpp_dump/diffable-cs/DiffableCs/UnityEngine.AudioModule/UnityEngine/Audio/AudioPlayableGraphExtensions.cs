namespace UnityEngine.Audio;

[NativeHeader("Runtime/Director/Core/HPlayableOutput.h")]
[NativeHeader("Modules/Audio/Public/ScriptBindings/AudioPlayableGraphExtensions.bindings.h")]
[StaticAccessor("AudioPlayableGraphExtensionsBindings", StaticAccessorType::DoubleColon (2))]
[Token(Token = "0x2000018")]
internal static class AudioPlayableGraphExtensions
{

	[Address(RVA = "0x19EC658", Offset = "0x19EC658", Length = "0x18C")]
	[NativeThrows]
	[Token(Token = "0x600007D")]
	internal static bool InternalCreateAudioOutput(ref PlayableGraph graph, string name, out PlayableOutputHandle handle) { }

	[Address(RVA = "0x19EC7E4", Offset = "0x19EC7E4", Length = "0x54")]
	[Token(Token = "0x600007E")]
	private static bool InternalCreateAudioOutput_Injected(ref PlayableGraph graph, ref ManagedSpanWrapper name, out PlayableOutputHandle handle) { }

}

