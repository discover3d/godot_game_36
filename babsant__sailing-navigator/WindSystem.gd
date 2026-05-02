extends Node2D
class_name WindSystem

var wind_direction: float = 45.0  # degrees
var wind_strength: float = 1.0
var change_timer: float = 0.0
var change_interval: float = 7.0  # seconds

onready var wind_particles = $WindParticles

signal wind_changed(direction, strength)

func _ready():
	change_interval = rand_range(5.0, 10.0)
	update_wind_visuals()

func _process(delta):
	if get_parent().game_active:
		change_timer += delta
		if change_timer >= change_interval:
			change_wind()
			change_timer = 0.0
			change_interval = rand_range(5.0, 10.0)

func change_wind():
	var change_type = randi() % 3
	
	match change_type:
		0:  # Small change
			wind_direction += rand_range(-15.0, 15.0)
			wind_strength += rand_range(-0.1, 0.1)
		1:  # Medium change
			wind_direction += rand_range(-45.0, 45.0)
			wind_strength += rand_range(-0.3, 0.3)
		2:  # Large change
			wind_direction = rand_range(0.0, 360.0)
			wind_strength = rand_range(0.5, 1.5)
	
	wind_direction = fmod(wind_direction + 360.0, 360.0)
	wind_strength = clamp(wind_strength, 0.3, 2.0)
	
	update_wind_visuals()
	emit_signal("wind_changed", wind_direction, wind_strength)

func get_wind_at_position(pos: Vector2) -> Vector2:
	var wind_vector = Vector2(cos(deg2rad(wind_direction)), sin(deg2rad(wind_direction)))
	return wind_vector * wind_strength

func get_wind_strength(pos: Vector2) -> float:
	return wind_strength

func get_apparent_wind_angle(boat_pos: Vector2, boat_velocity: Vector2) -> float:
	var true_wind = get_wind_at_position(boat_pos)
	var apparent_wind = true_wind - boat_velocity * 0.01  # Scale factor for apparent wind effect
	
	var boat_heading = Vector2(1, 0)  # Assuming boat faces right initially
	var angle = boat_heading.angle_to(apparent_wind)
	
	return rad2deg(angle)

func update_wind_visuals():
	wind_particles.set_wind_direction(wind_direction)
	wind_particles.set_wind_strength(wind_strength)