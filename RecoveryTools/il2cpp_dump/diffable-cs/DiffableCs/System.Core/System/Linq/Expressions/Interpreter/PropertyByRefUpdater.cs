namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x2000198")]
internal sealed class PropertyByRefUpdater : ByRefUpdater
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000360")]
	private readonly Nullable<LocalDefinition> _object; //Field offset: 0x18
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000361")]
	private readonly PropertyInfo _property; //Field offset: 0x30

	[Address(RVA = "0x14011DC", Offset = "0x14011DC", Length = "0x48")]
	[Token(Token = "0x60008C3")]
	public PropertyByRefUpdater(Nullable<LocalDefinition> obj, PropertyInfo property, int argumentIndex) { }

	[Address(RVA = "0x1401438", Offset = "0x1401438", Length = "0x154")]
	[Token(Token = "0x60008C5")]
	public virtual void UndefineTemps(InstructionList instructions, LocalVariables locals) { }

	[Address(RVA = "0x1401224", Offset = "0x1401224", Length = "0x1FC")]
	[Token(Token = "0x60008C4")]
	public virtual void Update(InterpretedFrame frame, object value) { }

}

