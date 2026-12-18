namespace UnityEngine._Scripting.APIUpdating;

[Token(Token = "0x20001BF")]
internal class APIUpdaterRuntimeHelpers
{

	[Address(RVA = "0x1A41698", Offset = "0x1A41698", Length = "0x130")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000C8A")]
	internal static bool GetMovedFromAttributeDataForType(Type sourceType, out string assembly, out string nsp, out string klass) { }

	[Address(RVA = "0x1A417C8", Offset = "0x1A417C8", Length = "0x2AC")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000C8B")]
	internal static bool GetObsoleteTypeRedirection(Type sourceType, out string assemblyName, out string nsp, out string className) { }

}

