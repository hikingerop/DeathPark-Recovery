namespace UnityEngine.UI;

[Token(Token = "0x200000C")]
public class ClipperRegistry
{
	[Token(Token = "0x400002D")]
	private static ClipperRegistry s_Instance; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400002E")]
	private readonly IndexedSet<IClipper> m_Clippers; //Field offset: 0x10

	[Token(Token = "0x17000012")]
	public static ClipperRegistry instance
	{
		[Address(RVA = "0x1B0C464", Offset = "0x1B0C464", Length = "0x74")]
		[Token(Token = "0x600004C")]
		 get { } //Length: 116
	}

	[Address(RVA = "0x1B0D7E0", Offset = "0x1B0D7E0", Length = "0x7C")]
	[Token(Token = "0x600004B")]
	protected ClipperRegistry() { }

	[Address(RVA = "0x1B0C4D8", Offset = "0x1B0C4D8", Length = "0x110")]
	[Token(Token = "0x600004D")]
	public void Cull() { }

	[Address(RVA = "0x1B0D928", Offset = "0x1B0D928", Length = "0x5C")]
	[Token(Token = "0x6000050")]
	public static void Disable(IClipper c) { }

	[Address(RVA = "0x1B0C464", Offset = "0x1B0C464", Length = "0x74")]
	[Token(Token = "0x600004C")]
	public static ClipperRegistry get_instance() { }

	[Address(RVA = "0x1B0D85C", Offset = "0x1B0D85C", Length = "0x70")]
	[Token(Token = "0x600004E")]
	public static void Register(IClipper c) { }

	[Address(RVA = "0x1B0D8CC", Offset = "0x1B0D8CC", Length = "0x5C")]
	[Token(Token = "0x600004F")]
	public static void Unregister(IClipper c) { }

}

