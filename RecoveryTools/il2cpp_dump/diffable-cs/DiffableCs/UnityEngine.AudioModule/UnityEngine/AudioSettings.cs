namespace UnityEngine;

[NativeHeader("Modules/Audio/Public/ScriptBindings/Audio.bindings.h")]
[StaticAccessor("GetAudioManager()", StaticAccessorType::Dot (0))]
[Token(Token = "0x2000005")]
public sealed class AudioSettings
{
	[Token(Token = "0x2000006")]
	internal sealed class AudioConfigurationChangeHandler : MulticastDelegate
	{

		[Address(RVA = "0x19E94AC", Offset = "0x19E94AC", Length = "0x8C")]
		[Token(Token = "0x6000006")]
		public AudioConfigurationChangeHandler(object object, IntPtr method) { }

		[Address(RVA = "0x19E9538", Offset = "0x19E9538", Length = "0x14")]
		[Token(Token = "0x6000007")]
		public override void Invoke(bool deviceWasChanged) { }

	}

	[Token(Token = "0x2000007")]
	internal static class Mobile
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		[Token(Token = "0x4000014")]
		private static bool <muteState>k__BackingField; //Field offset: 0x0
		[Token(Token = "0x4000015")]
		private static bool _stopAudioOutputOnMute; //Field offset: 0x1
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		[Token(Token = "0x4000016")]
		private static Action<Boolean> OnMuteStateChanged; //Field offset: 0x8

		[Token(Token = "0x17000001")]
		public private static bool muteState
		{
			[Address(RVA = "0x19E954C", Offset = "0x19E954C", Length = "0x48")]
			[CompilerGenerated]
			[Token(Token = "0x6000008")]
			 get { } //Length: 72
			[Address(RVA = "0x19E9594", Offset = "0x19E9594", Length = "0x50")]
			[CompilerGenerated]
			[Token(Token = "0x6000009")]
			private set { } //Length: 80
		}

		[Token(Token = "0x17000002")]
		public static bool stopAudioOutputOnMute
		{
			[Address(RVA = "0x19E95E4", Offset = "0x19E95E4", Length = "0x48")]
			[Token(Token = "0x600000A")]
			 get { } //Length: 72
		}

		[Address(RVA = "0x19E954C", Offset = "0x19E954C", Length = "0x48")]
		[CompilerGenerated]
		[Token(Token = "0x6000008")]
		public static bool get_muteState() { }

		[Address(RVA = "0x19E95E4", Offset = "0x19E95E4", Length = "0x48")]
		[Token(Token = "0x600000A")]
		public static bool get_stopAudioOutputOnMute() { }

		[Address(RVA = "0x19E97EC", Offset = "0x19E97EC", Length = "0x48")]
		[RequiredByNativeCode]
		[Token(Token = "0x600000C")]
		internal static bool InvokeIsStopAudioOutputOnMuteEnabled() { }

		[Address(RVA = "0x19E962C", Offset = "0x19E962C", Length = "0x170")]
		[RequiredByNativeCode]
		[Token(Token = "0x600000B")]
		internal static void InvokeOnMuteStateChanged(bool mute) { }

		[Address(RVA = "0x19E9594", Offset = "0x19E9594", Length = "0x50")]
		[CompilerGenerated]
		[Token(Token = "0x6000009")]
		private static void set_muteState(bool value) { }

		[Address(RVA = "0x19E97C4", Offset = "0x19E97C4", Length = "0x28")]
		[Token(Token = "0x600000D")]
		public static void StartAudioOutput() { }

		[Address(RVA = "0x19E979C", Offset = "0x19E979C", Length = "0x28")]
		[Token(Token = "0x600000E")]
		public static void StopAudioOutput() { }

	}

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[Token(Token = "0x4000011")]
	private static AudioConfigurationChangeHandler OnAudioConfigurationChanged; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[Token(Token = "0x4000012")]
	private static Action OnAudioSystemShuttingDown; //Field offset: 0x8
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[Token(Token = "0x4000013")]
	private static Action OnAudioSystemStartedUp; //Field offset: 0x10

	[Address(RVA = "0x19E9328", Offset = "0x19E9328", Length = "0x6C")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000001")]
	internal static void InvokeOnAudioConfigurationChanged(bool deviceWasChanged) { }

	[Address(RVA = "0x19E9394", Offset = "0x19E9394", Length = "0x64")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000002")]
	internal static void InvokeOnAudioSystemShuttingDown() { }

	[Address(RVA = "0x19E93F8", Offset = "0x19E93F8", Length = "0x64")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000003")]
	internal static void InvokeOnAudioSystemStartedUp() { }

	[Address(RVA = "0x19E945C", Offset = "0x19E945C", Length = "0x28")]
	[Token(Token = "0x6000004")]
	internal static bool StartAudioOutput() { }

	[Address(RVA = "0x19E9484", Offset = "0x19E9484", Length = "0x28")]
	[Token(Token = "0x6000005")]
	internal static bool StopAudioOutput() { }

}

