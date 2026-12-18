namespace UnityEngine.Rendering.RenderGraphModule.NativeRenderPassCompiler;

[Token(Token = "0x2000283")]
internal class CompilerContextData : IDisposable, ICompiledGraph
{
	[Token(Token = "0x2000284")]
	internal struct NativePassIterator
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000B57")]
		private readonly CompilerContextData m_Ctx; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000B58")]
		private int m_Index; //Field offset: 0x8

		[IsReadOnly]
		[Token(Token = "0x1700022C")]
		public NativePassData Current
		{
			[Address(RVA = "0x197DE88", Offset = "0x197DE88", Length = "0x58")]
			[Token(Token = "0x60011A2")]
			 get { } //Length: 88
		}

		[Address(RVA = "0x197DD80", Offset = "0x197DD80", Length = "0x10")]
		[Token(Token = "0x60011A1")]
		public NativePassIterator(CompilerContextData ctx) { }

		[Address(RVA = "0x197DE88", Offset = "0x197DE88", Length = "0x58")]
		[Token(Token = "0x60011A2")]
		public NativePassData get_Current() { }

		[Address(RVA = "0x197DE7C", Offset = "0x197DE7C", Length = "0xC")]
		[Token(Token = "0x60011A4")]
		public NativePassIterator GetEnumerator() { }

		[Address(RVA = "0x197DEE0", Offset = "0x197DEE0", Length = "0xC8")]
		[Token(Token = "0x60011A3")]
		public bool MoveNext() { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000B4A")]
	public ResourcesData resources; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000B4B")]
	public NativeList<PassData> passData; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000B4C")]
	public Dictionary<Int32, GraphicsFence> fences; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000B4D")]
	public DynamicArray<Name> passNames; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000B4E")]
	public NativeList<PassInputData> inputData; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000B4F")]
	public NativeList<PassOutputData> outputData; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000B50")]
	public NativeList<PassFragmentData> fragmentData; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000B51")]
	public NativeList<ResourceHandle> createData; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000B52")]
	public NativeList<ResourceHandle> destroyData; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000B53")]
	public NativeList<PassRandomWriteData> randomAccessResourceData; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000B54")]
	public NativeList<NativePassData> nativePassData; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000B55")]
	public NativeList<SubPassDescriptor> nativeSubPassData; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000B56")]
	private bool m_AreNativeListsAllocated; //Field offset: 0x70

	[Token(Token = "0x1700022B")]
	public NativePassIterator NativePasses
	{
		[Address(RVA = "0x197DD78", Offset = "0x197DD78", Length = "0x8")]
		[Token(Token = "0x600119C")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x197CD4C", Offset = "0x197CD4C", Length = "0xFC")]
	[Token(Token = "0x600118C")]
	public CompilerContextData() { }

	[Address(RVA = "0x197D650", Offset = "0x197D650", Length = "0x138")]
	[Token(Token = "0x6001194")]
	public bool AddToFragmentList(TextureAccess access, int listFirstIndex, int numItems) { }

	[Address(RVA = "0x197D9F4", Offset = "0x197D9F4", Length = "0x224")]
	[Token(Token = "0x6001199")]
	public bool AddToRandomAccessResourceList(ResourceHandle h, int randomWriteSlotIndex, bool preserveCounterValue, int listFirstIndex, int numItems) { }

	[Address(RVA = "0x197CE48", Offset = "0x197CE48", Length = "0x280")]
	[Token(Token = "0x600118D")]
	private void AllocateNativeDataStructuresIfNeeded(int estimatedNumPasses) { }

	[Address(RVA = "0x197E02C", Offset = "0x197E02C", Length = "0x170")]
	[Token(Token = "0x60011A0")]
	private void Cleanup() { }

	[Address(RVA = "0x197D150", Offset = "0x197D150", Length = "0x1C8")]
	[Token(Token = "0x600118F")]
	public override void Clear() { }

	[Address(RVA = "0x197DCC8", Offset = "0x197DCC8", Length = "0xB0")]
	[Token(Token = "0x600119B")]
	public void CullAllPasses(bool isCulled) { }

	[Address(RVA = "0x197E19C", Offset = "0x197E19C", Length = "0x60")]
	[Token(Token = "0x600119F")]
	public override void Dispose() { }

	[Address(RVA = "0x197DFA8", Offset = "0x197DFA8", Length = "0x84")]
	[Token(Token = "0x600119E")]
	protected virtual void Finalize() { }

	[Address(RVA = "0x197DD78", Offset = "0x197DD78", Length = "0x8")]
	[Token(Token = "0x600119C")]
	public NativePassIterator get_NativePasses() { }

	[Address(RVA = "0x197D788", Offset = "0x197D788", Length = "0x64")]
	[Token(Token = "0x6001195")]
	public Name GetFullPassName(int passId) { }

	[Address(RVA = "0x197DD90", Offset = "0x197DD90", Length = "0xEC")]
	[Token(Token = "0x600119D")]
	internal List<NativePassData> GetNativePasses() { }

	[Address(RVA = "0x197D7EC", Offset = "0x197D7EC", Length = "0x60")]
	[Token(Token = "0x6001196")]
	public string GetPassName(int passId) { }

	[Address(RVA = "0x197D84C", Offset = "0x197D84C", Length = "0xE4")]
	[Token(Token = "0x6001197")]
	public string GetResourceName(ResourceHandle h) { }

	[Address(RVA = "0x197D930", Offset = "0x197D930", Length = "0xC4")]
	[Token(Token = "0x6001198")]
	public string GetResourceVersionedName(ResourceHandle h) { }

	[Address(RVA = "0x197D0C8", Offset = "0x197D0C8", Length = "0x88")]
	[Token(Token = "0x600118E")]
	public void Initialize(RenderGraphResourceRegistry resourceRegistry, int estimatedNumPasses) { }

	[Address(RVA = "0x197D40C", Offset = "0x197D40C", Length = "0x128")]
	[Token(Token = "0x6001192")]
	public ReadOnlySpan<ResourceReaderData> Readers(ResourceHandle h) { }

	[Address(RVA = "0x197D534", Offset = "0x197D534", Length = "0x11C")]
	[Token(Token = "0x6001193")]
	public ResourceReaderData ResourceReader(ResourceHandle h, int i) { }

	[Address(RVA = "0x197DC18", Offset = "0x197DC18", Length = "0xB0")]
	[Token(Token = "0x600119A")]
	public void TagAllPasses(int value) { }

	[Address(RVA = "0x197D318", Offset = "0x197D318", Length = "0xD8")]
	[Token(Token = "0x6001190")]
	public ResourceUnversionedData UnversionedResourceData(ResourceHandle h) { }

	[Address(RVA = "0x197D3F0", Offset = "0x197D3F0", Length = "0x1C")]
	[Token(Token = "0x6001191")]
	public ResourceVersionedData VersionedResourceData(ResourceHandle h) { }

}

