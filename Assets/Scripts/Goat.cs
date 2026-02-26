using UnityEngine;

namespace FarmPrototype
{
    // INHERITANCE: Goat gets everything Animal has, just like Sheep.
    // But its personality is different — more energetic.
    public class Goat : Animal
    {
        [SerializeField] private float runChance = 0.35f; // 35% chance to run

        // ABSTRACTION: fulfilling the contract Animal demanded
        public override string AnimalName => "Goat";

        // POLYMORPHISM: same method name as Sheep, completely different behavior
        protected override void DoUniqueAction()
        {
            if (Random.value < runChance)
            {
                Animator.Play("run_forward");
            }
        }
    }
}