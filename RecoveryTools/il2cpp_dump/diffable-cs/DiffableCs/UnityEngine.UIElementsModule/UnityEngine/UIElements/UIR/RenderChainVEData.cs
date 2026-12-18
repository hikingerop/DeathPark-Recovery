namespace UnityEngine.UIElements.UIR;

[Token(Token = "0x200054F")]
internal struct RenderChainVEData
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4001266")]
	public VisualElement prev; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4001267")]
	public VisualElement next; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4001268")]
	public VisualElement groupTransformAncestor; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4001269")]
	public VisualElement boneTransformAncestor; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400126A")]
	public VisualElement prevDirty; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400126B")]
	public VisualElement nextDirty; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400126C")]
	public RenderDataFlags flags; //Field offset: 0x30
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x400126D")]
	public int hierarchyDepth; //Field offset: 0x34
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400126E")]
	public RenderDataDirtyTypes dirtiedValues; //Field offset: 0x38
	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x400126F")]
	public uint dirtyID; //Field offset: 0x3C
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4001270")]
	public RenderChainCommand firstHeadCommand; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4001271")]
	public RenderChainCommand lastHeadCommand; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4001272")]
	public RenderChainCommand firstTailCommand; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4001273")]
	public RenderChainCommand lastTailCommand; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4001274")]
	public bool localFlipsWinding; //Field offset: 0x60
	[FieldOffset(Offset = "0x61")]
	[Token(Token = "0x4001275")]
	public bool localTransformScaleZero; //Field offset: 0x61
	[FieldOffset(Offset = "0x62")]
	[Token(Token = "0x4001276")]
	public bool worldFlipsWinding; //Field offset: 0x62
	[FieldOffset(Offset = "0x63")]
	[Token(Token = "0x4001277")]
	public bool worldTransformScaleZero; //Field offset: 0x63
	[FieldOffset(Offset = "0x64")]
	[Token(Token = "0x4001278")]
	public ClipMethod clipMethod; //Field offset: 0x64
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4001279")]
	public int childrenStencilRef; //Field offset: 0x68
	[FieldOffset(Offset = "0x6C")]
	[Token(Token = "0x400127A")]
	public int childrenMaskDepth; //Field offset: 0x6C
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x400127B")]
	public MeshHandle headMesh; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x400127C")]
	public MeshHandle tailMesh; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x400127D")]
	public Matrix4x4 verticesSpace; //Field offset: 0x80
	[FieldOffset(Offset = "0xC0")]
	[Token(Token = "0x400127E")]
	public BMPAlloc transformID; //Field offset: 0xC0
	[FieldOffset(Offset = "0xC8")]
	[Token(Token = "0x400127F")]
	public BMPAlloc clipRectID; //Field offset: 0xC8
	[FieldOffset(Offset = "0xD0")]
	[Token(Token = "0x4001280")]
	public BMPAlloc opacityID; //Field offset: 0xD0
	[FieldOffset(Offset = "0xD8")]
	[Token(Token = "0x4001281")]
	public BMPAlloc textCoreSettingsID; //Field offset: 0xD8
	[FieldOffset(Offset = "0xE0")]
	[Token(Token = "0x4001282")]
	public BMPAlloc colorID; //Field offset: 0xE0
	[FieldOffset(Offset = "0xE8")]
	[Token(Token = "0x4001283")]
	public BMPAlloc backgroundColorID; //Field offset: 0xE8
	[FieldOffset(Offset = "0xF0")]
	[Token(Token = "0x4001284")]
	public BMPAlloc borderLeftColorID; //Field offset: 0xF0
	[FieldOffset(Offset = "0xF8")]
	[Token(Token = "0x4001285")]
	public BMPAlloc borderTopColorID; //Field offset: 0xF8
	[FieldOffset(Offset = "0x100")]
	[Token(Token = "0x4001286")]
	public BMPAlloc borderRightColorID; //Field offset: 0x100
	[FieldOffset(Offset = "0x108")]
	[Token(Token = "0x4001287")]
	public BMPAlloc borderBottomColorID; //Field offset: 0x108
	[FieldOffset(Offset = "0x110")]
	[Token(Token = "0x4001288")]
	public BMPAlloc tintColorID; //Field offset: 0x110
	[FieldOffset(Offset = "0x118")]
	[Token(Token = "0x4001289")]
	public float compositeOpacity; //Field offset: 0x118
	[FieldOffset(Offset = "0x11C")]
	[Token(Token = "0x400128A")]
	public float backgroundAlpha; //Field offset: 0x11C
	[FieldOffset(Offset = "0x120")]
	[Token(Token = "0x400128B")]
	public BasicNode<TextureEntry> textures; //Field offset: 0x120
	[FieldOffset(Offset = "0x128")]
	[Token(Token = "0x400128C")]
	public bool pendingRepaint; //Field offset: 0x128
	[FieldOffset(Offset = "0x129")]
	[Token(Token = "0x400128D")]
	public bool pendingHierarchicalRepaint; //Field offset: 0x129

	[Token(Token = "0x170009AC")]
	public bool hasExtraData
	{
		[Address(RVA = "0x1BDD58C", Offset = "0x1BDD58C", Length = "0xC")]
		[Token(Token = "0x60025DB")]
		 get { } //Length: 12
	}

	[Token(Token = "0x170009AD")]
	public bool hasExtraMeshes
	{
		[Address(RVA = "0x1BDD598", Offset = "0x1BDD598", Length = "0xC")]
		[Token(Token = "0x60025DC")]
		 get { } //Length: 12
	}

	[Token(Token = "0x170009AA")]
	public bool isGroupTransform
	{
		[Address(RVA = "0x1BDD574", Offset = "0x1BDD574", Length = "0xC")]
		[Token(Token = "0x60025D9")]
		 get { } //Length: 12
	}

	[Token(Token = "0x170009AB")]
	public bool isIgnoringDynamicColorHint
	{
		[Address(RVA = "0x1BDD580", Offset = "0x1BDD580", Length = "0xC")]
		[Token(Token = "0x60025DA")]
		 get { } //Length: 12
	}

	[Token(Token = "0x170009A9")]
	public bool isInChain
	{
		[Address(RVA = "0x1BDD568", Offset = "0x1BDD568", Length = "0xC")]
		[Token(Token = "0x60025D8")]
		 get { } //Length: 12
	}

	[Token(Token = "0x170009A8")]
	public RenderChainCommand lastTailOrHeadCommand
	{
		[Address(RVA = "0x1BDD4D8", Offset = "0x1BDD4D8", Length = "0x18")]
		[Token(Token = "0x60025D5")]
		 get { } //Length: 24
	}

	[Address(RVA = "0x1BDC380", Offset = "0x1BDC380", Length = "0x6C")]
	[Token(Token = "0x60025D6")]
	public static bool AllocatesID(BMPAlloc alloc) { }

	[Address(RVA = "0x1BDD58C", Offset = "0x1BDD58C", Length = "0xC")]
	[Token(Token = "0x60025DB")]
	public bool get_hasExtraData() { }

	[Address(RVA = "0x1BDD598", Offset = "0x1BDD598", Length = "0xC")]
	[Token(Token = "0x60025DC")]
	public bool get_hasExtraMeshes() { }

	[Address(RVA = "0x1BDD574", Offset = "0x1BDD574", Length = "0xC")]
	[Token(Token = "0x60025D9")]
	public bool get_isGroupTransform() { }

	[Address(RVA = "0x1BDD580", Offset = "0x1BDD580", Length = "0xC")]
	[Token(Token = "0x60025DA")]
	public bool get_isIgnoringDynamicColorHint() { }

	[Address(RVA = "0x1BDD568", Offset = "0x1BDD568", Length = "0xC")]
	[Token(Token = "0x60025D8")]
	public bool get_isInChain() { }

	[Address(RVA = "0x1BDD4D8", Offset = "0x1BDD4D8", Length = "0x18")]
	[Token(Token = "0x60025D5")]
	public RenderChainCommand get_lastTailOrHeadCommand() { }

	[Address(RVA = "0x1BDD500", Offset = "0x1BDD500", Length = "0x68")]
	[Token(Token = "0x60025D7")]
	public static bool InheritsID(BMPAlloc alloc) { }

}

