extends Panel
class_name ResultsPanel

onready var results_label = $VBoxContainer/ResultsLabel
onready var track_display = $VBoxContainer/TrackDisplay

func display_results(stats: Dictionary):
	var results_text = "GAME COMPLETE!\n\n"
	results_text += "Tacks Made: %d\n" % stats.tack_count
	results_text += "Distance Sailed: %.1fm\n" % stats.total_distance
	results_text += "Direct Distance: %.1fm\n" % stats.straight_line_distance
	results_text += "Efficiency: %.1f%%\n" % (stats.efficiency * 100)
	results_text += "Average Speed: %.1fm/s\n" % stats.average_speed
	results_text += "Final Distance to Target: %.1fm\n" % stats.final_position.distance_to(Vector2(600, -400))
	
	results_label.text = results_text
	
	track_display.show_track(stats.track_points)