namespace UnityEngine.Audio;

[NativeHeader("Runtime/Director/Core/HPlayable.h")]
[NativeHeader("Modules/Audio/Public/Director/AudioMixerPlayable.h")]
[NativeHeader("Modules/Audio/Public/ScriptBindings/AudioMixerPlayable.bindings.h")]
[RequiredByNativeCode]
[StaticAccessor("AudioMixerPlayableBindings", StaticAccessorType::DoubleColon (2))]
[Token(Token = "0x2000015")]
public struct AudioMixerPlayable : IPlayable, IEquatable<AudioMixerPlayable>
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400001C")]
	private PlayableHandle m_Handle; //Field offset: 0x0

	[Address(RVA = "0x19EC26C", Offset = "0x19EC26C", Length = "0xF0")]
	[Token(Token = "0x6000076")]
	internal AudioMixerPlayable(PlayableHandle handle) { }

	[Address(RVA = "0x19EC14C", Offset = "0x19EC14C", Length = "0x38")]
	[Token(Token = "0x6000074")]
	public static AudioMixerPlayable Create(PlayableGraph graph, int inputCount = 0, bool normalizeInputVolumes = false) { }

	[Address(RVA = "0x19EC35C", Offset = "0x19EC35C", Length = "0x54")]
	[NativeThrows]
	[Token(Token = "0x600007A")]
	private static bool CreateAudioMixerPlayableInternal(ref PlayableGraph graph, bool normalizeInputVolumes, ref PlayableHandle handle) { }

	[Address(RVA = "0x19EC184", Offset = "0x19EC184", Length = "0xE8")]
	[Token(Token = "0x6000075")]
	private static PlayableHandle CreateHandle(PlayableGraph graph, int inputCount, bool normalizeInputVolumes) { }

	[Address(RVA = "0x19EC3EC", Offset = "0x19EC3EC", Length = "0x78")]
	[Token(Token = "0x6000079")]
	public override bool Equals(AudioMixerPlayable other) { }

	[Address(RVA = "0x19EC3B0", Offset = "0x19EC3B0", Length = "0xC")]
	[Token(Token = "0x6000077")]
	public override PlayableHandle GetHandle() { }

	[Address(RVA = "0x19EC3BC", Offset = "0x19EC3BC", Length = "0x30")]
	[Token(Token = "0x6000078")]
	public static Playable op_Implicit(AudioMixerPlayable playable) { }

}

