 using System;
 using Microsoft.Xna.Framework;
 using Microsoft.Xna.Framework.Graphics;
 using Microsoft.Xna.Framework.Input;

namespace MyGame;

// Contains code for drawing the shop screen and its buttons.
internal static class ShopMenu
{
    // Sets the highest level allowed for weapon upgrades.
    public const int MaximumUpgradeLevel = 5;

    // Draws the shop screen using the game images, screen size, and player information.
    public static void Draw(
        // Tool used to draw images and text.
        SpriteBatch spriteBatch,
        // Font used for shop text.
        SpriteFont font,
        // Small image used to draw solid shapes.
        Texture2D pixel,
        // Background image behind the shop.
        Texture2D titleBackground,
        // Image for a weapon upgrade.
        Texture2D upgrade1Weapon,
        // Image for the shotgun.
        Texture2D shopWeapon,
        // Image shown for locked or unknown items.
        Texture2D unknownWeapon,
        // Heart-plus image used for unavailable shop items.
        Texture2D healthPlusIcon,
        // Rifle image revealed after wave ten.
        Texture2D waveFiveWeapon,
        // The current wave number, used to reveal locked shop items.
        int currentWave,
        // Width of the game window.
        int screenWidth,
        // Height of the game window.
        int screenHeight,
        // Size multiplier for the shop.
        float scale,
        // Tells whether the shotgun has been purchased.
        bool shotgunPurchased,
        // Tells whether the AR M4 has been purchased.
        bool arM4Purchased,
        // Tells whether Restore Health was purchased for the next wave.
        bool restoreHealthPurchased,
        int restoreHealthPrice,
        // The player's current amount of money.
        int money,
        // Current fire-rate and damage upgrade levels for each weapon.
        int pistolFireRateLevel,
        int pistolDamageLevel,
        int shotgunFireRateLevel,
        int shotgunDamageLevel,
        int arM4FireRateLevel,
        int arM4DamageLevel)
    {
        // Draw the background across the whole window.
        spriteBatch.Draw(titleBackground, new Rectangle(0, 0, screenWidth, screenHeight), Color.White);
        // Add a see-through dark layer over the background.
        spriteBatch.Draw(pixel, new Rectangle(0, 0, screenWidth, screenHeight), new Color(0, 0, 0, 145));

        // Find the shop panel's position and size.
        Rectangle panel = GetPanelBounds(screenWidth, screenHeight);
        // Draw the panel background.
        UIHelper.DrawPanel(spriteBatch, pixel, panel, new Color(90, 90, 90, 235));

        // Set the space between the panel edge and its contents.
        int padding = Math.Max(8, (int)(18 * scale));
        // Set the space between the two columns.
        int gap = Math.Max(6, (int)(12 * scale));
        // Calculate the width of each column.
        int columnWidth = (panel.Width - padding * 2 - gap) / 2;
        // Set the header height, with a minimum size.
        int headerHeight = Math.Max(28, (int)(54 * scale));
        // Set the height of the area that shows the money balance.
        int balanceHeight = Math.Max(20, (int)(28 * scale));
        // Find the left edge of the first column.
        int leftX = panel.X + padding;
        // Find the left edge of the second column.
        int rightX = leftX + columnWidth + gap;
        // Draw the player's money near the top of the panel.
        UIHelper.DrawText(
            // Pass the drawing tool.
            spriteBatch,
            // Pass the shop font.
            font,
            // Show the money with commas for large numbers.
            $"MONEY   ${money:N0}",
            // Place the text at the left side.
            leftX,
            // Place the text near the top of the panel.
            panel.Y + padding / 2,
            // Use a gold color.
            new Color(255, 220, 75),
            // Set the text size.
            0.45f * scale);
        // Find the top edge of the shop contents.
        int contentTop = panel.Y + padding + balanceHeight;
        // Create the rectangle for the Shop heading.
        Rectangle shopHeader = new(leftX, contentTop, columnWidth, headerHeight);
        // Create the rectangle for the Upgrades heading.
        Rectangle upgradeHeader = new(rightX, contentTop, columnWidth, headerHeight);
        // Draw the Shop heading.
        DrawCard(spriteBatch, font, pixel, shopHeader, "SHOP", scale, true);
        // Draw the Upgrades heading.
        DrawCard(spriteBatch, font, pixel, upgradeHeader, "UPGRADES", scale, true);
        // Find the area that can be clicked to buy the shotgun.
        Rectangle shotgunPurchaseBounds = GetShotgunPurchaseBounds(screenWidth, screenHeight);
        // Check whether the shotgun is not owned and the mouse is over its purchase area.
        bool shotgunHovered = currentWave >= 6 && !shotgunPurchased &&
            shotgunPurchaseBounds.Contains(Mouse.GetState().Position);
        Rectangle arM4PurchaseBounds = GetArM4PurchaseBounds(screenWidth, screenHeight);
        bool arM4Hovered = currentWave >= 11 && !arM4Purchased &&
            arM4PurchaseBounds.Contains(Mouse.GetState().Position);
        // Draw a vertical line between the two columns.
        spriteBatch.Draw(
            // Use the small image to draw the line.
            pixel,
            // Set the line's position, width, and height.
            new Rectangle(
                leftX + columnWidth + gap / 2,
                contentTop,
                Math.Max(1, (int)(2 * scale)),
                panel.Bottom - padding - contentTop),
            // Use a light gray color.
            new Color(205, 215, 200));

        // Set the space between item rows.
        int rowGap = Math.Max(6, (int)(10 * scale));
        // Calculate each row's height.
        int rowHeight = (panel.Height - padding * 2 - balanceHeight - headerHeight - rowGap * 3) / 3;
        // Choose a size for item pictures that fits in each row.
        int slotSize = Math.Min(rowHeight - (int)(8 * scale), (int)(96 * scale));
        // Draw the three item rows.
        for (int i = 0; i < 3; i++)
        {
            // Find the top edge of this row.
            int rowY = contentTop + headerHeight + rowGap + i * (rowHeight + rowGap);
            // Set the height of the text area beside the item picture.
            int infoHeight = Math.Max(1, (int)(slotSize * 0.4f));
            // Center the text area vertically beside the item picture.
            int infoY = rowY + (slotSize - infoHeight) / 2 + (int)(slotSize * 0.12f);
            // Create the rectangle for the item picture.
            Rectangle itemSlot = new(leftX, rowY, slotSize, slotSize);
            // Get the rectangle for this item's text.
            Rectangle itemInfo = GetInfoBounds(screenWidth, screenHeight, i, false);
            // Draw the item picture's background box without text.
            DrawCard(spriteBatch, font, pixel, itemSlot, string.Empty, scale, false, true);
            // Set the space between the picture and its border.
            int shopIconPadding = Math.Max(2, (int)(5 * scale));
            // Create a slightly smaller rectangle for the item image.
            Rectangle shopIconBounds = new(
                itemSlot.X + shopIconPadding,
                itemSlot.Y + shopIconPadding,
                itemSlot.Width - shopIconPadding * 2,
                itemSlot.Height - shopIconPadding * 2);
            Texture2D itemTexture = i switch
            {
                0 => shopWeapon,
                1 when currentWave >= 11 => waveFiveWeapon,
                1 => unknownWeapon,
                2 => healthPlusIcon,
                _ => unknownWeapon
            };
            if (i == 1 && currentWave >= 11)
            {
                float weaponScale = Math.Min(
                    shopIconBounds.Width / (float)itemTexture.Width,
                    shopIconBounds.Height / (float)itemTexture.Height) * 1.1f;
                int weaponWidth = (int)(itemTexture.Width * weaponScale);
                int weaponHeight = (int)(itemTexture.Height * weaponScale);
                Rectangle weaponBounds = new(
                    shopIconBounds.Center.X - weaponWidth / 2,
                    shopIconBounds.Center.Y - weaponHeight / 2,
                    weaponWidth,
                    weaponHeight);
                spriteBatch.Draw(itemTexture, weaponBounds, Color.White);
            }
            else
            {
                // Draw the shotgun picture for the first item, or the unknown-item picture for locked items.
                spriteBatch.Draw(itemTexture, shopIconBounds, Color.White);
            }

            // Draw the text and optional background for this item.
            DrawCard(
                // Pass the drawing tool.
                spriteBatch,
                // Pass the shop font.
                font,
                // Pass the image used for boxes.
                pixel,
                // Set the text area position and size.
                itemInfo,
                // Choose the label based on the item and whether the shotgun was purchased.
                i switch
                {
                    // Show this message if the shotgun is already owned.
                    0 when shotgunPurchased => "Item Purchased",
                    // Show the shotgun price once it is unlocked.
                    0 when currentWave >= 6 => "Buy : $5000",
                    // Show when the shotgun unlocks.
                    0 => "will be unlocked after wave 5",
                    // Show this message if the AR M4 is already owned.
                    1 when arM4Purchased => "Item Purchased",
                    // Show the AR M4 price once it is unlocked.
                    1 when currentWave >= 11 => "Buy : $10,000",
                    // Show when the AR M4 unlocks.
                    1 => "will be unlocked after wave 10",
                    // Show the restore-health purchase option.
                    2 when restoreHealthPurchased => "Item Purchased",
                    2 => $"Buy : ${restoreHealthPrice:N0}",
                    // Use a default label for any other item.
                    _ => $"ITEM {i + 1}"
                },
                // Pass the shop text size.
                scale,
                // These item rows are not headers.
                false,
                // Draw boxes around unlocked purchase options.
                drawBox: i == 0 && currentWave >= 6 ||
                    i == 1 && currentWave >= 11 ||
                    i == 2,
                // Use black text for locked items.
                blackText: i == 0 && currentWave < 6 ||
                    i == 1 && currentWave < 11 ||
                    i > 1,
                // Use yellow text for unlocked purchase prices.
                yellowText: i == 0 && currentWave >= 6 ||
                    i == 1 && currentWave >= 11 ||
                    i == 2,
                // Use green for the box when the shotgun was purchased.
                boxColor: i == 0 && shotgunPurchased || i == 1 && arM4Purchased
                    ? new Color(144, 238, 144)
                    : null,
                // Highlight the shotgun item when the mouse is over it.
                isHovered: i == 0 && shotgunHovered ||
                    i == 1 && arM4Hovered ||
                    i == 2 && GetRestoreHealthPurchaseBounds(screenWidth, screenHeight)
                        .Contains(Mouse.GetState().Position));

            // Draw the weapon name above its item information.
            if (i == 0 || i == 1 && currentWave >= 11 || i == 2)
            {
                string weaponLabel = i switch
                {
                    0 => "Shotgun",
                    1 => "AR M4",
                    _ => "Restore Health"
                };
                // Set the name's text size.
                float weaponLabelScale = 0.43f * scale;
                // Measure the name at the chosen size.
                Vector2 weaponLabelSize = font.MeasureString(weaponLabel) * weaponLabelScale;
                // Center the name above the item information, with AR M4 slightly higher.
                float labelOffset = i == 1 ? 6 * scale : 2 * scale;
                Vector2 weaponLabelPosition = new(
                    itemInfo.Center.X - weaponLabelSize.X / 2,
                    itemInfo.Y - weaponLabelSize.Y - labelOffset);
                // Draw the weapon name in red.
                spriteBatch.DrawString(
                    // Use the shop font.
                    font,
                    // Draw the weapon name.
                    weaponLabel,
                    // Use the centered position calculated above.
                    weaponLabelPosition,
                    // Use red text.
                    Color.Red,
                    // Do not rotate the text.
                    0,
                    // Start drawing from the text's top-left corner.
                    Vector2.Zero,
                    // Use the chosen name size.
                    weaponLabelScale,
                    // Do not flip the text.
                    SpriteEffects.None,
                    // Draw at the default depth.
                    0);
            }

            // Create the picture slot for this upgrade.
            Rectangle upgradeSlot = new(rightX, rowY, slotSize, slotSize);
            // Get the area used for the upgrade's text.
            Rectangle upgradeInfo = GetInfoBounds(screenWidth, screenHeight, i, true);
            Rectangle upgradeDetails = new(upgradeInfo.X, rowY, upgradeInfo.Width, slotSize);
            // Show the pistol upgrade and show the shotgun upgrade only after it is purchased.
            bool drawUpgrade = i == 0 ||
                i == 1 && shotgunPurchased ||
                i == 2 && arM4Purchased;
            // Draw upgrade details only when this upgrade is available to show.
            if (drawUpgrade)
            {
                // Draw the upgrade picture's background box without text.
                DrawCard(spriteBatch, font, pixel, upgradeSlot, string.Empty, scale, false, true);
                // Set the space between the picture and its border.
                int iconPadding = Math.Max(2, (int)(5 * scale));
                // Create a slightly smaller rectangle for the upgrade image.
                Rectangle iconBounds = new(
                    upgradeSlot.X + iconPadding,
                    upgradeSlot.Y + iconPadding,
                    upgradeSlot.Width - iconPadding * 2,
                    upgradeSlot.Height - iconPadding * 2);
                Texture2D upgradeTexture = i switch
                {
                    0 => upgrade1Weapon,
                    1 => shopWeapon,
                    _ => waveFiveWeapon
                };
                spriteBatch.Draw(upgradeTexture, iconBounds, Color.White);
                int fireRateLevel = i switch
                {
                    0 => pistolFireRateLevel,
                    1 => shotgunFireRateLevel,
                    _ => arM4FireRateLevel
                };
                int damageLevel = i switch
                {
                    0 => pistolDamageLevel,
                    1 => shotgunDamageLevel,
                    _ => arM4DamageLevel
                };
                int upgradeLevel = Math.Min(fireRateLevel, damageLevel);
                WeaponUpgradeType upgradeType = i switch
                {
                    0 => WeaponUpgradeType.Pistol,
                    1 => WeaponUpgradeType.Shotgun,
                    _ => WeaponUpgradeType.ARM4
                };
                // Use the lowest stat level for the next available price.
                int maximumUpgradeLevel = MaximumUpgradeLevel;
                // Show the cheapest next-level price for the selected weapon.
                int upgradePrice = WeaponUpgradePricing.GetLevelCost(upgradeType, upgradeLevel + 1);
                // Get the clickable area for this weapon's upgrade.
                Rectangle upgradeBounds = i switch
                {
                    0 => GetPistolUpgradeBounds(screenWidth, screenHeight),
                    1 => GetShotgunUpgradeBounds(screenWidth, screenHeight),
                    _ => GetArM4UpgradeBounds(screenWidth, screenHeight)
                };
                // Draw the upgrade price or show that the weapon is at its maximum level.
                DrawCard(
                    // Pass the drawing tool.
                    spriteBatch,
                    // Pass the shop font.
                    font,
                    // Pass the image used for boxes.
                    pixel,
                    // Set the text area position and size.
                    upgradeInfo,
                    // Show MAX LEVEL or the upgrade price.
                    upgradeLevel >= maximumUpgradeLevel
                        ? "MAX LEVEL"
                        : $"From : ${upgradePrice:N0}",
                    // Pass the shop text size.
                    scale,
                    // This is not a header.
                    false,
                    // Use yellow text for upgrade information.
                    yellowText: true,
                    // Highlight the upgrade if it can be bought and the mouse is over it.
                    isHovered: upgradeLevel < maximumUpgradeLevel &&
                        upgradeBounds.Contains(Mouse.GetState().Position));

                string weaponLabel = i switch
                {
                    0 => "Pistol",
                    1 => "Shotgun",
                    _ => "AR M4"
                };
                float weaponScale = 0.38f * scale;
                float levelScale = 0.3f * scale;
                string fireRateText = $"Fire Rate Level {fireRateLevel}/{maximumUpgradeLevel}";
                string damageText = $"Damage Level {damageLevel}/{maximumUpgradeLevel}";
                float levelTextGap = 8 * scale;
                float totalLevelTextWidth =
                    (font.MeasureString(fireRateText).X + font.MeasureString(damageText).X) * levelScale;
                float availableLevelTextWidth = Math.Max(1, upgradeDetails.Width - levelTextGap);
                if (totalLevelTextWidth > availableLevelTextWidth)
                {
                    levelScale *= availableLevelTextWidth / totalLevelTextWidth;
                }

                float fireRateTextWidth = font.MeasureString(fireRateText).X * levelScale;
                spriteBatch.DrawString(
                    font,
                    weaponLabel,
                    new Vector2(upgradeDetails.X, upgradeDetails.Y + 2 * scale),
                    Color.Red,
                    0,
                    Vector2.Zero,
                    weaponScale,
                    SpriteEffects.None,
                    0);
                spriteBatch.DrawString(
                    font,
                    fireRateText,
                    new Vector2(upgradeDetails.X, upgradeDetails.Y + 25 * scale),
                    Color.White,
                    0,
                    Vector2.Zero,
                    levelScale,
                    SpriteEffects.None,
                    0);
                spriteBatch.DrawString(
                    font,
                    damageText,
                    new Vector2(upgradeDetails.X + fireRateTextWidth + levelTextGap, upgradeDetails.Y + 25 * scale),
                    Color.White,
                    0,
                    Vector2.Zero,
                    levelScale,
                    SpriteEffects.None,
                    0);
            }
        }

        Rectangle nextWaveBounds = GetNextWaveBounds(screenWidth, screenHeight);
        bool nextWaveHovered = nextWaveBounds.Contains(Mouse.GetState().Position);
        spriteBatch.Draw(
            pixel,
            nextWaveBounds,
            nextWaveHovered ? new Color(120, 100, 25, 235) : new Color(75, 75, 75, 235));
        UIHelper.DrawOutline(
            spriteBatch,
            pixel,
            nextWaveBounds,
            nextWaveHovered ? Color.Yellow : new Color(205, 215, 200));

        string nextWaveLabel = "Next Wave";
        float nextWaveTextScale = 0.45f * scale;
        Vector2 nextWaveTextSize = font.MeasureString(nextWaveLabel) * nextWaveTextScale;
        Vector2 nextWaveTextPosition = new(
            nextWaveBounds.Center.X - nextWaveTextSize.X / 2,
            nextWaveBounds.Center.Y - nextWaveTextSize.Y / 2);
        spriteBatch.DrawString(
            font,
            nextWaveLabel,
            nextWaveTextPosition,
            Color.Red,
            0,
            Vector2.Zero,
            nextWaveTextScale,
            SpriteEffects.None,
            0);
    }

    public static Rectangle GetNextWaveBounds(int screenWidth, int screenHeight)
    {
        float scale = UIHelper.GetScale(screenWidth, screenHeight);
        Rectangle panel = GetPanelBounds(screenWidth, screenHeight);
        int padding = Math.Max(8, (int)(18 * scale));
        int width = Math.Max(1, (int)(190 * scale));
        int height = Math.Max(30, (int)(42 * scale));

        return new Rectangle(
            panel.Center.X - width / 2,
            Math.Min(panel.Bottom + padding, screenHeight - height - padding),
            width,
            height);
    }

    // Returns the position and size of the Shop button.
    public static Rectangle GetShopButtonBounds(int screenWidth, int screenHeight)
    {
        // Get a size multiplier that fits the current window.
        float scale = UIHelper.GetScale(screenWidth, screenHeight);
        // Set the button width.
        int width = (int)(112 * scale);
        // Set the button height.
        int height = (int)(48 * scale);
        // Set the space between the button and the screen edges.
        int margin = (int)(22 * scale);
        // Put the button in the bottom-right corner and return its rectangle.
        return new Rectangle(screenWidth - width - margin, screenHeight - height - margin, width, height);
    }

    // Returns the clickable area for buying the shotgun.
    public static Rectangle GetShotgunPurchaseBounds(int screenWidth, int screenHeight)
    {
        // The shotgun purchase information area is also its clickable area.
        return GetInfoBounds(screenWidth, screenHeight, 0, false);
    }

    // Returns the clickable area for buying the AR M4.
    public static Rectangle GetArM4PurchaseBounds(int screenWidth, int screenHeight) =>
        GetInfoBounds(screenWidth, screenHeight, 1, false);

    // Returns the clickable area for restoring health at the start of the next wave.
    public static Rectangle GetRestoreHealthPurchaseBounds(int screenWidth, int screenHeight) =>
        GetInfoBounds(screenWidth, screenHeight, 2, false);

    // Returns the clickable area for upgrading the pistol.
    public static Rectangle GetPistolUpgradeBounds(int screenWidth, int screenHeight) =>
        // Use the first row in the upgrades column.
        GetInfoBounds(screenWidth, screenHeight, 0, true);

    // Returns the clickable area for upgrading the shotgun.
    public static Rectangle GetShotgunUpgradeBounds(int screenWidth, int screenHeight) =>
        // Use the second row in the upgrades column.
        GetInfoBounds(screenWidth, screenHeight, 1, true);

    // Returns the clickable area for upgrading the AR M4.
    public static Rectangle GetArM4UpgradeBounds(int screenWidth, int screenHeight) =>
        // Use the third row in the upgrades column.
        GetInfoBounds(screenWidth, screenHeight, 2, true);

    // Calculates where an item's information and clickable area should appear.
    private static Rectangle GetInfoBounds(int screenWidth, int screenHeight, int index, bool upgrades)
    {
        // Get a size multiplier that fits the current window.
        float scale = UIHelper.GetScale(screenWidth, screenHeight);
        // Get the shop panel's position and size.
        Rectangle panel = GetPanelBounds(screenWidth, screenHeight);
        // Set the space between the panel edge and its contents.
        int padding = Math.Max(8, (int)(18 * scale));
        // Set the space between the two columns.
        int gap = Math.Max(6, (int)(12 * scale));
        // Calculate the width of each column.
        int columnWidth = (panel.Width - padding * 2 - gap) / 2;
        // Set the height of the column headings.
        int headerHeight = Math.Max(28, (int)(54 * scale));
        // Set the height of the area that shows the money balance.
        int balanceHeight = Math.Max(20, (int)(28 * scale));
        // Set the space between item rows.
        int rowGap = Math.Max(6, (int)(10 * scale));
        // Calculate each item row's height.
        int rowHeight = (panel.Height - padding * 2 - balanceHeight - headerHeight - rowGap * 3) / 3;
        // Choose an image slot size that fits inside a row.
        int slotSize = Math.Min(rowHeight - (int)(8 * scale), (int)(96 * scale));
        // Find the top edge of the shop contents.
        int contentTop = panel.Y + padding + balanceHeight;
        // Find the top edge of the selected item row.
        int rowY = contentTop + headerHeight + rowGap + index * (rowHeight + rowGap);
        // Set the height of the item's information area.
        int infoHeight = Math.Max(1, (int)(slotSize * 0.4f));
        // Put upgrade prices at the bottom, leaving room above for level details.
        int infoY = upgrades
            ? rowY + slotSize - infoHeight
            : rowY + (slotSize - infoHeight) / 2 + (int)(slotSize * 0.12f);
        // Use the right column for upgrades and the left column for shop items.
        int columnX = upgrades
            // This position is used for upgrade information.
            ? panel.X + padding + columnWidth + gap
            // This position is used for shop item information.
            : panel.X + padding;
        // Return the information area's position and size.
        return new Rectangle(
            // Place it beside the image slot.
            columnX + slotSize + gap / 2,
            // Use the vertical position calculated above.
            infoY,
            // Use the remaining width in the column.
            Math.Max(1, columnWidth - slotSize - gap / 2),
            // Use the calculated information height.
            infoHeight);
    }

    // Draws a card, its optional background, and its optional label.
    private static void DrawCard(
        // Tool used to draw images and text.
        SpriteBatch spriteBatch,
        // Font used for card text.
        SpriteFont font,
        // Small image used to draw solid shapes.
        Texture2D pixel,
        // Position and size of the card.
        Rectangle bounds,
        // Text shown inside the card.
        string label,
        // Size multiplier for the card.
        float scale,
        // Tells whether this card is a heading.
        bool isHeader,
        // Tells whether this card is an image slot.
        bool isWeaponSlot = false,
        // Tells whether to draw the card's background and border.
        bool drawBox = true,
        // Tells whether the label should be black.
        bool blackText = false,
        // Tells whether the label should be yellow.
        bool yellowText = false,
        // Optional background color for the card.
        Color? boxColor = null,
        // Tells whether the mouse is over the card.
        bool isHovered = false)
    {
        // Draw the card background and border when requested.
        if (drawBox)
        {
            // Draw the background using a color chosen from the card state.
            spriteBatch.Draw(
                // Use the small image to draw the background.
                pixel,
                // Use this card's position and size.
                bounds,
                // Use a hover color, a provided color, or a default color.
                isHovered
                    ? new Color(120, 100, 25, 235)
                    : boxColor ?? (isWeaponSlot
                        ? Color.White
                        : new Color(75, 75, 75, 235)));
            // Draw a border around the card.
            UIHelper.DrawOutline(
                // Pass the drawing tool.
                spriteBatch,
                // Pass the image used for the border.
                pixel,
                // Use this card's position and size.
                bounds,
                // Make the border yellow when the mouse is over the card.
                isHovered ? Color.Yellow : new Color(205, 215, 200));
        }

        // Do not draw text if the label is empty.
        if (label.Length == 0)
        {
            return;
        }

        // Choose a larger text size for headings and a smaller size for other cards.
        float textScale = (isHeader ? 0.52f : 0.36f) * scale;
        // Measure the label at its chosen size.
        Vector2 textSize = font.MeasureString(label) * textScale;
        // Center the label inside the card.
        Vector2 position = new(bounds.Center.X - textSize.X / 2, bounds.Center.Y - textSize.Y / 2);
        // Draw the card label.
        spriteBatch.DrawString(
            // Use the card font.
            font,
            // Draw this card's label.
            label,
            // Use the centered position.
            position,
            // Choose yellow, black, or red text.
            yellowText ? Color.Yellow : blackText ? Color.Black : Color.Red,
            // Do not rotate the text.
            0,
            // Start drawing from the text's top-left corner.
            Vector2.Zero,
            // Use the chosen text size.
            textScale,
            // Do not flip the text.
            SpriteEffects.None,
            // Draw at the default depth.
            0);
    }

    // Calculates a panel that fits in the center of the game window.
    private static Rectangle GetPanelBounds(int screenWidth, int screenHeight)
    {
        // Get a size multiplier that fits the current window.
        float scale = UIHelper.GetScale(screenWidth, screenHeight);
        // Set the panel width but leave space at the edges of the screen.
        int width = Math.Min(screenWidth - 32, (int)(860 * scale));
        // Set the panel height but leave space at the top and bottom.
        int height = Math.Min(screenHeight - 32, (int)(500 * scale));
        // Return a rectangle centered in the game window.
        return new Rectangle((screenWidth - width) / 2, (screenHeight - height) / 2, width, height);
    }
}
