namespace UnityEngine.TextCore;

[NativeHeader("Modules/TextCoreTextEngine/Native/TextGenerationSettings.h")]
[Token(Token = "0x2000005")]
[UsedByNativeCode("TextGenerationSettings")]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.IMGUIModule", "UnityEngine.UIElementsModule"})]
internal struct NativeTextGenerationSettings
{
	[CompilerGenerated]
	[Token(Token = "0x2000006")]
	private sealed class <>c
	{
		[Token(Token = "0x4000016")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x4000017")]
		public static Predicate<TextSpan> <>9__20_0; //Field offset: 0x8

		[Address(RVA = "0x1ACBFF8", Offset = "0x1ACBFF8", Length = "0x5C")]
		[Token(Token = "0x6000009")]
		private static <>c() { }

		[Address(RVA = "0x1ACC054", Offset = "0x1ACC054", Length = "0x8")]
		[Token(Token = "0x600000A")]
		public <>c() { }

		[Address(RVA = "0x1ACC05C", Offset = "0x1ACC05C", Length = "0x10")]
		[Token(Token = "0x600000B")]
		internal bool <get_hasLink>b__20_0(TextSpan span) { }

	}

	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000003")]
	public IntPtr fontAsset; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000004")]
	public IntPtr textSettings; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000005")]
	public string text; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000006")]
	public int screenWidth; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000007")]
	public int screenHeight; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000008")]
	public WhiteSpace wordWrap; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000009")]
	public TextOverflow overflow; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400000A")]
	public LanguageDirection languageDirection; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x400000B")]
	public int vertexPadding; //Field offset: 0x2C
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400000C")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal HorizontalAlignment horizontalAlignment; //Field offset: 0x30
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x400000D")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal VerticalAlignment verticalAlignment; //Field offset: 0x34
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400000E")]
	public int fontSize; //Field offset: 0x38
	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x400000F")]
	public FontStyles fontStyle; //Field offset: 0x3C
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000010")]
	public TextFontWeight fontWeight; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000011")]
	public TextSpan[] textSpans; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000012")]
	public Color32 color; //Field offset: 0x50
	[FieldOffset(Offset = "0x54")]
	[Token(Token = "0x4000013")]
	public int characterSpacing; //Field offset: 0x54
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000014")]
	public int wordSpacing; //Field offset: 0x58
	[FieldOffset(Offset = "0x5C")]
	[Token(Token = "0x4000015")]
	public int paragraphSpacing; //Field offset: 0x5C

	[Token(Token = "0x17000002")]
	public static NativeTextGenerationSettings Default
	{
		[Address(RVA = "0x1ACB3F0", Offset = "0x1ACB3F0", Length = "0x4C")]
		[Token(Token = "0x6000007")]
		 get { } //Length: 76
	}

	[Token(Token = "0x17000001")]
	public bool hasLink
	{
		[Address(RVA = "0x1ACB2C0", Offset = "0x1ACB2C0", Length = "0x10C")]
		[Token(Token = "0x6000005")]
		 get { } //Length: 268
	}

	[Address(RVA = "0x1ACB3CC", Offset = "0x1ACB3CC", Length = "0x24")]
	[IsReadOnly]
	[Token(Token = "0x6000006")]
	public TextSpan CreateTextSpan() { }

	[Address(RVA = "0x1ACB3F0", Offset = "0x1ACB3F0", Length = "0x4C")]
	[Token(Token = "0x6000007")]
	public static NativeTextGenerationSettings get_Default() { }

	[Address(RVA = "0x1ACB2C0", Offset = "0x1ACB2C0", Length = "0x10C")]
	[Token(Token = "0x6000005")]
	public bool get_hasLink() { }

	[Address(RVA = "0x1ACB43C", Offset = "0x1ACB43C", Length = "0x854")]
	[Token(Token = "0x6000008")]
	public virtual string ToString() { }

}

