extends Node2D

onready var Shoulder = get_node("Shoulder")
onready var Elbow = get_node("Elbow")
onready var Hand = get_node("Hand")

export var ShToEl : float
export var ElToHa : float
export var ShToHa : float

var midPointOfShToHa = Vector2()

func _ready():
	pass

func _physics_process(delta):
	hand()
	elbow()

func hand():
	var handDirector = (get_global_mouse_position() - Shoulder.global_position).normalized() * ShToHa

	if Shoulder.global_position.distance_to(get_global_mouse_position()) > ShToHa:
		Hand.global_position = Shoulder.global_position + handDirector
	else:
		Hand.global_position = get_global_mouse_position()

func elbow():
	midPointOfShToHa = (Shoulder.global_position + Hand.global_position) / 2
	$Midpoint.global_position = midPointOfShToHa

	var oppSide = midPointOfShToHa.distance_to(Shoulder.global_position)
	oppSide = clamp(oppSide, 0, 200)

	var sinnedvalue = oppSide / 200
	var theta = asin(sinnedvalue)

	var max_theta = PI / 2 # Adjust the maximum angle as needed
	theta = clamp(theta, -max_theta, max_theta)

	var perpDist = oppSide / tan(theta)

	Elbow.global_position = midPointOfShToHa + perpDist * Vector2(cos(theta), sin(theta))
