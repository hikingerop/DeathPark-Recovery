namespace UnityEngine.UIElements;

[Token(Token = "0x200043A")]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
internal struct StyleSelectorPart
{
	[FieldOffset(Offset = "0x0")]
	[SerializeField]
	[Token(Token = "0x4000DC2")]
	private string m_Value; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[SerializeField]
	[Token(Token = "0x4000DC3")]
	private StyleSelectorType m_Type; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000DC4")]
	internal object tempData; //Field offset: 0x10

	[Token(Token = "0x17000885")]
	public internal StyleSelectorType type
	{
		[Address(RVA = "0x1B8AD0C", Offset = "0x1B8AD0C", Length = "0x8")]
		[Token(Token = "0x6001F8D")]
		 get { } //Length: 8
		[Address(RVA = "0x1B8B824", Offset = "0x1B8B824", Length = "0x8")]
		[Token(Token = "0x6001F8E")]
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000884")]
	public string value
	{
		[Address(RVA = "0x1B8AD14", Offset = "0x1B8AD14", Length = "0x8")]
		[Token(Token = "0x6001F8C")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1B8B82C", Offset = "0x1B8B82C", Length = "0x18")]
	[Token(Token = "0x6001F90")]
	public static StyleSelectorPart CreateClass(string className) { }

	[Address(RVA = "0x1B8B844", Offset = "0x1B8B844", Length = "0x18")]
	[Token(Token = "0x6001F91")]
	public static StyleSelectorPart CreateId(string Id) { }

	[Address(RVA = "0x1B8B85C", Offset = "0x1B8B85C", Length = "0x18")]
	[Token(Token = "0x6001F92")]
	public static StyleSelectorPart CreatePredicate(object predicate) { }

	[Address(RVA = "0x1B8AD0C", Offset = "0x1B8AD0C", Length = "0x8")]
	[Token(Token = "0x6001F8D")]
	public StyleSelectorType get_type() { }

	[Address(RVA = "0x1B8AD14", Offset = "0x1B8AD14", Length = "0x8")]
	[Token(Token = "0x6001F8C")]
	public string get_value() { }

	[Address(RVA = "0x1B8B824", Offset = "0x1B8B824", Length = "0x8")]
	[Token(Token = "0x6001F8E")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal void set_type(StyleSelectorType value) { }

	[Address(RVA = "0x1B8B714", Offset = "0x1B8B714", Length = "0x110")]
	[Token(Token = "0x6001F8F")]
	public virtual string ToString() { }

}

