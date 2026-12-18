namespace UnityEngine;

[NativeHeader("PlatformDependent/iPhonePlayer/IOSScriptBindings.h")]
[Token(Token = "0x2000192")]
internal sealed class UnhandledExceptionHandler
{
	[CompilerGenerated]
	[Token(Token = "0x2000193")]
	private sealed class <>c
	{
		[Token(Token = "0x40005F8")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x40005F9")]
		public static UnhandledExceptionEventHandler <>9__0_0; //Field offset: 0x8

		[Address(RVA = "0x1A36C74", Offset = "0x1A36C74", Length = "0x5C")]
		[Token(Token = "0x6000AEB")]
		private static <>c() { }

		[Address(RVA = "0x1A36CD0", Offset = "0x1A36CD0", Length = "0x8")]
		[Token(Token = "0x6000AEC")]
		public <>c() { }

		[Address(RVA = "0x1A36CD8", Offset = "0x1A36CD8", Length = "0xB4")]
		[Token(Token = "0x6000AED")]
		internal void <RegisterUECatcher>b__0_0(object sender, UnhandledExceptionEventArgs e) { }

	}


	[Address(RVA = "0x1A36B80", Offset = "0x1A36B80", Length = "0xF4")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000AEA")]
	private static void RegisterUECatcher() { }

}

