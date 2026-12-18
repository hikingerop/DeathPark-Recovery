namespace UnityEngine.Experimental.Audio;

[NativeType(Header = "Modules/Audio/Public/ScriptBindings/AudioSampleProvider.bindings.h")]
[StaticAccessor("AudioSampleProviderBindings", StaticAccessorType::DoubleColon (2))]
[Token(Token = "0x200000F")]
public class AudioSampleProvider
{
	[Token(Token = "0x2000010")]
	internal sealed class SampleFramesHandler : MulticastDelegate
	{

		[Address(RVA = "0x19EB300", Offset = "0x19EB300", Length = "0x104")]
		[Token(Token = "0x600005B")]
		public SampleFramesHandler(object object, IntPtr method) { }

		[Address(RVA = "0x19EB404", Offset = "0x19EB404", Length = "0x14")]
		[Token(Token = "0x600005C")]
		public override void Invoke(AudioSampleProvider provider, uint sampleFrameCount) { }

	}

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000019")]
	private SampleFramesHandler sampleFramesAvailable; //Field offset: 0x10
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400001A")]
	private SampleFramesHandler sampleFramesOverflow; //Field offset: 0x18

	[Address(RVA = "0x19EB2B0", Offset = "0x19EB2B0", Length = "0x28")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000059")]
	private void InvokeSampleFramesAvailable(int sampleFrameCount) { }

	[Address(RVA = "0x19EB2D8", Offset = "0x19EB2D8", Length = "0x28")]
	[RequiredByNativeCode]
	[Token(Token = "0x600005A")]
	private void InvokeSampleFramesOverflow(int droppedSampleFrameCount) { }

}

