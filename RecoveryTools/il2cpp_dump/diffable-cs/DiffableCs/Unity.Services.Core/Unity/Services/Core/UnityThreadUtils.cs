namespace Unity.Services.Core;

[Token(Token = "0x200000B")]
internal static class UnityThreadUtils
{
	[Token(Token = "0x400000D")]
	private static int s_UnityThreadId; //Field offset: 0x0
	[CompilerGenerated]
	[Token(Token = "0x400000E")]
	private static TaskScheduler <UnityThreadScheduler>k__BackingField; //Field offset: 0x8

	[Token(Token = "0x17000008")]
	private static TaskScheduler UnityThreadScheduler
	{
		[Address(RVA = "0x199A09C", Offset = "0x199A09C", Length = "0x4C")]
		[CompilerGenerated]
		[Token(Token = "0x6000016")]
		private set { } //Length: 76
	}

	[Address(RVA = "0x199A0E8", Offset = "0x199A0E8", Length = "0xC0")]
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::SubsystemRegistration (4))]
	[Token(Token = "0x6000017")]
	private static void CaptureUnityThreadInfo() { }

	[Address(RVA = "0x199A09C", Offset = "0x199A09C", Length = "0x4C")]
	[CompilerGenerated]
	[Token(Token = "0x6000016")]
	private static void set_UnityThreadScheduler(TaskScheduler value) { }

}

