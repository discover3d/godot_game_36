extends Node2D

var game_time: float = 25.0
var time_remaining: float = 25.0
var game_active: bool = true

onready var boat = $Boat
onready var wind_system = $WindSystem
onready var ui = $UI

func _ready():
	randomize()

func _process(delta):
	if game_active:
		time_remaining -= delta
		if time_remaining <= 0:
			end_game()
	
	ui.update_timer(time_remaining)

func end_game():
	game_active = false
	boat.game_ended()
	ui.show_results(boat.get_game_stats())