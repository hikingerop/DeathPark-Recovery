namespace UnityEngine.UIElements;

[Token(Token = "0x200045C")]
internal class UITKTextJobSystem
{
	[CompilerGenerated]
	[Token(Token = "0x2000460")]
	private sealed class <>c
	{
		[Token(Token = "0x4000E8E")]
		public static readonly <>c <>9; //Field offset: 0x0

		[Address(RVA = "0x1B9A83C", Offset = "0x1B9A83C", Length = "0x5C")]
		[Token(Token = "0x6002080")]
		private static <>c() { }

		[Address(RVA = "0x1B9A898", Offset = "0x1B9A898", Length = "0x8")]
		[Token(Token = "0x6002081")]
		public <>c() { }

		[Address(RVA = "0x1B9A8A0", Offset = "0x1B9A8A0", Length = "0x54")]
		[Token(Token = "0x6002082")]
		internal ManagedJobData <.cctor>b__25_0() { }

		[Address(RVA = "0x1B9A8F4", Offset = "0x1B9A8F4", Length = "0x14")]
		[Token(Token = "0x6002083")]
		internal void <.cctor>b__25_1(ManagedJobData inst) { }

		[Address(RVA = "0x1B9A908", Offset = "0x1B9A908", Length = "0x68")]
		[Token(Token = "0x6002084")]
		internal List<Material> <.cctor>b__25_2() { }

		[Address(RVA = "0x1B9A970", Offset = "0x1B9A970", Length = "0x98")]
		[Token(Token = "0x6002085")]
		internal void <.cctor>b__25_3(List<Material> list) { }

		[Address(RVA = "0x1B9AA08", Offset = "0x1B9AA08", Length = "0x68")]
		[Token(Token = "0x6002086")]
		internal List<GlyphRenderMode> <.cctor>b__25_4() { }

		[Address(RVA = "0x1B9AA70", Offset = "0x1B9AA70", Length = "0x98")]
		[Token(Token = "0x6002087")]
		internal void <.cctor>b__25_5(List<GlyphRenderMode> list) { }

		[Address(RVA = "0x1B9AB08", Offset = "0x1B9AB08", Length = "0x68")]
		[Token(Token = "0x6002088")]
		internal List<NativeSlice`1<Vertex>> <.cctor>b__25_6() { }

		[Address(RVA = "0x1B9AB70", Offset = "0x1B9AB70", Length = "0x98")]
		[Token(Token = "0x6002089")]
		internal void <.cctor>b__25_7(List<NativeSlice`1<Vertex>> list) { }

		[Address(RVA = "0x1B9AC08", Offset = "0x1B9AC08", Length = "0x68")]
		[Token(Token = "0x600208A")]
		internal List<NativeSlice`1<UInt16>> <.cctor>b__25_8() { }

		[Address(RVA = "0x1B9AC70", Offset = "0x1B9AC70", Length = "0x98")]
		[Token(Token = "0x600208B")]
		internal void <.cctor>b__25_9(List<NativeSlice`1<UInt16>> list) { }

	}

	[Token(Token = "0x200045F")]
	private struct GenerateTextJobData : IJobParallelFor
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000E8C")]
		public GCHandle managedJobDataHandle; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[ReadOnly]
		[Token(Token = "0x4000E8D")]
		public TempMeshAllocator alloc; //Field offset: 0x8

		[Address(RVA = "0x1B9A658", Offset = "0x1B9A658", Length = "0x1E4")]
		[Token(Token = "0x600207F")]
		public override void Execute(int index) { }

	}

	[Token(Token = "0x200045D")]
	private class ManagedJobData
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000E84")]
		public TextElement visualElement; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000E85")]
		public MeshGenerationNode node; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000E86")]
		public List<Material> materials; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000E87")]
		public List<GlyphRenderMode> renderModes; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000E88")]
		public List<NativeSlice`1<Vertex>> vertices; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000E89")]
		public List<NativeSlice`1<UInt16>> indices; //Field offset: 0x38
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000E8A")]
		public bool prepareSuccess; //Field offset: 0x40

		[Address(RVA = "0x1B9A418", Offset = "0x1B9A418", Length = "0x8")]
		[Token(Token = "0x600207D")]
		public ManagedJobData() { }

		[Address(RVA = "0x1B99904", Offset = "0x1B99904", Length = "0x444")]
		[Token(Token = "0x600207C")]
		public void Release() { }

	}

	[Token(Token = "0x200045E")]
	private struct PrepareTextJobData : IJobParallelFor
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000E8B")]
		public GCHandle managedJobDataHandle; //Field offset: 0x0

		[Address(RVA = "0x1B9A420", Offset = "0x1B9A420", Length = "0x238")]
		[Token(Token = "0x600207E")]
		public override void Execute(int index) { }

	}

	[Token(Token = "0x4000E75")]
	private static readonly ProfilerMarker k_ExecuteMarker; //Field offset: 0x0
	[Token(Token = "0x4000E76")]
	private static readonly ProfilerMarker k_UpdateMainThreadMarker; //Field offset: 0x8
	[Token(Token = "0x4000E77")]
	private static readonly ProfilerMarker k_PrepareMainThreadMarker; //Field offset: 0x10
	[Token(Token = "0x4000E78")]
	private static readonly ProfilerMarker k_PrepareJobifiedMarker; //Field offset: 0x18
	[Token(Token = "0x4000E7C")]
	private static ObjectPool<ManagedJobData> s_JobDataPool; //Field offset: 0x20
	[Token(Token = "0x4000E7D")]
	private static ObjectPool<List`1<Material>> s_MaterialsPool; //Field offset: 0x28
	[Token(Token = "0x4000E7E")]
	private static ObjectPool<List`1<GlyphRenderMode>> s_RenderModesPool; //Field offset: 0x30
	[Token(Token = "0x4000E7F")]
	private static ObjectPool<List`1<NativeSlice`1<Vertex>>> s_VerticesPool; //Field offset: 0x38
	[Token(Token = "0x4000E80")]
	private static ObjectPool<List`1<NativeSlice`1<UInt16>>> s_IndicesPool; //Field offset: 0x40
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000E79")]
	private GCHandle textJobDatasHandle; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000E7A")]
	private List<ManagedJobData> textJobDatas; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000E7B")]
	private bool hasPendingTextWork; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000E81")]
	internal MeshGenerationCallback m_PrepareTextJobifiedCallback; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000E82")]
	internal MeshGenerationCallback m_GenerateTextJobifiedCallback; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000E83")]
	internal MeshGenerationCallback m_AddDrawEntriesCallback; //Field offset: 0x38

	[Address(RVA = "0x1B99D48", Offset = "0x1B99D48", Length = "0x6D0")]
	[Token(Token = "0x600207B")]
	private static UITKTextJobSystem() { }

	[Address(RVA = "0x1B96854", Offset = "0x1B96854", Length = "0x140")]
	[Token(Token = "0x6002074")]
	public UITKTextJobSystem() { }

	[Address(RVA = "0x1B9953C", Offset = "0x1B9953C", Length = "0x3C8")]
	[Token(Token = "0x600207A")]
	private void AddDrawEntries(MeshGenerationContext mgc, object _) { }

	[Address(RVA = "0x1B98C6C", Offset = "0x1B98C6C", Length = "0x8D0")]
	[Token(Token = "0x6002079")]
	private static void ConvertMeshInfoToUIRVertex(MeshInfo[] meshInfos, TempMeshAllocator alloc, TextElement visualElement, ref List<Material>& materials, ref List<NativeSlice`1<Vertex>>& verticesArray, ref List<NativeSlice`1<UInt16>>& indicesArray, ref List<GlyphRenderMode>& renderModes) { }

	[Address(RVA = "0x1B96994", Offset = "0x1B96994", Length = "0x11C")]
	[Token(Token = "0x6002076")]
	internal void GenerateText(MeshGenerationContext mgc, TextElement textElement) { }

	[Address(RVA = "0x1B988A4", Offset = "0x1B988A4", Length = "0x3C8")]
	[Token(Token = "0x6002078")]
	private void GenerateTextJobified(MeshGenerationContext mgc, object _) { }

	[Address(RVA = "0x1B98750", Offset = "0x1B98750", Length = "0x1C")]
	[Token(Token = "0x6002075")]
	private static void OnGetManagedJob(ManagedJobData managedJobData) { }

	[Address(RVA = "0x1B9876C", Offset = "0x1B9876C", Length = "0x138")]
	[Token(Token = "0x6002077")]
	internal void PrepareTextJobified(MeshGenerationContext mgc, object _) { }

}

