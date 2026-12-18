namespace UnityEngine.Timeline;

[Token(Token = "0x2000078")]
public interface IPropertyCollector
{

	[Token(Token = "0x600035C")]
	public void AddFromClip(AnimationClip clip) { }

	[Token(Token = "0x6000360")]
	public void AddFromClip(GameObject obj, AnimationClip clip) { }

	[Token(Token = "0x600035D")]
	public void AddFromClips(IEnumerable<AnimationClip> clips) { }

	[Token(Token = "0x6000361")]
	public void AddFromClips(GameObject obj, IEnumerable<AnimationClip> clips) { }

	[Token(Token = "0x6000365")]
	public void AddFromComponent(GameObject obj, Component component) { }

	[Token(Token = "0x600035E")]
	public void AddFromName(string name) { }

	[Token(Token = "0x600035F")]
	public void AddFromName(string name) { }

	[Token(Token = "0x6000362")]
	public void AddFromName(GameObject obj, string name) { }

	[Token(Token = "0x6000363")]
	public void AddFromName(GameObject obj, string name) { }

	[Token(Token = "0x6000364")]
	public void AddFromName(Component component, string name) { }

	[Token(Token = "0x6000366")]
	public void AddObjectProperties(object obj, AnimationClip clip) { }

	[Token(Token = "0x600035B")]
	public void PopActiveGameObject() { }

	[Token(Token = "0x600035A")]
	public void PushActiveGameObject(GameObject gameObject) { }

}

