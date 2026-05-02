extends Node
class_name PlayerState
## The base class for Player States
##
## A state accesses the logic to expand functionality within the context the character
## is in, such as the Grounded state holding the logic to move. States also determine
## what states they can transition to, such as the Grounded state being able to
## transition to an InAir state

## The state machine the state uses to change itself
var stateMachine:PlayerStateMachine

## The player the state references when accessing function logic
var player:Player

## State set up logic runs here. Typically, this is only called when the state becomes
## the current state.
## Generally doesn't need to be called outside of this.
func EnterState()->void:
	print("state "+name+" entered")

## State clean up logic. Typically, this is only called when changing to another
## state, in order to get the state ready to use again.
## Generally doesn't need to be called outside of this.
func ExitState()->void:
	print("exiting state "+name)

## The logic update runs when the game's processes are update. The state machine runs this
## but the rate isn't consistent. It just runs as fast as it can. It checks for
## transitions
## BE CAREFUL TO OVERLOAD THESE
func LogicUpdate(delta:float)->void:
	CheckForStateTransition()

## The physics update runs when the game's physics processes are updated. The state
## machine runs this logic, and it runs on a consistent framerate.
## BE CAREFUL TO OVERLOAD THESE
func PhysicsUpdate(delta:float)->void:
	pass

## This method will hold all the state transitions for a given state. Override this
## in the individual state classes to add specific transitions for that state
func CheckForStateTransition()->void:
	pass
