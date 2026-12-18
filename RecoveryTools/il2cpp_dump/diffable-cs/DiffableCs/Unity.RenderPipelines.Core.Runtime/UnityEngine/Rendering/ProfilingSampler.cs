namespace UnityEngine.Rendering;

[IgnoredByDeepProfiler]
[Token(Token = "0x20000D4")]
public class ProfilingSampler
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400028E")]
	private CustomSampler <sampler>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400028F")]
	private CustomSampler <inlineSampler>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000290")]
	private string <name>k__BackingField; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000291")]
	private Recorder m_Recorder; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000292")]
	private Recorder m_InlineRecorder; //Field offset: 0x30

	[Token(Token = "0x170000B5")]
	public float cpuElapsedTime
	{
		[Address(RVA = "0x18F9448", Offset = "0x18F9448", Length = "0x4C")]
		[Token(Token = "0x600070A")]
		 get { } //Length: 76
	}

	[Token(Token = "0x170000B6")]
	public int cpuSampleCount
	{
		[Address(RVA = "0x18F9494", Offset = "0x18F9494", Length = "0x40")]
		[Token(Token = "0x600070B")]
		 get { } //Length: 64
	}

	[Token(Token = "0x170000B2")]
	public bool enableRecording
	{
		[Address(RVA = "0x18F9378", Offset = "0x18F9378", Length = "0x44")]
		[Token(Token = "0x6000707")]
		 set { } //Length: 68
	}

	[Token(Token = "0x170000B3")]
	public float gpuElapsedTime
	{
		[Address(RVA = "0x18F93BC", Offset = "0x18F93BC", Length = "0x4C")]
		[Token(Token = "0x6000708")]
		 get { } //Length: 76
	}

	[Token(Token = "0x170000B4")]
	public int gpuSampleCount
	{
		[Address(RVA = "0x18F9408", Offset = "0x18F9408", Length = "0x40")]
		[Token(Token = "0x6000709")]
		 get { } //Length: 64
	}

	[Token(Token = "0x170000B7")]
	public float inlineCpuElapsedTime
	{
		[Address(RVA = "0x18F94D4", Offset = "0x18F94D4", Length = "0x4C")]
		[Token(Token = "0x600070C")]
		 get { } //Length: 76
	}

	[Token(Token = "0x170000B8")]
	public int inlineCpuSampleCount
	{
		[Address(RVA = "0x18F9520", Offset = "0x18F9520", Length = "0x40")]
		[Token(Token = "0x600070D")]
		 get { } //Length: 64
	}

	[Token(Token = "0x170000B0")]
	internal CustomSampler inlineSampler
	{
		[Address(RVA = "0x18F9358", Offset = "0x18F9358", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000703")]
		internal get { } //Length: 8
		[Address(RVA = "0x18F9360", Offset = "0x18F9360", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000704")]
		private set { } //Length: 8
	}

	[Token(Token = "0x170000B1")]
	public private string name
	{
		[Address(RVA = "0x18F9368", Offset = "0x18F9368", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000705")]
		 get { } //Length: 8
		[Address(RVA = "0x18F9370", Offset = "0x18F9370", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000706")]
		private set { } //Length: 8
	}

	[Token(Token = "0x170000AF")]
	internal CustomSampler sampler
	{
		[Address(RVA = "0x18F9348", Offset = "0x18F9348", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000701")]
		internal get { } //Length: 8
		[Address(RVA = "0x18F9350", Offset = "0x18F9350", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000702")]
		private set { } //Length: 8
	}

	[Address(RVA = "0x18F9560", Offset = "0x18F9560", Length = "0x8")]
	[Token(Token = "0x600070E")]
	private ProfilingSampler() { }

	[Address(RVA = "0x18F9160", Offset = "0x18F9160", Length = "0x100")]
	[Token(Token = "0x60006FD")]
	public ProfilingSampler(string name) { }

	[Address(RVA = "0x18F9260", Offset = "0x18F9260", Length = "0x64")]
	[Token(Token = "0x60006FE")]
	public void Begin(CommandBuffer cmd) { }

	[Address(RVA = "0x18F92C4", Offset = "0x18F92C4", Length = "0x64")]
	[Token(Token = "0x60006FF")]
	public void End(CommandBuffer cmd) { }

	[Address(RVA = "0xF4944C", Offset = "0xF4944C", Length = "0x8")]
	[Token(Token = "0x60006FC")]
	public static ProfilingSampler Get(TEnum marker) { }

	[Address(RVA = "0x18F9448", Offset = "0x18F9448", Length = "0x4C")]
	[Token(Token = "0x600070A")]
	public float get_cpuElapsedTime() { }

	[Address(RVA = "0x18F9494", Offset = "0x18F9494", Length = "0x40")]
	[Token(Token = "0x600070B")]
	public int get_cpuSampleCount() { }

	[Address(RVA = "0x18F93BC", Offset = "0x18F93BC", Length = "0x4C")]
	[Token(Token = "0x6000708")]
	public float get_gpuElapsedTime() { }

	[Address(RVA = "0x18F9408", Offset = "0x18F9408", Length = "0x40")]
	[Token(Token = "0x6000709")]
	public int get_gpuSampleCount() { }

	[Address(RVA = "0x18F94D4", Offset = "0x18F94D4", Length = "0x4C")]
	[Token(Token = "0x600070C")]
	public float get_inlineCpuElapsedTime() { }

	[Address(RVA = "0x18F9520", Offset = "0x18F9520", Length = "0x40")]
	[Token(Token = "0x600070D")]
	public int get_inlineCpuSampleCount() { }

	[Address(RVA = "0x18F9358", Offset = "0x18F9358", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000703")]
	internal CustomSampler get_inlineSampler() { }

	[Address(RVA = "0x18F9368", Offset = "0x18F9368", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000705")]
	public string get_name() { }

	[Address(RVA = "0x18F9348", Offset = "0x18F9348", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000701")]
	internal CustomSampler get_sampler() { }

	[Address(RVA = "0x18F9328", Offset = "0x18F9328", Length = "0x20")]
	[Token(Token = "0x6000700")]
	internal bool IsValid() { }

	[Address(RVA = "0x18F9378", Offset = "0x18F9378", Length = "0x44")]
	[Token(Token = "0x6000707")]
	public void set_enableRecording(bool value) { }

	[Address(RVA = "0x18F9360", Offset = "0x18F9360", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000704")]
	private void set_inlineSampler(CustomSampler value) { }

	[Address(RVA = "0x18F9370", Offset = "0x18F9370", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000706")]
	private void set_name(string value) { }

	[Address(RVA = "0x18F9350", Offset = "0x18F9350", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000702")]
	private void set_sampler(CustomSampler value) { }

}

