namespace UnityEngine.Playables;

[RequiredByNativeCode]
[Token(Token = "0x20002A6")]
public interface INotificationReceiver
{

	[RequiredByNativeCode]
	[Token(Token = "0x6000DDD")]
	public void OnNotify(Playable origin, INotification notification, object context) { }

}

