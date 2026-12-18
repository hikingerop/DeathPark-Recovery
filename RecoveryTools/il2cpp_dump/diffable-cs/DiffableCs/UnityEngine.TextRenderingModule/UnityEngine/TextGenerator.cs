namespace UnityEngine;

[NativeHeader("Modules/TextRendering/TextGenerator.h")]
[Token(Token = "0x2000005")]
[UsedByNativeCode]
public sealed class TextGenerator : IDisposable
{
	[Token(Token = "0x2000006")]
	public static class BindingsMarshaller
	{

		[Address(RVA = "0x1B0A420", Offset = "0x1B0A420", Length = "0x14")]
		[Token(Token = "0x6000028")]
		public static IntPtr ConvertToNative(TextGenerator textGenerator) { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400001D")]
	internal IntPtr m_Ptr; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400001E")]
	private string m_LastString; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400001F")]
	private TextGenerationSettings m_LastSettings; //Field offset: 0x20
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4000020")]
	private bool m_HasGenerated; //Field offset: 0x80
	[FieldOffset(Offset = "0x84")]
	[Token(Token = "0x4000021")]
	private TextGenerationError m_LastValid; //Field offset: 0x84
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x4000022")]
	private readonly List<UIVertex> m_Verts; //Field offset: 0x88
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x4000023")]
	private readonly List<UICharInfo> m_Characters; //Field offset: 0x90
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x4000024")]
	private readonly List<UILineInfo> m_Lines; //Field offset: 0x98
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x4000025")]
	private bool m_CachedVerts; //Field offset: 0xA0
	[FieldOffset(Offset = "0xA1")]
	[Token(Token = "0x4000026")]
	private bool m_CachedCharacters; //Field offset: 0xA1
	[FieldOffset(Offset = "0xA2")]
	[Token(Token = "0x4000027")]
	private bool m_CachedLines; //Field offset: 0xA2

	[Token(Token = "0x17000006")]
	public int characterCount
	{
		[Address(RVA = "0x1B092E8", Offset = "0x1B092E8", Length = "0x50")]
		[Token(Token = "0x6000018")]
		 get { } //Length: 80
	}

	[Token(Token = "0x17000001")]
	public int characterCountVisible
	{
		[Address(RVA = "0x1B092D4", Offset = "0x1B092D4", Length = "0x14")]
		[Token(Token = "0x6000008")]
		 get { } //Length: 20
	}

	[Token(Token = "0x17000003")]
	public IList<UICharInfo> characters
	{
		[Address(RVA = "0x1B09E04", Offset = "0x1B09E04", Length = "0x30")]
		[Token(Token = "0x6000015")]
		 get { } //Length: 48
	}

	[Token(Token = "0x17000007")]
	public int lineCount
	{
		[Address(RVA = "0x1B09EE4", Offset = "0x1B09EE4", Length = "0x50")]
		[Token(Token = "0x6000019")]
		 get { } //Length: 80
	}

	[Token(Token = "0x17000004")]
	public IList<UILineInfo> lines
	{
		[Address(RVA = "0x1B09E34", Offset = "0x1B09E34", Length = "0x30")]
		[Token(Token = "0x6000016")]
		 get { } //Length: 48
	}

	[Token(Token = "0x17000005")]
	public Rect rectExtents
	{
		[Address(RVA = "0x1B09814", Offset = "0x1B09814", Length = "0x6C")]
		[Token(Token = "0x6000017")]
		 get { } //Length: 108
	}

	[Token(Token = "0x17000002")]
	public IList<UIVertex> verts
	{
		[Address(RVA = "0x1B09DD4", Offset = "0x1B09DD4", Length = "0x30")]
		[Token(Token = "0x6000014")]
		 get { } //Length: 48
	}

	[Address(RVA = "0x1B08FC4", Offset = "0x1B08FC4", Length = "0x8")]
	[Token(Token = "0x6000004")]
	public TextGenerator() { }

	[Address(RVA = "0x1B08FCC", Offset = "0x1B08FCC", Length = "0x14C")]
	[Token(Token = "0x6000005")]
	public TextGenerator(int initialCapacity) { }

	[Address(RVA = "0x1B09140", Offset = "0x1B09140", Length = "0x10C")]
	[Token(Token = "0x6000006")]
	protected virtual void Finalize() { }

	[Address(RVA = "0x1B092E8", Offset = "0x1B092E8", Length = "0x50")]
	[Token(Token = "0x6000018")]
	public int get_characterCount() { }

	[Address(RVA = "0x1B09EA8", Offset = "0x1B09EA8", Length = "0x3C")]
	[Token(Token = "0x6000022")]
	private static int get_characterCount_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1B092D4", Offset = "0x1B092D4", Length = "0x14")]
	[Token(Token = "0x6000008")]
	public int get_characterCountVisible() { }

	[Address(RVA = "0x1B09E04", Offset = "0x1B09E04", Length = "0x30")]
	[Token(Token = "0x6000015")]
	public IList<UICharInfo> get_characters() { }

	[Address(RVA = "0x1B09EE4", Offset = "0x1B09EE4", Length = "0x50")]
	[Token(Token = "0x6000019")]
	public int get_lineCount() { }

	[Address(RVA = "0x1B09F34", Offset = "0x1B09F34", Length = "0x3C")]
	[Token(Token = "0x6000023")]
	private static int get_lineCount_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1B09E34", Offset = "0x1B09E34", Length = "0x30")]
	[Token(Token = "0x6000016")]
	public IList<UILineInfo> get_lines() { }

	[Address(RVA = "0x1B09814", Offset = "0x1B09814", Length = "0x6C")]
	[Token(Token = "0x6000017")]
	public Rect get_rectExtents() { }

	[Address(RVA = "0x1B09E64", Offset = "0x1B09E64", Length = "0x44")]
	[Token(Token = "0x6000021")]
	private static void get_rectExtents_Injected(IntPtr _unity_self, out Rect ret) { }

	[Address(RVA = "0x1B09DD4", Offset = "0x1B09DD4", Length = "0x30")]
	[Token(Token = "0x6000014")]
	public IList<UIVertex> get_verts() { }

	[Address(RVA = "0x1B09654", Offset = "0x1B09654", Length = "0x4")]
	[Token(Token = "0x600000B")]
	public void GetCharacters(List<UICharInfo> characters) { }

	[Address(RVA = "0x1B09658", Offset = "0x1B09658", Length = "0x58")]
	[NativeThrows]
	[Token(Token = "0x600001F")]
	private void GetCharactersInternal(object characters) { }

	[Address(RVA = "0x1B0A398", Offset = "0x1B0A398", Length = "0x44")]
	[Token(Token = "0x6000026")]
	private static void GetCharactersInternal_Injected(IntPtr _unity_self, object characters) { }

	[Address(RVA = "0x1B096B0", Offset = "0x1B096B0", Length = "0x4")]
	[Token(Token = "0x600000C")]
	public void GetLines(List<UILineInfo> lines) { }

	[Address(RVA = "0x1B096B4", Offset = "0x1B096B4", Length = "0x58")]
	[NativeThrows]
	[Token(Token = "0x6000020")]
	private void GetLinesInternal(object lines) { }

	[Address(RVA = "0x1B0A3DC", Offset = "0x1B0A3DC", Length = "0x44")]
	[Token(Token = "0x6000027")]
	private static void GetLinesInternal_Injected(IntPtr _unity_self, object lines) { }

	[Address(RVA = "0x1B09880", Offset = "0x1B09880", Length = "0x5C")]
	[Token(Token = "0x600000F")]
	public float GetPreferredHeight(string str, TextGenerationSettings settings) { }

	[Address(RVA = "0x1B09768", Offset = "0x1B09768", Length = "0x60")]
	[Token(Token = "0x600000E")]
	public float GetPreferredWidth(string str, TextGenerationSettings settings) { }

	[Address(RVA = "0x1B0970C", Offset = "0x1B0970C", Length = "0x4")]
	[Token(Token = "0x600000D")]
	public void GetVertices(List<UIVertex> vertices) { }

	[Address(RVA = "0x1B09710", Offset = "0x1B09710", Length = "0x58")]
	[NativeThrows]
	[Token(Token = "0x600001E")]
	private void GetVerticesInternal(object vertices) { }

	[Address(RVA = "0x1B0A354", Offset = "0x1B0A354", Length = "0x44")]
	[Token(Token = "0x6000025")]
	private static void GetVerticesInternal_Injected(IntPtr _unity_self, object vertices) { }

	[Address(RVA = "0x1B09118", Offset = "0x1B09118", Length = "0x28")]
	[NativeMethod(IsThreadSafe = True)]
	[Token(Token = "0x600001A")]
	private static IntPtr Internal_Create() { }

	[Address(RVA = "0x1B09298", Offset = "0x1B09298", Length = "0x3C")]
	[NativeMethod(IsThreadSafe = True)]
	[Token(Token = "0x600001B")]
	private static void Internal_Destroy(IntPtr ptr) { }

	[Address(RVA = "0x1B0964C", Offset = "0x1B0964C", Length = "0x8")]
	[Token(Token = "0x600000A")]
	public void Invalidate() { }

	[Address(RVA = "0x1B097C8", Offset = "0x1B097C8", Length = "0x4C")]
	[Token(Token = "0x6000011")]
	public bool Populate(string str, TextGenerationSettings settings) { }

	[Address(RVA = "0x1B09F70", Offset = "0x1B09F70", Length = "0x2B0")]
	[Token(Token = "0x600001C")]
	internal bool Populate_Internal(string str, Font font, Color color, int fontSize, float scaleFactor, float lineSpacing, FontStyle style, bool richText, bool resizeTextForBestFit, int resizeTextMinSize, int resizeTextMaxSize, int verticalOverFlow, int horizontalOverflow, bool updateBounds, TextAnchor anchor, float extentsX, float extentsY, float pivotX, float pivotY, bool generateOutOfBounds, bool alignByGeometry, out uint error) { }

	[Address(RVA = "0x1B09C28", Offset = "0x1B09C28", Length = "0x1AC")]
	[Token(Token = "0x600001D")]
	internal bool Populate_Internal(string str, Font font, Color color, int fontSize, float scaleFactor, float lineSpacing, FontStyle style, bool richText, bool resizeTextForBestFit, int resizeTextMinSize, int resizeTextMaxSize, VerticalWrapMode verticalOverFlow, HorizontalWrapMode horizontalOverflow, bool updateBounds, TextAnchor anchor, Vector2 extents, Vector2 pivot, bool generateOutOfBounds, bool alignByGeometry, out TextGenerationError error) { }

	[Address(RVA = "0x1B0A220", Offset = "0x1B0A220", Length = "0x134")]
	[Token(Token = "0x6000024")]
	private static bool Populate_Internal_Injected(IntPtr _unity_self, ref ManagedSpanWrapper str, IntPtr font, in Color color, int fontSize, float scaleFactor, float lineSpacing, FontStyle style, bool richText, bool resizeTextForBestFit, int resizeTextMinSize, int resizeTextMaxSize, int verticalOverFlow, int horizontalOverflow, bool updateBounds, TextAnchor anchor, float extentsX, float extentsY, float pivotX, float pivotY, bool generateOutOfBounds, bool alignByGeometry, out uint error) { }

	[Address(RVA = "0x1B09B20", Offset = "0x1B09B20", Length = "0x108")]
	[Token(Token = "0x6000013")]
	private TextGenerationError PopulateAlways(string str, TextGenerationSettings settings) { }

	[Address(RVA = "0x1B09A90", Offset = "0x1B09A90", Length = "0x90")]
	[Token(Token = "0x6000012")]
	private TextGenerationError PopulateWithError(string str, TextGenerationSettings settings) { }

	[Address(RVA = "0x1B098DC", Offset = "0x1B098DC", Length = "0x1B4")]
	[Token(Token = "0x6000010")]
	public bool PopulateWithErrors(string str, TextGenerationSettings settings, GameObject context) { }

	[Address(RVA = "0x1B0924C", Offset = "0x1B0924C", Length = "0x4C")]
	[Token(Token = "0x6000007")]
	private override void System.IDisposable.Dispose() { }

	[Address(RVA = "0x1B09338", Offset = "0x1B09338", Length = "0x29C")]
	[Token(Token = "0x6000009")]
	private TextGenerationSettings ValidatedSettings(TextGenerationSettings settings) { }

}

