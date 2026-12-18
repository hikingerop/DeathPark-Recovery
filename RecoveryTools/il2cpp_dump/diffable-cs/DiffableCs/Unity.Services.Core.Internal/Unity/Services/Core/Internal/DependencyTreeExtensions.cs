namespace Unity.Services.Core.Internal;

[Extension]
[Token(Token = "0x2000022")]
internal static class DependencyTreeExtensions
{

	[Address(RVA = "0x199E91C", Offset = "0x199E91C", Length = "0xB8")]
	[Token(Token = "0x6000050")]
	private static string GetComponentIdentifier(IServiceComponent component) { }

	[Address(RVA = "0x199E4C4", Offset = "0x199E4C4", Length = "0x364")]
	[Token(Token = "0x600004F")]
	private static JObject GetComponentJObject(DependencyTree tree, int componentHash) { }

	[Address(RVA = "0x199DD4C", Offset = "0x199DD4C", Length = "0x778")]
	[Token(Token = "0x600004E")]
	private static JObject GetPackageJObject(DependencyTree tree, int packageHash) { }

	[Address(RVA = "0x199E828", Offset = "0x199E828", Length = "0x84")]
	[Extension]
	[Token(Token = "0x600004C")]
	internal static bool IsOptional(DependencyTree tree, int componentTypeHash) { }

	[Address(RVA = "0x199E8AC", Offset = "0x199E8AC", Length = "0x70")]
	[Extension]
	[Token(Token = "0x600004D")]
	internal static bool IsProvided(DependencyTree tree, int componentTypeHash) { }

	[Address(RVA = "0x199D500", Offset = "0x199D500", Length = "0x84C")]
	[Extension]
	[Token(Token = "0x600004B")]
	internal static string ToJson(DependencyTree tree, ICollection<Int32> order = null) { }

}

