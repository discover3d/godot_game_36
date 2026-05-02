extends Control
class_name UI

onready var timer_label = $TimerLabel
onready var controls_label = $ControlsLabel
onready var wind_indicator = $WindIndicator
onready var destination_indicator = $DestinationIndicator
onready var results_panel = $ResultsPanel

onready var boat = get_parent().get_node("Boat")
onready var wind_system = get_parent().get_node("WindSystem")

func _ready():
	setup_controls_display()
	results_panel.visible = false
	wind_system.connect("wind_changed", self, "_on_wind_changed")

func setup_controls_display():
	controls_label.text = "Controls:\nD/C - Tiller Left/Right\nI/K - Cunningham Up/Down\nH/J - Outhaul Loosen/Tighten\nN/M - Boom Vang Loosen/Tighten"

func update_timer(time_remaining: float):
	timer_label.text = "Time: %.1f" % max(0, time_remaining)

func _process(_delta):
	if get_parent().game_active:
		update_destination_indicator()
		update_wind_indicator()

func update_destination_indicator():
	var distance = boat.get_distance_to_destination()
	var bearing = boat.get_destination_bearing()
	
	if distance < 100:  # Close to destination, show exact location
		destination_indicator.show_exact_destination(boat.destination, boat.global_position)
	else:  # Far from destination, show approximate heading
		destination_indicator.show_approximate_heading(bearing)

func update_wind_indicator():
	wind_indicator.update_wind(wind_system.wind_direction, wind_system.wind_strength)

func _on_wind_changed(direction: float, strength: float):
	# Could add wind change notification here
	pass

func show_results(stats: Dictionary):
	results_panel.visible = true
	results_panel.display_results(stats)