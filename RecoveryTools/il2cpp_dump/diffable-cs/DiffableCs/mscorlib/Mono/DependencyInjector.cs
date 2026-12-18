namespace Mono;

[Token(Token = "0x200000F")]
internal static class DependencyInjector
{
	[Token(Token = "0x4000088")]
	private static object locker; //Field offset: 0x0
	[Token(Token = "0x4000089")]
	private static ISystemDependencyProvider systemDependency; //Field offset: 0x8

	[Token(Token = "0x17000003")]
	internal static ISystemDependencyProvider SystemProvider
	{
		[Address(RVA = "0x112753C", Offset = "0x112753C", Length = "0x1F8")]
		[Token(Token = "0x600002D")]
		internal get { } //Length: 504
	}

	[Address(RVA = "0x1127A00", Offset = "0x1127A00", Length = "0x70")]
	[Token(Token = "0x6000030")]
	private static DependencyInjector() { }

	[Address(RVA = "0x112753C", Offset = "0x112753C", Length = "0x1F8")]
	[Token(Token = "0x600002D")]
	internal static ISystemDependencyProvider get_SystemProvider() { }

	[Address(RVA = "0x1127734", Offset = "0x1127734", Length = "0x140")]
	[Token(Token = "0x600002F")]
	private static ISystemDependencyProvider ReflectionLoad() { }

	[Address(RVA = "0x1127874", Offset = "0x1127874", Length = "0x18C")]
	[Token(Token = "0x600002E")]
	internal static void Register(ISystemDependencyProvider provider) { }

}

