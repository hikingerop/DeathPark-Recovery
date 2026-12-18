namespace System.Security.Cryptography;

[Token(Token = "0x20002FE")]
internal static class Utils
{
	[Token(Token = "0x4000CA8")]
	private static RNGCryptoServiceProvider _rng; //Field offset: 0x0

	[Token(Token = "0x17000292")]
	internal static RNGCryptoServiceProvider StaticRandomNumberGenerator
	{
		[Address(RVA = "0x117DC08", Offset = "0x117DC08", Length = "0x98")]
		[Token(Token = "0x60018E5")]
		internal get { } //Length: 152
	}

	[Address(RVA = "0x117E36C", Offset = "0x117E36C", Length = "0x8")]
	[Token(Token = "0x60018F3")]
	internal static bool _ProduceLegacyHmacValues() { }

	[Address(RVA = "0x117DF80", Offset = "0x117DF80", Length = "0x58")]
	[Token(Token = "0x60018EA")]
	internal static int ConvertByteArrayToInt(Byte[] input) { }

	[Address(RVA = "0x117DFD8", Offset = "0x117DFD8", Length = "0x118")]
	[Token(Token = "0x60018EB")]
	internal static Byte[] ConvertIntToByteArray(int dwInput) { }

	[Address(RVA = "0x117DDEC", Offset = "0x117DDEC", Length = "0x18")]
	[Token(Token = "0x60018E8")]
	internal static string DiscardWhiteSpaces(string inputBuffer) { }

	[Address(RVA = "0x117DE04", Offset = "0x117DE04", Length = "0x17C")]
	[Token(Token = "0x60018E9")]
	internal static string DiscardWhiteSpaces(string inputBuffer, int inputOffset, int inputCount) { }

	[Address(RVA = "0x117E22C", Offset = "0x117E22C", Length = "0x50")]
	[Token(Token = "0x60018EF")]
	internal static void DWORDFromBigEndian(UInt32* x, int digits, Byte* block) { }

	[Address(RVA = "0x117E0F0", Offset = "0x117E0F0", Length = "0x4C")]
	[Token(Token = "0x60018ED")]
	internal static void DWORDFromLittleEndian(UInt32* x, int digits, Byte* block) { }

	[Address(RVA = "0x117E27C", Offset = "0x117E27C", Length = "0xF0")]
	[Token(Token = "0x60018F0")]
	internal static void DWORDToBigEndian(Byte[] block, UInt32[] x, int digits) { }

	[Address(RVA = "0x117E13C", Offset = "0x117E13C", Length = "0xF0")]
	[Token(Token = "0x60018EE")]
	internal static void DWORDToLittleEndian(Byte[] block, UInt32[] x, int digits) { }

	[Address(RVA = "0x117D2C0", Offset = "0x117D2C0", Length = "0xCC")]
	[Token(Token = "0x60018EC")]
	internal static Byte[] FixupKeyParity(Byte[] key) { }

	[Address(RVA = "0x117DD7C", Offset = "0x117DD7C", Length = "0x70")]
	[Token(Token = "0x60018E6")]
	internal static Byte[] GenerateRandom(int keySize) { }

	[Address(RVA = "0x117DC08", Offset = "0x117DC08", Length = "0x98")]
	[Token(Token = "0x60018E5")]
	internal static RNGCryptoServiceProvider get_StaticRandomNumberGenerator() { }

	[Address(RVA = "0x117D634", Offset = "0x117D634", Length = "0x8")]
	[Token(Token = "0x60018E7")]
	internal static bool HasAlgorithm(int dwCalg, int dwKeySize) { }

	[Address(RVA = "0x117BCD0", Offset = "0x117BCD0", Length = "0x80")]
	[Token(Token = "0x60018F1")]
	internal static void QuadWordFromBigEndian(UInt64* x, int digits, Byte* block) { }

	[Address(RVA = "0x117BB18", Offset = "0x117BB18", Length = "0x1B8")]
	[Token(Token = "0x60018F2")]
	internal static void QuadWordToBigEndian(Byte[] block, UInt64[] x, int digits) { }

}

