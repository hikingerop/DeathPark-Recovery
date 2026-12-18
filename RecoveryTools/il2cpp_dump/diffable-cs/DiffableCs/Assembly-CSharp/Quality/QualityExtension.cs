namespace Quality;

[Token(Token = "0x20002BC")]
public class QualityExtension
{
	[CompilerGenerated]
	[Token(Token = "0x20002BD")]
	private sealed class <>c__DisplayClass6_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000B5F")]
		public int memorySize; //Field offset: 0x10

		[Address(RVA = "0xEA0E54", Offset = "0xEA0E54", Length = "0x8")]
		[Token(Token = "0x6000F19")]
		public <>c__DisplayClass6_0() { }

		[Address(RVA = "0xEA106C", Offset = "0xEA106C", Length = "0xCC")]
		[Token(Token = "0x6000F1A")]
		internal bool <GetRecommendedQuality>b__0(KeyValuePair<Int32, QualityType> level) { }

		[Address(RVA = "0xEA1138", Offset = "0xEA1138", Length = "0xCC")]
		[Token(Token = "0x6000F1B")]
		internal bool <GetRecommendedQuality>b__1(KeyValuePair<Int32, QualityType> level) { }

	}

	[Token(Token = "0x4000B59")]
	public static readonly QualityType[] AllValues; //Field offset: 0x0
	[Token(Token = "0x4000B5A")]
	private const int Size1Gb = 1024; //Field offset: 0x0
	[Token(Token = "0x4000B5B")]
	private const int Size2Gb = 2048; //Field offset: 0x0
	[Token(Token = "0x4000B5C")]
	private const int Size3Gb = 3072; //Field offset: 0x0
	[Token(Token = "0x4000B5D")]
	private static readonly SortedDictionary<Int32, QualityType> OpenGLES3Levels; //Field offset: 0x8
	[Token(Token = "0x4000B5E")]
	private static readonly SortedDictionary<Int32, QualityType> MetalLevels; //Field offset: 0x10

	[Address(RVA = "0xEA0E64", Offset = "0xEA0E64", Length = "0x208")]
	[Token(Token = "0x6000F18")]
	private static QualityExtension() { }

	[Address(RVA = "0xEA0E5C", Offset = "0xEA0E5C", Length = "0x8")]
	[Token(Token = "0x6000F17")]
	public QualityExtension() { }

	[Address(RVA = "0xEA0C40", Offset = "0xEA0C40", Length = "0x214")]
	[Token(Token = "0x6000F16")]
	public static QualityType GetRecommendedQuality() { }

}

