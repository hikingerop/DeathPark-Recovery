namespace UnityEngine;

[Token(Token = "0x2000150")]
internal class AttributeHelperEngine
{
	[Token(Token = "0x4000587")]
	public static DisallowMultipleComponent[] _disallowMultipleComponentArray; //Field offset: 0x0
	[Token(Token = "0x4000588")]
	public static ExecuteInEditMode[] _executeInEditModeArray; //Field offset: 0x8
	[Token(Token = "0x4000589")]
	public static RequireComponent[] _requireComponentArray; //Field offset: 0x10

	[Address(RVA = "0x1A2C684", Offset = "0x1A2C684", Length = "0xCC")]
	[Token(Token = "0x60009AD")]
	private static AttributeHelperEngine() { }

	[Address(RVA = "0x1A2C500", Offset = "0x1A2C500", Length = "0x104")]
	[RequiredByNativeCode]
	[Token(Token = "0x60009AA")]
	private static int CheckIsEditorScript(Type klass) { }

	[Address(RVA = "0xF01D2C", Offset = "0xF01D2C", Length = "0xD0")]
	[Token(Token = "0x60009AC")]
	private static T GetCustomAttributeOfType(Type klass) { }

	[Address(RVA = "0x1A2C604", Offset = "0x1A2C604", Length = "0x78")]
	[RequiredByNativeCode]
	[Token(Token = "0x60009AB")]
	private static int GetDefaultExecutionOrderFor(Type klass) { }

	[Address(RVA = "0x1A2C400", Offset = "0x1A2C400", Length = "0x100")]
	[Token(Token = "0x60009A9")]
	private static int GetExecuteMode(Type klass) { }

	[Address(RVA = "0x1A2BECC", Offset = "0x1A2BECC", Length = "0x128")]
	[RequiredByNativeCode]
	[Token(Token = "0x60009A7")]
	private static Type GetParentTypeDisallowingMultipleInclusion(Type type) { }

	[Address(RVA = "0x1A2BFF4", Offset = "0x1A2BFF4", Length = "0x40C")]
	[RequiredByNativeCode]
	[Token(Token = "0x60009A8")]
	private static Type[] GetRequiredComponents(Type klass) { }

}

