namespace UnityEngine.Rendering;

[Token(Token = "0x2000093")]
public class DebugOverlay
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40001F1")]
	private int <x>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x40001F2")]
	private int <y>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40001F3")]
	private int <overlaySize>k__BackingField; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x40001F4")]
	private int m_InitialPositionX; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40001F5")]
	private int m_ScreenWidth; //Field offset: 0x20

	[Token(Token = "0x17000061")]
	public private int overlaySize
	{
		[Address(RVA = "0x18F2C00", Offset = "0x18F2C00", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60005DA")]
		 get { } //Length: 8
		[Address(RVA = "0x18F2C08", Offset = "0x18F2C08", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60005DB")]
		private set { } //Length: 8
	}

	[Token(Token = "0x1700005F")]
	public private int x
	{
		[Address(RVA = "0x18F2BE0", Offset = "0x18F2BE0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60005D6")]
		 get { } //Length: 8
		[Address(RVA = "0x18F2BE8", Offset = "0x18F2BE8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60005D7")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000060")]
	public private int y
	{
		[Address(RVA = "0x18F2BF0", Offset = "0x18F2BF0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60005D8")]
		 get { } //Length: 8
		[Address(RVA = "0x18F2BF8", Offset = "0x18F2BF8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60005D9")]
		private set { } //Length: 8
	}

	[Address(RVA = "0x18F2CC0", Offset = "0x18F2CC0", Length = "0x8")]
	[Token(Token = "0x60005DF")]
	public DebugOverlay() { }

	[Address(RVA = "0x18F2C00", Offset = "0x18F2C00", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60005DA")]
	public int get_overlaySize() { }

	[Address(RVA = "0x18F2BE0", Offset = "0x18F2BE0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60005D6")]
	public int get_x() { }

	[Address(RVA = "0x18F2BF0", Offset = "0x18F2BF0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60005D8")]
	public int get_y() { }

	[Address(RVA = "0x18F2C20", Offset = "0x18F2C20", Length = "0x70")]
	[Token(Token = "0x60005DD")]
	public Rect Next(float aspect = 1) { }

	[Address(RVA = "0x18F2C08", Offset = "0x18F2C08", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60005DB")]
	private void set_overlaySize(int value) { }

	[Address(RVA = "0x18F2BE8", Offset = "0x18F2BE8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60005D7")]
	private void set_x(int value) { }

	[Address(RVA = "0x18F2BF8", Offset = "0x18F2BF8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60005D9")]
	private void set_y(int value) { }

	[Address(RVA = "0x18F2C90", Offset = "0x18F2C90", Length = "0x30")]
	[Token(Token = "0x60005DE")]
	public void SetViewport(CommandBuffer cmd) { }

	[Address(RVA = "0x18F2C10", Offset = "0x18F2C10", Length = "0x10")]
	[Token(Token = "0x60005DC")]
	public void StartOverlay(int initialX, int initialY, int overlaySize, int screenWidth) { }

}

