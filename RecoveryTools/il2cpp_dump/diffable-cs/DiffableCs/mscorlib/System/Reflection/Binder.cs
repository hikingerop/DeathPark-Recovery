namespace System.Reflection;

[Token(Token = "0x20004AA")]
public abstract class Binder
{

	[Address(RVA = "0x11E38C8", Offset = "0x11E38C8", Length = "0x8")]
	[Token(Token = "0x6002138")]
	protected Binder() { }

	[Token(Token = "0x6002139")]
	public abstract FieldInfo BindToField(BindingFlags bindingAttr, FieldInfo[] match, object value, CultureInfo culture) { }

	[Token(Token = "0x600213A")]
	public abstract MethodBase BindToMethod(BindingFlags bindingAttr, MethodBase[] match, ref Object[] args, ParameterModifier[] modifiers, CultureInfo culture, String[] names, out object state) { }

	[Token(Token = "0x600213B")]
	public abstract object ChangeType(object value, Type type, CultureInfo culture) { }

	[Token(Token = "0x600213C")]
	public abstract void ReorderArgumentArray(ref Object[] args, object state) { }

	[Token(Token = "0x600213D")]
	public abstract MethodBase SelectMethod(BindingFlags bindingAttr, MethodBase[] match, Type[] types, ParameterModifier[] modifiers) { }

	[Token(Token = "0x600213E")]
	public abstract PropertyInfo SelectProperty(BindingFlags bindingAttr, PropertyInfo[] match, Type returnType, Type[] indexes, ParameterModifier[] modifiers) { }

}

