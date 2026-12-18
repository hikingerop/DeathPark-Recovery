namespace UnityEngine;

[RequiredByNativeCode]
[Token(Token = "0x2000003")]
public abstract class StateMachineBehaviour : ScriptableObject
{

	[Address(RVA = "0x19E365C", Offset = "0x19E365C", Length = "0x8")]
	[Token(Token = "0x600000F")]
	protected StateMachineBehaviour() { }

	[Address(RVA = "0x19E3624", Offset = "0x19E3624", Length = "0x4")]
	[Token(Token = "0x6000001")]
	public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex) { }

	[Address(RVA = "0x19E3640", Offset = "0x19E3640", Length = "0x4")]
	[Token(Token = "0x6000008")]
	public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex, AnimatorControllerPlayable controller) { }

	[Address(RVA = "0x19E362C", Offset = "0x19E362C", Length = "0x4")]
	[Token(Token = "0x6000003")]
	public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex) { }

	[Address(RVA = "0x19E3648", Offset = "0x19E3648", Length = "0x4")]
	[Token(Token = "0x600000A")]
	public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex, AnimatorControllerPlayable controller) { }

	[Address(RVA = "0x19E3634", Offset = "0x19E3634", Length = "0x4")]
	[Token(Token = "0x6000005")]
	public override void OnStateIK(Animator animator, AnimatorStateInfo stateInfo, int layerIndex) { }

	[Address(RVA = "0x19E3650", Offset = "0x19E3650", Length = "0x4")]
	[Token(Token = "0x600000C")]
	public override void OnStateIK(Animator animator, AnimatorStateInfo stateInfo, int layerIndex, AnimatorControllerPlayable controller) { }

	[Address(RVA = "0x19E3638", Offset = "0x19E3638", Length = "0x4")]
	[Token(Token = "0x6000006")]
	public override void OnStateMachineEnter(Animator animator, int stateMachinePathHash) { }

	[Address(RVA = "0x19E3654", Offset = "0x19E3654", Length = "0x4")]
	[Token(Token = "0x600000D")]
	public override void OnStateMachineEnter(Animator animator, int stateMachinePathHash, AnimatorControllerPlayable controller) { }

	[Address(RVA = "0x19E363C", Offset = "0x19E363C", Length = "0x4")]
	[Token(Token = "0x6000007")]
	public override void OnStateMachineExit(Animator animator, int stateMachinePathHash) { }

	[Address(RVA = "0x19E3658", Offset = "0x19E3658", Length = "0x4")]
	[Token(Token = "0x600000E")]
	public override void OnStateMachineExit(Animator animator, int stateMachinePathHash, AnimatorControllerPlayable controller) { }

	[Address(RVA = "0x19E3630", Offset = "0x19E3630", Length = "0x4")]
	[Token(Token = "0x6000004")]
	public override void OnStateMove(Animator animator, AnimatorStateInfo stateInfo, int layerIndex) { }

	[Address(RVA = "0x19E364C", Offset = "0x19E364C", Length = "0x4")]
	[Token(Token = "0x600000B")]
	public override void OnStateMove(Animator animator, AnimatorStateInfo stateInfo, int layerIndex, AnimatorControllerPlayable controller) { }

	[Address(RVA = "0x19E3628", Offset = "0x19E3628", Length = "0x4")]
	[Token(Token = "0x6000002")]
	public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex) { }

	[Address(RVA = "0x19E3644", Offset = "0x19E3644", Length = "0x4")]
	[Token(Token = "0x6000009")]
	public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex, AnimatorControllerPlayable controller) { }

}

