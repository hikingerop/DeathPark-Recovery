namespace UnityEngine.UIElements.UIR;

[Token(Token = "0x200052A")]
internal class JobManager : IDisposable
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400114D")]
	private NativePagedList<NudgeJobData> m_NudgeJobs; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400114E")]
	private NativePagedList<ConvertMeshJobData> m_ConvertMeshJobs; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400114F")]
	private NativePagedList<CopyMeshJobData> m_CopyMeshJobs; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4001150")]
	private JobMerger m_JobMerger; //Field offset: 0x28
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4001151")]
	private bool <disposed>k__BackingField; //Field offset: 0x30

	[Token(Token = "0x17000986")]
	protected private bool disposed
	{
		[Address(RVA = "0x1BCF24C", Offset = "0x1BCF24C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002504")]
		 get { } //Length: 8
		[Address(RVA = "0x1BCF254", Offset = "0x1BCF254", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002505")]
		private set { } //Length: 8
	}

	[Address(RVA = "0x1BCF3E4", Offset = "0x1BCF3E4", Length = "0x15C")]
	[Token(Token = "0x6002508")]
	public JobManager() { }

	[Address(RVA = "0x1BCE858", Offset = "0x1BCE858", Length = "0x58")]
	[Token(Token = "0x60024FE")]
	public void Add(ref NudgeJobData job) { }

	[Address(RVA = "0x1BCE8B0", Offset = "0x1BCE8B0", Length = "0x58")]
	[Token(Token = "0x60024FF")]
	public void Add(ref ConvertMeshJobData job) { }

	[Address(RVA = "0x1BCE908", Offset = "0x1BCE908", Length = "0x58")]
	[Token(Token = "0x6002500")]
	public void Add(ref CopyMeshJobData job) { }

	[Address(RVA = "0x1BCECFC", Offset = "0x1BCECFC", Length = "0x2A8")]
	[Token(Token = "0x6002502")]
	public void CompleteConvertMeshJobs() { }

	[Address(RVA = "0x1BCEFA4", Offset = "0x1BCEFA4", Length = "0x2A8")]
	[Token(Token = "0x6002503")]
	public void CompleteCopyMeshJobs() { }

	[Address(RVA = "0x1BCE960", Offset = "0x1BCE960", Length = "0x2A8")]
	[Token(Token = "0x6002501")]
	public void CompleteNudgeJobs() { }

	[Address(RVA = "0x1BCF25C", Offset = "0x1BCF25C", Length = "0x64")]
	[Token(Token = "0x6002506")]
	public override void Dispose() { }

	[Address(RVA = "0x1BCF2C0", Offset = "0x1BCF2C0", Length = "0xC0")]
	[Token(Token = "0x6002507")]
	protected void Dispose(bool disposing) { }

	[Address(RVA = "0x1BCF24C", Offset = "0x1BCF24C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6002504")]
	protected bool get_disposed() { }

	[Address(RVA = "0x1BCF254", Offset = "0x1BCF254", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6002505")]
	private void set_disposed(bool value) { }

}

