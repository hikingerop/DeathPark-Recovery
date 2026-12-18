namespace UnityEngine.UIElements;

[Token(Token = "0x2000471")]
internal interface IUIElementsUtility
{

	[Token(Token = "0x60021AD")]
	public bool CleanupRoots() { }

	[Token(Token = "0x60021AE")]
	public bool EndContainerGUIFromException(Exception exception) { }

	[Token(Token = "0x60021AF")]
	public bool MakeCurrentIMGUIContainerDirty() { }

	[Token(Token = "0x60021AC")]
	public bool ProcessEvent(int instanceID, IntPtr nativeEventPtr, ref bool eventHandled) { }

	[Token(Token = "0x60021AB")]
	public bool ReleaseCapture() { }

	[Token(Token = "0x60021AA")]
	public bool TakeCapture() { }

}

