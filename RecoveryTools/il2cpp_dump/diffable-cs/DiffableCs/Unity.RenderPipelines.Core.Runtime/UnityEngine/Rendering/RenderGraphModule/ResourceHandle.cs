namespace UnityEngine.Rendering.RenderGraphModule;

[Token(Token = "0x200026D")]
internal struct ResourceHandle : IEquatable<ResourceHandle>
{
	[Token(Token = "0x4000ABB")]
	private const uint kValidityMask = 4294901760; //Field offset: 0x0
	[Token(Token = "0x4000ABC")]
	private const uint kIndexMask = 65535; //Field offset: 0x0
	[Token(Token = "0x4000ABF")]
	private static uint s_CurrentValidBit; //Field offset: 0x0
	[Token(Token = "0x4000AC0")]
	private static uint s_SharedResourceValidBit; //Field offset: 0x4
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000ABD")]
	private uint m_Value; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x4000ABE")]
	private int m_Version; //Field offset: 0x4
	[CompilerGenerated]
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000AC1")]
	private RenderGraphResourceType <type>k__BackingField; //Field offset: 0x8

	[Token(Token = "0x17000221")]
	public int index
	{
		[Address(RVA = "0x19784AC", Offset = "0x19784AC", Length = "0x8")]
		[Token(Token = "0x600111C")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000225")]
	public bool IsVersioned
	{
		[Address(RVA = "0x1978624", Offset = "0x1978624", Length = "0x10")]
		[Token(Token = "0x6001127")]
		 get { } //Length: 16
	}

	[Token(Token = "0x17000222")]
	public int iType
	{
		[Address(RVA = "0x19784B4", Offset = "0x19784B4", Length = "0x54")]
		[Token(Token = "0x600111D")]
		 get { } //Length: 84
	}

	[Token(Token = "0x17000224")]
	public private RenderGraphResourceType type
	{
		[Address(RVA = "0x1978518", Offset = "0x1978518", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x6001120")]
		 get { } //Length: 8
		[Address(RVA = "0x1978520", Offset = "0x1978520", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001121")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000223")]
	public int version
	{
		[Address(RVA = "0x1978508", Offset = "0x1978508", Length = "0x8")]
		[Token(Token = "0x600111E")]
		 get { } //Length: 8
		[Address(RVA = "0x1978510", Offset = "0x1978510", Length = "0x8")]
		[Token(Token = "0x600111F")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x19786C4", Offset = "0x19786C4", Length = "0x50")]
	[Token(Token = "0x6001129")]
	private static ResourceHandle() { }

	[Address(RVA = "0x197198C", Offset = "0x197198C", Length = "0xB4")]
	[Token(Token = "0x6001122")]
	internal ResourceHandle(int value, RenderGraphResourceType type, bool shared) { }

	[Address(RVA = "0x197415C", Offset = "0x197415C", Length = "0x70")]
	[Token(Token = "0x6001123")]
	internal ResourceHandle(in ResourceHandle h, int version) { }

	[Address(RVA = "0x1978634", Offset = "0x1978634", Length = "0x90")]
	[Token(Token = "0x6001128")]
	public override bool Equals(ResourceHandle hdl) { }

	[Address(RVA = "0x19784AC", Offset = "0x19784AC", Length = "0x8")]
	[Token(Token = "0x600111C")]
	public int get_index() { }

	[Address(RVA = "0x1978624", Offset = "0x1978624", Length = "0x10")]
	[Token(Token = "0x6001127")]
	public bool get_IsVersioned() { }

	[Address(RVA = "0x19784B4", Offset = "0x19784B4", Length = "0x54")]
	[Token(Token = "0x600111D")]
	public int get_iType() { }

	[Address(RVA = "0x1978518", Offset = "0x1978518", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x6001120")]
	public RenderGraphResourceType get_type() { }

	[Address(RVA = "0x1978508", Offset = "0x1978508", Length = "0x8")]
	[Token(Token = "0x600111E")]
	public int get_version() { }

	[Address(RVA = "0x19785C8", Offset = "0x19785C8", Length = "0x5C")]
	[Token(Token = "0x6001125")]
	public bool IsNull() { }

	[Address(RVA = "0x1978528", Offset = "0x1978528", Length = "0xA0")]
	[Token(Token = "0x6001124")]
	public bool IsValid() { }

	[Address(RVA = "0x19737EC", Offset = "0x19737EC", Length = "0xC0")]
	[Token(Token = "0x6001126")]
	public static void NewFrame(int executionIndex) { }

	[Address(RVA = "0x1978520", Offset = "0x1978520", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001121")]
	private void set_type(RenderGraphResourceType value) { }

	[Address(RVA = "0x1978510", Offset = "0x1978510", Length = "0x8")]
	[Token(Token = "0x600111F")]
	public void set_version(int value) { }

}

