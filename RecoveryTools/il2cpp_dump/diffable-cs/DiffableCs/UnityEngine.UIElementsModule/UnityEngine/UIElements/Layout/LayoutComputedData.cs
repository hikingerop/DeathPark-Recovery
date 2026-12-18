namespace UnityEngine.UIElements.Layout;

[Token(Token = "0x2000592")]
internal struct LayoutComputedData
{
	[CompilerGenerated]
	[Token(Token = "0x2000593")]
	[UnsafeValueType]
	internal struct <Border>e__FixedBuffer
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001402")]
		public float FixedElementField; //Field offset: 0x0

	}

	[CompilerGenerated]
	[Token(Token = "0x2000594")]
	[UnsafeValueType]
	internal struct <Dimensions>e__FixedBuffer
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001403")]
		public float FixedElementField; //Field offset: 0x0

	}

	[CompilerGenerated]
	[Token(Token = "0x2000595")]
	[UnsafeValueType]
	internal struct <Margin>e__FixedBuffer
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001404")]
		public float FixedElementField; //Field offset: 0x0

	}

	[CompilerGenerated]
	[Token(Token = "0x2000596")]
	[UnsafeValueType]
	internal struct <MeasuredDimensions>e__FixedBuffer
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001405")]
		public float FixedElementField; //Field offset: 0x0

	}

	[CompilerGenerated]
	[Token(Token = "0x2000597")]
	[UnsafeValueType]
	internal struct <Padding>e__FixedBuffer
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001406")]
		public float FixedElementField; //Field offset: 0x0

	}

	[CompilerGenerated]
	[Token(Token = "0x2000598")]
	[UnsafeValueType]
	internal struct <Position>e__FixedBuffer
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001407")]
		public float FixedElementField; //Field offset: 0x0

	}

	[FieldOffset(Offset = "0x0")]
	[FixedBuffer(typeof(float), 4)]
	[Token(Token = "0x40013F5")]
	public <Position>e__FixedBuffer Position; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[FixedBuffer(typeof(float), 2)]
	[Token(Token = "0x40013F6")]
	public <Dimensions>e__FixedBuffer Dimensions; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[FixedBuffer(typeof(float), 6)]
	[Token(Token = "0x40013F7")]
	public <Margin>e__FixedBuffer Margin; //Field offset: 0x18
	[FieldOffset(Offset = "0x30")]
	[FixedBuffer(typeof(float), 6)]
	[Token(Token = "0x40013F8")]
	public <Border>e__FixedBuffer Border; //Field offset: 0x30
	[FieldOffset(Offset = "0x48")]
	[FixedBuffer(typeof(float), 6)]
	[Token(Token = "0x40013F9")]
	public <Padding>e__FixedBuffer Padding; //Field offset: 0x48
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x40013FA")]
	public LayoutDirection Direction; //Field offset: 0x60
	[FieldOffset(Offset = "0x64")]
	[Token(Token = "0x40013FB")]
	public uint ComputedFlexBasisGeneration; //Field offset: 0x64
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x40013FC")]
	public float ComputedFlexBasis; //Field offset: 0x68
	[FieldOffset(Offset = "0x6C")]
	[Token(Token = "0x40013FD")]
	public bool HadOverflow; //Field offset: 0x6C
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x40013FE")]
	public uint GenerationCount; //Field offset: 0x70
	[FieldOffset(Offset = "0x74")]
	[Token(Token = "0x40013FF")]
	public LayoutDirection LastParentDirection; //Field offset: 0x74
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4001400")]
	public float LastPointScaleFactor; //Field offset: 0x78
	[FieldOffset(Offset = "0x7C")]
	[FixedBuffer(typeof(float), 2)]
	[Token(Token = "0x4001401")]
	public <MeasuredDimensions>e__FixedBuffer MeasuredDimensions; //Field offset: 0x7C

	[Token(Token = "0x17000A1A")]
	public Single* BorderBuffer
	{
		[Address(RVA = "0x1BF26DC", Offset = "0x1BF26DC", Length = "0x8")]
		[Token(Token = "0x6002784")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000A18")]
	public static LayoutComputedData Default
	{
		[Address(RVA = "0x1BEED54", Offset = "0x1BEED54", Length = "0x130")]
		[Token(Token = "0x6002782")]
		 get { } //Length: 304
	}

	[Token(Token = "0x17000A19")]
	public Single* MarginBuffer
	{
		[Address(RVA = "0x1BF26D4", Offset = "0x1BF26D4", Length = "0x8")]
		[Token(Token = "0x6002783")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000A1B")]
	public Single* PaddingBuffer
	{
		[Address(RVA = "0x1BF26E4", Offset = "0x1BF26E4", Length = "0x8")]
		[Token(Token = "0x6002785")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1BF26DC", Offset = "0x1BF26DC", Length = "0x8")]
	[Token(Token = "0x6002784")]
	public Single* get_BorderBuffer() { }

	[Address(RVA = "0x1BEED54", Offset = "0x1BEED54", Length = "0x130")]
	[Token(Token = "0x6002782")]
	public static LayoutComputedData get_Default() { }

	[Address(RVA = "0x1BF26D4", Offset = "0x1BF26D4", Length = "0x8")]
	[Token(Token = "0x6002783")]
	public Single* get_MarginBuffer() { }

	[Address(RVA = "0x1BF26E4", Offset = "0x1BF26E4", Length = "0x8")]
	[Token(Token = "0x6002785")]
	public Single* get_PaddingBuffer() { }

}

