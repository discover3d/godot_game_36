extends Control
class_name TrackDisplay

var track_points: Array = []

func show_track(points: Array):
	track_points = points
	update()

func _draw():
	if track_points.size() < 2:
		return
	
	# Find bounds of the track
	var min_pos = track_points[0]
	var max_pos = track_points[0]
	
	for point in track_points:
		min_pos.x = min(min_pos.x, point.x)
		min_pos.y = min(min_pos.y, point.y)
		max_pos.x = max(max_pos.x, point.x)
		max_pos.y = max(max_pos.y, point.y)
	
	# Scale and center the track to fit in the display
	var track_size = max_pos - min_pos
	var scale_factor = min(rect_size.x / (track_size.x + 100), rect_size.y / (track_size.y + 100))
	var offset = (rect_size - track_size * scale_factor) * 0.5 - min_pos * scale_factor
	
	# Draw track line
	for i in range(1, track_points.size()):
		var start = track_points[i-1] * scale_factor + offset
		var end = track_points[i] * scale_factor + offset
		
		# Color gradient from green (start) to red (end)
		var t = float(i) / track_points.size()
		var color = Color.GREEN.linear_interpolate(Color.RED, t)
		
		draw_line(start, end, color, 2)
	
	# Draw start and finish markers
	if track_points.size() > 0:
		var start_pos = track_points[0] * scale_factor + offset
		var end_pos = track_points[-1] * scale_factor + offset
		
		draw_circle(start_pos, 6, Color.GREEN)
		draw_circle(end_pos, 6, Color.RED)
		
		draw_string(get_default_font(), start_pos + Vector2(10, 0), "START", Color.GREEN)
		draw_string(get_default_font(), end_pos + Vector2(10, 0), "FINISH", Color.RED)
	
	# Draw destination
	var dest_screen = Vector2(600, -400) * scale_factor + offset
	draw_circle(dest_screen, 8, Color.YELLOW)
	draw_string(get_default_font(), dest_screen + Vector2(10, 0), "TARGET", Color.YELLOW)