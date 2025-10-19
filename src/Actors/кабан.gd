extends KinematicBody2D
class_name Actor

var velocity := Vector2.ZERO

const FLOOR_NORMAL := Vector2.UP

var speed := Vector2(700.0, 1000.0)

var gravity := 7000.0

func _physics_process(delta) -> void:
	
	velocity.y += gravity * delta

