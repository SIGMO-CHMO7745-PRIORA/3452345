extends Actor

func _get_physicl_process(delta):
	var direction := get_direction()
	velocity = calculater_move_velocity(velocity, direction, speed)
	velocity = move_and_slide(velocity, FLOOR_NORMAL, true)

func get_direction() -> Vector2:
	return Vector2(
		Input.get_action_strength("move_right") - Input.get_action_strength("move_left"),
		-1.0 if is_on_floor() and Input.is_action_just_pressed("jump")
		else 1.0
	)
func calculater_move_velocity(
	linear_velocity: Vector2,
	direction: Vector2,
	speed: Vector2
) -> Vector2:
	var new_velocity := linear_velocity
	new_velocity.x = speed.x * direction.x
	
	if direction.y != 1.0:
		new_velocity.y = speed.y * direction.y
	return new_velocity
	
	
	
	
