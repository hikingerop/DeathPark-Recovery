namespace UnityEngine.Rendering.RenderGraphModule.NativeRenderPassCompiler;

[DefaultMember("Item")]
[Token(Token = "0x2000285")]
public struct FixedAttachmentArray
{
	[Token(Token = "0x4000B59")]
	public static FixedAttachmentArray<DataType> Empty; //Field offset: 0x0
	[Token(Token = "0x4000B5A")]
	public const int MaxAttachments = 8; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000B5B")]
	private DataType a0; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000B5C")]
	private DataType a1; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000B5D")]
	private DataType a2; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000B5E")]
	private DataType a3; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000B5F")]
	private DataType a4; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000B60")]
	private DataType a5; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000B61")]
	private DataType a6; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000B62")]
	private DataType a7; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000B63")]
	private int activeAttachments; //Field offset: 0x0

	[Token(Token = "0x1700022E")]
	public DataType Item
	{
		[Address(RVA = "0xFEDB88", Offset = "0xFEDB88", Length = "0x4C")]
		[Token(Token = "0x60011AB")]
		 get { } //Length: 76
	}

	[Token(Token = "0x1700022D")]
	public int size
	{
		[Address(RVA = "0xFED99C", Offset = "0xFED99C", Length = "0x48")]
		[Token(Token = "0x60011A8")]
		 get { } //Length: 72
	}

	[Address(RVA = "0xFEDBD4", Offset = "0xFEDBD4", Length = "0x100")]
	[Token(Token = "0x60011AC")]
	private static FixedAttachmentArray`1() { }

	[Address(RVA = "0xFED188", Offset = "0xFED188", Length = "0x3F0")]
	[Token(Token = "0x60011A5")]
	public FixedAttachmentArray`1(int numAttachments) { }

	[Address(RVA = "0xFED578", Offset = "0xFED578", Length = "0x1D8")]
	[Token(Token = "0x60011A6")]
	public FixedAttachmentArray`1(DataType[] attachments) { }

	[Address(RVA = "0xFED750", Offset = "0xFED750", Length = "0x24C")]
	[Token(Token = "0x60011A7")]
	public FixedAttachmentArray`1(NativeArray<DataType> attachments) { }

	[Address(RVA = "0xFEDA40", Offset = "0xFEDA40", Length = "0x148")]
	[Token(Token = "0x60011AA")]
	public int Add(in DataType data) { }

	[Address(RVA = "0xFED9E4", Offset = "0xFED9E4", Length = "0x5C")]
	[Token(Token = "0x60011A9")]
	public void Clear() { }

	[Address(RVA = "0xFEDB88", Offset = "0xFEDB88", Length = "0x4C")]
	[Token(Token = "0x60011AB")]
	public DataType get_Item(int index) { }

	[Address(RVA = "0xFED99C", Offset = "0xFED99C", Length = "0x48")]
	[Token(Token = "0x60011A8")]
	public int get_size() { }

}

