namespace System.ComponentModel;

[Token(Token = "0x2000113")]
public sealed class CollectionChangeEventHandler : MulticastDelegate
{

	[Address(RVA = "0x1715DB4", Offset = "0x1715DB4", Length = "0x104")]
	[Token(Token = "0x6000679")]
	public CollectionChangeEventHandler(object object, IntPtr method) { }

	[Address(RVA = "0x1715EB8", Offset = "0x1715EB8", Length = "0x14")]
	[Token(Token = "0x600067A")]
	public override void Invoke(object sender, CollectionChangeEventArgs e) { }

}

