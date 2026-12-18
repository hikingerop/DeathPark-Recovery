namespace UnityEngine;

[RequireComponent(typeof(Transform))]
[StaticAccessor("AudioSourceBindings", StaticAccessorType::DoubleColon (2))]
[Token(Token = "0x200000D")]
public sealed class AudioSource : AudioBehaviour
{

	[Token(Token = "0x1700000A")]
	public AudioClip clip
	{
		[Address(RVA = "0x19EA778", Offset = "0x19EA778", Length = "0x5C")]
		[Token(Token = "0x6000030")]
		 get { } //Length: 92
		[Address(RVA = "0x19EA868", Offset = "0x19EA868", Length = "0x4")]
		[Token(Token = "0x6000031")]
		 set { } //Length: 4
	}

	[Token(Token = "0x17000010")]
	public bool ignoreListenerPause
	{
		[Address(RVA = "0x19EAEA0", Offset = "0x19EAEA0", Length = "0x80")]
		[Token(Token = "0x600003E")]
		 set { } //Length: 128
	}

	[Token(Token = "0x1700000D")]
	public bool isPlaying
	{
		[Address(RVA = "0x19EAC64", Offset = "0x19EAC64", Length = "0x78")]
		[NativeName("IsPlayingScripting")]
		[Token(Token = "0x600003B")]
		 get { } //Length: 120
	}

	[Token(Token = "0x1700000E")]
	public bool loop
	{
		[Address(RVA = "0x19EAD18", Offset = "0x19EAD18", Length = "0x80")]
		[Token(Token = "0x600003C")]
		 set { } //Length: 128
	}

	[Token(Token = "0x17000013")]
	public float maxDistance
	{
		[Address(RVA = "0x19EB110", Offset = "0x19EB110", Length = "0x88")]
		[Token(Token = "0x6000042")]
		 set { } //Length: 136
	}

	[Token(Token = "0x1700000C")]
	public AudioMixerGroup outputAudioMixerGroup
	{
		[Address(RVA = "0x19EA9A0", Offset = "0x19EA9A0", Length = "0xB4")]
		[Token(Token = "0x6000034")]
		 set { } //Length: 180
	}

	[Token(Token = "0x17000009")]
	public float pitch
	{
		[Address(RVA = "0x19EA774", Offset = "0x19EA774", Length = "0x4")]
		[Token(Token = "0x600002F")]
		 set { } //Length: 4
	}

	[Token(Token = "0x1700000F")]
	public bool playOnAwake
	{
		[Address(RVA = "0x19EADDC", Offset = "0x19EADDC", Length = "0x80")]
		[Token(Token = "0x600003D")]
		 set { } //Length: 128
	}

	[Token(Token = "0x1700000B")]
	public AudioResource resource
	{
		[Address(RVA = "0x19EA7D4", Offset = "0x19EA7D4", Length = "0x94")]
		[Token(Token = "0x6000032")]
		 get { } //Length: 148
		[Address(RVA = "0x19EA86C", Offset = "0x19EA86C", Length = "0xB4")]
		[Token(Token = "0x6000033")]
		 set { } //Length: 180
	}

	[Token(Token = "0x17000012")]
	public float reverbZoneMix
	{
		[Address(RVA = "0x19EB03C", Offset = "0x19EB03C", Length = "0x88")]
		[Token(Token = "0x6000041")]
		 set { } //Length: 136
	}

	[Token(Token = "0x17000014")]
	public AudioRolloffMode rolloffMode
	{
		[Address(RVA = "0x19EB1E4", Offset = "0x19EB1E4", Length = "0x80")]
		[Token(Token = "0x6000043")]
		 set { } //Length: 128
	}

	[NativeProperty("SpatialBlendMix")]
	[Token(Token = "0x17000011")]
	public float spatialBlend
	{
		[Address(RVA = "0x19EAF64", Offset = "0x19EAF64", Length = "0x88")]
		[Token(Token = "0x600003F")]
		 set { } //Length: 136
	}

	[Token(Token = "0x17000008")]
	public float volume
	{
		[Address(RVA = "0x19EA5EC", Offset = "0x19EA5EC", Length = "0x78")]
		[Token(Token = "0x600002D")]
		 get { } //Length: 120
		[Address(RVA = "0x19EA6A0", Offset = "0x19EA6A0", Length = "0x88")]
		[Token(Token = "0x600002E")]
		 set { } //Length: 136
	}

	[Address(RVA = "0x19EB2A8", Offset = "0x19EB2A8", Length = "0x8")]
	[Token(Token = "0x6000044")]
	public AudioSource() { }

	[Address(RVA = "0x19EA778", Offset = "0x19EA778", Length = "0x5C")]
	[Token(Token = "0x6000030")]
	public AudioClip get_clip() { }

	[Address(RVA = "0x19EAC64", Offset = "0x19EAC64", Length = "0x78")]
	[NativeName("IsPlayingScripting")]
	[Token(Token = "0x600003B")]
	public bool get_isPlaying() { }

	[Address(RVA = "0x19EACDC", Offset = "0x19EACDC", Length = "0x3C")]
	[Token(Token = "0x6000051")]
	private static bool get_isPlaying_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x19EA7D4", Offset = "0x19EA7D4", Length = "0x94")]
	[Token(Token = "0x6000032")]
	public AudioResource get_resource() { }

	[Address(RVA = "0x19EA920", Offset = "0x19EA920", Length = "0x3C")]
	[Token(Token = "0x600004D")]
	private static IntPtr get_resource_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x19EA5EC", Offset = "0x19EA5EC", Length = "0x78")]
	[Token(Token = "0x600002D")]
	public float get_volume() { }

	[Address(RVA = "0x19EA664", Offset = "0x19EA664", Length = "0x3C")]
	[Token(Token = "0x600004B")]
	private static float get_volume_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x19EABB0", Offset = "0x19EABB0", Length = "0x78")]
	[Token(Token = "0x600003A")]
	public void Pause() { }

	[Address(RVA = "0x19EAC28", Offset = "0x19EAC28", Length = "0x3C")]
	[Token(Token = "0x6000050")]
	private static void Pause_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x19EA1B8", Offset = "0x19EA1B8", Length = "0x88")]
	[Token(Token = "0x6000029")]
	private void Play(double delay) { }

	[Address(RVA = "0x19EAA98", Offset = "0x19EAA98", Length = "0x8")]
	[ExcludeFromDocs]
	[Token(Token = "0x6000035")]
	public void Play() { }

	[Address(RVA = "0x19EA240", Offset = "0x19EA240", Length = "0x4C")]
	[Token(Token = "0x6000047")]
	private static void Play_Injected(IntPtr _unity_self, double delay) { }

	[Address(RVA = "0x19EAAA0", Offset = "0x19EAAA0", Length = "0x24")]
	[Token(Token = "0x6000036")]
	public void PlayDelayed(float delay) { }

	[Address(RVA = "0x19EA0C4", Offset = "0x19EA0C4", Length = "0xB0")]
	[Token(Token = "0x6000028")]
	private static void PlayHelper(AudioSource source, ulong delay) { }

	[Address(RVA = "0x19EA174", Offset = "0x19EA174", Length = "0x44")]
	[Token(Token = "0x6000046")]
	private static void PlayHelper_Injected(IntPtr source, ulong delay) { }

	[Address(RVA = "0x19EAAC4", Offset = "0x19EAAC4", Length = "0x8")]
	[ExcludeFromDocs]
	[Token(Token = "0x6000037")]
	public void PlayOneShot(AudioClip clip) { }

	[Address(RVA = "0x19EAACC", Offset = "0x19EAACC", Length = "0xDC")]
	[Token(Token = "0x6000038")]
	public void PlayOneShot(AudioClip clip, float volumeScale) { }

	[Address(RVA = "0x19EA28C", Offset = "0x19EA28C", Length = "0x12C")]
	[Token(Token = "0x600002A")]
	private static void PlayOneShotHelper(AudioSource source, AudioClip clip, float volumeScale) { }

	[Address(RVA = "0x19EA3B8", Offset = "0x19EA3B8", Length = "0x54")]
	[Token(Token = "0x6000048")]
	private static void PlayOneShotHelper_Injected(IntPtr source, IntPtr clip, float volumeScale) { }

	[Address(RVA = "0x19EA868", Offset = "0x19EA868", Length = "0x4")]
	[Token(Token = "0x6000031")]
	public void set_clip(AudioClip value) { }

	[Address(RVA = "0x19EAEA0", Offset = "0x19EAEA0", Length = "0x80")]
	[Token(Token = "0x600003E")]
	public void set_ignoreListenerPause(bool value) { }

	[Address(RVA = "0x19EAF20", Offset = "0x19EAF20", Length = "0x44")]
	[Token(Token = "0x6000054")]
	private static void set_ignoreListenerPause_Injected(IntPtr _unity_self, bool value) { }

	[Address(RVA = "0x19EAD18", Offset = "0x19EAD18", Length = "0x80")]
	[Token(Token = "0x600003C")]
	public void set_loop(bool value) { }

	[Address(RVA = "0x19EAD98", Offset = "0x19EAD98", Length = "0x44")]
	[Token(Token = "0x6000052")]
	private static void set_loop_Injected(IntPtr _unity_self, bool value) { }

	[Address(RVA = "0x19EB110", Offset = "0x19EB110", Length = "0x88")]
	[Token(Token = "0x6000042")]
	public void set_maxDistance(float value) { }

	[Address(RVA = "0x19EB198", Offset = "0x19EB198", Length = "0x4C")]
	[Token(Token = "0x6000057")]
	private static void set_maxDistance_Injected(IntPtr _unity_self, float value) { }

	[Address(RVA = "0x19EA9A0", Offset = "0x19EA9A0", Length = "0xB4")]
	[Token(Token = "0x6000034")]
	public void set_outputAudioMixerGroup(AudioMixerGroup value) { }

	[Address(RVA = "0x19EAA54", Offset = "0x19EAA54", Length = "0x44")]
	[Token(Token = "0x600004F")]
	private static void set_outputAudioMixerGroup_Injected(IntPtr _unity_self, IntPtr value) { }

	[Address(RVA = "0x19EA774", Offset = "0x19EA774", Length = "0x4")]
	[Token(Token = "0x600002F")]
	public void set_pitch(float value) { }

	[Address(RVA = "0x19EADDC", Offset = "0x19EADDC", Length = "0x80")]
	[Token(Token = "0x600003D")]
	public void set_playOnAwake(bool value) { }

	[Address(RVA = "0x19EAE5C", Offset = "0x19EAE5C", Length = "0x44")]
	[Token(Token = "0x6000053")]
	private static void set_playOnAwake_Injected(IntPtr _unity_self, bool value) { }

	[Address(RVA = "0x19EA86C", Offset = "0x19EA86C", Length = "0xB4")]
	[Token(Token = "0x6000033")]
	public void set_resource(AudioResource value) { }

	[Address(RVA = "0x19EA95C", Offset = "0x19EA95C", Length = "0x44")]
	[Token(Token = "0x600004E")]
	private static void set_resource_Injected(IntPtr _unity_self, IntPtr value) { }

	[Address(RVA = "0x19EB03C", Offset = "0x19EB03C", Length = "0x88")]
	[Token(Token = "0x6000041")]
	public void set_reverbZoneMix(float value) { }

	[Address(RVA = "0x19EB0C4", Offset = "0x19EB0C4", Length = "0x4C")]
	[Token(Token = "0x6000056")]
	private static void set_reverbZoneMix_Injected(IntPtr _unity_self, float value) { }

	[Address(RVA = "0x19EB1E4", Offset = "0x19EB1E4", Length = "0x80")]
	[Token(Token = "0x6000043")]
	public void set_rolloffMode(AudioRolloffMode value) { }

	[Address(RVA = "0x19EB264", Offset = "0x19EB264", Length = "0x44")]
	[Token(Token = "0x6000058")]
	private static void set_rolloffMode_Injected(IntPtr _unity_self, AudioRolloffMode value) { }

	[Address(RVA = "0x19EAF64", Offset = "0x19EAF64", Length = "0x88")]
	[Token(Token = "0x600003F")]
	public void set_spatialBlend(float value) { }

	[Address(RVA = "0x19EAFEC", Offset = "0x19EAFEC", Length = "0x4C")]
	[Token(Token = "0x6000055")]
	private static void set_spatialBlend_Injected(IntPtr _unity_self, float value) { }

	[Address(RVA = "0x19EA6A0", Offset = "0x19EA6A0", Length = "0x88")]
	[Token(Token = "0x600002E")]
	public void set_volume(float value) { }

	[Address(RVA = "0x19EA728", Offset = "0x19EA728", Length = "0x4C")]
	[Token(Token = "0x600004C")]
	private static void set_volume_Injected(IntPtr _unity_self, float value) { }

	[Address(RVA = "0x19EB038", Offset = "0x19EB038", Length = "0x4")]
	[Token(Token = "0x6000040")]
	public void SetCustomCurve(AudioSourceCurveType type, AnimationCurve curve) { }

	[Address(RVA = "0x19EA4D0", Offset = "0x19EA4D0", Length = "0xC8")]
	[NativeThrows]
	[Token(Token = "0x600002C")]
	private static void SetCustomCurveHelper(AudioSource source, AudioSourceCurveType type, AnimationCurve curve) { }

	[Address(RVA = "0x19EA598", Offset = "0x19EA598", Length = "0x54")]
	[Token(Token = "0x600004A")]
	private static void SetCustomCurveHelper_Injected(IntPtr source, AudioSourceCurveType type, IntPtr curve) { }

	[Address(RVA = "0x19E9FC0", Offset = "0x19E9FC0", Length = "0xB8")]
	[Token(Token = "0x6000027")]
	private static void SetPitch(AudioSource source, float pitch) { }

	[Address(RVA = "0x19EA078", Offset = "0x19EA078", Length = "0x4C")]
	[Token(Token = "0x6000045")]
	private static void SetPitch_Injected(IntPtr source, float pitch) { }

	[Address(RVA = "0x19EABA8", Offset = "0x19EABA8", Length = "0x8")]
	[Token(Token = "0x6000039")]
	public void Stop() { }

	[Address(RVA = "0x19EA40C", Offset = "0x19EA40C", Length = "0x80")]
	[Token(Token = "0x600002B")]
	private void Stop(bool stopOneShots) { }

	[Address(RVA = "0x19EA48C", Offset = "0x19EA48C", Length = "0x44")]
	[Token(Token = "0x6000049")]
	private static void Stop_Injected(IntPtr _unity_self, bool stopOneShots) { }

}

