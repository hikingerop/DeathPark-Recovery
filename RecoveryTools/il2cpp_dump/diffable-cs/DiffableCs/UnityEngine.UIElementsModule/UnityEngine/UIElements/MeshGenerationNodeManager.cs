namespace UnityEngine.UIElements;

[Token(Token = "0x20002AF")]
internal class MeshGenerationNodeManager : IDisposable
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000AD5")]
	private List<MeshGenerationNodeImpl> m_Nodes; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000AD6")]
	private int m_UsedCounter; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000AD7")]
	private EntryRecorder m_EntryRecorder; //Field offset: 0x20
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000AD8")]
	private bool <disposed>k__BackingField; //Field offset: 0x28

	[Token(Token = "0x17000392")]
	protected private bool disposed
	{
		[Address(RVA = "0x1CC5544", Offset = "0x1CC5544", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60012BA")]
		 get { } //Length: 8
		[Address(RVA = "0x1CC554C", Offset = "0x1CC554C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60012BB")]
		private set { } //Length: 8
	}

	[Address(RVA = "0x1CC52C8", Offset = "0x1CC52C8", Length = "0x8C")]
	[Token(Token = "0x60012B5")]
	public MeshGenerationNodeManager(EntryRecorder entryRecorder) { }

	[Address(RVA = "0x1CC5354", Offset = "0x1CC5354", Length = "0x15C")]
	[Token(Token = "0x60012B8")]
	private MeshGenerationNodeImpl CreateImpl(Entry parentEntry, bool safe) { }

	[Address(RVA = "0x1CC46EC", Offset = "0x1CC46EC", Length = "0x28")]
	[Token(Token = "0x60012B6")]
	public void CreateNode(Entry parentEntry, out MeshGenerationNode node) { }

	[Address(RVA = "0x1CC475C", Offset = "0x1CC475C", Length = "0x28")]
	[Token(Token = "0x60012B7")]
	public void CreateUnsafeNode(Entry parentEntry, out UnsafeMeshGenerationNode node) { }

	[Address(RVA = "0x1CC5554", Offset = "0x1CC5554", Length = "0x64")]
	[Token(Token = "0x60012BC")]
	public override void Dispose() { }

	[Address(RVA = "0x1CC55B8", Offset = "0x1CC55B8", Length = "0x120")]
	[Token(Token = "0x60012BD")]
	protected void Dispose(bool disposing) { }

	[Address(RVA = "0x1CC5544", Offset = "0x1CC5544", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60012BA")]
	protected bool get_disposed() { }

	[Address(RVA = "0x1CC54B0", Offset = "0x1CC54B0", Length = "0x94")]
	[Token(Token = "0x60012B9")]
	public void ResetAll() { }

	[Address(RVA = "0x1CC554C", Offset = "0x1CC554C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60012BB")]
	private void set_disposed(bool value) { }

}

