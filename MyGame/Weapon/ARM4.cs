using Microsoft.Xna.Framework;

namespace MyGame;

// Automatic rifle that fires one fast, accurate bullet per shot.
public class ARM4 : Weapon
{
    public ARM4() : base(new WeaponStats(
        name: "AR M4",
        damage: 12,
        fireDelay: 0.12f,
        bulletSpeed: 2200f,
        bulletSize: new Vector2(24f, 4f),
        bulletColor: Color.Yellow))
    {
    }

    protected override void Fire(Vector2 muzzlePosition, float aimAngle, BulletManager bullets)
    {
        bullets.Add(new Bullet(muzzlePosition, aimAngle, Stats));
    }
}
