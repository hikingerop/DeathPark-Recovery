namespace UnityEngine.UIElements.UIR;

[Token(Token = "0x2000526")]
internal class EntryRecorder
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4001139")]
	private EntryPool m_EntryPool; //Field offset: 0x10

	[Address(RVA = "0x1BCCD18", Offset = "0x1BCCD18", Length = "0x7C")]
	[Token(Token = "0x60024D2")]
	public EntryRecorder(EntryPool entryPool) { }

	[Address(RVA = "0x1BCDDD8", Offset = "0x1BCDDD8", Length = "0x94")]
	[Token(Token = "0x60024E9")]
	private static void Append(Entry parentEntry, Entry entry) { }

	[Address(RVA = "0x1BCCE18", Offset = "0x1BCCE18", Length = "0x268")]
	[Token(Token = "0x60024E8")]
	private static void AppendMeshEntry(Entry parentEntry, Entry entry) { }

	[Address(RVA = "0x1BCD37C", Offset = "0x1BCD37C", Length = "0xB0")]
	[Token(Token = "0x60024D9")]
	public void BeginStencilMask(Entry parentEntry) { }

	[Address(RVA = "0x1BCDA5C", Offset = "0x1BCDA5C", Length = "0xB0")]
	[Token(Token = "0x60024E3")]
	public void BlitAndPopRenderTexture(Entry parentEntry) { }

	[Address(RVA = "0x1BCDC74", Offset = "0x1BCDC74", Length = "0xB0")]
	[Token(Token = "0x60024E6")]
	public void CutRenderChain(Entry parentEntry) { }

	[Address(RVA = "0x1BCD2CC", Offset = "0x1BCD2CC", Length = "0xB0")]
	[Token(Token = "0x60024D8")]
	public void DrawChildren(Entry parentEntry) { }

	[Address(RVA = "0x1BCD198", Offset = "0x1BCD198", Length = "0x70")]
	[Token(Token = "0x60024D6")]
	public void DrawGradients(Entry parentEntry, NativeSlice<Vertex> vertices, NativeSlice<UInt16> indices, VectorImage gradientsOwner) { }

	[Address(RVA = "0x1BCD208", Offset = "0x1BCD208", Length = "0xC4")]
	[Token(Token = "0x60024D7")]
	public void DrawImmediate(Entry parentEntry, Action callback, bool cullingEnabled) { }

	[Address(RVA = "0x1BCCD94", Offset = "0x1BCCD94", Length = "0x84")]
	[Token(Token = "0x60024D3")]
	public void DrawMesh(Entry parentEntry, NativeSlice<Vertex> vertices, NativeSlice<UInt16> indices, Texture texture, bool skipAtlas) { }

	[Address(RVA = "0x1BCD080", Offset = "0x1BCD080", Length = "0x8C")]
	[Token(Token = "0x60024D4")]
	public void DrawRasterText(Entry parentEntry, NativeSlice<Vertex> vertices, NativeSlice<UInt16> indices, Texture texture, bool multiChannel) { }

	[Address(RVA = "0x1BCD10C", Offset = "0x1BCD10C", Length = "0x8C")]
	[Token(Token = "0x60024D5")]
	public void DrawSdfText(Entry parentEntry, NativeSlice<Vertex> vertices, NativeSlice<UInt16> indices, Texture texture, float scale, float sharpness) { }

	[Address(RVA = "0x1BCD42C", Offset = "0x1BCD42C", Length = "0xB0")]
	[Token(Token = "0x60024DA")]
	public void EndStencilMask(Entry parentEntry) { }

	[Address(RVA = "0x1BCDD24", Offset = "0x1BCDD24", Length = "0xB4")]
	[Token(Token = "0x60024E7")]
	public Entry InsertPlaceholder(Entry parentEntry) { }

	[Address(RVA = "0x1BCD63C", Offset = "0x1BCD63C", Length = "0xB0")]
	[Token(Token = "0x60024DD")]
	public void PopClippingRect(Entry parentEntry) { }

	[Address(RVA = "0x1BCDBC4", Offset = "0x1BCDBC4", Length = "0xB0")]
	[Token(Token = "0x60024E5")]
	public void PopDefaultMaterial(Entry parentEntry) { }

	[Address(RVA = "0x1BCD8FC", Offset = "0x1BCD8FC", Length = "0xB0")]
	[Token(Token = "0x60024E1")]
	public void PopGroupMatrix(Entry parentEntry) { }

	[Address(RVA = "0x1BCD79C", Offset = "0x1BCD79C", Length = "0xB0")]
	[Token(Token = "0x60024DF")]
	public void PopScissors(Entry parentEntry) { }

	[Address(RVA = "0x1BCD4DC", Offset = "0x1BCD4DC", Length = "0xB0")]
	[Token(Token = "0x60024DB")]
	public void PopStencilMask(Entry parentEntry) { }

	[Address(RVA = "0x1BCD58C", Offset = "0x1BCD58C", Length = "0xB0")]
	[Token(Token = "0x60024DC")]
	public void PushClippingRect(Entry parentEntry) { }

	[Address(RVA = "0x1BCDB0C", Offset = "0x1BCDB0C", Length = "0xB8")]
	[Token(Token = "0x60024E4")]
	public void PushDefaultMaterial(Entry parentEntry, Material material) { }

	[Address(RVA = "0x1BCD84C", Offset = "0x1BCD84C", Length = "0xB0")]
	[Token(Token = "0x60024E0")]
	public void PushGroupMatrix(Entry parentEntry) { }

	[Address(RVA = "0x1BCD9AC", Offset = "0x1BCD9AC", Length = "0xB0")]
	[Token(Token = "0x60024E2")]
	public void PushRenderTexture(Entry parentEntry) { }

	[Address(RVA = "0x1BCD6EC", Offset = "0x1BCD6EC", Length = "0xB0")]
	[Token(Token = "0x60024DE")]
	public void PushScissors(Entry parentEntry) { }

}

