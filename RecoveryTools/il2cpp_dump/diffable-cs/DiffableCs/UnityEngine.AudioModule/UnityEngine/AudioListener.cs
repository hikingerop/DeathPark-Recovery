namespace UnityEngine;

[RequireComponent(typeof(Transform))]
[StaticAccessor("AudioListenerBindings", StaticAccessorType::DoubleColon (2))]
[Token(Token = "0x200000C")]
public sealed class AudioListener : AudioBehaviour
{

	[NativeProperty("ListenerPause")]
	[Token(Token = "0x17000007")]
	public static bool pause
	{
		[Address(RVA = "0x19E9F4C", Offset = "0x19E9F4C", Length = "0x28")]
		[Token(Token = "0x6000020")]
		 get { } //Length: 40
		[Address(RVA = "0x19E9F74", Offset = "0x19E9F74", Length = "0x3C")]
		[Token(Token = "0x6000021")]
		 set { } //Length: 60
	}

	[Token(Token = "0x17000006")]
	public static float volume
	{
		[Address(RVA = "0x19E9F14", Offset = "0x19E9F14", Length = "0x38")]
		[Token(Token = "0x600001F")]
		 set { } //Length: 56
	}

	[Address(RVA = "0x19E9FB8", Offset = "0x19E9FB8", Length = "0x8")]
	[Token(Token = "0x6000024")]
	public AudioListener() { }

	[Address(RVA = "0x19E9F4C", Offset = "0x19E9F4C", Length = "0x28")]
	[Token(Token = "0x6000020")]
	public static bool get_pause() { }

	[Address(RVA = "0x19E9FB0", Offset = "0x19E9FB0", Length = "0x4")]
	[Token(Token = "0x6000022")]
	public static void GetOutputData(Single[] samples, int channel) { }

	[Address(RVA = "0x19E9C40", Offset = "0x19E9C40", Length = "0x114")]
	[NativeThrows]
	[Token(Token = "0x600001D")]
	private static void GetOutputDataHelper(out Single[] samples, int channel) { }

	[Address(RVA = "0x19E9D54", Offset = "0x19E9D54", Length = "0x44")]
	[Token(Token = "0x6000025")]
	private static void GetOutputDataHelper_Injected(out BlittableArrayWrapper samples, int channel) { }

	[Address(RVA = "0x19E9FB4", Offset = "0x19E9FB4", Length = "0x4")]
	[Token(Token = "0x6000023")]
	public static void GetSpectrumData(Single[] samples, int channel, FFTWindow window) { }

	[Address(RVA = "0x19E9D98", Offset = "0x19E9D98", Length = "0x128")]
	[NativeThrows]
	[Token(Token = "0x600001E")]
	private static void GetSpectrumDataHelper(out Single[] samples, int channel, FFTWindow window) { }

	[Address(RVA = "0x19E9EC0", Offset = "0x19E9EC0", Length = "0x54")]
	[Token(Token = "0x6000026")]
	private static void GetSpectrumDataHelper_Injected(out BlittableArrayWrapper samples, int channel, FFTWindow window) { }

	[Address(RVA = "0x19E9F74", Offset = "0x19E9F74", Length = "0x3C")]
	[Token(Token = "0x6000021")]
	public static void set_pause(bool value) { }

	[Address(RVA = "0x19E9F14", Offset = "0x19E9F14", Length = "0x38")]
	[Token(Token = "0x600001F")]
	public static void set_volume(float value) { }

}

