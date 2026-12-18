namespace UnityEngine.TextCore;

[Token(Token = "0x200000D")]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
internal static class RichTextTagParser
{
	[Nullable(0)]
	[NullableContext(1)]
	[Token(Token = "0x2000015")]
	public class ParseError : IEquatable<ParseError>
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400006E")]
		public readonly int position; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400006F")]
		public readonly string message; //Field offset: 0x18

		[CompilerGenerated]
		[Token(Token = "0x17000007")]
		protected override Type EqualityContract
		{
			[Address(RVA = "0x1ACFF80", Offset = "0x1ACFF80", Length = "0x60")]
			[CompilerGenerated]
			[Token(Token = "0x6000028")]
			 get { } //Length: 96
		}

		[Address(RVA = "0x1ACCE48", Offset = "0x1ACCE48", Length = "0x30")]
		[Token(Token = "0x6000029")]
		internal ParseError(string message, int position) { }

		[Address(RVA = "0x1AD0278", Offset = "0x1AD0278", Length = "0x88")]
		[CompilerGenerated]
		[NullableContext(2)]
		[Token(Token = "0x600002D")]
		public virtual bool Equals(object obj) { }

		[Address(RVA = "0x1AD0300", Offset = "0x1AD0300", Length = "0x124")]
		[CompilerGenerated]
		[NullableContext(2)]
		[Token(Token = "0x600002E")]
		public override bool Equals(ParseError other) { }

		[Address(RVA = "0x1ACFF80", Offset = "0x1ACFF80", Length = "0x60")]
		[CompilerGenerated]
		[Token(Token = "0x6000028")]
		protected override Type get_EqualityContract() { }

		[Address(RVA = "0x1AD0180", Offset = "0x1AD0180", Length = "0xF8")]
		[CompilerGenerated]
		[Token(Token = "0x600002C")]
		public virtual int GetHashCode() { }

		[Address(RVA = "0x1AD00C8", Offset = "0x1AD00C8", Length = "0xB8")]
		[CompilerGenerated]
		[Token(Token = "0x600002B")]
		protected override bool PrintMembers(StringBuilder builder) { }

		[Address(RVA = "0x1ACFFE0", Offset = "0x1ACFFE0", Length = "0xE8")]
		[CompilerGenerated]
		[Token(Token = "0x600002A")]
		public virtual string ToString() { }

	}

	[Token(Token = "0x2000014")]
	internal struct Segment
	{
		[FieldOffset(Offset = "0x0")]
		[Nullable(2)]
		[Token(Token = "0x400006B")]
		public List<Tag> tags; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400006C")]
		public int start; //Field offset: 0x8
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400006D")]
		public int end; //Field offset: 0xC

	}

	[Token(Token = "0x2000013")]
	public struct Tag
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000066")]
		public TagType tagType; //Field offset: 0x0
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000067")]
		public bool isClosing; //Field offset: 0x4
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000068")]
		public int start; //Field offset: 0x8
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000069")]
		public int end; //Field offset: 0xC
		[FieldOffset(Offset = "0x10")]
		[Nullable(2)]
		[Token(Token = "0x400006A")]
		public TagValue value; //Field offset: 0x10

	}

	[Token(Token = "0x200000E")]
	internal enum TagType
	{
		Hyperlink = 0,
		Align = 1,
		AllCaps = 2,
		Alpha = 3,
		Bold = 4,
		Br = 5,
		Color = 6,
		CSpace = 7,
		Font = 8,
		FontWeight = 9,
		Italic = 10,
		Indent = 11,
		LineHeight = 12,
		LineIndent = 13,
		Link = 14,
		Lowercase = 15,
		Mark = 16,
		Mspace = 17,
		NoBr = 18,
		NoParse = 19,
		Strikethrough = 20,
		Size = 21,
		SmallCaps = 22,
		Space = 23,
		Sprite = 24,
		Style = 25,
		Subscript = 26,
		Superscript = 27,
		Underline = 28,
		Uppercase = 29,
		Unknown = 30,
	}

	[Nullable(0)]
	[NullableContext(1)]
	[Token(Token = "0x200000F")]
	public class TagTypeInfo : IEquatable<TagTypeInfo>
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000055")]
		public TagType TagType; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000056")]
		public string name; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000057")]
		public TagValueType valueType; //Field offset: 0x20
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000058")]
		public TagUnitType unitType; //Field offset: 0x24

		[CompilerGenerated]
		[Token(Token = "0x17000003")]
		protected override Type EqualityContract
		{
			[Address(RVA = "0x1ACF3EC", Offset = "0x1ACF3EC", Length = "0x60")]
			[CompilerGenerated]
			[Token(Token = "0x6000017")]
			 get { } //Length: 96
		}

		[Address(RVA = "0x1ACF3A8", Offset = "0x1ACF3A8", Length = "0x44")]
		[Token(Token = "0x6000018")]
		internal TagTypeInfo(TagType tagType, string name, TagValueType valueType = 0, TagUnitType unitType = 0) { }

		[Address(RVA = "0x1ACF874", Offset = "0x1ACF874", Length = "0x88")]
		[CompilerGenerated]
		[NullableContext(2)]
		[Token(Token = "0x600001C")]
		public virtual bool Equals(object obj) { }

		[Address(RVA = "0x1ACF8FC", Offset = "0x1ACF8FC", Length = "0x194")]
		[CompilerGenerated]
		[NullableContext(2)]
		[Token(Token = "0x600001D")]
		public override bool Equals(TagTypeInfo other) { }

		[Address(RVA = "0x1ACF3EC", Offset = "0x1ACF3EC", Length = "0x60")]
		[CompilerGenerated]
		[Token(Token = "0x6000017")]
		protected override Type get_EqualityContract() { }

		[Address(RVA = "0x1ACF6FC", Offset = "0x1ACF6FC", Length = "0x178")]
		[CompilerGenerated]
		[Token(Token = "0x600001B")]
		public virtual int GetHashCode() { }

		[Address(RVA = "0x1ACF534", Offset = "0x1ACF534", Length = "0x1C8")]
		[CompilerGenerated]
		[Token(Token = "0x600001A")]
		protected override bool PrintMembers(StringBuilder builder) { }

		[Address(RVA = "0x1ACF44C", Offset = "0x1ACF44C", Length = "0xE8")]
		[CompilerGenerated]
		[Token(Token = "0x6000019")]
		public virtual string ToString() { }

	}

	[Token(Token = "0x2000011")]
	public enum TagUnitType
	{
		Pixels = 0,
		FontUnits = 1,
		Percentage = 2,
	}

	[Nullable(0)]
	[NullableContext(2)]
	[Token(Token = "0x2000012")]
	public class TagValue : IEquatable<TagValue>
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000062")]
		internal TagValueType type; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000063")]
		private string m_stringValue; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000064")]
		private float m_numericalValue; //Field offset: 0x20
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000065")]
		private Color m_colorValue; //Field offset: 0x24

		[Token(Token = "0x17000006")]
		internal Color ColorValue
		{
			[Address(RVA = "0x1ACE49C", Offset = "0x1ACE49C", Length = "0x64")]
			[Token(Token = "0x6000022")]
			internal get { } //Length: 100
		}

		[CompilerGenerated]
		[Nullable(1)]
		[Token(Token = "0x17000004")]
		protected override Type EqualityContract
		{
			[Address(RVA = "0x1ACFA90", Offset = "0x1ACFA90", Length = "0x60")]
			[CompilerGenerated]
			[NullableContext(1)]
			[Token(Token = "0x600001E")]
			 get { } //Length: 96
		}

		[Token(Token = "0x17000005")]
		internal string StringValue
		{
			[Address(RVA = "0x1ACE500", Offset = "0x1ACE500", Length = "0x60")]
			[Token(Token = "0x6000021")]
			internal get { } //Length: 96
		}

		[Address(RVA = "0x1ACCE78", Offset = "0x1ACCE78", Length = "0x48")]
		[Token(Token = "0x600001F")]
		internal TagValue(Color value) { }

		[Address(RVA = "0x1ACCEC0", Offset = "0x1ACCEC0", Length = "0x30")]
		[NullableContext(1)]
		[Token(Token = "0x6000020")]
		internal TagValue(string value) { }

		[Address(RVA = "0x1ACFD5C", Offset = "0x1ACFD5C", Length = "0x88")]
		[CompilerGenerated]
		[Token(Token = "0x6000026")]
		public virtual bool Equals(object obj) { }

		[Address(RVA = "0x1ACFDE4", Offset = "0x1ACFDE4", Length = "0x19C")]
		[CompilerGenerated]
		[Token(Token = "0x6000027")]
		public override bool Equals(TagValue other) { }

		[Address(RVA = "0x1ACE49C", Offset = "0x1ACE49C", Length = "0x64")]
		[Token(Token = "0x6000022")]
		internal Color get_ColorValue() { }

		[Address(RVA = "0x1ACFA90", Offset = "0x1ACFA90", Length = "0x60")]
		[CompilerGenerated]
		[NullableContext(1)]
		[Token(Token = "0x600001E")]
		protected override Type get_EqualityContract() { }

		[Address(RVA = "0x1ACE500", Offset = "0x1ACE500", Length = "0x60")]
		[Token(Token = "0x6000021")]
		internal string get_StringValue() { }

		[Address(RVA = "0x1ACFBE0", Offset = "0x1ACFBE0", Length = "0x17C")]
		[CompilerGenerated]
		[Token(Token = "0x6000025")]
		public virtual int GetHashCode() { }

		[Address(RVA = "0x1ACFBD8", Offset = "0x1ACFBD8", Length = "0x8")]
		[CompilerGenerated]
		[NullableContext(1)]
		[Token(Token = "0x6000024")]
		protected override bool PrintMembers(StringBuilder builder) { }

		[Address(RVA = "0x1ACFAF0", Offset = "0x1ACFAF0", Length = "0xE8")]
		[CompilerGenerated]
		[NullableContext(1)]
		[Token(Token = "0x6000023")]
		public virtual string ToString() { }

	}

	[Token(Token = "0x2000010")]
	public enum TagValueType
	{
		None = 0,
		NumericalValue = 1,
		StringValue = 2,
		ColorValue = 4,
	}

	[Nullable(1)]
	[Token(Token = "0x4000034")]
	internal static readonly TagTypeInfo[] TagsInfo; //Field offset: 0x0

	[Address(RVA = "0x1ACE838", Offset = "0x1ACE838", Length = "0xB70")]
	[Token(Token = "0x6000016")]
	private static RichTextTagParser() { }

	[Address(RVA = "0x1ACDED4", Offset = "0x1ACDED4", Length = "0x264")]
	[NullableContext(1)]
	[Token(Token = "0x6000013")]
	private static int AddLink(TagType type, string value, List<ValueTuple`3<Int32, TagType, String>> links) { }

	[Address(RVA = "0x1ACDE08", Offset = "0x1ACDE08", Length = "0xCC")]
	[NullableContext(1)]
	[Token(Token = "0x6000012")]
	internal static void ApplyStateToSegment(string input, List<Tag> tags, Segment[] segments) { }

	[Address(RVA = "0x1ACE560", Offset = "0x1ACE560", Length = "0x2D8")]
	[Token(Token = "0x6000015")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static void CreateTextGenerationSettingsArray(ref NativeTextGenerationSettings tgs, List<ValueTuple`3<Int32, TagType, String>> links, Color hyperlinkColor) { }

	[Address(RVA = "0x1ACE138", Offset = "0x1ACE138", Length = "0x364")]
	[Token(Token = "0x6000014")]
	private static TextSpan CreateTextSpan(Segment segment, ref NativeTextGenerationSettings tgs, List<ValueTuple`3<Int32, TagType, String>> links, Color hyperlinkColor) { }

	[Address(RVA = "0x1ACC418", Offset = "0x1ACC418", Length = "0xA30")]
	[NullableContext(1)]
	[Token(Token = "0x600000F")]
	internal static List<Tag> FindTags(string inputStr, List<ParseError> errors = null) { }

	[Address(RVA = "0x1ACDBF0", Offset = "0x1ACDBF0", Length = "0x218")]
	[NullableContext(1)]
	[Token(Token = "0x6000011")]
	internal static Segment[] GenerateSegments(string input, List<Tag> tags) { }

	[Address(RVA = "0x1ACCEF0", Offset = "0x1ACCEF0", Length = "0xD00")]
	[NullableContext(1)]
	[Token(Token = "0x6000010")]
	internal static List<Tag> PickResultingTags(List<Tag> allTags, string input, int atPosition, List<Tag> applicableTags = null) { }

	[Address(RVA = "0x1ACC194", Offset = "0x1ACC194", Length = "0x284")]
	[Token(Token = "0x600000E")]
	private static bool SpanToEnum(ReadOnlySpan<Char> tagCandidate, out TagType tagType, out string error, out ReadOnlySpan<Char>& attribute) { }

	[Address(RVA = "0x1ACC06C", Offset = "0x1ACC06C", Length = "0x128")]
	[Token(Token = "0x600000D")]
	private static bool tagMatch(ReadOnlySpan<Char> tagCandidate, string tagName) { }

}

