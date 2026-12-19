using Godot;
using System;

[GlobalClass] public partial class CollectableWeapon : Collectable
{

    [Export] float baseDamage = 5;
    [Export] float baseSpeed = 1;
    [Export] public AudioStream equipSound;
    [Export] public string animMeta = "longBlunt";

}
