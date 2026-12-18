namespace System.Collections;

[Token(Token = "0x200057E")]
public interface IStructuralEquatable
{

	[Token(Token = "0x6002885")]
	public bool Equals(object other, IEqualityComparer comparer) { }

	[Token(Token = "0x6002886")]
	public int GetHashCode(IEqualityComparer comparer) { }

}

