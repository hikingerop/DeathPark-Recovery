namespace UnityEngine.TextCore.Text;

[NativeHeader("Modules/TextCoreTextEngine/Native/TextSelectionService.h")]
[Token(Token = "0x2000059")]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule", "Unity.UIElements.PlayModeTests"})]
internal class TextSelectionService
{

	[Address(RVA = "0x1B01820", Offset = "0x1B01820", Length = "0x44")]
	[NativeMethod(Name = "TextSelectionService::GetCharacterHeightFromIndex")]
	[Token(Token = "0x6000250")]
	internal static float GetCharacterHeightFromIndex(IntPtr textGenerationInfo, int index) { }

	[Address(RVA = "0x1B014D8", Offset = "0x1B014D8", Length = "0x48")]
	[NativeMethod(Name = "TextSelectionService::GetCursorLogicalIndexFromPosition")]
	[Token(Token = "0x600024B")]
	internal static int GetCursorLogicalIndexFromPosition(IntPtr textGenerationInfo, Vector2 position) { }

	[Address(RVA = "0x1B01520", Offset = "0x1B01520", Length = "0x44")]
	[Token(Token = "0x600025D")]
	private static int GetCursorLogicalIndexFromPosition_Injected(IntPtr textGenerationInfo, in Vector2 position) { }

	[Address(RVA = "0x1B01564", Offset = "0x1B01564", Length = "0x5C")]
	[NativeMethod(Name = "TextSelectionService::GetCursorPositionFromLogicalIndex")]
	[Token(Token = "0x600024C")]
	internal static Vector2 GetCursorPositionFromLogicalIndex(IntPtr textGenerationInfo, int logicalIndex) { }

	[Address(RVA = "0x1B015C0", Offset = "0x1B015C0", Length = "0x54")]
	[Token(Token = "0x600025E")]
	private static void GetCursorPositionFromLogicalIndex_Injected(IntPtr textGenerationInfo, int logicalIndex, out Vector2 ret) { }

	[Address(RVA = "0x1B018A8", Offset = "0x1B018A8", Length = "0x44")]
	[NativeMethod(Name = "TextSelectionService::GetEndOfPreviousWord")]
	[Token(Token = "0x6000252")]
	internal static int GetEndOfPreviousWord(IntPtr textGenerationInfo, int currentIndex) { }

	[Address(RVA = "0x1B018EC", Offset = "0x1B018EC", Length = "0x44")]
	[NativeMethod(Name = "TextSelectionService::GetFirstCharacterIndexOnLine")]
	[Token(Token = "0x6000253")]
	internal static int GetFirstCharacterIndexOnLine(IntPtr textGenerationInfo, int currentIndex) { }

	[Address(RVA = "0x1B0169C", Offset = "0x1B0169C", Length = "0x128")]
	[NativeMethod(Name = "TextSelectionService::GetHighlightRectangles")]
	[Token(Token = "0x600024F")]
	internal static Rect[] GetHighlightRectangles(IntPtr textGenerationInfo, int cursorIndex, int selectIndex) { }

	[Address(RVA = "0x1B017C4", Offset = "0x1B017C4", Length = "0x5C")]
	[Token(Token = "0x600025F")]
	private static void GetHighlightRectangles_Injected(IntPtr textGenerationInfo, int cursorIndex, int selectIndex, out BlittableArrayWrapper ret) { }

	[Address(RVA = "0x1B01930", Offset = "0x1B01930", Length = "0x44")]
	[NativeMethod(Name = "TextSelectionService::GetLastCharacterIndexOnLine")]
	[Token(Token = "0x6000254")]
	internal static int GetLastCharacterIndexOnLine(IntPtr textGenerationInfo, int currentIndex) { }

	[Address(RVA = "0x1B01974", Offset = "0x1B01974", Length = "0x44")]
	[NativeMethod(Name = "TextSelectionService::GetLineHeight")]
	[Token(Token = "0x6000255")]
	internal static float GetLineHeight(IntPtr textGenerationInfo, int lineIndex) { }

	[Address(RVA = "0x1B019B8", Offset = "0x1B019B8", Length = "0x44")]
	[NativeMethod(Name = "TextSelectionService::GetLineNumberFromLogicalIndex")]
	[Token(Token = "0x6000256")]
	internal static int GetLineNumber(IntPtr textGenerationInfo, int logicalIndex) { }

	[Address(RVA = "0x1B01864", Offset = "0x1B01864", Length = "0x44")]
	[NativeMethod(Name = "TextSelectionService::GetStartOfNextWord")]
	[Token(Token = "0x6000251")]
	internal static int GetStartOfNextWord(IntPtr textGenerationInfo, int currentIndex) { }

	[Address(RVA = "0x1B01658", Offset = "0x1B01658", Length = "0x44")]
	[NativeMethod(Name = "TextSelectionService::LineDownCharacterPosition")]
	[Token(Token = "0x600024E")]
	internal static int LineDownCharacterPosition(IntPtr textGenerationInfo, int originalPos) { }

	[Address(RVA = "0x1B01614", Offset = "0x1B01614", Length = "0x44")]
	[NativeMethod(Name = "TextSelectionService::LineUpCharacterPosition")]
	[Token(Token = "0x600024D")]
	internal static int LineUpCharacterPosition(IntPtr textGenerationInfo, int originalPos) { }

	[Address(RVA = "0x1B01494", Offset = "0x1B01494", Length = "0x44")]
	[NativeMethod(Name = "TextSelectionService::NextCodePointIndex")]
	[Token(Token = "0x600024A")]
	internal static int NextCodePointIndex(IntPtr textGenerationInfo, int currentIndex) { }

	[Address(RVA = "0x1B01450", Offset = "0x1B01450", Length = "0x44")]
	[NativeMethod(Name = "TextSelectionService::PreviousCodePointIndex")]
	[Token(Token = "0x6000249")]
	internal static int PreviousCodePointIndex(IntPtr textGenerationInfo, int currentIndex) { }

	[Address(RVA = "0x1B01B0C", Offset = "0x1B01B0C", Length = "0x54")]
	[NativeMethod(Name = "TextSelectionService::SelectCurrentParagraph")]
	[Token(Token = "0x600025B")]
	internal static void SelectCurrentParagraph(IntPtr textGenerationInfo, ref int cursorIndex, ref int selectIndex) { }

	[Address(RVA = "0x1B013F4", Offset = "0x1B013F4", Length = "0x5C")]
	[NativeMethod(Name = "TextSelectionService::SelectCurrentWord")]
	[Token(Token = "0x6000248")]
	internal static void SelectCurrentWord(IntPtr textGenerationInfo, int currentIndex, ref int startIndex, ref int endIndex) { }

	[Address(RVA = "0x1B01A84", Offset = "0x1B01A84", Length = "0x44")]
	[NativeMethod(Name = "TextSelectionService::SelectToEndOfParagraph")]
	[Token(Token = "0x6000259")]
	internal static void SelectToEndOfParagraph(IntPtr textGenerationInfo, ref int cursorIndex) { }

	[Address(RVA = "0x1B01AC8", Offset = "0x1B01AC8", Length = "0x44")]
	[NativeMethod(Name = "TextSelectionService::SelectToNextParagraph")]
	[Token(Token = "0x600025A")]
	internal static void SelectToNextParagraph(IntPtr textGenerationInfo, ref int cursorIndex) { }

	[Address(RVA = "0x1B019FC", Offset = "0x1B019FC", Length = "0x44")]
	[NativeMethod(Name = "TextSelectionService::SelectToPreviousParagraph")]
	[Token(Token = "0x6000257")]
	internal static void SelectToPreviousParagraph(IntPtr textGenerationInfo, ref int cursorIndex) { }

	[Address(RVA = "0x1B01A40", Offset = "0x1B01A40", Length = "0x44")]
	[NativeMethod(Name = "TextSelectionService::SelectToStartOfParagraph")]
	[Token(Token = "0x6000258")]
	internal static void SelectToStartOfParagraph(IntPtr textGenerationInfo, ref int cursorIndex) { }

	[Address(RVA = "0x1B012B8", Offset = "0x1B012B8", Length = "0xE0")]
	[NativeMethod(Name = "TextSelectionService::Substring")]
	[Token(Token = "0x6000247")]
	internal static string Substring(IntPtr textGenerationInfo, int startIndex, int endIndex) { }

	[Address(RVA = "0x1B01398", Offset = "0x1B01398", Length = "0x5C")]
	[Token(Token = "0x600025C")]
	private static void Substring_Injected(IntPtr textGenerationInfo, int startIndex, int endIndex, out ManagedSpanWrapper ret) { }

}

