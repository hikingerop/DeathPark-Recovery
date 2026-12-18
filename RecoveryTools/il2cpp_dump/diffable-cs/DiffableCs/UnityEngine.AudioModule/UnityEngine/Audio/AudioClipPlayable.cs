namespace UnityEngine.Audio;

[NativeHeader("Runtime/Director/Core/HPlayable.h")]
[NativeHeader("Modules/Audio/Public/ScriptBindings/AudioClipPlayable.bindings.h")]
[NativeHeader("Modules/Audio/Public/Director/AudioClipPlayable.h")]
[RequiredByNativeCode]
[StaticAccessor("AudioClipPlayableBindings", StaticAccessorType::DoubleColon (2))]
[Token(Token = "0x2000012")]
public struct AudioClipPlayable : IPlayable, IEquatable<AudioClipPlayable>
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400001B")]
	private PlayableHandle m_Handle; //Field offset: 0x0

	[Address(RVA = "0x19EB5CC", Offset = "0x19EB5CC", Length = "0xF0")]
	[Token(Token = "0x6000060")]
	internal AudioClipPlayable(PlayableHandle handle) { }

	[Address(RVA = "0x19EB418", Offset = "0x19EB418", Length = "0x104")]
	[Token(Token = "0x600005E")]
	public static AudioClipPlayable Create(PlayableGraph graph, AudioClip clip, bool looping) { }

	[Address(RVA = "0x19EB51C", Offset = "0x19EB51C", Length = "0xB0")]
	[Token(Token = "0x600005F")]
	private static PlayableHandle CreateHandle(PlayableGraph graph, AudioClip clip, bool looping) { }

	[Address(RVA = "0x19EB820", Offset = "0x19EB820", Length = "0x78")]
	[Token(Token = "0x6000064")]
	public override bool Equals(AudioClipPlayable other) { }

	[Address(RVA = "0x19EB760", Offset = "0x19EB760", Length = "0xC")]
	[Token(Token = "0x6000061")]
	public override PlayableHandle GetHandle() { }

	[Address(RVA = "0x19EB6BC", Offset = "0x19EB6BC", Length = "0xA4")]
	[NativeThrows]
	[Token(Token = "0x600006E")]
	private static bool InternalCreateAudioClipPlayable(ref PlayableGraph graph, AudioClip clip, bool looping, ref PlayableHandle handle) { }

	[Address(RVA = "0x19EBE30", Offset = "0x19EBE30", Length = "0x5C")]
	[Token(Token = "0x600006F")]
	private static bool InternalCreateAudioClipPlayable_Injected(ref PlayableGraph graph, IntPtr clip, bool looping, ref PlayableHandle handle) { }

	[Address(RVA = "0x19EB79C", Offset = "0x19EB79C", Length = "0x84")]
	[Token(Token = "0x6000063")]
	public static AudioClipPlayable op_Explicit(Playable playable) { }

	[Address(RVA = "0x19EB76C", Offset = "0x19EB76C", Length = "0x30")]
	[Token(Token = "0x6000062")]
	public static Playable op_Implicit(AudioClipPlayable playable) { }

	[Address(RVA = "0x19EBBEC", Offset = "0x19EBBEC", Length = "0x1AC")]
	[Token(Token = "0x6000068")]
	public void Seek(double startTime, double startDelay, double duration) { }

	[Address(RVA = "0x19EBDE4", Offset = "0x19EBDE4", Length = "0x4C")]
	[NativeThrows]
	[Token(Token = "0x600006D")]
	private static void SetPauseDelayInternal(ref PlayableHandle hdl, double delay) { }

	[Address(RVA = "0x19EBAD0", Offset = "0x19EBAD0", Length = "0xD0")]
	[Token(Token = "0x6000067")]
	internal void SetSpatialBlend(float value) { }

	[Address(RVA = "0x19EBBA0", Offset = "0x19EBBA0", Length = "0x4C")]
	[NativeThrows]
	[Token(Token = "0x600006B")]
	private static void SetSpatialBlendInternal(ref PlayableHandle hdl, float spatialBlend) { }

	[Address(RVA = "0x19EBD98", Offset = "0x19EBD98", Length = "0x4C")]
	[NativeThrows]
	[Token(Token = "0x600006C")]
	private static void SetStartDelayInternal(ref PlayableHandle hdl, double delay) { }

	[Address(RVA = "0x19EB9B4", Offset = "0x19EB9B4", Length = "0xD0")]
	[Token(Token = "0x6000066")]
	internal void SetStereoPan(float value) { }

	[Address(RVA = "0x19EBA84", Offset = "0x19EBA84", Length = "0x4C")]
	[NativeThrows]
	[Token(Token = "0x600006A")]
	private static void SetStereoPanInternal(ref PlayableHandle hdl, float stereoPan) { }

	[Address(RVA = "0x19EB898", Offset = "0x19EB898", Length = "0xD0")]
	[Token(Token = "0x6000065")]
	internal void SetVolume(float value) { }

	[Address(RVA = "0x19EB968", Offset = "0x19EB968", Length = "0x4C")]
	[NativeThrows]
	[Token(Token = "0x6000069")]
	private static void SetVolumeInternal(ref PlayableHandle hdl, float volume) { }

}

