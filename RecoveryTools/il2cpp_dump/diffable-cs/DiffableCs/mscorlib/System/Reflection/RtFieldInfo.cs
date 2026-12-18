namespace System.Reflection;

[Token(Token = "0x20004EB")]
internal abstract class RtFieldInfo : FieldInfo
{

	[Address(RVA = "0x11F0844", Offset = "0x11F0844", Length = "0x8")]
	[Token(Token = "0x6002386")]
	protected RtFieldInfo() { }

	[Token(Token = "0x6002385")]
	internal abstract void CheckConsistency(object target) { }

	[Token(Token = "0x6002383")]
	internal abstract object UnsafeGetValue(object obj) { }

	[Token(Token = "0x6002384")]
	internal abstract void UnsafeSetValue(object obj, object value, BindingFlags invokeAttr, Binder binder, CultureInfo culture) { }

}

