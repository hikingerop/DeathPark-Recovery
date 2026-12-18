namespace System.Security;

[ComVisible(True)]
[Token(Token = "0x20002A9")]
public sealed class SecurityElement
{
	[Token(Token = "0x20002AA")]
	public class SecurityAttribute
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000B83")]
		private string _name; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000B84")]
		private string _value; //Field offset: 0x18

		[Token(Token = "0x17000254")]
		public string Name
		{
			[Address(RVA = "0x11672EC", Offset = "0x11672EC", Length = "0x8")]
			[Token(Token = "0x600172F")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000255")]
		public string Value
		{
			[Address(RVA = "0x11672F4", Offset = "0x11672F4", Length = "0x8")]
			[Token(Token = "0x6001730")]
			 get { } //Length: 8
		}

		[Address(RVA = "0x11662E4", Offset = "0x11662E4", Length = "0x15C")]
		[Token(Token = "0x600172E")]
		public SecurityAttribute(string name, string value) { }

		[Address(RVA = "0x11672EC", Offset = "0x11672EC", Length = "0x8")]
		[Token(Token = "0x600172F")]
		public string get_Name() { }

		[Address(RVA = "0x11672F4", Offset = "0x11672F4", Length = "0x8")]
		[Token(Token = "0x6001730")]
		public string get_Value() { }

	}

	[Token(Token = "0x4000B7E")]
	private static readonly Char[] invalid_tag_chars; //Field offset: 0x0
	[Token(Token = "0x4000B7F")]
	private static readonly Char[] invalid_text_chars; //Field offset: 0x8
	[Token(Token = "0x4000B80")]
	private static readonly Char[] invalid_attr_name_chars; //Field offset: 0x10
	[Token(Token = "0x4000B81")]
	private static readonly Char[] invalid_attr_value_chars; //Field offset: 0x18
	[Token(Token = "0x4000B82")]
	private static readonly Char[] invalid_chars; //Field offset: 0x20
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000B7A")]
	private string text; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000B7B")]
	private string tag; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000B7C")]
	private ArrayList attributes; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000B7D")]
	private ArrayList children; //Field offset: 0x28

	[Token(Token = "0x17000250")]
	public ArrayList Children
	{
		[Address(RVA = "0x1165DBC", Offset = "0x1165DBC", Length = "0x8")]
		[Token(Token = "0x600171C")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000253")]
	internal string m_strText
	{
		[Address(RVA = "0x1166F20", Offset = "0x1166F20", Length = "0x8")]
		[Token(Token = "0x600172B")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000251")]
	public string Tag
	{
		[Address(RVA = "0x1165DC4", Offset = "0x1165DC4", Length = "0x8")]
		[Token(Token = "0x600171D")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000252")]
	public string Text
	{
		[Address(RVA = "0x1165CC8", Offset = "0x1165CC8", Length = "0xF4")]
		[Token(Token = "0x600171E")]
		 set { } //Length: 244
	}

	[Address(RVA = "0x1167168", Offset = "0x1167168", Length = "0x184")]
	[Token(Token = "0x600172D")]
	private static SecurityElement() { }

	[Address(RVA = "0x1163F44", Offset = "0x1163F44", Length = "0x8")]
	[Token(Token = "0x600171A")]
	public SecurityElement(string tag) { }

	[Address(RVA = "0x1165B08", Offset = "0x1165B08", Length = "0x144")]
	[Token(Token = "0x600171B")]
	public SecurityElement(string tag, string text) { }

	[Address(RVA = "0x1163F4C", Offset = "0x1163F4C", Length = "0x194")]
	[Token(Token = "0x600171F")]
	public void AddAttribute(string name, string value) { }

	[Address(RVA = "0x11640E0", Offset = "0x11640E0", Length = "0xCC")]
	[Token(Token = "0x6001720")]
	public void AddChild(SecurityElement child) { }

	[Address(RVA = "0x1166440", Offset = "0x1166440", Length = "0x208")]
	[Token(Token = "0x6001721")]
	public static string Escape(string str) { }

	[Address(RVA = "0x1165DBC", Offset = "0x1165DBC", Length = "0x8")]
	[Token(Token = "0x600171C")]
	public ArrayList get_Children() { }

	[Address(RVA = "0x1165DC4", Offset = "0x1165DC4", Length = "0x8")]
	[Token(Token = "0x600171D")]
	public string get_Tag() { }

	[Address(RVA = "0x1166018", Offset = "0x1166018", Length = "0x2CC")]
	[Token(Token = "0x600172A")]
	internal SecurityAttribute GetAttribute(string name) { }

	[Address(RVA = "0x1166648", Offset = "0x1166648", Length = "0x7C")]
	[Token(Token = "0x6001723")]
	public static bool IsValidAttributeName(string name) { }

	[Address(RVA = "0x11666C4", Offset = "0x11666C4", Length = "0x7C")]
	[Token(Token = "0x6001724")]
	public static bool IsValidAttributeValue(string value) { }

	[Address(RVA = "0x1165C4C", Offset = "0x1165C4C", Length = "0x7C")]
	[Token(Token = "0x6001725")]
	public static bool IsValidTag(string tag) { }

	[Address(RVA = "0x1165DCC", Offset = "0x1165DCC", Length = "0x7C")]
	[Token(Token = "0x6001726")]
	public static bool IsValidText(string text) { }

	[Address(RVA = "0x1166740", Offset = "0x1166740", Length = "0x124")]
	[Token(Token = "0x6001727")]
	public SecurityElement SearchForChildByTag(string tag) { }

	[Address(RVA = "0x1166F28", Offset = "0x1166F28", Length = "0x240")]
	[Token(Token = "0x600172C")]
	internal string SearchForTextOfLocalName(string strLocalName) { }

	[Address(RVA = "0x1166F20", Offset = "0x1166F20", Length = "0x8")]
	[Token(Token = "0x600172B")]
	internal void set_m_strText(string value) { }

	[Address(RVA = "0x1165CC8", Offset = "0x1165CC8", Length = "0xF4")]
	[Token(Token = "0x600171E")]
	public void set_Text(string value) { }

	[Address(RVA = "0x1166864", Offset = "0x1166864", Length = "0x88")]
	[Token(Token = "0x6001728")]
	public virtual string ToString() { }

	[Address(RVA = "0x11668EC", Offset = "0x11668EC", Length = "0x634")]
	[Token(Token = "0x6001729")]
	private void ToXml(ref StringBuilder s, int level) { }

	[Address(RVA = "0x1165E48", Offset = "0x1165E48", Length = "0x1D0")]
	[Token(Token = "0x6001722")]
	private static string Unescape(string str) { }

}

