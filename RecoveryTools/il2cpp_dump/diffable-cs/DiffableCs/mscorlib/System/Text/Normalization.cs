namespace System.Text;

[Token(Token = "0x200029E")]
internal class Normalization
{
	[Token(Token = "0x4000B5E")]
	private static Byte* props; //Field offset: 0x0
	[Token(Token = "0x4000B5F")]
	private static Int32* mappedChars; //Field offset: 0x8
	[Token(Token = "0x4000B60")]
	private static Int16* charMapIndex; //Field offset: 0x10
	[Token(Token = "0x4000B61")]
	private static Int16* helperIndex; //Field offset: 0x18
	[Token(Token = "0x4000B62")]
	private static UInt16* mapIdxToComposite; //Field offset: 0x20
	[Token(Token = "0x4000B63")]
	private static Byte* combiningClass; //Field offset: 0x28
	[Token(Token = "0x4000B64")]
	private static object forLock; //Field offset: 0x30
	[Token(Token = "0x4000B65")]
	public static readonly bool isReady; //Field offset: 0x38

	[Address(RVA = "0x1163040", Offset = "0x1163040", Length = "0x208")]
	[Token(Token = "0x60016D8")]
	private static Normalization() { }

	[Address(RVA = "0x1161A20", Offset = "0x1161A20", Length = "0x94")]
	[Token(Token = "0x60016C3")]
	private static int CharMapIdx(int cp) { }

	[Address(RVA = "0x1162000", Offset = "0x1162000", Length = "0x110")]
	[Token(Token = "0x60016C9")]
	private static void Combine(StringBuilder sb, int i, int checkType) { }

	[Address(RVA = "0x1161EC4", Offset = "0x1161EC4", Length = "0x13C")]
	[Token(Token = "0x60016C8")]
	private static StringBuilder Combine(string source, int start, int checkType) { }

	[Address(RVA = "0x116223C", Offset = "0x116223C", Length = "0x1C8")]
	[Token(Token = "0x60016CA")]
	private static int CombineHangul(StringBuilder sb, string s, int current) { }

	[Address(RVA = "0x1161CAC", Offset = "0x1161CAC", Length = "0xE8")]
	[Token(Token = "0x60016C7")]
	private static string Compose(string source, int checkType) { }

	[Address(RVA = "0x116278C", Offset = "0x116278C", Length = "0x94")]
	[Token(Token = "0x60016CE")]
	private static string Decompose(string source, int checkType) { }

	[Address(RVA = "0x1161D94", Offset = "0x1161D94", Length = "0x130")]
	[Token(Token = "0x60016CF")]
	private static void Decompose(string source, ref StringBuilder sb, int checkType) { }

	[Address(RVA = "0x1162820", Offset = "0x1162820", Length = "0x1E0")]
	[Token(Token = "0x60016D1")]
	private static void DecomposeChar(ref StringBuilder sb, ref Int32[] buf, string s, int i, int checkType, ref int start) { }

	[Address(RVA = "0x1162638", Offset = "0x1162638", Length = "0x3C")]
	[Token(Token = "0x60016CB")]
	private static int Fetch(StringBuilder sb, string s, int i) { }

	[Address(RVA = "0x1162C70", Offset = "0x1162C70", Length = "0x1B8")]
	[Token(Token = "0x60016D4")]
	private static int GetCanonical(int c, Int32[] buf, int bufIdx, int checkType) { }

	[Address(RVA = "0x1162E28", Offset = "0x1162E28", Length = "0xE4")]
	[Token(Token = "0x60016D3")]
	private static int GetCanonicalHangul(int s, Int32[] buf, int bufIdx) { }

	[Address(RVA = "0x1161AB4", Offset = "0x1161AB4", Length = "0xA8")]
	[Token(Token = "0x60016C4")]
	private static byte GetCombiningClass(int c) { }

	[Address(RVA = "0x1161B5C", Offset = "0x1161B5C", Length = "0xA8")]
	[Token(Token = "0x60016C5")]
	private static int GetPrimaryCompositeFromMapIndex(int src) { }

	[Address(RVA = "0x1161C04", Offset = "0x1161C04", Length = "0xA8")]
	[Token(Token = "0x60016C6")]
	private static int GetPrimaryCompositeHelperIndex(int cp) { }

	[Address(RVA = "0x116303C", Offset = "0x116303C", Length = "0x4")]
	[Token(Token = "0x60016D7")]
	private static void load_normalization_resource(out IntPtr props, out IntPtr mappedChars, out IntPtr charMapIndex, out IntPtr helperIndex, out IntPtr mapIdxToComposite, out IntPtr combiningClass) { }

	[Address(RVA = "0x1162FB0", Offset = "0x1162FB0", Length = "0x8C")]
	[Token(Token = "0x60016D6")]
	public static string Normalize(string source, int type) { }

	[Address(RVA = "0x1162F0C", Offset = "0x1162F0C", Length = "0xA4")]
	[Token(Token = "0x60016D5")]
	public static string Normalize(string source, NormalizationForm normalizationForm) { }

	[Address(RVA = "0x116198C", Offset = "0x116198C", Length = "0x94")]
	[Token(Token = "0x60016C2")]
	private static uint PropValue(int cp) { }

	[Address(RVA = "0x1162110", Offset = "0x1162110", Length = "0x12C")]
	[Token(Token = "0x60016D2")]
	public static NormalizationCheck QuickCheck(char c, int type) { }

	[Address(RVA = "0x1162A00", Offset = "0x1162A00", Length = "0x270")]
	[Token(Token = "0x60016D0")]
	private static void ReorderCanonical(string src, ref StringBuilder sb, int start) { }

	[Address(RVA = "0x1162674", Offset = "0x1162674", Length = "0x118")]
	[Token(Token = "0x60016CD")]
	private static int TryCompose(int i, int starter, int candidate) { }

	[Address(RVA = "0x1162404", Offset = "0x1162404", Length = "0x234")]
	[Token(Token = "0x60016CC")]
	private static int TryComposeWithPreviousStarter(StringBuilder sb, string s, int current) { }

}

