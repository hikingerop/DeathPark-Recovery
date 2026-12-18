namespace UnityEngine;

[RequiredByNativeCode]
[Token(Token = "0x20001A5")]
public interface ISerializationCallbackReceiver
{

	[RequiredByNativeCode]
	[Token(Token = "0x6000B52")]
	public void OnAfterDeserialize() { }

	[RequiredByNativeCode]
	[Token(Token = "0x6000B51")]
	public void OnBeforeSerialize() { }

}

