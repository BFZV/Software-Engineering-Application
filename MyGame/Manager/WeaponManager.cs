using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace MyGame;

// Connects the player to the weapons.
// Left mouse button -> fire the equipped weapon toward the mouse pointer
// 1 / 2 / 3 -> equip the pistol / shotgun / purchased AR M4
// The shot starts at the tip of the player's gun and aims the way the player
// sprite is already facing. The bullets it creates are handed to the
// BulletManager, which tests them against the enemy sprites.
public class WeaponManager
{
    private readonly List<Weapon> weapons;
    private readonly BulletManager bulletManager;
    private readonly SoundEffect pistolShotSound;
    private readonly SoundEffect shotgunShotSound;
    private readonly SoundEffect arM4ShotSound;

    // Index into the weapons list of the weapon the player is holding.
    private int currentIndex;

    // False right after gameplay (re)starts, until the mouse button has been let go once.
    // This stops the click that pressed "Start Game" or "Resume" from also firing a shot.
    private bool triggerArmed;
    private bool arM4Unlocked;
    private bool shotgunUnlocked;
    public bool AudioEnabled { get; set; } = true;

    public Weapon CurrentWeapon => weapons[currentIndex];

    // How many bullets are in the air right now (handy for debugging).
    public int BulletsInFlight => bulletManager.Count;

    public WeaponManager(
        Texture2D bulletPixel,
        SoundEffect pistolShotSound,
        SoundEffect shotgunShotSound,
        SoundEffect arM4ShotSound)
    {
        bulletManager = new BulletManager(bulletPixel);
        this.pistolShotSound = pistolShotSound;
        this.shotgunShotSound = shotgunShotSound;
        this.arM4ShotSound = arM4ShotSound;

        // The weapon order corresponds to keys 1, 2, and 3.
        weapons = new List<Weapon>
        {
            new Pistol(),
            new Shotgun(),
            new ARM4()
        };
    }

    // Call when gameplay becomes active again (start, resume, restart).
    public void RequireTriggerRelease()
    {
        triggerArmed = false;
    }

    public void Reset()
    {
        bulletManager.Clear();
        currentIndex = 0;
        shotgunUnlocked = false;
        arM4Unlocked = false;

        foreach (Weapon weapon in weapons)
        {
            weapon.ResetCooldown();
            weapon.ResetUpgrades();
        }

        RequireTriggerRelease();
    }

    public void EquipShotgun()
    {
        shotgunUnlocked = true;
        currentIndex = 1;
    }

    public void UnlockAndEquipARM4()
    {
        arM4Unlocked = true;
        currentIndex = 2;
    }

    public void SetUpgradeLevels(WeaponUpgradeType weaponType, int fireRateLevel, int damageLevel)
    {
        Weapon weapon = weaponType switch
        {
            WeaponUpgradeType.Pistol => weapons[0],
            WeaponUpgradeType.Shotgun => weapons[1],
            WeaponUpgradeType.ARM4 => weapons[2],
            _ => throw new ArgumentOutOfRangeException(nameof(weaponType))
        };
        weapon.SetUpgradeLevels(fireRateLevel, damageLevel);
    }

    public void Update(
        GameTime gameTime,
        PlayerSprite playerSprite,
        bool canShoot,
        Rectangle screenBounds,
        IReadOnlyList<Enemy> enemies)
    {
        float elapsed = (float)gameTime.ElapsedGameTime.TotalSeconds;

        // Every weapon keeps cooling down, even if it is not the one being held.
        foreach (Weapon weapon in weapons)
        {
            weapon.Update(elapsed);
        }

        // Equip a weapon with the number keys: 1 = pistol, 2 = shotgun, 3 = AR M4.
        // Locked weapons can only be selected after they have been purchased.
        KeyboardState keyboard = Keyboard.GetState();

        for (int i = 0; i < weapons.Count; i++)
        {
            bool unlocked = i switch
            {
                1 => shotgunUnlocked,
                2 => arM4Unlocked,
                _ => true
            };

            if (keyboard.IsKeyDown(Keys.D1 + i) && unlocked)
                currentIndex = i;
        }

        // Hold the left mouse button to keep firing (the weapon's FireDelay limits the pace).
        bool triggerHeld = Mouse.GetState().LeftButton == ButtonState.Pressed;

        if (!triggerHeld)
            triggerArmed = true;

        if (canShoot && triggerHeld && triggerArmed)
        {
            // The player sprite already turns toward the mouse, so reuse its rotation as the aim.
            float aimAngle = playerSprite.Rotation;

            Vector2 aimDirection = new Vector2(
                (float)Math.Cos(aimAngle),
                (float)Math.Sin(aimAngle));

            // The gun tip is half a sprite-width in front of the player's center.
            float gunLength = playerSprite.FrameSize.X * playerSprite.Scale / 2f;
            Vector2 muzzlePosition = playerSprite.Center + aimDirection * gunLength;

            Weapon currentWeapon = CurrentWeapon;
            bool shotFired = currentWeapon.TryFire(muzzlePosition, aimAngle, bulletManager);
            if (shotFired && AudioEnabled)
            {
                if (currentWeapon is Pistol)
                    pistolShotSound.Play();
                else if (currentWeapon is Shotgun)
                    shotgunShotSound.Play();
                else if (currentWeapon is ARM4)
                    arM4ShotSound.Play();
            }
        }

        // Move the bullets and remove any that hit an enemy or the screen boundary.
        bulletManager.Update(gameTime, screenBounds, enemies);
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        bulletManager.Draw(spriteBatch);
    }
}