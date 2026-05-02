extends Control

var active_route = 'Camp'

func _ready():
	# Assume you have a list of buttons or you can find them using get_children() or other means
	var buttons = get_tree().get_nodes_in_group("navigation_button") # Assuming all buttons are in a group named 'buttons'
	for button in buttons:
		if button.name ==active_route:
			button["custom_styles/normal"].bg_color = Color("#bada55")
			
		button.pressed.connect( _on_Button_pressed.bind(button) )

func _on_Button_pressed(button):
	var panel_name = button.name
	var root = get_tree().get_root().get_node("Game").get_node("LayoutContainer/ContentPane/ContentRoot/" + str(panel_name))
	print( root )
	# Here, 'button' is the reference to the button that was pressed.
	# You can use 'button.name' or any other property to differentiate between them

