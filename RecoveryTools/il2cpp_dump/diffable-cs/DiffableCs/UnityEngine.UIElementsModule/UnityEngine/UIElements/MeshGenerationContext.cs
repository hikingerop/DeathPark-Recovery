namespace UnityEngine.UIElements;

[Token(Token = "0x20002AA")]
public class MeshGenerationContext
{
	[Flags]
	[Token(Token = "0x20002AB")]
	public enum MeshFlags
	{
		None = 0,
		SkipDynamicAtlas = 2,
		IsUsingVectorImageGradients = 4,
		SliceTiled = 8,
	}

	[Token(Token = "0x4000AC7")]
	private static readonly ProfilerMarker k_AllocateMarker; //Field offset: 0x0
	[Token(Token = "0x4000AC8")]
	private static readonly ProfilerMarker k_DrawVectorImageMarker; //Field offset: 0x8
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000ABE")]
	private VisualElement <visualElement>k__BackingField; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000ABF")]
	private Painter2D m_Painter2D; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000AC0")]
	private MeshWriteDataPool m_MeshWriteDataPool; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000AC1")]
	private TempMeshAllocatorImpl m_Allocator; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000AC2")]
	private MeshGenerationDeferrer m_MeshGenerationDeferrer; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000AC3")]
	private MeshGenerationNodeManager m_MeshGenerationNodeManager; //Field offset: 0x38
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000AC4")]
	private IMeshGenerator <meshGenerator>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000AC5")]
	private EntryRecorder <entryRecorder>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000AC6")]
	private Entry <parentEntry>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000AC9")]
	private bool <disposed>k__BackingField; //Field offset: 0x58

	[Token(Token = "0x17000390")]
	internal bool disposed
	{
		[Address(RVA = "0x1CC4A80", Offset = "0x1CC4A80", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600129C")]
		internal get { } //Length: 8
		[Address(RVA = "0x1CC4A88", Offset = "0x1CC4A88", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600129D")]
		private set { } //Length: 8
	}

	[Token(Token = "0x1700038E")]
	internal EntryRecorder entryRecorder
	{
		[Address(RVA = "0x1CC45CC", Offset = "0x1CC45CC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001290")]
		internal get { } //Length: 8
		[Address(RVA = "0x1CC45D4", Offset = "0x1CC45D4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001291")]
		private set { } //Length: 8
	}

	[Token(Token = "0x1700038C")]
	internal bool hasPainter2D
	{
		[Address(RVA = "0x1CC45AC", Offset = "0x1CC45AC", Length = "0x10")]
		[Token(Token = "0x600128D")]
		internal get { } //Length: 16
	}

	[Token(Token = "0x1700038D")]
	internal IMeshGenerator meshGenerator
	{
		[Address(RVA = "0x1CC45BC", Offset = "0x1CC45BC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600128E")]
		internal get { } //Length: 8
		[Address(RVA = "0x1CC45C4", Offset = "0x1CC45C4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600128F")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x1700038B")]
	public Painter2D painter2D
	{
		[Address(RVA = "0x1CC43F4", Offset = "0x1CC43F4", Length = "0xB8")]
		[Token(Token = "0x600128C")]
		 get { } //Length: 184
	}

	[Token(Token = "0x1700038F")]
	internal Entry parentEntry
	{
		[Address(RVA = "0x1CC45DC", Offset = "0x1CC45DC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001292")]
		internal get { } //Length: 8
		[Address(RVA = "0x1CC45E4", Offset = "0x1CC45E4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001293")]
		private set { } //Length: 8
	}

	[Token(Token = "0x1700038A")]
	public private VisualElement visualElement
	{
		[Address(RVA = "0x1CC43E4", Offset = "0x1CC43E4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600128A")]
		 get { } //Length: 8
		[Address(RVA = "0x1CC43EC", Offset = "0x1CC43EC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600128B")]
		private set { } //Length: 8
	}

	[Address(RVA = "0x1CC4C10", Offset = "0x1CC4C10", Length = "0xB8")]
	[Token(Token = "0x60012A0")]
	private static MeshGenerationContext() { }

	[Address(RVA = "0x1CC45EC", Offset = "0x1CC45EC", Length = "0xA0")]
	[Token(Token = "0x6001294")]
	internal MeshGenerationContext(MeshWriteDataPool meshWriteDataPool, EntryRecorder entryRecorder, TempMeshAllocatorImpl allocator, MeshGenerationDeferrer meshGenerationDeferrer, MeshGenerationNodeManager meshGenerationNodeManager) { }

	[Address(RVA = "0x1CC479C", Offset = "0x1CC479C", Length = "0x1C")]
	[Token(Token = "0x6001299")]
	internal void AddMeshGenerationCallback(MeshGenerationCallback callback, object userData, MeshGenerationCallbackType callbackType, bool isJobDependent) { }

	[Address(RVA = "0x1CC4784", Offset = "0x1CC4784", Length = "0x18")]
	[Token(Token = "0x6001298")]
	public void AddMeshGenerationJob(JobHandle jobHandle) { }

	[Address(RVA = "0x1CC47B8", Offset = "0x1CC47B8", Length = "0x190")]
	[Token(Token = "0x600129A")]
	internal void Begin(Entry parentEntry, VisualElement ve) { }

	[Address(RVA = "0x1CC4A90", Offset = "0x1CC4A90", Length = "0x64")]
	[Token(Token = "0x600129E")]
	internal void Dispose() { }

	[Address(RVA = "0x1CC4AF4", Offset = "0x1CC4AF4", Length = "0xB8")]
	[Token(Token = "0x600129F")]
	private void Dispose(bool disposing) { }

	[Address(RVA = "0x1CC4948", Offset = "0x1CC4948", Length = "0x120")]
	[Token(Token = "0x600129B")]
	internal void End() { }

	[Address(RVA = "0x1CC4A80", Offset = "0x1CC4A80", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600129C")]
	internal bool get_disposed() { }

	[Address(RVA = "0x1CC45CC", Offset = "0x1CC45CC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001290")]
	internal EntryRecorder get_entryRecorder() { }

	[Address(RVA = "0x1CC45AC", Offset = "0x1CC45AC", Length = "0x10")]
	[Token(Token = "0x600128D")]
	internal bool get_hasPainter2D() { }

	[Address(RVA = "0x1CC45BC", Offset = "0x1CC45BC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600128E")]
	internal IMeshGenerator get_meshGenerator() { }

	[Address(RVA = "0x1CC43F4", Offset = "0x1CC43F4", Length = "0xB8")]
	[Token(Token = "0x600128C")]
	public Painter2D get_painter2D() { }

	[Address(RVA = "0x1CC45DC", Offset = "0x1CC45DC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001292")]
	internal Entry get_parentEntry() { }

	[Address(RVA = "0x1CC43E4", Offset = "0x1CC43E4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600128A")]
	public VisualElement get_visualElement() { }

	[Address(RVA = "0x1CC468C", Offset = "0x1CC468C", Length = "0x18")]
	[Token(Token = "0x6001295")]
	public void GetTempMeshAllocator(out TempMeshAllocator allocator) { }

	[Address(RVA = "0x1CC46A4", Offset = "0x1CC46A4", Length = "0x48")]
	[Token(Token = "0x6001296")]
	public void InsertMeshGenerationNode(out MeshGenerationNode node) { }

	[Address(RVA = "0x1CC4714", Offset = "0x1CC4714", Length = "0x48")]
	[Token(Token = "0x6001297")]
	internal void InsertUnsafeMeshGenerationNode(out UnsafeMeshGenerationNode node) { }

	[Address(RVA = "0x1CC4A88", Offset = "0x1CC4A88", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600129D")]
	private void set_disposed(bool value) { }

	[Address(RVA = "0x1CC45D4", Offset = "0x1CC45D4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001291")]
	private void set_entryRecorder(EntryRecorder value) { }

	[Address(RVA = "0x1CC45C4", Offset = "0x1CC45C4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600128F")]
	internal void set_meshGenerator(IMeshGenerator value) { }

	[Address(RVA = "0x1CC45E4", Offset = "0x1CC45E4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001293")]
	private void set_parentEntry(Entry value) { }

	[Address(RVA = "0x1CC43EC", Offset = "0x1CC43EC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600128B")]
	private void set_visualElement(VisualElement value) { }

}

