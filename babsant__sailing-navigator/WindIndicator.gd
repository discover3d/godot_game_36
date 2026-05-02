extends Control
class_name WindIndicator

var wind_direction: float = 0.0
var wind_strength: float = 1.0

func update_wind(direction: float, strength: float):
	wind_direction = direction
	wind_strength = strength
	update()

func _draw():
	var center = Vector2(50, 50)
	var radius = 40
	
	# Draw compass circle
	draw_circle(center, radius, Color(0.2, 0.2, 0.2, 0.8))
	draw_arc(center, radius, 0, TAU, 32, Color.WHITE, 2)
	
	# Draw cardinal directions
	draw_string(get_default_font(), center + Vector2(-5, -radius - 10), "N", Color.WHITE)
	draw_string(get_default_font(), center + Vector2(radius + 5, 5), "E", Color.WHITE)
	draw_string(get_default_font(), center + Vector2(-5, radius + 20), "S", Color.WHITE)
	draw_string(get_default_font(), center + Vector2(-radius - 15, 5), "W", Color.WHITE)
	
	# Draw wind direction arrow
	var wind_vec = Vector2(cos(deg2rad(wind_direction)), sin(deg2rad(wind_direction)))
	var arrow_start = center - wind_vec * (radius - 10)
	var arrow_end = center - wind_vec * 10
	
	var color_intensity = wind_strength / 2.0
	var wind_color = Color(0, 1, 0).linear_interpolate(Color(1, 0, 0), color_intensity)
	
	draw_line(arrow_start, arrow_end, wind_color, 4)
	
	# Draw arrowhead
	var arrowhead1 = arrow_end + wind_vec * 8 + Vector2(-wind_vec.y, wind_vec.x) * 4
	var arrowhead2 = arrow_end + wind_vec * 8 + Vector2(wind_vec.y, -wind_vec.x) * 4
	
	draw_line(arrow_end, arrowhead1, wind_color, 3)
	draw_line(arrow_end, arrowhead2, wind_color, 3)
	
	# Draw wind strength indicator
	draw_string(get_default_font(), center + Vector2(-radius, radius + 35), 
		"Wind: %.1f" % wind_strength, wind_color)