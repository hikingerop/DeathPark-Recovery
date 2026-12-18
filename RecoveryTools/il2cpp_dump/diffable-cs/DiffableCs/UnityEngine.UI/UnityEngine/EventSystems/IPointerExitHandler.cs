namespace UnityEngine.EventSystems;

[Token(Token = "0x20000A0")]
public interface IPointerExitHandler : IEventSystemHandler
{

	[Token(Token = "0x6000644")]
	public void OnPointerExit(PointerEventData eventData) { }

}

