namespace System.Dynamic;

[Token(Token = "0x2000274")]
public interface IDynamicMetaObjectProvider
{

	[Token(Token = "0x6000C45")]
	public DynamicMetaObject GetMetaObject(Expression parameter) { }

}

