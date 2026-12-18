namespace Mono.Security.Cryptography;

[Token(Token = "0x200003B")]
public sealed class PKCS8
{
	[Token(Token = "0x200003D")]
	internal class EncryptedPrivateKeyInfo
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000216")]
		private string _algorithm; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000217")]
		private Byte[] _salt; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000218")]
		private int _iterations; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000219")]
		private Byte[] _data; //Field offset: 0x28

		[Token(Token = "0x1700007A")]
		public string Algorithm
		{
			[Address(RVA = "0x110C980", Offset = "0x110C980", Length = "0x8")]
			[Token(Token = "0x600018C")]
			 get { } //Length: 8
		}

		[Token(Token = "0x1700007B")]
		public Byte[] EncryptedData
		{
			[Address(RVA = "0x110C988", Offset = "0x110C988", Length = "0x74")]
			[Token(Token = "0x600018D")]
			 get { } //Length: 116
		}

		[Token(Token = "0x1700007D")]
		public int IterationCount
		{
			[Address(RVA = "0x110CAB0", Offset = "0x110CAB0", Length = "0x8")]
			[Token(Token = "0x600018F")]
			 get { } //Length: 8
		}

		[Token(Token = "0x1700007C")]
		public Byte[] Salt
		{
			[Address(RVA = "0x110C9FC", Offset = "0x110C9FC", Length = "0xB4")]
			[Token(Token = "0x600018E")]
			 get { } //Length: 180
		}

		[Address(RVA = "0x110C6C0", Offset = "0x110C6C0", Length = "0x8")]
		[Token(Token = "0x600018A")]
		public EncryptedPrivateKeyInfo() { }

		[Address(RVA = "0x110C6C8", Offset = "0x110C6C8", Length = "0x2C")]
		[Token(Token = "0x600018B")]
		public EncryptedPrivateKeyInfo(Byte[] data) { }

		[Address(RVA = "0x110C6F4", Offset = "0x110C6F4", Length = "0x28C")]
		[Token(Token = "0x6000190")]
		private void Decode(Byte[] data) { }

		[Address(RVA = "0x110C980", Offset = "0x110C980", Length = "0x8")]
		[Token(Token = "0x600018C")]
		public string get_Algorithm() { }

		[Address(RVA = "0x110C988", Offset = "0x110C988", Length = "0x74")]
		[Token(Token = "0x600018D")]
		public Byte[] get_EncryptedData() { }

		[Address(RVA = "0x110CAB0", Offset = "0x110CAB0", Length = "0x8")]
		[Token(Token = "0x600018F")]
		public int get_IterationCount() { }

		[Address(RVA = "0x110C9FC", Offset = "0x110C9FC", Length = "0xB4")]
		[Token(Token = "0x600018E")]
		public Byte[] get_Salt() { }

	}

	[Token(Token = "0x200003C")]
	internal class PrivateKeyInfo
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000212")]
		private int _version; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000213")]
		private string _algorithm; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000214")]
		private Byte[] _key; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000215")]
		private ArrayList _list; //Field offset: 0x28

		[Token(Token = "0x17000078")]
		public string Algorithm
		{
			[Address(RVA = "0x110BCA4", Offset = "0x110BCA4", Length = "0x8")]
			[Token(Token = "0x6000180")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000079")]
		public Byte[] PrivateKey
		{
			[Address(RVA = "0x110BCAC", Offset = "0x110BCAC", Length = "0x74")]
			[Token(Token = "0x6000181")]
			 get { } //Length: 116
		}

		[Address(RVA = "0x110B9C4", Offset = "0x110B9C4", Length = "0x68")]
		[Token(Token = "0x600017E")]
		public PrivateKeyInfo() { }

		[Address(RVA = "0x110BA2C", Offset = "0x110BA2C", Length = "0x28")]
		[Token(Token = "0x600017F")]
		public PrivateKeyInfo(Byte[] data) { }

		[Address(RVA = "0x110BA54", Offset = "0x110BA54", Length = "0x250")]
		[Token(Token = "0x6000182")]
		private void Decode(Byte[] data) { }

		[Address(RVA = "0x110C438", Offset = "0x110C438", Length = "0x118")]
		[Token(Token = "0x6000187")]
		public static DSA DecodeDSA(Byte[] privateKey, DSAParameters dsaParameters) { }

		[Address(RVA = "0x110BE5C", Offset = "0x110BE5C", Length = "0x3E4")]
		[Token(Token = "0x6000185")]
		public static RSA DecodeRSA(Byte[] keypair) { }

		[Address(RVA = "0x110C240", Offset = "0x110C240", Length = "0x1F8")]
		[Token(Token = "0x6000186")]
		public static Byte[] Encode(RSA rsa) { }

		[Address(RVA = "0x110C550", Offset = "0x110C550", Length = "0x4C")]
		[Token(Token = "0x6000188")]
		public static Byte[] Encode(DSA dsa) { }

		[Address(RVA = "0x110C59C", Offset = "0x110C59C", Length = "0x124")]
		[Token(Token = "0x6000189")]
		public static Byte[] Encode(AsymmetricAlgorithm aa) { }

		[Address(RVA = "0x110BCA4", Offset = "0x110BCA4", Length = "0x8")]
		[Token(Token = "0x6000180")]
		public string get_Algorithm() { }

		[Address(RVA = "0x110BCAC", Offset = "0x110BCAC", Length = "0x74")]
		[Token(Token = "0x6000181")]
		public Byte[] get_PrivateKey() { }

		[Address(RVA = "0x110BDBC", Offset = "0x110BDBC", Length = "0xA0")]
		[Token(Token = "0x6000184")]
		private static Byte[] Normalize(Byte[] bigInt, int length) { }

		[Address(RVA = "0x110BD20", Offset = "0x110BD20", Length = "0x9C")]
		[Token(Token = "0x6000183")]
		private static Byte[] RemoveLeadingZero(Byte[] bigInt) { }

	}


}

