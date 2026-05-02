extends Node2D
class_name WindParticles

var wind_direction: float = 0.0
var wind_strength: float = 1.0
var particles: Array = []

func _ready():
	for i in range(50):
		create_wind_particle()

func _process(delta):
	update_particles(delta)
	update()  # Trigger redraw
	
	if particles.size() < 50:
		create_wind_particle()

func create_wind_particle():
	var particle = {
		"position": get_random_edge_position(),
		"size": rand_range(2.0, 6.0),
		"speed": rand_range(50.0, 150.0) * wind_strength,
		"lifetime": rand_range(3.0, 8.0),
		"max_lifetime": 0.0
	}
	particle.max_lifetime = particle.lifetime
	particles.append(particle)

func get_random_edge_position() -> Vector2:
	var screen_size = get_viewport().size
	var side = randi() % 4
	
	match side:
		0: # Top
			return Vector2(rand_range(-100, screen_size.x + 100), -50)
		1: # Right
			return Vector2(screen_size.x + 50, rand_range(-100, screen_size.y + 100))
		2: # Bottom
			return Vector2(rand_range(-100, screen_size.x + 100), screen_size.y + 50)
		3: # Left
			return Vector2(-50, rand_range(-100, screen_size.y + 100))
	
	return Vector2.ZERO

func update_particles(delta):
	var wind_vec = Vector2(cos(deg2rad(wind_direction)), sin(deg2rad(wind_direction)))
	
	for i in range(particles.size() - 1, -1, -1):
		var particle = particles[i]
		
		particle.position += wind_vec * particle.speed * delta
		particle.lifetime -= delta
		
		if particle.lifetime <= 0 or is_particle_off_screen(particle.position):
			particles.remove(i)

func is_particle_off_screen(pos: Vector2) -> bool:
	var screen_size = get_viewport().size
	return pos.x < -100 or pos.x > screen_size.x + 100 or pos.y < -100 or pos.y > screen_size.y + 100

func _draw():
	for particle in particles:
		var alpha = particle.lifetime / particle.max_lifetime
		var color = Color(0.7, 0.9, 1.0, alpha * 0.6)
		
		# Draw wavy line to represent wind
		var wind_vec = Vector2(cos(deg2rad(wind_direction)), sin(deg2rad(wind_direction)))
		var perpendicular = Vector2(-wind_vec.y, wind_vec.x)
		
		var start_pos = particle.position
		var end_pos = start_pos + wind_vec * particle.size * 3
		
		# Add some wave effect
		var wave_offset = sin(particle.position.x * 0.1 + particle.position.y * 0.1) * perpendicular * 2
		end_pos += wave_offset
		
		draw_line(start_pos, end_pos, color, 1.5)

func set_wind_direction(direction: float):
	wind_direction = direction

func set_wind_strength(strength: float):
	wind_strength = strength
	
	# Update existing particles
	for particle in particles:
		particle.speed = rand_range(50.0, 150.0) * wind_strength

