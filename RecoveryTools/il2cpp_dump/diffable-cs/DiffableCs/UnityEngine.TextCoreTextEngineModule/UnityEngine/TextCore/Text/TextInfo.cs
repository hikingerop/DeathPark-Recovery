namespace UnityEngine.TextCore.Text;

[Token(Token = "0x200005F")]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.IMGUIModule", "UnityEngine.UIElementsModule"})]
internal class TextInfo
{
	[Token(Token = "0x4000360")]
	private static Vector2 s_InfinityVectorPositive; //Field offset: 0x0
	[Token(Token = "0x4000361")]
	private static Vector2 s_InfinityVectorNegative; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000362")]
	public int characterCount; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000363")]
	public int spriteCount; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000364")]
	public int spaceCount; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000365")]
	public int wordCount; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000366")]
	public int linkCount; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000367")]
	public int lineCount; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000368")]
	public int materialCount; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000369")]
	public TextElementInfo[] textElementInfo; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400036A")]
	public WordInfo[] wordInfo; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400036B")]
	public LinkInfo[] linkInfo; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x400036C")]
	public LineInfo[] lineInfo; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x400036D")]
	public MeshInfo[] meshInfo; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x400036E")]
	public double lastTimeInCache; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x400036F")]
	public Action removedFromCache; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000370")]
	public bool hasMultipleColors; //Field offset: 0x68

	[Address(RVA = "0x1B06CEC", Offset = "0x1B06CEC", Length = "0x6C")]
	[Token(Token = "0x60002CE")]
	private static TextInfo() { }

	[Address(RVA = "0x1B05874", Offset = "0x1B05874", Length = "0x1A4")]
	[Token(Token = "0x60002B5")]
	public TextInfo() { }

	[Address(RVA = "0x1B0643C", Offset = "0x1B0643C", Length = "0x54")]
	[Token(Token = "0x60002B6")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal void Clear() { }

	[Address(RVA = "0x1B06504", Offset = "0x1B06504", Length = "0x174")]
	[Token(Token = "0x60002B8")]
	internal void ClearLineInfo() { }

	[Address(RVA = "0x1B06490", Offset = "0x1B06490", Length = "0x74")]
	[Token(Token = "0x60002B7")]
	internal void ClearMeshInfo(bool updateMesh) { }

	[Address(RVA = "0x1B06BD0", Offset = "0x1B06BD0", Length = "0x11C")]
	[Token(Token = "0x60002C6")]
	private static float DistanceToLine(Vector3 a, Vector3 b, Vector3 point) { }

	[Address(RVA = "0x1B03FC4", Offset = "0x1B03FC4", Length = "0x294")]
	[Token(Token = "0x60002C2")]
	public int FindIntersectingLink(Vector3 position, Rect screenRect, bool inverseYAxis = true) { }

	[Address(RVA = "0x1B06798", Offset = "0x1B06798", Length = "0x274")]
	[Token(Token = "0x60002C1")]
	public int FindNearestCharacterOnLine(Vector2 position, int line, bool visibleOnly) { }

	[Address(RVA = "0x1B066FC", Offset = "0x1B066FC", Length = "0x9C")]
	[Token(Token = "0x60002C0")]
	public int FindNearestLine(Vector2 position) { }

	[Address(RVA = "0x1B04704", Offset = "0x1B04704", Length = "0x54")]
	[Token(Token = "0x60002CA")]
	public float GetCharacterHeightFromIndex(int index) { }

	[Address(RVA = "0x1B042AC", Offset = "0x1B042AC", Length = "0x4C")]
	[Token(Token = "0x60002C3")]
	public int GetCorrespondingStringIndex(int index) { }

	[Address(RVA = "0x1B03AD0", Offset = "0x1B03AD0", Length = "0xB4")]
	[Token(Token = "0x60002BD")]
	public int GetCursorIndexFromPosition(Vector2 position, Rect screenRect, bool inverseYAxis = true) { }

	[Address(RVA = "0x1B06678", Offset = "0x1B06678", Length = "0x84")]
	[Token(Token = "0x60002BB")]
	public override Vector2 GetCursorPositionFromStringIndexUsingCharacterHeight(int index, Rect screenRect, float lineHeight, bool inverseYAxis = true) { }

	[Address(RVA = "0x1B038A0", Offset = "0x1B038A0", Length = "0xB4")]
	[Token(Token = "0x60002BC")]
	public Vector2 GetCursorPositionFromStringIndexUsingLineHeight(int index, Rect screenRect, float lineHeight, bool useXAdvance = false, bool inverseYAxis = true) { }

	[Address(RVA = "0x1B04574", Offset = "0x1B04574", Length = "0x4C")]
	[Token(Token = "0x60002C8")]
	public float GetLineHeight(int lineNumber) { }

	[Address(RVA = "0x1B0463C", Offset = "0x1B0463C", Length = "0x4C")]
	[Token(Token = "0x60002C9")]
	public float GetLineHeightFromCharacterIndex(int index) { }

	[Address(RVA = "0x1B043E4", Offset = "0x1B043E4", Length = "0x4C")]
	[Token(Token = "0x60002C4")]
	public LineInfo GetLineInfoFromCharacterIndex(int index) { }

	[Address(RVA = "0x1B044AC", Offset = "0x1B044AC", Length = "0x4C")]
	[Token(Token = "0x60002C7")]
	public int GetLineNumber(int index) { }

	[Address(RVA = "0x1B04E80", Offset = "0x1B04E80", Length = "0xAC")]
	[Token(Token = "0x60002CC")]
	public int IndexOf(char value, int startIndex) { }

	[Address(RVA = "0x1B04FEC", Offset = "0x1B04FEC", Length = "0x9C")]
	[Token(Token = "0x60002CD")]
	public int LastIndexOf(char value, int startIndex) { }

	[Address(RVA = "0x1B03C00", Offset = "0x1B03C00", Length = "0x12C")]
	[Token(Token = "0x60002BE")]
	public int LineDownCharacterPosition(int originalPos) { }

	[Address(RVA = "0x1B03DA8", Offset = "0x1B03DA8", Length = "0x138")]
	[Token(Token = "0x60002BF")]
	public int LineUpCharacterPosition(int originalPos) { }

	[Address(RVA = "0x1B06A0C", Offset = "0x1B06A0C", Length = "0x1C4")]
	[Token(Token = "0x60002C5")]
	private static bool PointIntersectRectangle(Vector3 m, Vector3 a, Vector3 b, Vector3 c, Vector3 d) { }

	[Address(RVA = "0x1B05E38", Offset = "0x1B05E38", Length = "0x2C")]
	[Token(Token = "0x60002B4")]
	public void RemoveFromCache() { }

	[Address(RVA = "0xF56E5C", Offset = "0xF56E5C", Length = "0xAC")]
	[Token(Token = "0x60002BA")]
	internal static void Resize(ref T[] array, int size, bool isBlockAllocated) { }

	[Address(RVA = "0xF56DFC", Offset = "0xF56DFC", Length = "0x60")]
	[Token(Token = "0x60002B9")]
	internal static void Resize(ref T[] array, int size) { }

	[Address(RVA = "0x1B047BC", Offset = "0x1B047BC", Length = "0x16C")]
	[Token(Token = "0x60002CB")]
	public string Substring(int startIndex, int length) { }

}

