namespace UnityEngine.UIElements.Layout;

[Token(Token = "0x20005A0")]
internal struct LayoutNodeData
{
	[Flags]
	[Token(Token = "0x20005A1")]
	public enum FlexStatus
	{
		IsDirty = 1,
		HasNewLayout = 4,
		DependsOnParentSize = 64,
		Fixed = 8,
		MinViolation = 16,
		MaxViolation = 32,
	}

	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400141C")]
	public FixedBuffer2<LayoutValue> ResolvedDimensions; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400141D")]
	private float TargetSize; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x400141E")]
	public int ManagedMeasureFunctionIndex; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400141F")]
	public int ManagedBaselineFunctionIndex; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4001420")]
	public int ManagedOwnerIndex; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4001421")]
	public int LineIndex; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4001422")]
	public LayoutHandle Config; //Field offset: 0x24
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4001423")]
	public LayoutHandle Parent; //Field offset: 0x2C
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x4001424")]
	public LayoutHandle NextChild; //Field offset: 0x34
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4001425")]
	public LayoutList<LayoutHandle> Children; //Field offset: 0x40
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4001426")]
	private FlexStatus Status; //Field offset: 0x50

	[Token(Token = "0x17000A1F")]
	public bool HasNewLayout
	{
		[Address(RVA = "0x1BF137C", Offset = "0x1BF137C", Length = "0xC")]
		[Token(Token = "0x60027A7")]
		 get { } //Length: 12
		[Address(RVA = "0x1BF1404", Offset = "0x1BF1404", Length = "0x20")]
		[Token(Token = "0x60027A8")]
		 set { } //Length: 32
	}

	[Token(Token = "0x17000A20")]
	public bool IsDirty
	{
		[Address(RVA = "0x1BF1298", Offset = "0x1BF1298", Length = "0xC")]
		[Token(Token = "0x60027A9")]
		 get { } //Length: 12
		[Address(RVA = "0x1BF1310", Offset = "0x1BF1310", Length = "0x10")]
		[Token(Token = "0x60027AA")]
		 set { } //Length: 16
	}

	[Address(RVA = "0x1BF137C", Offset = "0x1BF137C", Length = "0xC")]
	[Token(Token = "0x60027A7")]
	public bool get_HasNewLayout() { }

	[Address(RVA = "0x1BF1298", Offset = "0x1BF1298", Length = "0xC")]
	[Token(Token = "0x60027A9")]
	public bool get_IsDirty() { }

	[Address(RVA = "0x1BF1404", Offset = "0x1BF1404", Length = "0x20")]
	[Token(Token = "0x60027A8")]
	public void set_HasNewLayout(bool value) { }

	[Address(RVA = "0x1BF1310", Offset = "0x1BF1310", Length = "0x10")]
	[Token(Token = "0x60027AA")]
	public void set_IsDirty(bool value) { }

}

