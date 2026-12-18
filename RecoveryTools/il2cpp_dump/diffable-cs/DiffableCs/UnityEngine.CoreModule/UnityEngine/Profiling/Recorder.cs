namespace UnityEngine.Profiling;

[Token(Token = "0x20001C1")]
[UsedByNativeCode]
public sealed class Recorder
{
	[Token(Token = "0x4000670")]
	internal static Recorder s_InvalidRecorder; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000671")]
	private ProfilerRecorder m_RecorderCPU; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000672")]
	private ProfilerRecorder m_RecorderGPU; //Field offset: 0x18

	[Token(Token = "0x1700022B")]
	public long elapsedNanoseconds
	{
		[Address(RVA = "0x1A41D94", Offset = "0x1A41D94", Length = "0x34")]
		[Token(Token = "0x6000C96")]
		 get { } //Length: 52
	}

	[Token(Token = "0x1700022A")]
	public bool enabled
	{
		[Address(RVA = "0x1A41D1C", Offset = "0x1A41D1C", Length = "0xC")]
		[Token(Token = "0x6000C94")]
		 get { } //Length: 12
		[Address(RVA = "0x1A41D28", Offset = "0x1A41D28", Length = "0x4")]
		[Token(Token = "0x6000C95")]
		 set { } //Length: 4
	}

	[Token(Token = "0x1700022C")]
	public long gpuElapsedNanoseconds
	{
		[Address(RVA = "0x1A41DC8", Offset = "0x1A41DC8", Length = "0x34")]
		[Token(Token = "0x6000C97")]
		 get { } //Length: 52
	}

	[Token(Token = "0x1700022E")]
	public int gpuSampleBlockCount
	{
		[Address(RVA = "0x1A41E58", Offset = "0x1A41E58", Length = "0x5C")]
		[Token(Token = "0x6000C99")]
		 get { } //Length: 92
	}

	[Token(Token = "0x1700022D")]
	public int sampleBlockCount
	{
		[Address(RVA = "0x1A41DFC", Offset = "0x1A41DFC", Length = "0x5C")]
		[Token(Token = "0x6000C98")]
		 get { } //Length: 92
	}

	[Address(RVA = "0x1A41EB4", Offset = "0x1A41EB4", Length = "0x5C")]
	[Token(Token = "0x6000C9B")]
	private static Recorder() { }

	[Address(RVA = "0x1A41BBC", Offset = "0x1A41BBC", Length = "0x8")]
	[Token(Token = "0x6000C91")]
	internal Recorder() { }

	[Address(RVA = "0x1A41BC4", Offset = "0x1A41BC4", Length = "0xB8")]
	[Token(Token = "0x6000C92")]
	internal Recorder(ProfilerRecorderHandle handle) { }

	[Address(RVA = "0x1A41C7C", Offset = "0x1A41C7C", Length = "0xA0")]
	[Token(Token = "0x6000C93")]
	protected virtual void Finalize() { }

	[Address(RVA = "0x1A41D94", Offset = "0x1A41D94", Length = "0x34")]
	[Token(Token = "0x6000C96")]
	public long get_elapsedNanoseconds() { }

	[Address(RVA = "0x1A41D1C", Offset = "0x1A41D1C", Length = "0xC")]
	[Token(Token = "0x6000C94")]
	public bool get_enabled() { }

	[Address(RVA = "0x1A41DC8", Offset = "0x1A41DC8", Length = "0x34")]
	[Token(Token = "0x6000C97")]
	public long get_gpuElapsedNanoseconds() { }

	[Address(RVA = "0x1A41E58", Offset = "0x1A41E58", Length = "0x5C")]
	[Token(Token = "0x6000C99")]
	public int get_gpuSampleBlockCount() { }

	[Address(RVA = "0x1A41DFC", Offset = "0x1A41DFC", Length = "0x5C")]
	[Token(Token = "0x6000C98")]
	public int get_sampleBlockCount() { }

	[Address(RVA = "0x1A41D28", Offset = "0x1A41D28", Length = "0x4")]
	[Token(Token = "0x6000C95")]
	public void set_enabled(bool value) { }

	[Address(RVA = "0x1A41D2C", Offset = "0x1A41D2C", Length = "0x68")]
	[Token(Token = "0x6000C9A")]
	private void SetEnabled(bool state) { }

}

