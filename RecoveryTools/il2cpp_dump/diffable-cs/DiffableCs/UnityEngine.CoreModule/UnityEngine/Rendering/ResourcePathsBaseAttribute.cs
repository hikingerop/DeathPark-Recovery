namespace UnityEngine.Rendering;

[AttributeUsage(AttributeTargets::Field (256), Inherited = True)]
[Token(Token = "0x20002F7")]
public abstract class ResourcePathsBaseAttribute : Attribute
{

	[Address(RVA = "0x1A4F41C", Offset = "0x1A4F41C", Length = "0x8")]
	[Token(Token = "0x6000F19")]
	protected ResourcePathsBaseAttribute(String[] paths, bool isField, SearchType location) { }

}

