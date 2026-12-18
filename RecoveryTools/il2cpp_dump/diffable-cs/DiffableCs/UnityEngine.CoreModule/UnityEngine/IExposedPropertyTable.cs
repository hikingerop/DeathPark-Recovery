namespace UnityEngine;

[Token(Token = "0x20000A2")]
public interface IExposedPropertyTable
{

	[Token(Token = "0x6000298")]
	public object GetReferenceValue(PropertyName id, out bool idValid) { }

}

