extends CharacterBody3D

class_name Player

@export var character : Node3D

const SPEED = 5.75
const JUMP_VELOCITY = 9.5

# Get the gravity from the project settings to be synced with RigidBody nodes.
var gravity: float = ProjectSettings.get_setting("physics/3d/default_gravity")

# camera vars
@onready var selfieStick : SpringArm3D = $SelfieStick
var horizontal_look_sensitivity : float = 0.25
var vertical_look_sensitivity : float = 0.1

func _ready() -> void:
	Input.mouse_mode = 2
	character = $Character

func _unhandled_input(event: InputEvent) -> void:
	if event is InputEventMouseMotion:
		selfieStick.rotation.x -= deg_to_rad(event.relative.y * vertical_look_sensitivity)
		selfieStick.rotation.x = clamp(selfieStick.rotation.x, deg_to_rad(-90), deg_to_rad(90))
		selfieStick.rotation.y -= deg_to_rad(event.relative.x * horizontal_look_sensitivity)

func _physics_process(delta: float) -> void:
	# Add the gravity.
	AddGravity(delta)
	# Get the input direction and handle the movement/deceleration.
	# MoveCharacter(delta)

func AddGravity(delta: float) -> void:
	if not is_on_floor():
		velocity.y -= gravity * delta

## Handle Jump
func Jump() -> void:
	# if Input.is_action_just_pressed("jump") and is_on_floor():
	if is_on_floor():
		velocity.y = JUMP_VELOCITY

func MoveCharacter(delta: float) -> void:
	var input_dir := Input.get_vector("move_left", "move_right", "move_forward", "move_backward")
	var direction := (transform.basis * Vector3(input_dir.x, 0, input_dir.y)).normalized()
	direction = direction.rotated(Vector3.UP, selfieStick.rotation.y).normalized()
	if direction:
		velocity.x = direction.x * SPEED
		velocity.z = direction.z * SPEED
		if velocity.length() > 0.2:
			var look_dir = Vector2(velocity.x, velocity.z)
			var angular_rotation = 5.0
			character.rotation.y = lerp_angle(character.rotation.y, atan2(look_dir.x, look_dir.y), delta * angular_rotation)
	else:
		velocity.x = move_toward(velocity.x, 0, SPEED)
		velocity.z = move_toward(velocity.z, 0, SPEED)

	move_and_slide()

# end
