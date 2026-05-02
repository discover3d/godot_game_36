extends CharacterBody3D

# Programmer: granta
# Date: 4/6/2025
# Purpose: Player implementation.
#
# Used "src/game/server/hl2/hl2_player.cpp" as a reference for this file.

#
# MAKE SURE TO USE TAB SIZE 4 IN VSCODE!!
#

# Movement
var speed := 5.0
var sprint_speed := 8.5
var crouch_speed := 2.0
var jump_velocity := 4.5
var gravity: float = ProjectSettings.get_setting("physics/3d/default_gravity", 9.8) as float

# Crouching
var is_crouching := false
var crouch_height := 0.5
var stand_height := 1.8
var crouch_transition_speed := 10.0

# Suit power
var suit_power := 100.0
var max_suit_power := 100.0
var sprint_drain_rate := 12.5
var flashlight_drain_rate := 2.222
var suit_recharge_rate := 12.5
var is_sprinting := false

# Flashlight
var is_flashlight_on := false

# Node refs
@onready var head: Node3D = $head
@onready var player_cam: Camera3D = $head/player_cam
@onready var player_flashlight: SpotLight3D = $head/player_cam/player_flashlight
@onready var player_phys: CollisionShape3D = $player_phys
@onready var player_shape: CapsuleShape3D = load("res://core/data/entities/info_player_start.shape")
@onready var player_raycast: RayCast3D = $head/player_cam/player_raycast

func _ready() -> void:
	# make sure the nodes are correctly loaded

	# BASE nodes (most important)
	# Disables the physics process, stopping the game.
	
	# NEW: player_shape
	if not player_phys:
		push_error("CollisionShape3D node not found! This will cause movement to fail.")
		set_physics_process(false)
	else:
		# assign the shape to the player_phys
		if player_shape:
			player_phys.shape = player_shape
			# make sure stand_height matches the loaded info_player_start shape height
			stand_height = player_shape.height
		else:
			push_error("Failed to load player_shape from 'res://core/data/entities/info_player_start.shape'.")
			
	# head
	if not head:
		push_error("Critical BASE player node 'head' under 'player/head' wasn't found.")
		set_physics_process(false)
	# player_cam
	if not player_cam:
		push_error("Critical BASE player node 'player_cam' under 'player/head/player_cam' wasn't found.")
		set_physics_process(false)

	# Still BASE nodes but not as important.
	# player_flashlight
	if not player_flashlight:
		push_error("Critical player flashlight node 'player_flashlight' under 'player/head/player_cam/ wasn't found.")
	# player_phys
	if not player_phys:
		push_error("Critical player collision node 'player_phys' under 'player/player_phys' wasn't found.")
	# player_raycast
	if not player_raycast:
		push_error("Critical player raycast node 'player_raycast' under 'player/head/player_cam/player_raycast' wasn't found.")

func _physics_process(delta: float) -> void:
	handle_movement(delta)
	handle_suit_power(delta)
	update_flashlight()

func _input(event: InputEvent) -> void:
	if event is InputEventMouseMotion and Input.mouse_mode == Input.MOUSE_MODE_CAPTURED:
		head.rotate_y(deg_to_rad(event.relative.x * -0.1))
		player_cam.rotate_x(deg_to_rad(event.relative.y * -0.1))
		player_cam.rotation.x = clamp(player_cam.rotation.x, deg_to_rad(-90), deg_to_rad(90))

func handle_movement(delta: float) -> void:
	if Input.is_action_pressed("duck"):
		is_crouching = true
	else:
		is_crouching = false

	var target_height := crouch_height if is_crouching else stand_height
	var current_height: float = player_phys.shape.height if player_phys and player_phys.shape else stand_height
	player_phys.shape.height = lerp(current_height, target_height, crouch_transition_speed * delta)
	player_phys.position.y = player_phys.shape.height / 2		# keeping it centered

	var move_dir := Vector3.ZERO
	var cam_xform := player_cam.global_transform
	if Input.is_action_pressed("moveforward"):
		move_dir -= cam_xform.basis.z
	if Input.is_action_pressed("movebackward"):
		move_dir += cam_xform.basis.z
	if Input.is_action_pressed("strafeleft"):
		move_dir -= cam_xform.basis.x
	if Input.is_action_pressed("straferight"):
		move_dir += cam_xform.basis.x
	move_dir.y = 0
	move_dir = move_dir.normalized()

	var current_speed := speed
	if is_crouching:
		current_speed = crouch_speed
	elif Input.is_action_pressed("sprint") and suit_power > 0:
		current_speed = sprint_speed
		is_sprinting = true
	else:
		is_sprinting = false
	
	velocity.x = move_dir.x * current_speed
	velocity.z = move_dir.z * current_speed

	if not is_on_floor():
		velocity.y -= gravity * delta
	
	if Input.is_action_just_pressed("jump") and is_on_floor():
		velocity.y = jump_velocity
	
	move_and_slide()

func handle_suit_power(delta: float) -> void:
	if is_sprinting:
		suit_power -= sprint_drain_rate * delta
	if is_flashlight_on:
		suit_power -= flashlight_drain_rate * delta
	
	if not is_sprinting and not is_flashlight_on:
		suit_power += suit_recharge_rate * delta

	suit_power = clamp(suit_power, 0, max_suit_power)

func toggle_flashlight() -> void:
	if suit_power > 0:
		is_flashlight_on = !is_flashlight_on
		player_flashlight.visible = is_flashlight_on
	else:
		is_flashlight_on = false
		player_flashlight.visible = false
		# No suit power can be used for the flashlight

func update_flashlight() -> void:
	if is_flashlight_on and suit_power <= 0:
		is_flashlight_on = false
		player_flashlight.visible = false
		# Flashlight turns off due to no suit power at the moment
