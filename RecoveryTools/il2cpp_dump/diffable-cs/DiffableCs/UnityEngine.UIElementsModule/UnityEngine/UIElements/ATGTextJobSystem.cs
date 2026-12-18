namespace UnityEngine.UIElements;

[Token(Token = "0x2000452")]
internal class ATGTextJobSystem
{
	[CompilerGenerated]
	[Token(Token = "0x2000455")]
	private sealed class <>c
	{
		[Token(Token = "0x4000E55")]
		public static readonly <>c <>9; //Field offset: 0x0

		[Address(RVA = "0x1B948BC", Offset = "0x1B948BC", Length = "0x5C")]
		[Token(Token = "0x600202F")]
		private static <>c() { }

		[Address(RVA = "0x1B94918", Offset = "0x1B94918", Length = "0x8")]
		[Token(Token = "0x6002030")]
		public <>c() { }

		[Address(RVA = "0x1B94920", Offset = "0x1B94920", Length = "0x54")]
		[Token(Token = "0x6002031")]
		internal ManagedJobData <.cctor>b__21_0() { }

		[Address(RVA = "0x1B94974", Offset = "0x1B94974", Length = "0x14")]
		[Token(Token = "0x6002032")]
		internal void <.cctor>b__21_1(ManagedJobData inst) { }

	}

	[Token(Token = "0x2000454")]
	private struct GenerateTextJobData : IJobParallelFor
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000E54")]
		public GCHandle managedJobDataHandle; //Field offset: 0x0

		[Address(RVA = "0x1B93450", Offset = "0x1B93450", Length = "0x1B8")]
		[Token(Token = "0x600202E")]
		public override void Execute(int index) { }

	}

	[Token(Token = "0x2000453")]
	private class ManagedJobData
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000E50")]
		public TextElement textElement; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000E51")]
		public MeshGenerationNode node; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000E52")]
		public NativeTextInfo textInfo; //Field offset: 0x20
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000E53")]
		public bool success; //Field offset: 0x30

		[Address(RVA = "0x1B948B4", Offset = "0x1B948B4", Length = "0x8")]
		[Token(Token = "0x600202D")]
		public ManagedJobData() { }

		[Address(RVA = "0x1B9458C", Offset = "0x1B9458C", Length = "0x11C")]
		[Token(Token = "0x600202C")]
		public void Release() { }

	}

	[Token(Token = "0x4000E45")]
	private static ObjectPool<ManagedJobData> s_JobDataPool; //Field offset: 0x0
	[Token(Token = "0x4000E48")]
	private static readonly ProfilerMarker k_GenerateTextMarker; //Field offset: 0x8
	[Token(Token = "0x4000E49")]
	private static readonly ProfilerMarker k_ATGTextJobMarker; //Field offset: 0x10
	[Token(Token = "0x4000E4A")]
	private static readonly bool k_IsMultiThreaded; //Field offset: 0x18
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000E42")]
	private GCHandle textJobDatasHandle; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000E43")]
	private List<ManagedJobData> textJobDatas; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000E44")]
	private bool hasPendingTextWork; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000E46")]
	internal MeshGenerationCallback m_GenerateTextJobifiedCallback; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000E47")]
	internal MeshGenerationCallback m_AddDrawEntriesCallback; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000E4B")]
	private List<Texture2D> atlases; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000E4C")]
	private List<Single> sdfScalesArray; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000E4D")]
	private List<NativeSlice`1<Vertex>> verticesArray; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000E4E")]
	private List<NativeSlice`1<UInt16>> indicesArray; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000E4F")]
	private List<GlyphRenderMode> renderModes; //Field offset: 0x58

	[Address(RVA = "0x1B946A8", Offset = "0x1B946A8", Length = "0x20C")]
	[Token(Token = "0x600202B")]
	private static ATGTextJobSystem() { }

	[Address(RVA = "0x1B92DFC", Offset = "0x1B92DFC", Length = "0x254")]
	[Token(Token = "0x6002026")]
	public ATGTextJobSystem() { }

	[Address(RVA = "0x1B93608", Offset = "0x1B93608", Length = "0x6AC")]
	[Token(Token = "0x6002029")]
	private void AddDrawEntries(MeshGenerationContext mgc, object _) { }

	[Address(RVA = "0x1B93CB4", Offset = "0x1B93CB4", Length = "0x8D8")]
	[Token(Token = "0x600202A")]
	private static void ConvertMeshInfoToUIRVertex(ATGMeshInfo[] meshInfos, TempMeshAllocator alloc, TextElement visualElement, ref List<Texture2D>& atlases, ref List<NativeSlice`1<Vertex>>& verticesArray, ref List<NativeSlice`1<UInt16>>& indicesArray, ref List<GlyphRenderMode>& renderModes, ref List<Single>& sdfScales) { }

	[Address(RVA = "0x1B93050", Offset = "0x1B93050", Length = "0x144")]
	[Token(Token = "0x6002027")]
	public void GenerateText(MeshGenerationContext mgc, TextElement textElement) { }

	[Address(RVA = "0x1B93194", Offset = "0x1B93194", Length = "0x2BC")]
	[Token(Token = "0x6002028")]
	private void GenerateTextJobified(MeshGenerationContext mgc, object _) { }

}

