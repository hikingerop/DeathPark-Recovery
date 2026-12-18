namespace UnityEngine.Rendering;

[Token(Token = "0x2000087")]
public class DebugFrameTiming
{
	[Token(Token = "0x40001A2")]
	private const string k_FpsFormatString = "{0:F1}"; //Field offset: 0x0
	[Token(Token = "0x40001A3")]
	private const string k_MsFormatString = "{0:F2}ms"; //Field offset: 0x0
	[Token(Token = "0x40001A4")]
	private const float k_RefreshRate = 0.2; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40001A5")]
	internal FrameTimeSampleHistory m_FrameHistory; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40001A6")]
	internal BottleneckHistory m_BottleneckHistory; //Field offset: 0x18
	[CompilerGenerated]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40001A7")]
	private int <bottleneckHistorySize>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x40001A8")]
	private int <sampleHistorySize>k__BackingField; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40001A9")]
	private FrameTiming[] m_Timing; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40001AA")]
	private FrameTimeSample m_Sample; //Field offset: 0x30

	[Token(Token = "0x17000053")]
	public int bottleneckHistorySize
	{
		[Address(RVA = "0x18EC64C", Offset = "0x18EC64C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000567")]
		 get { } //Length: 8
		[Address(RVA = "0x18EC654", Offset = "0x18EC654", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000568")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000054")]
	public int sampleHistorySize
	{
		[Address(RVA = "0x18EC65C", Offset = "0x18EC65C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000569")]
		 get { } //Length: 8
		[Address(RVA = "0x18EC664", Offset = "0x18EC664", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600056A")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x18EC66C", Offset = "0x18EC66C", Length = "0xD0")]
	[Token(Token = "0x600056B")]
	public DebugFrameTiming() { }

	[Address(RVA = "0x18EE2A8", Offset = "0x18EE2A8", Length = "0x34")]
	[CompilerGenerated]
	[Token(Token = "0x600056F")]
	private object <RegisterDebugUI>b__17_0() { }

	[Address(RVA = "0x18EE2DC", Offset = "0x18EE2DC", Length = "0x34")]
	[CompilerGenerated]
	[Token(Token = "0x6000570")]
	private object <RegisterDebugUI>b__17_1() { }

	[Address(RVA = "0x18EE4B0", Offset = "0x18EE4B0", Length = "0x34")]
	[CompilerGenerated]
	[Token(Token = "0x6000579")]
	private object <RegisterDebugUI>b__17_10() { }

	[Address(RVA = "0x18EE4E4", Offset = "0x18EE4E4", Length = "0x34")]
	[CompilerGenerated]
	[Token(Token = "0x600057A")]
	private object <RegisterDebugUI>b__17_11() { }

	[Address(RVA = "0x18EE518", Offset = "0x18EE518", Length = "0x34")]
	[CompilerGenerated]
	[Token(Token = "0x600057B")]
	private object <RegisterDebugUI>b__17_12() { }

	[Address(RVA = "0x18EE54C", Offset = "0x18EE54C", Length = "0x34")]
	[CompilerGenerated]
	[Token(Token = "0x600057C")]
	private object <RegisterDebugUI>b__17_13() { }

	[Address(RVA = "0x18EE580", Offset = "0x18EE580", Length = "0x34")]
	[CompilerGenerated]
	[Token(Token = "0x600057D")]
	private object <RegisterDebugUI>b__17_14() { }

	[Address(RVA = "0x18EE5B4", Offset = "0x18EE5B4", Length = "0x34")]
	[CompilerGenerated]
	[Token(Token = "0x600057E")]
	private object <RegisterDebugUI>b__17_15() { }

	[Address(RVA = "0x18EE5E8", Offset = "0x18EE5E8", Length = "0x34")]
	[CompilerGenerated]
	[Token(Token = "0x600057F")]
	private object <RegisterDebugUI>b__17_16() { }

	[Address(RVA = "0x18EE61C", Offset = "0x18EE61C", Length = "0x34")]
	[CompilerGenerated]
	[Token(Token = "0x6000580")]
	private object <RegisterDebugUI>b__17_17() { }

	[Address(RVA = "0x18EE650", Offset = "0x18EE650", Length = "0x34")]
	[CompilerGenerated]
	[Token(Token = "0x6000581")]
	private object <RegisterDebugUI>b__17_18() { }

	[Address(RVA = "0x18EE684", Offset = "0x18EE684", Length = "0x34")]
	[CompilerGenerated]
	[Token(Token = "0x6000582")]
	private object <RegisterDebugUI>b__17_19() { }

	[Address(RVA = "0x18EE310", Offset = "0x18EE310", Length = "0x34")]
	[CompilerGenerated]
	[Token(Token = "0x6000571")]
	private object <RegisterDebugUI>b__17_2() { }

	[Address(RVA = "0x18EE6B8", Offset = "0x18EE6B8", Length = "0x34")]
	[CompilerGenerated]
	[Token(Token = "0x6000583")]
	private object <RegisterDebugUI>b__17_20() { }

	[Address(RVA = "0x18EE6EC", Offset = "0x18EE6EC", Length = "0x34")]
	[CompilerGenerated]
	[Token(Token = "0x6000584")]
	private object <RegisterDebugUI>b__17_21() { }

	[Address(RVA = "0x18EE344", Offset = "0x18EE344", Length = "0x34")]
	[CompilerGenerated]
	[Token(Token = "0x6000572")]
	private object <RegisterDebugUI>b__17_3() { }

	[Address(RVA = "0x18EE378", Offset = "0x18EE378", Length = "0x34")]
	[CompilerGenerated]
	[Token(Token = "0x6000573")]
	private object <RegisterDebugUI>b__17_4() { }

	[Address(RVA = "0x18EE3AC", Offset = "0x18EE3AC", Length = "0x34")]
	[CompilerGenerated]
	[Token(Token = "0x6000574")]
	private object <RegisterDebugUI>b__17_5() { }

	[Address(RVA = "0x18EE3E0", Offset = "0x18EE3E0", Length = "0x34")]
	[CompilerGenerated]
	[Token(Token = "0x6000575")]
	private object <RegisterDebugUI>b__17_6() { }

	[Address(RVA = "0x18EE414", Offset = "0x18EE414", Length = "0x34")]
	[CompilerGenerated]
	[Token(Token = "0x6000576")]
	private object <RegisterDebugUI>b__17_7() { }

	[Address(RVA = "0x18EE448", Offset = "0x18EE448", Length = "0x34")]
	[CompilerGenerated]
	[Token(Token = "0x6000577")]
	private object <RegisterDebugUI>b__17_8() { }

	[Address(RVA = "0x18EE47C", Offset = "0x18EE47C", Length = "0x34")]
	[CompilerGenerated]
	[Token(Token = "0x6000578")]
	private object <RegisterDebugUI>b__17_9() { }

	[Address(RVA = "0x18EC64C", Offset = "0x18EC64C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000567")]
	public int get_bottleneckHistorySize() { }

	[Address(RVA = "0x18EC65C", Offset = "0x18EC65C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000569")]
	public int get_sampleHistorySize() { }

	[Address(RVA = "0x18ED020", Offset = "0x18ED020", Length = "0x1024")]
	[Token(Token = "0x600056D")]
	public void RegisterDebugUI(List<Widget> list) { }

	[Address(RVA = "0x18EE148", Offset = "0x18EE148", Length = "0x28")]
	[Token(Token = "0x600056E")]
	internal void Reset() { }

	[Address(RVA = "0x18EC654", Offset = "0x18EC654", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000568")]
	public void set_bottleneckHistorySize(int value) { }

	[Address(RVA = "0x18EC664", Offset = "0x18EC664", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600056A")]
	public void set_sampleHistorySize(int value) { }

	[Address(RVA = "0x18EC894", Offset = "0x18EC894", Length = "0x1C8")]
	[Token(Token = "0x600056C")]
	public void UpdateFrameTiming() { }

}

