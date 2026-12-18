namespace UnityEngine.EventSystems;

[Token(Token = "0x20000AC")]
public interface IDeselectHandler : IEventSystemHandler
{

	[Token(Token = "0x6000650")]
	public void OnDeselect(BaseEventData eventData) { }

}

