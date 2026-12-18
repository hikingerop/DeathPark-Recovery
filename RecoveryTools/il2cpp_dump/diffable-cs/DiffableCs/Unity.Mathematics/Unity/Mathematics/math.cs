namespace Unity.Mathematics;

[Il2CppEagerStaticClassConstruction]
[Token(Token = "0x2000003")]
public static class math
{
	[Token(Token = "0x2000004")]
	public struct LongDoubleUnion
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000001")]
		public long longValue; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000002")]
		public double doubleValue; //Field offset: 0x0

	}


	[Address(RVA = "0x17AA8FC", Offset = "0x17AA8FC", Length = "0x8")]
	[Token(Token = "0x6000006")]
	public static float asfloat(uint x) { }

	[Address(RVA = "0x17AA8E8", Offset = "0x17AA8E8", Length = "0x14")]
	[Token(Token = "0x6000005")]
	public static uint3 asuint(float3 x) { }

	[Address(RVA = "0x17AAA38", Offset = "0x17AAA38", Length = "0x20")]
	[Token(Token = "0x600000F")]
	public static uint ceilpow2(uint x) { }

	[Address(RVA = "0x17AAA18", Offset = "0x17AAA18", Length = "0x20")]
	[Token(Token = "0x600000E")]
	public static int ceilpow2(int x) { }

	[Address(RVA = "0x17AAA68", Offset = "0x17AAA68", Length = "0x18")]
	[Token(Token = "0x6000011")]
	public static uint csum(uint4 x) { }

	[Address(RVA = "0x17AAA58", Offset = "0x17AAA58", Length = "0x10")]
	[Token(Token = "0x6000010")]
	public static uint csum(uint3 x) { }

	[Address(RVA = "0x17AA824", Offset = "0x17AA824", Length = "0x24")]
	[Token(Token = "0x6000003")]
	public static float3x3 float3x3(float m00, float m01, float m02, float m10, float m11, float m12, float m20, float m21, float m22) { }

	[Address(RVA = "0x17AA7DC", Offset = "0x17AA7DC", Length = "0x48")]
	[Token(Token = "0x6000002")]
	public static uint hash(float3 v) { }

	[Address(RVA = "0x17AAA90", Offset = "0x17AAA90", Length = "0x40")]
	[Token(Token = "0x6000013")]
	public static uint hash(uint3 v) { }

	[Address(RVA = "0x17AAAE8", Offset = "0x17AAAE8", Length = "0x58")]
	[Token(Token = "0x6000015")]
	public static uint hash(uint4 v) { }

	[Address(RVA = "0x17AA848", Offset = "0x17AA848", Length = "0xA0")]
	[Token(Token = "0x6000004")]
	public static uint hash(float3x3 v) { }

	[Address(RVA = "0x17AA934", Offset = "0x17AA934", Length = "0x6C")]
	[Token(Token = "0x600000B")]
	public static float log2(float x) { }

	[Address(RVA = "0x17AA9A0", Offset = "0x17AA9A0", Length = "0x3C")]
	[Token(Token = "0x600000C")]
	public static int lzcnt(int x) { }

	[Address(RVA = "0x17AA9DC", Offset = "0x17AA9DC", Length = "0x3C")]
	[Token(Token = "0x600000D")]
	public static int lzcnt(uint x) { }

	[Address(RVA = "0x17AA928", Offset = "0x17AA928", Length = "0xC")]
	[Token(Token = "0x600000A")]
	public static long max(long x, long y) { }

	[Address(RVA = "0x17AA91C", Offset = "0x17AA91C", Length = "0xC")]
	[Token(Token = "0x6000009")]
	public static int max(int x, int y) { }

	[Address(RVA = "0x17AA910", Offset = "0x17AA910", Length = "0xC")]
	[Token(Token = "0x6000008")]
	public static long min(long x, long y) { }

	[Address(RVA = "0x17AA904", Offset = "0x17AA904", Length = "0xC")]
	[Token(Token = "0x6000007")]
	public static int min(int x, int y) { }

	[Address(RVA = "0x17AAA80", Offset = "0x17AAA80", Length = "0x10")]
	[Token(Token = "0x6000012")]
	public static uint3 uint3(uint x, uint y, uint z) { }

	[Address(RVA = "0x17AAAD0", Offset = "0x17AAAD0", Length = "0x18")]
	[Token(Token = "0x6000014")]
	public static uint4 uint4(uint x, uint y, uint z, uint w) { }

}

