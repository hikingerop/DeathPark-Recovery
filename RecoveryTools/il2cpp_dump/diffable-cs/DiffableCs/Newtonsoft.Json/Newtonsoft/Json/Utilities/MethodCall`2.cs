namespace Newtonsoft.Json.Utilities;

[Token(Token = "0x2000081")]
internal sealed class MethodCall : MulticastDelegate
{

	[Address(RVA = "0x101BB9C", Offset = "0x101BB9C", Length = "0x108")]
	[Token(Token = "0x600033E")]
	public MethodCall`2(object object, IntPtr method) { }

	[Address(RVA = "0x101BCA4", Offset = "0x101BCA4", Length = "0x14")]
	[NullableContext(1)]
	[Token(Token = "0x600033F")]
	public override TResult Invoke(T target, Object[] args) { }

}

