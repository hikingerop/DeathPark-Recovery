namespace Unity.Burst;

[Token(Token = "0x2000005")]
public sealed class BurstCompilerOptions
{
	[Token(Token = "0x4000005")]
	internal static readonly bool ForceDisableBurstCompilation; //Field offset: 0x0
	[Token(Token = "0x4000006")]
	private static readonly bool ForceBurstCompilationSynchronously; //Field offset: 0x1
	[Token(Token = "0x4000007")]
	internal static readonly bool IsSecondaryUnityProcess; //Field offset: 0x2
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000008")]
	private bool _enableBurstCompilation; //Field offset: 0x10
	[FieldOffset(Offset = "0x11")]
	[Token(Token = "0x4000009")]
	private bool _enableBurstSafetyChecks; //Field offset: 0x11
	[CompilerGenerated]
	[FieldOffset(Offset = "0x12")]
	[Token(Token = "0x400000A")]
	private readonly bool <IsGlobal>k__BackingField; //Field offset: 0x12
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400000B")]
	private Action <OptionsChanged>k__BackingField; //Field offset: 0x18

	[Token(Token = "0x17000003")]
	public bool EnableBurstCompilation
	{
		[Address(RVA = "0x17A44E0", Offset = "0x17A44E0", Length = "0x120")]
		[Token(Token = "0x6000007")]
		 set { } //Length: 288
	}

	[Token(Token = "0x17000004")]
	public bool EnableBurstSafetyChecks
	{
		[Address(RVA = "0x17A4600", Offset = "0x17A4600", Length = "0x30")]
		[Token(Token = "0x6000008")]
		 set { } //Length: 48
	}

	[Token(Token = "0x17000002")]
	private bool IsGlobal
	{
		[Address(RVA = "0x17A4630", Offset = "0x17A4630", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000006")]
		private get { } //Length: 8
	}

	[Token(Token = "0x17000005")]
	internal Action OptionsChanged
	{
		[Address(RVA = "0x17A4658", Offset = "0x17A4658", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000009")]
		internal get { } //Length: 8
	}

	[Address(RVA = "0x17A4660", Offset = "0x17A4660", Length = "0x178")]
	[Token(Token = "0x600000C")]
	private static BurstCompilerOptions() { }

	[Address(RVA = "0x17A4474", Offset = "0x17A4474", Length = "0x64")]
	[Token(Token = "0x6000005")]
	internal BurstCompilerOptions(bool isGlobal) { }

	[Address(RVA = "0x17A47D8", Offset = "0x17A47D8", Length = "0x8")]
	[Token(Token = "0x600000D")]
	private static bool CheckIsSecondaryUnityProcess() { }

	[Address(RVA = "0x17A4630", Offset = "0x17A4630", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000006")]
	private bool get_IsGlobal() { }

	[Address(RVA = "0x17A4658", Offset = "0x17A4658", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000009")]
	internal Action get_OptionsChanged() { }

	[Address(RVA = "0x17A4654", Offset = "0x17A4654", Length = "0x4")]
	[Token(Token = "0x600000B")]
	private void MaybeTriggerRecompilation() { }

	[Address(RVA = "0x17A4638", Offset = "0x17A4638", Length = "0x1C")]
	[Token(Token = "0x600000A")]
	private void OnOptionsChanged() { }

	[Address(RVA = "0x17A44E0", Offset = "0x17A44E0", Length = "0x120")]
	[Token(Token = "0x6000007")]
	public void set_EnableBurstCompilation(bool value) { }

	[Address(RVA = "0x17A4600", Offset = "0x17A4600", Length = "0x30")]
	[Token(Token = "0x6000008")]
	public void set_EnableBurstSafetyChecks(bool value) { }

}

