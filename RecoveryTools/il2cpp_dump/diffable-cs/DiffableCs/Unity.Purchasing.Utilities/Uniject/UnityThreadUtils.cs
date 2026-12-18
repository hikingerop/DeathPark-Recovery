namespace Uniject;

[Preserve]
[Token(Token = "0x2000007")]
internal class UnityThreadUtils : IThreadUtils
{
	[Token(Token = "0x4000003")]
	private static int s_UnityThreadId; //Field offset: 0x0
	[Token(Token = "0x4000004")]
	private static TaskScheduler UnityThreadScheduler; //Field offset: 0x8

	[Token(Token = "0x17000002")]
	public override bool IsRunningOnMainThread
	{
		[Address(RVA = "0x18D229C", Offset = "0x18D229C", Length = "0x60")]
		[Token(Token = "0x6000009")]
		 get { } //Length: 96
	}

	[Address(RVA = "0x18D23F4", Offset = "0x18D23F4", Length = "0x8")]
	[Token(Token = "0x600000B")]
	public UnityThreadUtils() { }

	[Address(RVA = "0x18D2200", Offset = "0x18D2200", Length = "0x9C")]
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::SubsystemRegistration (4))]
	[Token(Token = "0x6000008")]
	private static void CaptureUnityThreadInfo() { }

	[Address(RVA = "0x18D229C", Offset = "0x18D229C", Length = "0x60")]
	[Token(Token = "0x6000009")]
	public override bool get_IsRunningOnMainThread() { }

	[Address(RVA = "0x18D22FC", Offset = "0x18D22FC", Length = "0xF8")]
	[Token(Token = "0x600000A")]
	public override Task PostAsync(Action action) { }

}

