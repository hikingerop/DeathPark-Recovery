namespace UnityEngine.Rendering;

[DefaultMember("Item")]
[Token(Token = "0x2000309")]
public struct AttachmentIndexArray
{
	[Token(Token = "0x40008DD")]
	public static AttachmentIndexArray Emtpy; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40008DE")]
	private int a0; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x40008DF")]
	private int a1; //Field offset: 0x4
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x40008E0")]
	private int a2; //Field offset: 0x8
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x40008E1")]
	private int a3; //Field offset: 0xC
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40008E2")]
	private int a4; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x40008E3")]
	private int a5; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40008E4")]
	private int a6; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x40008E5")]
	private int a7; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40008E6")]
	private int activeAttachments; //Field offset: 0x20

	[Token(Token = "0x17000297")]
	public int Item
	{
		[Address(RVA = "0x1A61870", Offset = "0x1A61870", Length = "0xB8")]
		[Token(Token = "0x600115D")]
		 get { } //Length: 184
		[Address(RVA = "0x1A61928", Offset = "0x1A61928", Length = "0xB8")]
		[Token(Token = "0x600115E")]
		 set { } //Length: 184
	}

	[Token(Token = "0x17000298")]
	public int Length
	{
		[Address(RVA = "0x1A619E0", Offset = "0x1A619E0", Length = "0x8")]
		[Token(Token = "0x600115F")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1A619E8", Offset = "0x1A619E8", Length = "0x50")]
	[Token(Token = "0x6001160")]
	private static AttachmentIndexArray() { }

	[Address(RVA = "0x1A617DC", Offset = "0x1A617DC", Length = "0x94")]
	[Token(Token = "0x600115C")]
	public AttachmentIndexArray(int numAttachments) { }

	[Address(RVA = "0x1A61870", Offset = "0x1A61870", Length = "0xB8")]
	[Token(Token = "0x600115D")]
	public int get_Item(int index) { }

	[Address(RVA = "0x1A619E0", Offset = "0x1A619E0", Length = "0x8")]
	[Token(Token = "0x600115F")]
	public int get_Length() { }

	[Address(RVA = "0x1A61928", Offset = "0x1A61928", Length = "0xB8")]
	[Token(Token = "0x600115E")]
	public void set_Item(int index, int value) { }

}

