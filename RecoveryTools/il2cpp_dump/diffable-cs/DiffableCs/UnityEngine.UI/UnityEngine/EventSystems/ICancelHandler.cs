namespace UnityEngine.EventSystems;

[Token(Token = "0x20000AF")]
public interface ICancelHandler : IEventSystemHandler
{

	[Token(Token = "0x6000653")]
	public void OnCancel(BaseEventData eventData) { }

}

