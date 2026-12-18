namespace UnityEngine.Purchasing.Security;

[Token(Token = "0x200000F")]
internal class PKCS7
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000029")]
	private Asn1Node root; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400002A")]
	private Asn1Node <data>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400002B")]
	private List<SignerInfo> <sinfos>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400002C")]
	private List<X509Cert> <certChain>k__BackingField; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400002D")]
	private bool validStructure; //Field offset: 0x30

	[Token(Token = "0x1700001D")]
	public private List<X509Cert> certChain
	{
		[Address(RVA = "0x18A38FC", Offset = "0x18A38FC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000084")]
		 get { } //Length: 8
		[Address(RVA = "0x18A3904", Offset = "0x18A3904", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000085")]
		private set { } //Length: 8
	}

	[Token(Token = "0x1700001B")]
	public private Asn1Node data
	{
		[Address(RVA = "0x18A38DC", Offset = "0x18A38DC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000080")]
		 get { } //Length: 8
		[Address(RVA = "0x18A38E4", Offset = "0x18A38E4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000081")]
		private set { } //Length: 8
	}

	[Token(Token = "0x1700001C")]
	public private List<SignerInfo> sinfos
	{
		[Address(RVA = "0x18A38EC", Offset = "0x18A38EC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000082")]
		 get { } //Length: 8
		[Address(RVA = "0x18A38F4", Offset = "0x18A38F4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000083")]
		private set { } //Length: 8
	}

	[Address(RVA = "0x18A1DD0", Offset = "0x18A1DD0", Length = "0x2C")]
	[Token(Token = "0x6000086")]
	public PKCS7(Asn1Node node) { }

	[Address(RVA = "0x18A390C", Offset = "0x18A390C", Length = "0x484")]
	[Token(Token = "0x6000087")]
	private void CheckStructure() { }

	[Address(RVA = "0x18A38FC", Offset = "0x18A38FC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000084")]
	public List<X509Cert> get_certChain() { }

	[Address(RVA = "0x18A38DC", Offset = "0x18A38DC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000080")]
	public Asn1Node get_data() { }

	[Address(RVA = "0x18A38EC", Offset = "0x18A38EC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000082")]
	public List<SignerInfo> get_sinfos() { }

	[Address(RVA = "0x18A3904", Offset = "0x18A3904", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000085")]
	private void set_certChain(List<X509Cert> value) { }

	[Address(RVA = "0x18A38E4", Offset = "0x18A38E4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000081")]
	private void set_data(Asn1Node value) { }

	[Address(RVA = "0x18A38F4", Offset = "0x18A38F4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000083")]
	private void set_sinfos(List<SignerInfo> value) { }

}

