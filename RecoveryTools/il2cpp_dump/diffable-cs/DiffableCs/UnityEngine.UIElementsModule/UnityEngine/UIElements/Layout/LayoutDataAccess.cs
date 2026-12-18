namespace UnityEngine.UIElements.Layout;

[IsReadOnly]
[RequiredByNativeCode]
[Token(Token = "0x200059A")]
internal struct LayoutDataAccess
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400140A")]
	private readonly int m_Manager; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x400140B")]
	private readonly LayoutDataStore m_Nodes; //Field offset: 0x8
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400140C")]
	private readonly LayoutDataStore m_Configs; //Field offset: 0x18

	[Token(Token = "0x17000A1D")]
	public bool IsValid
	{
		[Address(RVA = "0x1BEF1BC", Offset = "0x1BEF1BC", Length = "0x20")]
		[Token(Token = "0x6002787")]
		 get { } //Length: 32
	}

	[Address(RVA = "0x1BEE80C", Offset = "0x1BEE80C", Length = "0x10")]
	[Token(Token = "0x6002788")]
	internal LayoutDataAccess(int manager, LayoutDataStore nodes, LayoutDataStore configs) { }

	[Address(RVA = "0x1BEF1BC", Offset = "0x1BEF1BC", Length = "0x20")]
	[Token(Token = "0x6002787")]
	public bool get_IsValid() { }

	[Address(RVA = "0x1BF2A24", Offset = "0x1BF2A24", Length = "0x74")]
	[Token(Token = "0x6002793")]
	public LayoutBaselineFunction GetBaselineFunction(LayoutHandle handle) { }

	[Address(RVA = "0x1BF27A0", Offset = "0x1BF27A0", Length = "0x54")]
	[Token(Token = "0x600278D")]
	public LayoutComputedData GetComputedData(LayoutHandle handle) { }

	[Address(RVA = "0x1BF27F4", Offset = "0x1BF27F4", Length = "0x50")]
	[Token(Token = "0x600278E")]
	public LayoutConfigData GetConfigData(LayoutHandle handle) { }

	[Address(RVA = "0x1BF2844", Offset = "0x1BF2844", Length = "0x74")]
	[Token(Token = "0x600278F")]
	public LayoutMeasureFunction GetMeasureFunction(LayoutHandle handle) { }

	[Address(RVA = "0x1BF26FC", Offset = "0x1BF26FC", Length = "0x50")]
	[Token(Token = "0x600278B")]
	public LayoutNodeData GetNodeData(LayoutHandle handle) { }

	[Address(RVA = "0x1BF2934", Offset = "0x1BF2934", Length = "0x74")]
	[Token(Token = "0x6002791")]
	public VisualElement GetOwner(LayoutHandle handle) { }

	[Address(RVA = "0x1BF274C", Offset = "0x1BF274C", Length = "0x54")]
	[Token(Token = "0x600278C")]
	public LayoutStyleData GetStyleData(LayoutHandle handle) { }

	[Address(RVA = "0xF2CEE0", Offset = "0xF2CEE0", Length = "0x28")]
	[Token(Token = "0x600278A")]
	private T GetTypedConfigDataRef(LayoutHandle handle, LayoutConfigDataType type) { }

	[Address(RVA = "0xF2CF08", Offset = "0xF2CF08", Length = "0x28")]
	[Token(Token = "0x6002789")]
	private T GetTypedNodeDataRef(LayoutHandle handle, LayoutNodeDataType type) { }

	[Address(RVA = "0x1BF28B8", Offset = "0x1BF28B8", Length = "0x7C")]
	[Token(Token = "0x6002790")]
	public void SetMeasureFunction(LayoutHandle handle, LayoutMeasureFunction value) { }

	[Address(RVA = "0x1BF29A8", Offset = "0x1BF29A8", Length = "0x7C")]
	[Token(Token = "0x6002792")]
	public void SetOwner(LayoutHandle handle, VisualElement value) { }

}

