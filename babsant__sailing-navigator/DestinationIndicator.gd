extends Control
class_name DestinationIndicator

var destination_position: Vector2
var boat_position: Vector2
var showing_exact: bool = false

func show_exact_destination(dest_pos: Vector2, boat_pos: Vector2):
	destination_position = dest_pos
	boat_position = boat_pos
	showing_exact = true
	update()

func show_approximate_heading(bearing: float):
	showing_exact = false
	# Convert bearing to screen position for arrow
	var screen_center = rect_size * 0.5
	var arrow_distance = 100
	var arrow_end = screen_center + Vector2(cos(bearing), sin(bearing)) * arrow_distance
	destination_position = arrow_end
	update()

func _draw():
	if showing_exact:
		# Convert world position to screen position (simplified)
		var screen_dest = (destination_position - boat_position) * 0.5 + rect_size * 0.5
		
		if rect_has_point(Rect2(Vector2.ZERO, rect_size), screen_dest):
			draw_circle(screen_dest, 8, Color.RED)
			draw_string(get_default_font(), screen_dest + Vector2(10, -10), "FINISH", Color.RED)
	else:
		# Draw approximate direction arrow
		var screen_center = rect_size * 0.5
		var arrow_start = screen_center
		var arrow_end = destination_position
		
		draw_line(arrow_start, arrow_end, Color.YELLOW, 3)
		
		# Draw arrowhead
		var direction = (arrow_end - arrow_start).normalized()
		var arrowhead1 = arrow_end - direction * 10 + Vector2(-direction.y, direction.x) * 5
		var arrowhead2 = arrow_end - direction * 10 + Vector2(direction.y, -direction.x) * 5
		
		draw_line(arrow_end, arrowhead1, Color.YELLOW, 3)
		draw_line(arrow_end, arrowhead2, Color.YELLOW, 3)
		
		draw_string(get_default_font(), screen_center + Vector2(10, -10), "DESTINATION", Color.YELLOW)