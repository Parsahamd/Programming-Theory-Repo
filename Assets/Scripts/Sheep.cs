using UnityEngine;

namespace FarmPrototype
{
    // INHERITANCE: Sheep gets all of Animal's roaming, resting, 
    // and animation logic for free. It only defines what makes it unique.
    public class Sheep : Animal
    {
        [SerializeField] private float trotChance = 0.4f; // 40% chance to trot

        // ABSTRACTION: fulfilling the contract Animal demanded
        public override string AnimalName => "Sheep";

        // POLYMORPHISM: same method name as Goat, completely different behavior
        protected override void DoUniqueAction()
        {
            if (Random.value < trotChance)
            {
                Animator.Play("trot_forward");
            }
        }
    }
}