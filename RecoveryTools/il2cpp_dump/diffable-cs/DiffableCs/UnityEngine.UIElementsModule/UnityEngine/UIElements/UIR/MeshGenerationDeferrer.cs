namespace UnityEngine.UIElements.UIR;

[Token(Token = "0x2000534")]
internal class MeshGenerationDeferrer : IDisposable
{
	[Token(Token = "0x2000535")]
	private struct CallbackInfo
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001189")]
		public MeshGenerationCallback callback; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400118A")]
		public object userData; //Field offset: 0x8

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4001180")]
	private Queue<CallbackInfo> m_Fork; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4001181")]
	private Queue<CallbackInfo> m_WorkThenFork; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4001182")]
	private Queue<CallbackInfo> m_Work; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4001183")]
	private Queue<CallbackInfo> m_JobDependentFork; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4001184")]
	private Queue<CallbackInfo> m_JobDependentWorkThenFork; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4001185")]
	private Queue<CallbackInfo> m_JobDependentWork; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4001186")]
	private Queue<JobHandle> m_Dependencies; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4001187")]
	private JobMerger m_DependencyMerger; //Field offset: 0x48
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4001188")]
	private bool <disposed>k__BackingField; //Field offset: 0x50

	[Token(Token = "0x17000989")]
	protected private bool disposed
	{
		[Address(RVA = "0x1BCFD5C", Offset = "0x1BCFD5C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002522")]
		 get { } //Length: 8
		[Address(RVA = "0x1BCFD64", Offset = "0x1BCFD64", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002523")]
		private set { } //Length: 8
	}

	[Address(RVA = "0x1BCFE08", Offset = "0x1BCFE08", Length = "0x184")]
	[Token(Token = "0x6002526")]
	public MeshGenerationDeferrer() { }

	[Address(RVA = "0x1BCF7F8", Offset = "0x1BCF7F8", Length = "0x150")]
	[Token(Token = "0x600251F")]
	public void AddMeshGenerationCallback(MeshGenerationCallback callback, object userData, MeshGenerationCallbackType callbackType, bool isJobDependent) { }

	[Address(RVA = "0x1BCF784", Offset = "0x1BCF784", Length = "0x74")]
	[Token(Token = "0x600251E")]
	public void AddMeshGenerationJob(JobHandle jobHandle) { }

	[Address(RVA = "0x1BCFD6C", Offset = "0x1BCFD6C", Length = "0x64")]
	[Token(Token = "0x6002524")]
	public override void Dispose() { }

	[Address(RVA = "0x1BCFDD0", Offset = "0x1BCFDD0", Length = "0x38")]
	[Token(Token = "0x6002525")]
	protected void Dispose(bool disposing) { }

	[Address(RVA = "0x1BCFD5C", Offset = "0x1BCFD5C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6002522")]
	protected bool get_disposed() { }

	[Address(RVA = "0x1BCFBC8", Offset = "0x1BCFBC8", Length = "0x194")]
	[Token(Token = "0x6002521")]
	private static void Invoke(CallbackInfo ci, MeshGenerationContext mgc) { }

	[Address(RVA = "0x1BCF948", Offset = "0x1BCF948", Length = "0x280")]
	[Token(Token = "0x6002520")]
	public void ProcessDeferredWork(MeshGenerationContext meshGenerationContext) { }

	[Address(RVA = "0x1BCFD64", Offset = "0x1BCFD64", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6002523")]
	private void set_disposed(bool value) { }

}

