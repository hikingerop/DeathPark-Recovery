namespace UnityEngine;

[NativeHeader("Modules/Audio/Public/ScriptBindings/Audio.bindings.h")]
[StaticAccessor("AudioClipBindings", StaticAccessorType::DoubleColon (2))]
[Token(Token = "0x2000008")]
public sealed class AudioClip : AudioResource
{
	[Token(Token = "0x2000009")]
	internal sealed class PCMReaderCallback : MulticastDelegate
	{

		[Address(RVA = "0x19E9AE8", Offset = "0x19E9AE8", Length = "0x9C")]
		[Token(Token = "0x6000018")]
		public PCMReaderCallback(object object, IntPtr method) { }

		[Address(RVA = "0x19E9B84", Offset = "0x19E9B84", Length = "0x14")]
		[Token(Token = "0x6000019")]
		public override void Invoke(Single[] data) { }

	}

	[Token(Token = "0x200000A")]
	internal sealed class PCMSetPositionCallback : MulticastDelegate
	{

		[Address(RVA = "0x19E9B98", Offset = "0x19E9B98", Length = "0x8C")]
		[Token(Token = "0x600001A")]
		public PCMSetPositionCallback(object object, IntPtr method) { }

		[Address(RVA = "0x19E9C24", Offset = "0x19E9C24", Length = "0x14")]
		[Token(Token = "0x600001B")]
		public override void Invoke(int position) { }

	}

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000017")]
	private PCMReaderCallback m_PCMReaderCallback; //Field offset: 0x18
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000018")]
	private PCMSetPositionCallback m_PCMSetPositionCallback; //Field offset: 0x20

	[Token(Token = "0x17000005")]
	public int frequency
	{
		[Address(RVA = "0x19E99FC", Offset = "0x19E99FC", Length = "0x78")]
		[Token(Token = "0x6000012")]
		 get { } //Length: 120
	}

	[NativeProperty("LengthSec")]
	[Token(Token = "0x17000003")]
	public float length
	{
		[Address(RVA = "0x19E9894", Offset = "0x19E9894", Length = "0x78")]
		[Token(Token = "0x6000010")]
		 get { } //Length: 120
	}

	[NativeProperty("SampleCount")]
	[Token(Token = "0x17000004")]
	public int samples
	{
		[Address(RVA = "0x19E9948", Offset = "0x19E9948", Length = "0x78")]
		[Token(Token = "0x6000011")]
		 get { } //Length: 120
	}

	[Address(RVA = "0x19E9834", Offset = "0x19E9834", Length = "0x8")]
	[Token(Token = "0x600000F")]
	private AudioClip() { }

	[Address(RVA = "0x19E99FC", Offset = "0x19E99FC", Length = "0x78")]
	[Token(Token = "0x6000012")]
	public int get_frequency() { }

	[Address(RVA = "0x19E9A74", Offset = "0x19E9A74", Length = "0x3C")]
	[Token(Token = "0x6000017")]
	private static int get_frequency_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x19E9894", Offset = "0x19E9894", Length = "0x78")]
	[Token(Token = "0x6000010")]
	public float get_length() { }

	[Address(RVA = "0x19E990C", Offset = "0x19E990C", Length = "0x3C")]
	[Token(Token = "0x6000015")]
	private static float get_length_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x19E9948", Offset = "0x19E9948", Length = "0x78")]
	[Token(Token = "0x6000011")]
	public int get_samples() { }

	[Address(RVA = "0x19E99C0", Offset = "0x19E99C0", Length = "0x3C")]
	[Token(Token = "0x6000016")]
	private static int get_samples_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x19E9AB0", Offset = "0x19E9AB0", Length = "0x1C")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000013")]
	private void InvokePCMReaderCallback_Internal(Single[] data) { }

	[Address(RVA = "0x19E9ACC", Offset = "0x19E9ACC", Length = "0x1C")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000014")]
	private void InvokePCMSetPositionCallback_Internal(int position) { }

}

