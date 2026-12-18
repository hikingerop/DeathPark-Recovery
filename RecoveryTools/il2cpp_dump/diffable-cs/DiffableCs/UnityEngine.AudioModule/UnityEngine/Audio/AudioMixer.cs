namespace UnityEngine.Audio;

[ExcludeFromObjectFactory]
[ExcludeFromPreset]
[NativeHeader("Modules/Audio/Public/AudioMixer.h")]
[NativeHeader("Modules/Audio/Public/ScriptBindings/AudioMixer.bindings.h")]
[Token(Token = "0x2000013")]
public class AudioMixer : object
{

	[Address(RVA = "0x19EBE8C", Offset = "0x19EBE8C", Length = "0x58")]
	[Token(Token = "0x6000070")]
	internal AudioMixer() { }

	[Address(RVA = "0x19EBEE4", Offset = "0x19EBEE4", Length = "0x1BC")]
	[NativeMethod]
	[Token(Token = "0x6000071")]
	public bool SetFloat(string name, float value) { }

	[Address(RVA = "0x19EC0A0", Offset = "0x19EC0A0", Length = "0x54")]
	[Token(Token = "0x6000072")]
	private static bool SetFloat_Injected(IntPtr _unity_self, ref ManagedSpanWrapper name, float value) { }

}

