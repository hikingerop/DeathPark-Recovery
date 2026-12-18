namespace UnityEngine.UIElements;

[Token(Token = "0x2000447")]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
internal class StyleVariableContext
{
	[CompilerGenerated]
	[Token(Token = "0x2000448")]
	private struct <>c__DisplayClass7_0
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000E15")]
		public int hash; //Field offset: 0x0

	}

	[Token(Token = "0x4000E10")]
	public static readonly StyleVariableContext none; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000E11")]
	private int m_VariableHash; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000E12")]
	private List<StyleVariable> m_Variables; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000E13")]
	private List<Int32> m_SortedHash; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000E14")]
	private List<Int32> m_UnsortedHash; //Field offset: 0x28

	[Address(RVA = "0x1B8D87C", Offset = "0x1B8D87C", Length = "0x58")]
	[Token(Token = "0x6001FCB")]
	private static StyleVariableContext() { }

	[Address(RVA = "0x1B8D5A0", Offset = "0x1B8D5A0", Length = "0xE4")]
	[Token(Token = "0x6001FC7")]
	public StyleVariableContext() { }

	[Address(RVA = "0x1B8D684", Offset = "0x1B8D684", Length = "0x10C")]
	[Token(Token = "0x6001FC8")]
	public StyleVariableContext(StyleVariableContext other) { }

	[Address(RVA = "0x1B8D314", Offset = "0x1B8D314", Length = "0xC")]
	[CompilerGenerated]
	[Token(Token = "0x6001FCC")]
	internal static int <Add>g__ComputeOrderSensitiveHash|7_0(int index, ref <>c__DisplayClass7_0 unnamed_param_1) { }

	[Address(RVA = "0x1B8D0A4", Offset = "0x1B8D0A4", Length = "0x270")]
	[Token(Token = "0x6001FC4")]
	public void Add(StyleVariable sv) { }

	[Address(RVA = "0x1B8D320", Offset = "0x1B8D320", Length = "0x10C")]
	[Token(Token = "0x6001FC5")]
	public void AddInitialRange(StyleVariableContext other) { }

	[Address(RVA = "0x1B8D42C", Offset = "0x1B8D42C", Length = "0x174")]
	[Token(Token = "0x6001FC6")]
	public void Clear() { }

	[Address(RVA = "0x1B8D874", Offset = "0x1B8D874", Length = "0x8")]
	[Token(Token = "0x6001FCA")]
	public int GetVariableHash() { }

	[Address(RVA = "0x1B8D790", Offset = "0x1B8D790", Length = "0xE4")]
	[Token(Token = "0x6001FC9")]
	public bool TryFindVariable(string name, out StyleVariable v) { }

}

