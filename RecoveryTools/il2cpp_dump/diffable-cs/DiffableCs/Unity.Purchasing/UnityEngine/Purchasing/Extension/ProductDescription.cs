namespace UnityEngine.Purchasing.Extension;

[Token(Token = "0x2000129")]
public class ProductDescription
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400028F")]
	private string <storeSpecificId>k__BackingField; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000290")]
	public ProductType type; //Field offset: 0x18
	[CompilerGenerated]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000291")]
	private ProductMetadata <metadata>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000292")]
	private string <receipt>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000293")]
	private string <transactionId>k__BackingField; //Field offset: 0x30

	[Token(Token = "0x1700007C")]
	public private ProductMetadata metadata
	{
		[Address(RVA = "0x18D5330", Offset = "0x18D5330", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600038E")]
		 get { } //Length: 8
		[Address(RVA = "0x18D5338", Offset = "0x18D5338", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600038F")]
		private set { } //Length: 8
	}

	[Token(Token = "0x1700007D")]
	public private string receipt
	{
		[Address(RVA = "0x18D5340", Offset = "0x18D5340", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000390")]
		 get { } //Length: 8
		[Address(RVA = "0x18D5348", Offset = "0x18D5348", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000391")]
		private set { } //Length: 8
	}

	[Token(Token = "0x1700007B")]
	public private string storeSpecificId
	{
		[Address(RVA = "0x18D5320", Offset = "0x18D5320", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600038C")]
		 get { } //Length: 8
		[Address(RVA = "0x18D5328", Offset = "0x18D5328", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600038D")]
		private set { } //Length: 8
	}

	[Token(Token = "0x1700007E")]
	public string transactionId
	{
		[Address(RVA = "0x18D5350", Offset = "0x18D5350", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000392")]
		 get { } //Length: 8
		[Address(RVA = "0x18D5358", Offset = "0x18D5358", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000393")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x18D5254", Offset = "0x18D5254", Length = "0x44")]
	[Token(Token = "0x6000389")]
	public ProductDescription(string id, ProductMetadata metadata, string receipt, string transactionId) { }

	[Address(RVA = "0x18D5298", Offset = "0x18D5298", Length = "0x54")]
	[Token(Token = "0x600038A")]
	public ProductDescription(string id, ProductMetadata metadata, string receipt, string transactionId, ProductType type) { }

	[Address(RVA = "0x18D52EC", Offset = "0x18D52EC", Length = "0x34")]
	[Token(Token = "0x600038B")]
	public ProductDescription(string id, ProductMetadata metadata) { }

	[Address(RVA = "0x18D5330", Offset = "0x18D5330", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600038E")]
	public ProductMetadata get_metadata() { }

	[Address(RVA = "0x18D5340", Offset = "0x18D5340", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000390")]
	public string get_receipt() { }

	[Address(RVA = "0x18D5320", Offset = "0x18D5320", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600038C")]
	public string get_storeSpecificId() { }

	[Address(RVA = "0x18D5350", Offset = "0x18D5350", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000392")]
	public string get_transactionId() { }

	[Address(RVA = "0x18D5338", Offset = "0x18D5338", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600038F")]
	private void set_metadata(ProductMetadata value) { }

	[Address(RVA = "0x18D5348", Offset = "0x18D5348", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000391")]
	private void set_receipt(string value) { }

	[Address(RVA = "0x18D5328", Offset = "0x18D5328", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600038D")]
	private void set_storeSpecificId(string value) { }

	[Address(RVA = "0x18D5358", Offset = "0x18D5358", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000393")]
	public void set_transactionId(string value) { }

	[Address(RVA = "0x18D5360", Offset = "0x18D5360", Length = "0x194")]
	[Token(Token = "0x6000394")]
	public virtual string ToString() { }

}

