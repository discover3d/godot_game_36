extends RigidBody2D
class_name Boat

var tiller_angle: float = 0.0
var cunningham: float = 0.5  # 0 = loose, 1 = tight
var outhaul: float = 0.5     # 0 = loose, 1 = tight
var boom_vang: float = 0.5   # 0 = loose, 1 = tight

var max_speed: float = 200.0
var current_speed: float = 0.0
var heading: float = 0.0

var track_points: Array = []
var tack_count: int = 0
var last_tack_heading: float = 0.0

var destination: Vector2 = Vector2(600, -400)
var start_position: Vector2

onready var sail_shape = $SailShape
onready var wind_system = get_parent().get_node("WindSystem")

signal boat_moved(position, heading)

func _ready():
	start_position = global_position
	gravity_scale = 0
	linear_damp = 0.8
	angular_damp = 2.0

func _physics_process(delta):
	if get_parent().game_active:
		handle_input(delta)
		update_sail_efficiency()
		apply_wind_force(delta)
		update_tracking()

func handle_input(delta):
	var tiller_input = 0.0
	if Input.is_action_pressed("tiller_left"):
		tiller_input -= 1.0
	if Input.is_action_pressed("tiller_right"):
		tiller_input += 1.0
	
	tiller_angle = lerp(tiller_angle, tiller_input * 30.0, delta * 3.0)
	
	if Input.is_action_pressed("cunningham_up"):
		cunningham = min(1.0, cunningham + delta * 0.5)
	if Input.is_action_pressed("cunningham_down"):
		cunningham = max(0.0, cunningham - delta * 0.5)
	
	if Input.is_action_pressed("outhaul_tighten"):
		outhaul = min(1.0, outhaul + delta * 0.5)
	if Input.is_action_pressed("outhaul_loosen"):
		outhaul = max(0.0, outhaul - delta * 0.5)
	
	if Input.is_action_pressed("boom_vang_tighten"):
		boom_vang = min(1.0, boom_vang + delta * 0.5)
	if Input.is_action_pressed("boom_vang_loosen"):
		boom_vang = max(0.0, boom_vang - delta * 0.5)

func update_sail_efficiency():
	var wind_angle = wind_system.get_apparent_wind_angle(global_position, linear_velocity)
	var wind_strength = wind_system.get_wind_strength(global_position)
	
	var optimal_cunningham = calculate_optimal_cunningham(wind_angle, wind_strength)
	var optimal_outhaul = calculate_optimal_outhaul(wind_angle, wind_strength)
	var optimal_boom_vang = calculate_optimal_boom_vang(wind_angle, wind_strength)
	
	var cunningham_efficiency = 1.0 - abs(cunningham - optimal_cunningham) * 0.3
	var outhaul_efficiency = 1.0 - abs(outhaul - optimal_outhaul) * 0.3
	var boom_vang_efficiency = 1.0 - abs(boom_vang - optimal_boom_vang) * 0.3
	
	var total_efficiency = (cunningham_efficiency + outhaul_efficiency + boom_vang_efficiency) / 3.0
	
	sail_shape.update_shape(cunningham, outhaul, boom_vang, total_efficiency)

func calculate_optimal_cunningham(wind_angle: float, wind_strength: float) -> float:
	var abs_angle = abs(wind_angle)
	if abs_angle < 45:  # Close hauled
		return 0.8 + wind_strength * 0.2
	elif abs_angle < 90:  # Reaching
		return 0.4 + wind_strength * 0.1
	else:  # Running
		return 0.1

func calculate_optimal_outhaul(wind_angle: float, wind_strength: float) -> float:
	var abs_angle = abs(wind_angle)
	if abs_angle < 45:  # Close hauled
		return 0.9
	elif abs_angle < 120:  # Reaching
		return 0.5
	else:  # Running
		return 0.2

func calculate_optimal_boom_vang(wind_angle: float, wind_strength: float) -> float:
	var abs_angle = abs(wind_angle)
	if abs_angle < 60:  # Close hauled
		return 0.8
	elif abs_angle < 120:  # Reaching
		return 0.6
	else:  # Running
		return 0.3

func apply_wind_force(delta):
	var wind_vector = wind_system.get_wind_at_position(global_position)
	var wind_angle = wind_system.get_apparent_wind_angle(global_position, linear_velocity)
	
	var sail_efficiency = sail_shape.get_efficiency()
	
	var force_magnitude = wind_vector.length() * sail_efficiency * get_sail_force_multiplier(wind_angle)
	var force_direction = Vector2(cos(deg2rad(rotation_degrees + wind_angle)), sin(deg2rad(rotation_degrees + wind_angle)))
	
	var wind_force = force_direction * force_magnitude * 50.0
	
	apply_central_impulse(wind_force * delta)
	
	var torque = tiller_angle * current_speed * 0.1
	apply_torque_impulse(torque * delta)
	
	current_speed = linear_velocity.length()
	heading = rotation_degrees

func get_sail_force_multiplier(wind_angle: float) -> float:
	var abs_angle = abs(wind_angle)
	
	if abs_angle < 30:  # No go zone
		return 0.1
	elif abs_angle < 45:  # Close hauled
		return 0.6
	elif abs_angle < 90:  # Beam reach
		return 1.0
	elif abs_angle < 135:  # Broad reach
		return 0.9
	else:  # Running
		return 0.7

func update_tracking():
	track_points.append(global_position)
	
	var heading_change = abs(heading - last_tack_heading)
	if heading_change > 80:  # Significant direction change indicates tack
		tack_count += 1
		last_tack_heading = heading
	
	emit_signal("boat_moved", global_position, heading)

func get_distance_to_destination() -> float:
	return global_position.distance_to(destination)

func get_destination_bearing() -> float:
	return global_position.angle_to_point(destination)

func game_ended():
	mode = RigidBody2D.MODE_STATIC

func get_game_stats() -> Dictionary:
	var total_distance = 0.0
	for i in range(1, track_points.size()):
		total_distance += track_points[i-1].distance_to(track_points[i])
	
	var straight_line_distance = start_position.distance_to(destination)
	var efficiency = straight_line_distance / total_distance if total_distance > 0 else 0
	
	return {
		"track_points": track_points,
		"tack_count": tack_count,
		"total_distance": total_distance,
		"straight_line_distance": straight_line_distance,
		"efficiency": efficiency,
		"final_position": global_position,
		"average_speed": total_distance / 25.0
	}