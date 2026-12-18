namespace UnityEngine.UIElements.UIR;

[Token(Token = "0x2000541")]
internal class OpacityIdAccelerator : IDisposable
{
	[Token(Token = "0x2000542")]
	private struct OpacityIdUpdateJob : IJobParallelFor
	{
		[FieldOffset(Offset = "0x0")]
		[NativeDisableContainerSafetyRestriction]
		[Token(Token = "0x40011F0")]
		public NativeSlice<Vertex> oldVerts; //Field offset: 0x0
		[FieldOffset(Offset = "0x10")]
		[NativeDisableContainerSafetyRestriction]
		[Token(Token = "0x40011F1")]
		public NativeSlice<Vertex> newVerts; //Field offset: 0x10
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40011F2")]
		public Color32 opacityData; //Field offset: 0x20

		[Address(RVA = "0x1BD6540", Offset = "0x1BD6540", Length = "0xD8")]
		[Token(Token = "0x6002578")]
		public override void Execute(int i) { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40011ED")]
	private NativeArray<JobHandle> m_Jobs; //Field offset: 0x10
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40011EE")]
	private int m_NextJobIndex; //Field offset: 0x20
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x40011EF")]
	private bool <disposed>k__BackingField; //Field offset: 0x24

	[Token(Token = "0x17000992")]
	protected private bool disposed
	{
		[Address(RVA = "0x1BD63E8", Offset = "0x1BD63E8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002573")]
		 get { } //Length: 8
		[Address(RVA = "0x1BD63F0", Offset = "0x1BD63F0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002574")]
		private set { } //Length: 8
	}

	[Address(RVA = "0x1BD64C8", Offset = "0x1BD64C8", Length = "0x78")]
	[Token(Token = "0x6002577")]
	public OpacityIdAccelerator() { }

	[Address(RVA = "0x1BD6350", Offset = "0x1BD6350", Length = "0x98")]
	[Token(Token = "0x6002572")]
	public void CompleteJobs() { }

	[Address(RVA = "0x1BD625C", Offset = "0x1BD625C", Length = "0xF4")]
	[Token(Token = "0x6002571")]
	public void CreateJob(NativeSlice<Vertex> oldVerts, NativeSlice<Vertex> newVerts, Color32 opacityData, int vertexCount) { }

	[Address(RVA = "0x1BD63F8", Offset = "0x1BD63F8", Length = "0x6C")]
	[Token(Token = "0x6002575")]
	public override void Dispose() { }

	[Address(RVA = "0x1BD6464", Offset = "0x1BD6464", Length = "0x64")]
	[Token(Token = "0x6002576")]
	protected override void Dispose(bool disposing) { }

	[Address(RVA = "0x1BD63E8", Offset = "0x1BD63E8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6002573")]
	protected bool get_disposed() { }

	[Address(RVA = "0x1BD63F0", Offset = "0x1BD63F0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6002574")]
	private void set_disposed(bool value) { }

}

