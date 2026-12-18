namespace Unity.Services.Core.Internal;

[Token(Token = "0x2000021")]
internal class DependencyTreeSortFailedException : Exception
{

	[Address(RVA = "0x199D398", Offset = "0x199D398", Length = "0x94")]
	[Token(Token = "0x6000049")]
	public DependencyTreeSortFailedException(DependencyTree tree, ICollection<Int32> target, Exception inner) { }

	[Address(RVA = "0x199D42C", Offset = "0x199D42C", Length = "0xD4")]
	[Token(Token = "0x600004A")]
	private static string CreateExceptionMessage(DependencyTree tree, ICollection<Int32> target, Exception inner = null) { }

}

