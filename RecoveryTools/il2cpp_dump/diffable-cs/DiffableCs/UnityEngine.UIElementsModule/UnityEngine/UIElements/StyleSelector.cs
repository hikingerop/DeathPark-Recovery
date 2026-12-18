namespace UnityEngine.UIElements;

[Token(Token = "0x2000438")]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
internal class StyleSelector
{
	[CompilerGenerated]
	[Token(Token = "0x2000439")]
	private sealed class <>c
	{
		[Token(Token = "0x4000DC0")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x4000DC1")]
		public static Func<StyleSelectorPart, String> <>9__10_0; //Field offset: 0x8

		[Address(RVA = "0x1B8B6A8", Offset = "0x1B8B6A8", Length = "0x5C")]
		[Token(Token = "0x6001F89")]
		private static <>c() { }

		[Address(RVA = "0x1B8B704", Offset = "0x1B8B704", Length = "0x8")]
		[Token(Token = "0x6001F8A")]
		public <>c() { }

		[Address(RVA = "0x1B8B70C", Offset = "0x1B8B70C", Length = "0x8")]
		[Token(Token = "0x6001F8B")]
		internal string <ToString>b__10_0(StyleSelectorPart p) { }

	}

	[FieldOffset(Offset = "0x10")]
	[SerializeField]
	[Token(Token = "0x4000DBC")]
	private StyleSelectorPart[] m_Parts; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	[Token(Token = "0x4000DBD")]
	private StyleSelectorRelationship m_PreviousRelationship; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000DBE")]
	internal int pseudoStateMask; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000DBF")]
	internal int negatedPseudoStateMask; //Field offset: 0x20

	[Token(Token = "0x17000882")]
	public internal StyleSelectorPart[] parts
	{
		[Address(RVA = "0x1B8AD04", Offset = "0x1B8AD04", Length = "0x8")]
		[Token(Token = "0x6001F83")]
		 get { } //Length: 8
		[Address(RVA = "0x1B8B540", Offset = "0x1B8B540", Length = "0x8")]
		[Token(Token = "0x6001F84")]
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000883")]
	public internal StyleSelectorRelationship previousRelationship
	{
		[Address(RVA = "0x1B8B548", Offset = "0x1B8B548", Length = "0x8")]
		[Token(Token = "0x6001F85")]
		 get { } //Length: 8
		[Address(RVA = "0x1B8B550", Offset = "0x1B8B550", Length = "0x8")]
		[Token(Token = "0x6001F86")]
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
		internal set { } //Length: 8
	}

	[Address(RVA = "0x1B8B698", Offset = "0x1B8B698", Length = "0x10")]
	[Token(Token = "0x6001F88")]
	public StyleSelector() { }

	[Address(RVA = "0x1B8AD04", Offset = "0x1B8AD04", Length = "0x8")]
	[Token(Token = "0x6001F83")]
	public StyleSelectorPart[] get_parts() { }

	[Address(RVA = "0x1B8B548", Offset = "0x1B8B548", Length = "0x8")]
	[Token(Token = "0x6001F85")]
	public StyleSelectorRelationship get_previousRelationship() { }

	[Address(RVA = "0x1B8B540", Offset = "0x1B8B540", Length = "0x8")]
	[Token(Token = "0x6001F84")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal void set_parts(StyleSelectorPart[] value) { }

	[Address(RVA = "0x1B8B550", Offset = "0x1B8B550", Length = "0x8")]
	[Token(Token = "0x6001F86")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal void set_previousRelationship(StyleSelectorRelationship value) { }

	[Address(RVA = "0x1B8B558", Offset = "0x1B8B558", Length = "0x140")]
	[Token(Token = "0x6001F87")]
	public virtual string ToString() { }

}

