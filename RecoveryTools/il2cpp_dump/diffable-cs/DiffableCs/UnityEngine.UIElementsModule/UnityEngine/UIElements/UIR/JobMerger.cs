namespace UnityEngine.UIElements.UIR;

[Token(Token = "0x200052E")]
internal class JobMerger : IDisposable
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4001175")]
	private NativeArray<JobHandle> m_Jobs; //Field offset: 0x10
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4001176")]
	private int m_JobCount; //Field offset: 0x20
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4001177")]
	private bool <disposed>k__BackingField; //Field offset: 0x24

	[Token(Token = "0x17000987")]
	protected private bool disposed
	{
		[Address(RVA = "0x1BCF5F8", Offset = "0x1BCF5F8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600250C")]
		 get { } //Length: 8
		[Address(RVA = "0x1BCF600", Offset = "0x1BCF600", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600250D")]
		private set { } //Length: 8
	}

	[Address(RVA = "0x1BCF540", Offset = "0x1BCF540", Length = "0xB8")]
	[Token(Token = "0x6002509")]
	public JobMerger(int capacity) { }

	[Address(RVA = "0x1BCEC08", Offset = "0x1BCEC08", Length = "0x6C")]
	[Token(Token = "0x600250A")]
	public void Add(JobHandle job) { }

	[Address(RVA = "0x1BCF380", Offset = "0x1BCF380", Length = "0x64")]
	[Token(Token = "0x600250E")]
	public override void Dispose() { }

	[Address(RVA = "0x1BCF608", Offset = "0x1BCF608", Length = "0x64")]
	[Token(Token = "0x600250F")]
	protected void Dispose(bool disposing) { }

	[Address(RVA = "0x1BCF5F8", Offset = "0x1BCF5F8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600250C")]
	protected bool get_disposed() { }

	[Address(RVA = "0x1BCEC74", Offset = "0x1BCEC74", Length = "0x88")]
	[Token(Token = "0x600250B")]
	public JobHandle MergeAndReset() { }

	[Address(RVA = "0x1BCF600", Offset = "0x1BCF600", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600250D")]
	private void set_disposed(bool value) { }

}

