namespace UnityEngine.Rendering;

[Token(Token = "0x20000DA")]
public struct ShaderDebugPrintInput
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40002B4")]
	private Vector2 <pos>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x40002B5")]
	private bool <leftDown>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	[FieldOffset(Offset = "0x9")]
	[Token(Token = "0x40002B6")]
	private bool <rightDown>k__BackingField; //Field offset: 0x9
	[CompilerGenerated]
	[FieldOffset(Offset = "0xA")]
	[Token(Token = "0x40002B7")]
	private bool <middleDown>k__BackingField; //Field offset: 0xA

	[Token(Token = "0x170000BD")]
	public bool leftDown
	{
		[Address(RVA = "0x18FADC4", Offset = "0x18FADC4", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x6000728")]
		 get { } //Length: 8
		[Address(RVA = "0x18FADCC", Offset = "0x18FADCC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000729")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170000BF")]
	public bool middleDown
	{
		[Address(RVA = "0x18FADE4", Offset = "0x18FADE4", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x600072C")]
		 get { } //Length: 8
		[Address(RVA = "0x18FADEC", Offset = "0x18FADEC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600072D")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170000BC")]
	public Vector2 pos
	{
		[Address(RVA = "0x18FADB4", Offset = "0x18FADB4", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x6000726")]
		 get { } //Length: 8
		[Address(RVA = "0x18FADBC", Offset = "0x18FADBC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000727")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170000BE")]
	public bool rightDown
	{
		[Address(RVA = "0x18FADD4", Offset = "0x18FADD4", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x600072A")]
		 get { } //Length: 8
		[Address(RVA = "0x18FADDC", Offset = "0x18FADDC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600072B")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x18FADC4", Offset = "0x18FADC4", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x6000728")]
	public bool get_leftDown() { }

	[Address(RVA = "0x18FADE4", Offset = "0x18FADE4", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x600072C")]
	public bool get_middleDown() { }

	[Address(RVA = "0x18FADB4", Offset = "0x18FADB4", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x6000726")]
	public Vector2 get_pos() { }

	[Address(RVA = "0x18FADD4", Offset = "0x18FADD4", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x600072A")]
	public bool get_rightDown() { }

	[Address(RVA = "0x18FADCC", Offset = "0x18FADCC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000729")]
	public void set_leftDown(bool value) { }

	[Address(RVA = "0x18FADEC", Offset = "0x18FADEC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600072D")]
	public void set_middleDown(bool value) { }

	[Address(RVA = "0x18FADBC", Offset = "0x18FADBC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000727")]
	public void set_pos(Vector2 value) { }

	[Address(RVA = "0x18FADDC", Offset = "0x18FADDC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600072B")]
	public void set_rightDown(bool value) { }

	[Address(RVA = "0x18FADF4", Offset = "0x18FADF4", Length = "0x1E0")]
	[Token(Token = "0x600072E")]
	public string String() { }

}

