namespace UnityEngine.UIElements;

[IsReadOnly]
[Token(Token = "0x200003D")]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
internal struct PropertyPathInfo
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400013A")]
	public readonly PropertyPath propertyPath; //Field offset: 0x0
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x400013B")]
	public readonly Type type; //Field offset: 0x90

	[Address(RVA = "0x1B369DC", Offset = "0x1B369DC", Length = "0x28")]
	[Token(Token = "0x60001F0")]
	internal PropertyPathInfo(in PropertyPath propertyPath, Type type) { }

}

