using Microsoft.Xna.Framework;

namespace MyGame;

public class Zombie : Enemy
{
    public Zombie(EnemySprite zombieSprite, Vector2 position, float speed, int health)
        : base(zombieSprite, position, speed, health)
    {
    }

    public override void TakeDamage(int amount)
    {
        base.TakeDamage(amount);

        if (IsDead)
        {
            //Zombie dies, play death animation
        }
    }
}