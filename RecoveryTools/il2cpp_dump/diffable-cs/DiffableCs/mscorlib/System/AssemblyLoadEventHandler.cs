namespace System;

[Token(Token = "0x2000091")]
public sealed class AssemblyLoadEventHandler : MulticastDelegate
{

	[Address(RVA = "0x12264B0", Offset = "0x12264B0", Length = "0x104")]
	[Token(Token = "0x60003D9")]
	public AssemblyLoadEventHandler(object object, IntPtr method) { }

	[Address(RVA = "0x12265B4", Offset = "0x12265B4", Length = "0x14")]
	[Token(Token = "0x60003DA")]
	public override void Invoke(object sender, AssemblyLoadEventArgs args) { }

}

