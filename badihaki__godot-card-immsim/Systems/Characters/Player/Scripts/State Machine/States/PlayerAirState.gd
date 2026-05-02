extends PlayerState

class_name PlayerAirState

func CheckForStateTransition()->void:
	if player.is_on_floor():
		stateMachine.ChangeState(stateMachine.get_node("./Grounded"))
