namespace UnityEngine.Audio;

[NativeHeader("Modules/Audio/Public/ScriptBindings/AudioPlayableOutput.bindings.h")]
[NativeHeader("Modules/Audio/Public/Director/AudioPlayableOutput.h")]
[NativeHeader("Modules/Audio/Public/AudioSource.h")]
[RequiredByNativeCode]
[StaticAccessor("AudioPlayableOutputBindings", StaticAccessorType::DoubleColon (2))]
[Token(Token = "0x2000019")]
public struct AudioPlayableOutput : IPlayableOutput
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400001D")]
	private PlayableOutputHandle m_Handle; //Field offset: 0x0

	[Token(Token = "0x17000015")]
	public static AudioPlayableOutput Null
	{
		[Address(RVA = "0x19EC838", Offset = "0x19EC838", Length = "0x7C")]
		[Token(Token = "0x6000081")]
		 get { } //Length: 124
	}

	[Address(RVA = "0x19EC8B4", Offset = "0x19EC8B4", Length = "0xF0")]
	[Token(Token = "0x6000080")]
	internal AudioPlayableOutput(PlayableOutputHandle handle) { }

	[Address(RVA = "0x19EC5C8", Offset = "0x19EC5C8", Length = "0x60")]
	[Token(Token = "0x600007F")]
	public static AudioPlayableOutput Create(PlayableGraph graph, string name, AudioSource target) { }

	[Address(RVA = "0x19EC838", Offset = "0x19EC838", Length = "0x7C")]
	[Token(Token = "0x6000081")]
	public static AudioPlayableOutput get_Null() { }

	[Address(RVA = "0x19EC9A8", Offset = "0x19EC9A8", Length = "0xC")]
	[Token(Token = "0x6000082")]
	public override PlayableOutputHandle GetHandle() { }

	[Address(RVA = "0x19ECB08", Offset = "0x19ECB08", Length = "0x44")]
	[NativeThrows]
	[Token(Token = "0x6000088")]
	private static void InternalSetEvaluateOnSeek(ref PlayableOutputHandle output, bool value) { }

	[Address(RVA = "0x19ECA38", Offset = "0x19ECA38", Length = "0x8C")]
	[NativeThrows]
	[Token(Token = "0x6000087")]
	private static void InternalSetTarget(ref PlayableOutputHandle output, AudioSource target) { }

	[Address(RVA = "0x19ECB4C", Offset = "0x19ECB4C", Length = "0x44")]
	[Token(Token = "0x6000089")]
	private static void InternalSetTarget_Injected(ref PlayableOutputHandle output, IntPtr target) { }

	[Address(RVA = "0x19EC9B4", Offset = "0x19EC9B4", Length = "0x84")]
	[Token(Token = "0x6000084")]
	public static AudioPlayableOutput op_Explicit(PlayableOutput output) { }

	[Address(RVA = "0x19EC628", Offset = "0x19EC628", Length = "0x30")]
	[Token(Token = "0x6000083")]
	public static PlayableOutput op_Implicit(AudioPlayableOutput output) { }

	[Address(RVA = "0x19ECAC4", Offset = "0x19ECAC4", Length = "0x44")]
	[Token(Token = "0x6000086")]
	public void SetEvaluateOnSeek(bool value) { }

	[Address(RVA = "0x19EC9A4", Offset = "0x19EC9A4", Length = "0x4")]
	[Token(Token = "0x6000085")]
	public void SetTarget(AudioSource value) { }

}

