namespace UnityEngine.Scripting.APIUpdating;

[AttributeUsage(5148)]
[Token(Token = "0x20001F1")]
public class MovedFromAttribute : Attribute
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40006BE")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal MovedFromAttributeData data; //Field offset: 0x10

	[Address(RVA = "0x1A44D14", Offset = "0x1A44D14", Length = "0x68")]
	[Token(Token = "0x6000D3B")]
	public MovedFromAttribute(bool autoUpdateAPI, string sourceNamespace = null, string sourceAssembly = null, string sourceClassName = null) { }

	[Address(RVA = "0x1A44D7C", Offset = "0x1A44D7C", Length = "0x44")]
	[Token(Token = "0x6000D3C")]
	public MovedFromAttribute(string sourceNamespace) { }

}

