extends Node2D
class_name SailShape

var cunningham_value: float = 0.5
var outhaul_value: float = 0.5
var boom_vang_value: float = 0.5
var efficiency: float = 1.0

func update_shape(cunningham: float, outhaul: float, boom_vang: float, sail_efficiency: float):
	cunningham_value = cunningham
	outhaul_value = outhaul
	boom_vang_value = boom_vang
	efficiency = sail_efficiency
	update()

func get_efficiency() -> float:
	return efficiency

func _draw():
	# Draw main sail
	var sail_width = 20 + outhaul_value * 10  # Outhaul affects sail width
	var sail_height = 40 - cunningham_value * 10  # Cunningham affects sail height
	var sail_curve = boom_vang_value * 5  # Boom vang affects sail curve
	
	# Create sail shape points
	var sail_points = PoolVector2Array()
	
	# Mast (left edge)
	sail_points.append(Vector2(-2, -sail_height/2))
	sail_points.append(Vector2(-2, sail_height/2))
	
	# Sail curve
	for i in range(10):
		var t = float(i) / 9.0
		var x = -2 + sail_width * t
		var y_top = -sail_height/2 + sin(t * PI) * sail_curve
		var y_bottom = sail_height/2 - sin(t * PI) * sail_curve
		
		if i == 0:
			continue
		
		sail_points.insert(1 + i, Vector2(x, y_top))
		sail_points.append(Vector2(x, y_bottom))
	
	# Color based on efficiency
	var color = Color.WHITE.linear_interpolate(Color.RED, 1.0 - efficiency)
	color.a = 0.7
	
	# Draw sail
	if sail_points.size() >= 3:
		draw_colored_polygon(sail_points, color)
	
	# Draw mast
	draw_line(Vector2(-2, -sail_height/2 - 5), Vector2(-2, sail_height/2 + 5), Color.BROWN, 3)
	
	# Draw boom
	draw_line(Vector2(-2, sail_height/2), Vector2(sail_width - 2, sail_height/2), Color.BROWN, 2)