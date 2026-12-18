namespace Mono.Security;

[Token(Token = "0x2000006")]
public sealed class PKCS7
{
	[Token(Token = "0x2000007")]
	internal class ContentInfo
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000004")]
		private string contentType; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000005")]
		private ASN1 content; //Field offset: 0x18

		[Token(Token = "0x17000006")]
		public ASN1 ASN1
		{
			[Address(RVA = "0x10F5E84", Offset = "0x10F5E84", Length = "0x4")]
			[Token(Token = "0x6000027")]
			 get { } //Length: 4
		}

		[Token(Token = "0x17000007")]
		public ASN1 Content
		{
			[Address(RVA = "0x10F5F34", Offset = "0x10F5F34", Length = "0x8")]
			[Token(Token = "0x6000028")]
			 get { } //Length: 8
			[Address(RVA = "0x10F5F3C", Offset = "0x10F5F3C", Length = "0x8")]
			[Token(Token = "0x6000029")]
			 set { } //Length: 8
		}

		[Token(Token = "0x17000008")]
		public string ContentType
		{
			[Address(RVA = "0x10F5F44", Offset = "0x10F5F44", Length = "0x8")]
			[Token(Token = "0x600002A")]
			 get { } //Length: 8
			[Address(RVA = "0x10F5F4C", Offset = "0x10F5F4C", Length = "0x8")]
			[Token(Token = "0x600002B")]
			 set { } //Length: 8
		}

		[Address(RVA = "0x10F5C08", Offset = "0x10F5C08", Length = "0x70")]
		[Token(Token = "0x6000023")]
		public ContentInfo() { }

		[Address(RVA = "0x10F5C78", Offset = "0x10F5C78", Length = "0x24")]
		[Token(Token = "0x6000024")]
		public ContentInfo(string oid) { }

		[Address(RVA = "0x10F5C9C", Offset = "0x10F5C9C", Length = "0x68")]
		[Token(Token = "0x6000025")]
		public ContentInfo(Byte[] data) { }

		[Address(RVA = "0x10F5D04", Offset = "0x10F5D04", Length = "0x180")]
		[Token(Token = "0x6000026")]
		public ContentInfo(ASN1 asn1) { }

		[Address(RVA = "0x10F5E84", Offset = "0x10F5E84", Length = "0x4")]
		[Token(Token = "0x6000027")]
		public ASN1 get_ASN1() { }

		[Address(RVA = "0x10F5F34", Offset = "0x10F5F34", Length = "0x8")]
		[Token(Token = "0x6000028")]
		public ASN1 get_Content() { }

		[Address(RVA = "0x10F5F44", Offset = "0x10F5F44", Length = "0x8")]
		[Token(Token = "0x600002A")]
		public string get_ContentType() { }

		[Address(RVA = "0x10F5E88", Offset = "0x10F5E88", Length = "0xAC")]
		[Token(Token = "0x600002C")]
		internal ASN1 GetASN1() { }

		[Address(RVA = "0x10F5F3C", Offset = "0x10F5F3C", Length = "0x8")]
		[Token(Token = "0x6000029")]
		public void set_Content(ASN1 value) { }

		[Address(RVA = "0x10F5F4C", Offset = "0x10F5F4C", Length = "0x8")]
		[Token(Token = "0x600002B")]
		public void set_ContentType(string value) { }

	}

	[Token(Token = "0x2000008")]
	internal class EncryptedData
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000006")]
		private byte _version; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000007")]
		private ContentInfo _content; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000008")]
		private ContentInfo _encryptionAlgorithm; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000009")]
		private Byte[] _encrypted; //Field offset: 0x28

		[Token(Token = "0x1700000A")]
		public Byte[] EncryptedContent
		{
			[Address(RVA = "0x10F621C", Offset = "0x10F621C", Length = "0x74")]
			[Token(Token = "0x6000030")]
			 get { } //Length: 116
		}

		[Token(Token = "0x17000009")]
		public ContentInfo EncryptionAlgorithm
		{
			[Address(RVA = "0x10F6214", Offset = "0x10F6214", Length = "0x8")]
			[Token(Token = "0x600002F")]
			 get { } //Length: 8
		}

		[Address(RVA = "0x10F5F54", Offset = "0x10F5F54", Length = "0x1C")]
		[Token(Token = "0x600002D")]
		public EncryptedData() { }

		[Address(RVA = "0x10F5F70", Offset = "0x10F5F70", Length = "0x2A4")]
		[Token(Token = "0x600002E")]
		public EncryptedData(ASN1 asn1) { }

		[Address(RVA = "0x10F621C", Offset = "0x10F621C", Length = "0x74")]
		[Token(Token = "0x6000030")]
		public Byte[] get_EncryptedContent() { }

		[Address(RVA = "0x10F6214", Offset = "0x10F6214", Length = "0x8")]
		[Token(Token = "0x600002F")]
		public ContentInfo get_EncryptionAlgorithm() { }

	}

	[Token(Token = "0x2000009")]
	internal class SignedData
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400000A")]
		private byte version; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400000B")]
		private string hashAlgorithm; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400000C")]
		private ContentInfo contentInfo; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400000D")]
		private X509CertificateCollection certs; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x400000E")]
		private ArrayList crls; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x400000F")]
		private SignerInfo signerInfo; //Field offset: 0x38
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000010")]
		private bool mda; //Field offset: 0x40

		[Token(Token = "0x1700000B")]
		public X509CertificateCollection Certificates
		{
			[Address(RVA = "0x10F6F1C", Offset = "0x10F6F1C", Length = "0x8")]
			[Token(Token = "0x6000032")]
			 get { } //Length: 8
		}

		[Token(Token = "0x1700000C")]
		public ContentInfo ContentInfo
		{
			[Address(RVA = "0x10F6F24", Offset = "0x10F6F24", Length = "0x8")]
			[Token(Token = "0x6000033")]
			 get { } //Length: 8
		}

		[Token(Token = "0x1700000D")]
		public string HashName
		{
			[Address(RVA = "0x10F6F00", Offset = "0x10F6F00", Length = "0x1C")]
			[Token(Token = "0x6000034")]
			 set { } //Length: 28
		}

		[Token(Token = "0x1700000E")]
		public SignerInfo SignerInfo
		{
			[Address(RVA = "0x10F6F2C", Offset = "0x10F6F2C", Length = "0x8")]
			[Token(Token = "0x6000035")]
			 get { } //Length: 8
		}

		[Address(RVA = "0x10F6290", Offset = "0x10F6290", Length = "0x4C4")]
		[Token(Token = "0x6000031")]
		public SignedData(ASN1 asn1) { }

		[Address(RVA = "0x10F6F1C", Offset = "0x10F6F1C", Length = "0x8")]
		[Token(Token = "0x6000032")]
		public X509CertificateCollection get_Certificates() { }

		[Address(RVA = "0x10F6F24", Offset = "0x10F6F24", Length = "0x8")]
		[Token(Token = "0x6000033")]
		public ContentInfo get_ContentInfo() { }

		[Address(RVA = "0x10F6F2C", Offset = "0x10F6F2C", Length = "0x8")]
		[Token(Token = "0x6000035")]
		public SignerInfo get_SignerInfo() { }

		[Address(RVA = "0x10F6D4C", Offset = "0x10F6D4C", Length = "0x1B4")]
		[Token(Token = "0x6000036")]
		internal string OidToName(string oid) { }

		[Address(RVA = "0x10F6F00", Offset = "0x10F6F00", Length = "0x1C")]
		[Token(Token = "0x6000034")]
		public void set_HashName(string value) { }

	}

	[Token(Token = "0x200000A")]
	internal class SignerInfo
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000011")]
		private byte version; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000012")]
		private string hashAlgorithm; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000013")]
		private ArrayList authenticatedAttributes; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000014")]
		private ArrayList unauthenticatedAttributes; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000015")]
		private Byte[] signature; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000016")]
		private string issuer; //Field offset: 0x38
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000017")]
		private Byte[] serial; //Field offset: 0x40
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000018")]
		private Byte[] ski; //Field offset: 0x48

		[Token(Token = "0x17000011")]
		public ArrayList AuthenticatedAttributes
		{
			[Address(RVA = "0x10F70EC", Offset = "0x10F70EC", Length = "0x8")]
			[Token(Token = "0x600003B")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000012")]
		public string HashName
		{
			[Address(RVA = "0x10F70F4", Offset = "0x10F70F4", Length = "0x8")]
			[Token(Token = "0x600003C")]
			 get { } //Length: 8
			[Address(RVA = "0x10F70FC", Offset = "0x10F70FC", Length = "0x8")]
			[Token(Token = "0x600003D")]
			 set { } //Length: 8
		}

		[Token(Token = "0x1700000F")]
		public string IssuerName
		{
			[Address(RVA = "0x10F7070", Offset = "0x10F7070", Length = "0x8")]
			[Token(Token = "0x6000039")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000010")]
		public Byte[] SerialNumber
		{
			[Address(RVA = "0x10F7078", Offset = "0x10F7078", Length = "0x74")]
			[Token(Token = "0x600003A")]
			 get { } //Length: 116
		}

		[Token(Token = "0x17000013")]
		public Byte[] Signature
		{
			[Address(RVA = "0x10F7104", Offset = "0x10F7104", Length = "0x74")]
			[Token(Token = "0x600003E")]
			 get { } //Length: 116
		}

		[Token(Token = "0x17000014")]
		public ArrayList UnauthenticatedAttributes
		{
			[Address(RVA = "0x10F7178", Offset = "0x10F7178", Length = "0x8")]
			[Token(Token = "0x600003F")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000015")]
		public byte Version
		{
			[Address(RVA = "0x10F7180", Offset = "0x10F7180", Length = "0x8")]
			[Token(Token = "0x6000040")]
			 get { } //Length: 8
		}

		[Address(RVA = "0x10F6CC8", Offset = "0x10F6CC8", Length = "0x84")]
		[Token(Token = "0x6000037")]
		public SignerInfo() { }

		[Address(RVA = "0x10F6958", Offset = "0x10F6958", Length = "0x370")]
		[Token(Token = "0x6000038")]
		public SignerInfo(ASN1 asn1) { }

		[Address(RVA = "0x10F70EC", Offset = "0x10F70EC", Length = "0x8")]
		[Token(Token = "0x600003B")]
		public ArrayList get_AuthenticatedAttributes() { }

		[Address(RVA = "0x10F70F4", Offset = "0x10F70F4", Length = "0x8")]
		[Token(Token = "0x600003C")]
		public string get_HashName() { }

		[Address(RVA = "0x10F7070", Offset = "0x10F7070", Length = "0x8")]
		[Token(Token = "0x6000039")]
		public string get_IssuerName() { }

		[Address(RVA = "0x10F7078", Offset = "0x10F7078", Length = "0x74")]
		[Token(Token = "0x600003A")]
		public Byte[] get_SerialNumber() { }

		[Address(RVA = "0x10F7104", Offset = "0x10F7104", Length = "0x74")]
		[Token(Token = "0x600003E")]
		public Byte[] get_Signature() { }

		[Address(RVA = "0x10F7178", Offset = "0x10F7178", Length = "0x8")]
		[Token(Token = "0x600003F")]
		public ArrayList get_UnauthenticatedAttributes() { }

		[Address(RVA = "0x10F7180", Offset = "0x10F7180", Length = "0x8")]
		[Token(Token = "0x6000040")]
		public byte get_Version() { }

		[Address(RVA = "0x10F70FC", Offset = "0x10F70FC", Length = "0x8")]
		[Token(Token = "0x600003D")]
		public void set_HashName(string value) { }

	}


}

