namespace UnityEngine.Rendering.RenderGraphModule.NativeRenderPassCompiler;

[DefaultMember("Item")]
[Token(Token = "0x200029A")]
internal class ResourcesData
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000C01")]
	public NativeList<ResourceUnversionedData>[] unversionedData; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000C02")]
	public NativeList<ResourceVersionedData>[] versionedData; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000C03")]
	public NativeList<ResourceReaderData>[] readerData; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000C04")]
	public Int32[] MaxVersions; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000C05")]
	public Int32[] MaxReaders; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000C06")]
	public DynamicArray<Name>[] resourceNames; //Field offset: 0x38

	[Token(Token = "0x1700022F")]
	public ResourceVersionedData Item
	{
		[Address(RVA = "0x198A5BC", Offset = "0x198A5BC", Length = "0x158")]
		[Token(Token = "0x6001201")]
		 get { } //Length: 344
	}

	[Address(RVA = "0x198BDEC", Offset = "0x198BDEC", Length = "0x1C0")]
	[Token(Token = "0x60011FB")]
	public ResourcesData() { }

	[Address(RVA = "0xF4F4A0", Offset = "0xF4F4A0", Length = "0xBC")]
	[Token(Token = "0x60011FD")]
	private void AllocateAndResizeNativeListIfNeeded(ref NativeList<T>& nativeList, int size, NativeArrayOptions options) { }

	[Address(RVA = "0x198BFAC", Offset = "0x198BFAC", Length = "0x16C")]
	[Token(Token = "0x60011FC")]
	public void Clear() { }

	[Address(RVA = "0x198CB18", Offset = "0x198CB18", Length = "0x134")]
	[Token(Token = "0x6001202")]
	public void Dispose() { }

	[Address(RVA = "0x198A5BC", Offset = "0x198A5BC", Length = "0x158")]
	[Token(Token = "0x6001201")]
	public ResourceVersionedData get_Item(ResourceHandle h) { }

	[Address(RVA = "0x198C934", Offset = "0x198C934", Length = "0xC0")]
	[Token(Token = "0x60011FF")]
	public int Index(ResourceHandle h) { }

	[Address(RVA = "0x198C9F4", Offset = "0x198C9F4", Length = "0x124")]
	[Token(Token = "0x6001200")]
	public int IndexReader(ResourceHandle h, int readerID) { }

	[Address(RVA = "0x198C118", Offset = "0x198C118", Length = "0x81C")]
	[Token(Token = "0x60011FE")]
	public void Initialize(RenderGraphResourceRegistry resources) { }

}

