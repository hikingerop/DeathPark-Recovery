namespace System.Security.Cryptography.X509Certificates;

[Token(Token = "0x20000DB")]
public sealed class PublicKey
{
	[Token(Token = "0x400043E")]
	private static Byte[] Empty; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400043B")]
	private AsnEncodedData _keyValue; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400043C")]
	private AsnEncodedData _params; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400043D")]
	private Oid _oid; //Field offset: 0x20

	[Token(Token = "0x170000CA")]
	public AsnEncodedData EncodedKeyValue
	{
		[Address(RVA = "0x1702AAC", Offset = "0x1702AAC", Length = "0x8")]
		[Token(Token = "0x60004DB")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170000CB")]
	public AsnEncodedData EncodedParameters
	{
		[Address(RVA = "0x1702AB4", Offset = "0x1702AB4", Length = "0x8")]
		[Token(Token = "0x60004DC")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170000CC")]
	public AsymmetricAlgorithm Key
	{
		[Address(RVA = "0x1702ABC", Offset = "0x1702ABC", Length = "0x1A4")]
		[Token(Token = "0x60004DD")]
		 get { } //Length: 420
	}

	[Token(Token = "0x170000CD")]
	public Oid Oid
	{
		[Address(RVA = "0x1703438", Offset = "0x1703438", Length = "0x8")]
		[Token(Token = "0x60004DE")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x17034D4", Offset = "0x17034D4", Length = "0x68")]
	[Token(Token = "0x60004E2")]
	private static PublicKey() { }

	[Address(RVA = "0x1702954", Offset = "0x1702954", Length = "0x158")]
	[Token(Token = "0x60004DA")]
	public PublicKey(Oid oid, AsnEncodedData parameters, AsnEncodedData keyValue) { }

	[Address(RVA = "0x1702FC8", Offset = "0x1702FC8", Length = "0x470")]
	[Token(Token = "0x60004E0")]
	internal static DSA DecodeDSA(Byte[] rawPublicKey, Byte[] rawParameters) { }

	[Address(RVA = "0x1702C60", Offset = "0x1702C60", Length = "0x368")]
	[Token(Token = "0x60004E1")]
	internal static RSA DecodeRSA(Byte[] rawPublicKey) { }

	[Address(RVA = "0x1702AAC", Offset = "0x1702AAC", Length = "0x8")]
	[Token(Token = "0x60004DB")]
	public AsnEncodedData get_EncodedKeyValue() { }

	[Address(RVA = "0x1702AB4", Offset = "0x1702AB4", Length = "0x8")]
	[Token(Token = "0x60004DC")]
	public AsnEncodedData get_EncodedParameters() { }

	[Address(RVA = "0x1702ABC", Offset = "0x1702ABC", Length = "0x1A4")]
	[Token(Token = "0x60004DD")]
	public AsymmetricAlgorithm get_Key() { }

	[Address(RVA = "0x1703438", Offset = "0x1703438", Length = "0x8")]
	[Token(Token = "0x60004DE")]
	public Oid get_Oid() { }

	[Address(RVA = "0x1703440", Offset = "0x1703440", Length = "0x94")]
	[Token(Token = "0x60004DF")]
	private static Byte[] GetUnsignedBigInteger(Byte[] integer) { }

}

