namespace Unity.Profiling;

[Token(Token = "0x200002A")]
public struct DebugScreenCapture
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400006B")]
	private NativeArray<Byte> <RawImageDataReference>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400006C")]
	private TextureFormat <ImageFormat>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x400006D")]
	private int <Width>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400006E")]
	private int <Height>k__BackingField; //Field offset: 0x18

	[Token(Token = "0x17000011")]
	public int Height
	{
		[Address(RVA = "0x19EEC74", Offset = "0x19EEC74", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000075")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700000F")]
	public TextureFormat ImageFormat
	{
		[Address(RVA = "0x19EEC64", Offset = "0x19EEC64", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000073")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700000E")]
	public NativeArray<Byte> RawImageDataReference
	{
		[Address(RVA = "0x19EEC5C", Offset = "0x19EEC5C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000072")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000010")]
	public int Width
	{
		[Address(RVA = "0x19EEC6C", Offset = "0x19EEC6C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000074")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x19EEC74", Offset = "0x19EEC74", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000075")]
	public void set_Height(int value) { }

	[Address(RVA = "0x19EEC64", Offset = "0x19EEC64", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000073")]
	public void set_ImageFormat(TextureFormat value) { }

	[Address(RVA = "0x19EEC5C", Offset = "0x19EEC5C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000072")]
	public void set_RawImageDataReference(NativeArray<Byte> value) { }

	[Address(RVA = "0x19EEC6C", Offset = "0x19EEC6C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000074")]
	public void set_Width(int value) { }

}

