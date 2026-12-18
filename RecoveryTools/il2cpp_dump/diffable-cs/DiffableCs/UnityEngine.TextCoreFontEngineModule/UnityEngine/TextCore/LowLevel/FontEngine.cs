namespace UnityEngine.TextCore.LowLevel;

[NativeHeader("Modules/TextCoreFontEngine/Native/FontEngine.h")]
[Token(Token = "0x200000C")]
public sealed class FontEngine
{
	[Token(Token = "0x4000060")]
	private static Glyph[] s_Glyphs; //Field offset: 0x0
	[Token(Token = "0x4000061")]
	private static UInt32[] s_GlyphIndexes_MarshallingArray_A; //Field offset: 0x8
	[Token(Token = "0x4000062")]
	private static GlyphMarshallingStruct[] s_GlyphMarshallingStruct_IN; //Field offset: 0x10
	[Token(Token = "0x4000063")]
	private static GlyphMarshallingStruct[] s_GlyphMarshallingStruct_OUT; //Field offset: 0x18
	[Token(Token = "0x4000064")]
	private static GlyphRect[] s_FreeGlyphRects; //Field offset: 0x20
	[Token(Token = "0x4000065")]
	private static GlyphRect[] s_UsedGlyphRects; //Field offset: 0x28
	[Token(Token = "0x4000066")]
	private static LigatureSubstitutionRecord[] s_LigatureSubstitutionRecords_MarshallingArray; //Field offset: 0x30
	[Token(Token = "0x4000067")]
	private static GlyphPairAdjustmentRecord[] s_PairAdjustmentRecords_MarshallingArray; //Field offset: 0x38
	[Token(Token = "0x4000068")]
	private static MarkToBaseAdjustmentRecord[] s_MarkToBaseAdjustmentRecords_MarshallingArray; //Field offset: 0x40
	[Token(Token = "0x4000069")]
	private static MarkToMarkAdjustmentRecord[] s_MarkToMarkAdjustmentRecords_MarshallingArray; //Field offset: 0x48
	[Token(Token = "0x400006A")]
	private static Dictionary<UInt32, Glyph> s_GlyphLookupDictionary; //Field offset: 0x50

	[Address(RVA = "0x1ACA94C", Offset = "0x1ACA94C", Length = "0x158")]
	[Token(Token = "0x6000063")]
	private static FontEngine() { }

	[Address(RVA = "0xF25D94", Offset = "0xF25D94", Length = "0x228")]
	[Token(Token = "0x6000060")]
	private static void GenericListToMarshallingArray(ref List<T>& srcList, ref T[] dstArray) { }

	[Address(RVA = "0x1AC93A8", Offset = "0x1AC93A8", Length = "0x28")]
	[NativeMethod(Name = "TextCore::FontEngine::GetAllLigatureSubstitutionRecords", IsThreadSafe = True, IsFreeFunction = True)]
	[Token(Token = "0x600004A")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.TextCoreTextEngineModule"})]
	internal static LigatureSubstitutionRecord[] GetAllLigatureSubstitutionRecords() { }

	[Address(RVA = "0x1AC9D80", Offset = "0x1AC9D80", Length = "0x134")]
	[NativeMethod(Name = "TextCore::FontEngine::GetAllMarkToBaseAdjustmentRecords", IsThreadSafe = True, IsFreeFunction = True)]
	[Token(Token = "0x6000055")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.TextCoreTextEngineModule"})]
	internal static MarkToBaseAdjustmentRecord[] GetAllMarkToBaseAdjustmentRecords() { }

	[Address(RVA = "0x1AC9EB4", Offset = "0x1AC9EB4", Length = "0x3C")]
	[Token(Token = "0x600006E")]
	private static void GetAllMarkToBaseAdjustmentRecords_Injected(out BlittableArrayWrapper ret) { }

	[Address(RVA = "0x1ACA2FC", Offset = "0x1ACA2FC", Length = "0x134")]
	[NativeMethod(Name = "TextCore::FontEngine::GetAllMarkToMarkAdjustmentRecords", IsThreadSafe = True, IsFreeFunction = True)]
	[Token(Token = "0x600005A")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.TextCoreTextEngineModule"})]
	internal static MarkToMarkAdjustmentRecord[] GetAllMarkToMarkAdjustmentRecords() { }

	[Address(RVA = "0x1ACA430", Offset = "0x1ACA430", Length = "0x3C")]
	[Token(Token = "0x6000071")]
	private static void GetAllMarkToMarkAdjustmentRecords_Injected(out BlittableArrayWrapper ret) { }

	[Address(RVA = "0x1AC9800", Offset = "0x1AC9800", Length = "0x134")]
	[NativeMethod(Name = "TextCore::FontEngine::GetAllPairAdjustmentRecords", IsThreadSafe = True, IsFreeFunction = True)]
	[Token(Token = "0x6000050")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.TextCoreTextEngineModule"})]
	internal static GlyphPairAdjustmentRecord[] GetAllPairAdjustmentRecords() { }

	[Address(RVA = "0x1AC9934", Offset = "0x1AC9934", Length = "0x3C")]
	[Token(Token = "0x600006B")]
	private static void GetAllPairAdjustmentRecords_Injected(out BlittableArrayWrapper ret) { }

	[Address(RVA = "0x1AC7CA8", Offset = "0x1AC7CA8", Length = "0xA0")]
	[Token(Token = "0x600003F")]
	public static FaceInfo GetFaceInfo() { }

	[Address(RVA = "0x1AC7D48", Offset = "0x1AC7D48", Length = "0x3C")]
	[NativeMethod(Name = "TextCore::FontEngine::GetFaceInfo", IsThreadSafe = True, IsFreeFunction = True)]
	[Token(Token = "0x6000040")]
	private static int GetFaceInfo_Internal(ref FaceInfo faceInfo) { }

	[Address(RVA = "0x1AC7DC8", Offset = "0x1AC7DC8", Length = "0x3C")]
	[NativeMethod(Name = "TextCore::FontEngine::GetGlyphIndex", IsThreadSafe = True, IsFreeFunction = True)]
	[Token(Token = "0x6000042")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.TextCoreTextEngineModule"})]
	internal static uint GetGlyphIndex(uint unicode) { }

	[Address(RVA = "0x1AC94CC", Offset = "0x1AC94CC", Length = "0x124")]
	[Token(Token = "0x600004D")]
	private static LigatureSubstitutionRecord[] GetLigatureSubstitutionRecords(UInt32[] glyphIndexes) { }

	[Address(RVA = "0x1AC95F0", Offset = "0x1AC95F0", Length = "0x8C")]
	[Token(Token = "0x600004C")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.TextCoreTextEngineModule"})]
	internal static LigatureSubstitutionRecord[] GetLigatureSubstitutionRecords(List<UInt32> glyphIndexes) { }

	[Address(RVA = "0x1AC93D0", Offset = "0x1AC93D0", Length = "0x70")]
	[Token(Token = "0x600004B")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.TextCoreTextEngineModule"})]
	internal static LigatureSubstitutionRecord[] GetLigatureSubstitutionRecords(uint glyphIndex) { }

	[Address(RVA = "0x1AC9780", Offset = "0x1AC9780", Length = "0x3C")]
	[NativeMethod(Name = "TextCore::FontEngine::GetLigatureSubstitutionRecordsFromMarshallingArray", IsFreeFunction = True)]
	[Token(Token = "0x600004F")]
	private static int GetLigatureSubstitutionRecordsFromMarshallingArray(out LigatureSubstitutionRecord[] ligatureSubstitutionRecords) { }

	[Address(RVA = "0x1AC9EF0", Offset = "0x1AC9EF0", Length = "0x8C")]
	[Token(Token = "0x6000056")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.TextCoreTextEngineModule"})]
	internal static MarkToBaseAdjustmentRecord[] GetMarkToBaseAdjustmentRecords(List<UInt32> glyphIndexes) { }

	[Address(RVA = "0x1AC9F7C", Offset = "0x1AC9F7C", Length = "0x124")]
	[Token(Token = "0x6000057")]
	private static MarkToBaseAdjustmentRecord[] GetMarkToBaseAdjustmentRecords(UInt32[] glyphIndexes) { }

	[Address(RVA = "0x1ACA1A4", Offset = "0x1ACA1A4", Length = "0xD8")]
	[NativeMethod(Name = "TextCore::FontEngine::GetMarkToBaseAdjustmentRecordsFromMarshallingArray", IsFreeFunction = True)]
	[Token(Token = "0x6000059")]
	private static int GetMarkToBaseAdjustmentRecordsFromMarshallingArray(Span<MarkToBaseAdjustmentRecord> adjustmentRecords) { }

	[Address(RVA = "0x1ACA2C0", Offset = "0x1ACA2C0", Length = "0x3C")]
	[Token(Token = "0x6000070")]
	private static int GetMarkToBaseAdjustmentRecordsFromMarshallingArray_Injected(ref ManagedSpanWrapper adjustmentRecords) { }

	[Address(RVA = "0x1ACA4EC", Offset = "0x1ACA4EC", Length = "0x128")]
	[Token(Token = "0x600005C")]
	private static MarkToMarkAdjustmentRecord[] GetMarkToMarkAdjustmentRecords(UInt32[] glyphIndexes) { }

	[Address(RVA = "0x1ACA46C", Offset = "0x1ACA46C", Length = "0x80")]
	[Token(Token = "0x600005B")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.TextCoreTextEngineModule"})]
	internal static MarkToMarkAdjustmentRecord[] GetMarkToMarkAdjustmentRecords(List<UInt32> glyphIndexes) { }

	[Address(RVA = "0x1ACA718", Offset = "0x1ACA718", Length = "0xD8")]
	[NativeMethod(Name = "TextCore::FontEngine::GetMarkToMarkAdjustmentRecordsFromMarshallingArray", IsFreeFunction = True)]
	[Token(Token = "0x600005E")]
	private static int GetMarkToMarkAdjustmentRecordsFromMarshallingArray(Span<MarkToMarkAdjustmentRecord> adjustmentRecords) { }

	[Address(RVA = "0x1ACA834", Offset = "0x1ACA834", Length = "0x3C")]
	[Token(Token = "0x6000073")]
	private static int GetMarkToMarkAdjustmentRecordsFromMarshallingArray_Injected(ref ManagedSpanWrapper adjustmentRecords) { }

	[Address(RVA = "0x1AC9970", Offset = "0x1AC9970", Length = "0x8C")]
	[Token(Token = "0x6000051")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.TextCoreTextEngineModule"})]
	internal static GlyphPairAdjustmentRecord[] GetPairAdjustmentRecords(List<UInt32> glyphIndexes) { }

	[Address(RVA = "0x1AC99FC", Offset = "0x1AC99FC", Length = "0x128")]
	[Token(Token = "0x6000052")]
	private static GlyphPairAdjustmentRecord[] GetPairAdjustmentRecords(UInt32[] glyphIndexes) { }

	[Address(RVA = "0x1AC9C28", Offset = "0x1AC9C28", Length = "0xD8")]
	[NativeMethod(Name = "TextCore::FontEngine::GetGlyphPairAdjustmentRecordsFromMarshallingArray", IsFreeFunction = True)]
	[Token(Token = "0x6000054")]
	private static int GetPairAdjustmentRecordsFromMarshallingArray(Span<GlyphPairAdjustmentRecord> glyphPairAdjustmentRecords) { }

	[Address(RVA = "0x1AC9D44", Offset = "0x1AC9D44", Length = "0x3C")]
	[Token(Token = "0x600006D")]
	private static int GetPairAdjustmentRecordsFromMarshallingArray_Injected(ref ManagedSpanWrapper glyphPairAdjustmentRecords) { }

	[Address(RVA = "0x1AC7D84", Offset = "0x1AC7D84", Length = "0x44")]
	[NativeMethod(Name = "TextCore::FontEngine::GetVariantGlyphIndex", IsThreadSafe = True, IsFreeFunction = True)]
	[Token(Token = "0x6000041")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.TextCoreTextEngineModule"})]
	internal static uint GetVariantGlyphIndex(uint unicode, uint variantSelectorUnicode) { }

	[Address(RVA = "0x1AC9440", Offset = "0x1AC9440", Length = "0x8C")]
	[Token(Token = "0x600005F")]
	private static void GlyphIndexToMarshallingArray(uint glyphIndex, ref UInt32[] dstArray) { }

	[Address(RVA = "0x1AC794C", Offset = "0x1AC794C", Length = "0x28")]
	[Token(Token = "0x600003C")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.TextCoreTextEngineModule"})]
	internal static bool IsColorFontFace() { }

	[Address(RVA = "0x1AC7090", Offset = "0x1AC7090", Length = "0xF8")]
	[Token(Token = "0x6000036")]
	public static FontEngineError LoadFontFace(string filePath, float pointSize, int faceIndex) { }

	[Address(RVA = "0x1AC738C", Offset = "0x1AC738C", Length = "0xF8")]
	[Token(Token = "0x6000038")]
	public static FontEngineError LoadFontFace(Font font, float pointSize, int faceIndex) { }

	[Address(RVA = "0x1AC7590", Offset = "0x1AC7590", Length = "0xF8")]
	[Token(Token = "0x600003A")]
	public static FontEngineError LoadFontFace(string familyName, string styleName, float pointSize) { }

	[Address(RVA = "0x1AC7484", Offset = "0x1AC7484", Length = "0xB8")]
	[NativeMethod(Name = "TextCore::FontEngine::LoadFontFace", IsFreeFunction = True)]
	[Token(Token = "0x6000039")]
	private static int LoadFontFace_With_Size_and_FaceIndex_FromFont_Internal(Font font, int pointSize, int faceIndex) { }

	[Address(RVA = "0x1AC753C", Offset = "0x1AC753C", Length = "0x54")]
	[Token(Token = "0x6000065")]
	private static int LoadFontFace_With_Size_and_FaceIndex_FromFont_Internal_Injected(IntPtr font, int pointSize, int faceIndex) { }

	[Address(RVA = "0x1AC7188", Offset = "0x1AC7188", Length = "0x1B0")]
	[NativeMethod(Name = "TextCore::FontEngine::LoadFontFace", IsFreeFunction = True)]
	[Token(Token = "0x6000037")]
	private static int LoadFontFace_With_Size_And_FaceIndex_Internal(string filePath, int pointSize, int faceIndex) { }

	[Address(RVA = "0x1AC7338", Offset = "0x1AC7338", Length = "0x54")]
	[Token(Token = "0x6000064")]
	private static int LoadFontFace_With_Size_And_FaceIndex_Internal_Injected(ref ManagedSpanWrapper filePath, int pointSize, int faceIndex) { }

	[Address(RVA = "0x1AC7688", Offset = "0x1AC7688", Length = "0x270")]
	[NativeMethod(Name = "TextCore::FontEngine::LoadFontFace", IsFreeFunction = True)]
	[Token(Token = "0x600003B")]
	private static int LoadFontFace_With_Size_by_FamilyName_and_StyleName_Internal(string familyName, string styleName, int pointSize) { }

	[Address(RVA = "0x1AC78F8", Offset = "0x1AC78F8", Length = "0x54")]
	[Token(Token = "0x6000066")]
	private static int LoadFontFace_With_Size_by_FamilyName_and_StyleName_Internal_Injected(ref ManagedSpanWrapper familyName, ref ManagedSpanWrapper styleName, int pointSize) { }

	[Address(RVA = "0x1AC967C", Offset = "0x1AC967C", Length = "0x104")]
	[NativeMethod(Name = "TextCore::FontEngine::PopulateLigatureSubstitutionRecordMarshallingArray", IsFreeFunction = True)]
	[Token(Token = "0x600004E")]
	private static int PopulateLigatureSubstitutionRecordMarshallingArray(UInt32[] glyphIndexes, out int recordCount) { }

	[Address(RVA = "0x1AC97BC", Offset = "0x1AC97BC", Length = "0x44")]
	[Token(Token = "0x600006A")]
	private static int PopulateLigatureSubstitutionRecordMarshallingArray_Injected(ref ManagedSpanWrapper glyphIndexes, out int recordCount) { }

	[Address(RVA = "0x1ACA0A0", Offset = "0x1ACA0A0", Length = "0x104")]
	[NativeMethod(Name = "TextCore::FontEngine::PopulateMarkToBaseAdjustmentRecordMarshallingArray", IsFreeFunction = True)]
	[Token(Token = "0x6000058")]
	private static int PopulateMarkToBaseAdjustmentRecordMarshallingArray(UInt32[] glyphIndexes, out int recordCount) { }

	[Address(RVA = "0x1ACA27C", Offset = "0x1ACA27C", Length = "0x44")]
	[Token(Token = "0x600006F")]
	private static int PopulateMarkToBaseAdjustmentRecordMarshallingArray_Injected(ref ManagedSpanWrapper glyphIndexes, out int recordCount) { }

	[Address(RVA = "0x1ACA614", Offset = "0x1ACA614", Length = "0x104")]
	[NativeMethod(Name = "TextCore::FontEngine::PopulateMarkToMarkAdjustmentRecordMarshallingArray", IsFreeFunction = True)]
	[Token(Token = "0x600005D")]
	private static int PopulateMarkToMarkAdjustmentRecordMarshallingArray(UInt32[] glyphIndexes, out int recordCount) { }

	[Address(RVA = "0x1ACA7F0", Offset = "0x1ACA7F0", Length = "0x44")]
	[Token(Token = "0x6000072")]
	private static int PopulateMarkToMarkAdjustmentRecordMarshallingArray_Injected(ref ManagedSpanWrapper glyphIndexes, out int recordCount) { }

	[Address(RVA = "0x1AC9B24", Offset = "0x1AC9B24", Length = "0x104")]
	[NativeMethod(Name = "TextCore::FontEngine::PopulatePairAdjustmentRecordMarshallingArray", IsFreeFunction = True)]
	[Token(Token = "0x6000053")]
	private static int PopulatePairAdjustmentRecordMarshallingArray(UInt32[] glyphIndexes, out int recordCount) { }

	[Address(RVA = "0x1AC9D00", Offset = "0x1AC9D00", Length = "0x44")]
	[Token(Token = "0x600006C")]
	private static int PopulatePairAdjustmentRecordMarshallingArray_Injected(ref ManagedSpanWrapper glyphIndexes, out int recordCount) { }

	[Address(RVA = "0x1ACA870", Offset = "0x1ACA870", Length = "0xA0")]
	[NativeMethod(Name = "TextCore::FontEngine::ResetAtlasTexture", IsFreeFunction = True)]
	[Token(Token = "0x6000062")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.TextCoreTextEngineModule"})]
	internal static void ResetAtlasTexture(Texture2D texture) { }

	[Address(RVA = "0x1ACA910", Offset = "0x1ACA910", Length = "0x3C")]
	[Token(Token = "0x6000074")]
	private static void ResetAtlasTexture_Injected(IntPtr texture) { }

	[Address(RVA = "0xF25FBC", Offset = "0xF25FBC", Length = "0x98")]
	[Token(Token = "0x6000061")]
	private static void SetMarshallingArraySize(ref T[] marshallingArray, int recordCount) { }

	[Address(RVA = "0x1AC7F8C", Offset = "0x1AC7F8C", Length = "0x3C")]
	[NativeMethod(Name = "TextCore::FontEngine::SetTextureUploadMode", IsThreadSafe = True, IsFreeFunction = True)]
	[Token(Token = "0x6000045")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.TextCoreTextEngineModule"})]
	internal static void SetTextureUploadMode(bool shouldUploadImmediately) { }

	[Address(RVA = "0x1AC8774", Offset = "0x1AC8774", Length = "0x840")]
	[Token(Token = "0x6000048")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.TextCoreTextEngineModule"})]
	internal static bool TryAddGlyphsToTexture(List<UInt32> glyphIndexes, int padding, GlyphPackingMode packingMode, List<GlyphRect> freeGlyphRects, List<GlyphRect> usedGlyphRects, GlyphRenderMode renderMode, Texture2D texture, out Glyph[] glyphs) { }

	[Address(RVA = "0x1AC8FC8", Offset = "0x1AC8FC8", Length = "0x338")]
	[NativeMethod(Name = "TextCore::FontEngine::TryAddGlyphsToTexture", IsThreadSafe = True, IsFreeFunction = True)]
	[Token(Token = "0x6000049")]
	private static bool TryAddGlyphsToTexture_Internal(UInt32[] glyphIndex, int padding, GlyphPackingMode packingMode, out GlyphRect[] freeGlyphRects, ref int freeGlyphRectCount, out GlyphRect[] usedGlyphRects, ref int usedGlyphRectCount, GlyphRenderMode renderMode, Texture2D texture, out GlyphMarshallingStruct[] glyphs, ref int glyphCount) { }

	[Address(RVA = "0x1AC9300", Offset = "0x1AC9300", Length = "0xA8")]
	[Token(Token = "0x6000069")]
	private static bool TryAddGlyphsToTexture_Internal_Injected(ref ManagedSpanWrapper glyphIndex, int padding, GlyphPackingMode packingMode, out BlittableArrayWrapper freeGlyphRects, ref int freeGlyphRectCount, out BlittableArrayWrapper usedGlyphRects, ref int usedGlyphRectCount, GlyphRenderMode renderMode, IntPtr texture, out BlittableArrayWrapper glyphs, ref int glyphCount) { }

	[Address(RVA = "0x1AC7FC8", Offset = "0x1AC7FC8", Length = "0x4E0")]
	[Token(Token = "0x6000046")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.TextCoreTextEngineModule"})]
	internal static bool TryAddGlyphToTexture(uint glyphIndex, int padding, GlyphPackingMode packingMode, List<GlyphRect> freeGlyphRects, List<GlyphRect> usedGlyphRects, GlyphRenderMode renderMode, Texture2D texture, out Glyph glyph) { }

	[Address(RVA = "0x1AC84A8", Offset = "0x1AC84A8", Length = "0x230")]
	[NativeMethod(Name = "TextCore::FontEngine::TryAddGlyphToTexture", IsThreadSafe = True, IsFreeFunction = True)]
	[Token(Token = "0x6000047")]
	private static bool TryAddGlyphToTexture_Internal(uint glyphIndex, int padding, GlyphPackingMode packingMode, out GlyphRect[] freeGlyphRects, ref int freeGlyphRectCount, out GlyphRect[] usedGlyphRects, ref int usedGlyphRectCount, GlyphRenderMode renderMode, Texture2D texture, out GlyphMarshallingStruct glyph) { }

	[Address(RVA = "0x1AC86D8", Offset = "0x1AC86D8", Length = "0x9C")]
	[Token(Token = "0x6000068")]
	private static bool TryAddGlyphToTexture_Internal_Injected(uint glyphIndex, int padding, GlyphPackingMode packingMode, out BlittableArrayWrapper freeGlyphRects, ref int freeGlyphRectCount, out BlittableArrayWrapper usedGlyphRects, ref int usedGlyphRectCount, GlyphRenderMode renderMode, IntPtr texture, out GlyphMarshallingStruct glyph) { }

	[Address(RVA = "0x1AC7E04", Offset = "0x1AC7E04", Length = "0x134")]
	[Token(Token = "0x6000043")]
	public static bool TryGetGlyphWithUnicodeValue(uint unicode, GlyphLoadFlags flags, out Glyph glyph) { }

	[Address(RVA = "0x1AC7F38", Offset = "0x1AC7F38", Length = "0x54")]
	[NativeMethod(Name = "TextCore::FontEngine::TryGetGlyphWithUnicodeValue", IsThreadSafe = True, IsFreeFunction = True)]
	[Token(Token = "0x6000044")]
	private static bool TryGetGlyphWithUnicodeValue_Internal(uint unicode, GlyphLoadFlags loadFlags, ref GlyphMarshallingStruct glyphStruct) { }

	[Address(RVA = "0x1AC7974", Offset = "0x1AC7974", Length = "0x6C")]
	[Token(Token = "0x600003D")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.TextCoreTextEngineModule"})]
	internal static bool TryGetSystemFontReference(string familyName, string styleName, out FontReference fontRef) { }

	[Address(RVA = "0x1AC79E0", Offset = "0x1AC79E0", Length = "0x274")]
	[NativeMethod(Name = "TextCore::FontEngine::TryGetSystemFontReference", IsThreadSafe = True, IsFreeFunction = True)]
	[Token(Token = "0x600003E")]
	private static bool TryGetSystemFontReference_Internal(string familyName, string styleName, out FontReference fontRef) { }

	[Address(RVA = "0x1AC7C54", Offset = "0x1AC7C54", Length = "0x54")]
	[Token(Token = "0x6000067")]
	private static bool TryGetSystemFontReference_Internal_Injected(ref ManagedSpanWrapper familyName, ref ManagedSpanWrapper styleName, out FontReference fontRef) { }

}

