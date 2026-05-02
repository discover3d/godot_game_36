extends Node

class_name  PlayerStateMachine

## A State machine for the player.
##
## Finite State Machines (FSM) are used to furtherencapsulate functionality, 
## limiting the functions of a system to a few methods at a time. This state machine
## encapsulates the players functionality. This script should be added to a main
## node called StateMachine. The child nodes will inherit from <PlayerState>

## The player state machine needs a player (<CharacterBody3D>) to be able to do
## anything with
@export var player : Player

## An array of player states, derived from the children nodes. 
## WARNING: I dont think we need this one?
var states: Array[PlayerState]

## the current state. Exported so it can be viewed in the inspector. To change,
## don't use the inspector. Instead, use the ChangeState method in code
@export var current_state : PlayerState

var stateMachineReady:bool = false

func _ready() -> void:
	if get_parent() is Player:
		player = get_parent()
	for child in get_children():
		if child is PlayerState:
			child.stateMachine = self as PlayerStateMachine
			child.player = player
			states.append(child)
		else:
			push_warning(child.name + " Not a state")
	InitializeStateMachine(states[0])
	stateMachineReady = true

## InitializeStateMachine starts the state machine by setting a state and entering that state.
func InitializeStateMachine(state:PlayerState)->void:
	current_state = state
	current_state.EnterState()

## The ChangeState function runs <ExitState()> on the current state to clean up any
## logic, sets the current state to the state parameter, then runs <EnterState()> 
## to run any setup logic
func ChangeState(state:PlayerState)->void:
	current_state.ExitState()
	current_state = state
	current_state.EnterState()

func _process(delta: float) -> void:
	if stateMachineReady:
		current_state.LogicUpdate(delta)

func _physics_process(delta: float) -> void:
	if stateMachineReady:
		current_state.PhysicsUpdate(delta)
