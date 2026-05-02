extends PlayerState

class_name PlayerGroundedState

func PhysicsUpdate(delta:float)->void:
	super(delta)
	player.MoveCharacter(delta)

func CheckForStateTransition()->void:
	if Input.is_action_just_pressed("jump"):
		player.Jump()
		stateMachine.ChangeState(stateMachine.get_node("./InAir"))
	super()
