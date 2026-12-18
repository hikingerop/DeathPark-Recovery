namespace System.Reflection;

[ClassInterface(ClassInterfaceType::None (0))]
[ComDefaultInterface(typeof(_ParameterInfo))]
[ComVisible(True)]
[Token(Token = "0x20004F1")]
internal class RuntimeParameterInfo : ParameterInfo
{
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40013E1")]
	internal MarshalAsAttribute marshalAs; //Field offset: 0x40

	[Token(Token = "0x170004EA")]
	public virtual object DefaultValue
	{
		[Address(RVA = "0x11F4430", Offset = "0x11F4430", Length = "0x354")]
		[Token(Token = "0x600241B")]
		 get { } //Length: 852
	}

	[Address(RVA = "0x11F4238", Offset = "0x11F4238", Length = "0x68")]
	[Token(Token = "0x6002417")]
	internal RuntimeParameterInfo(string name, Type type, int position, int attrs, object defaultValue, MemberInfo member, MarshalAsAttribute marshalAs) { }

	[Address(RVA = "0x11F42A0", Offset = "0x11F42A0", Length = "0x90")]
	[Token(Token = "0x6002419")]
	internal RuntimeParameterInfo(ParameterInfo pinfo, MemberInfo member) { }

	[Address(RVA = "0x11F43E0", Offset = "0x11F43E0", Length = "0x50")]
	[Token(Token = "0x600241A")]
	internal RuntimeParameterInfo(Type type, MemberInfo member, MarshalAsAttribute marshalAs) { }

	[Address(RVA = "0x11F18A8", Offset = "0x11F18A8", Length = "0x1F4")]
	[Token(Token = "0x6002418")]
	internal static void FormatParameters(StringBuilder sb, ParameterInfo[] p, CallingConventions callingConvention, bool serialization) { }

	[Address(RVA = "0x11F4430", Offset = "0x11F4430", Length = "0x354")]
	[Token(Token = "0x600241B")]
	public virtual object get_DefaultValue() { }

	[Address(RVA = "0x11F4784", Offset = "0x11F4784", Length = "0x5C")]
	[Token(Token = "0x600241C")]
	public virtual Object[] GetCustomAttributes(bool inherit) { }

	[Address(RVA = "0x11F47E0", Offset = "0x11F47E0", Length = "0x6C")]
	[Token(Token = "0x600241D")]
	public virtual Object[] GetCustomAttributes(Type attributeType, bool inherit) { }

	[Address(RVA = "0x11F4330", Offset = "0x11F4330", Length = "0xB0")]
	[Token(Token = "0x600241E")]
	internal object GetDefaultValueImpl(ParameterInfo pinfo) { }

	[Address(RVA = "0x11F48BC", Offset = "0x11F48BC", Length = "0x254")]
	[Token(Token = "0x6002420")]
	internal Object[] GetPseudoCustomAttributes() { }

	[Address(RVA = "0x11F4B10", Offset = "0x11F4B10", Length = "0x4E4")]
	[Token(Token = "0x6002421")]
	internal CustomAttributeData[] GetPseudoCustomAttributesData() { }

	[Address(RVA = "0x11F484C", Offset = "0x11F484C", Length = "0x70")]
	[Token(Token = "0x600241F")]
	public virtual bool IsDefined(Type attributeType, bool inherit) { }

	[Address(RVA = "0x11F4FF4", Offset = "0x11F4FF4", Length = "0x68")]
	[Token(Token = "0x6002422")]
	internal static ParameterInfo New(ParameterInfo pinfo, MemberInfo member) { }

	[Address(RVA = "0x11F15A8", Offset = "0x11F15A8", Length = "0x84")]
	[Token(Token = "0x6002423")]
	internal static ParameterInfo New(Type type, MemberInfo member, MarshalAsAttribute marshalAs) { }

}

